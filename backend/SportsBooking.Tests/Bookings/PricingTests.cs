using Microsoft.Extensions.Options;
using SportsBooking.Application.Bookings.Pricing;
using SportsBooking.Application.Bookings.Pricing.Strategies;
using SportsBooking.Application.Memberships;
using SportsBooking.Application.Memberships.Factories;
using SportsBooking.Application.Common.Exceptions;
using SportsBooking.Domain.Entities;
using SportsBooking.Domain.Enums;
using SportsBooking.Infrastructure.Persistence.Repositories;
using SportsBooking.Tests.Persistence;

namespace SportsBooking.Tests.Bookings;

public class PricingTests : IDisposable
{
    private static readonly DateTime Now = new(2026, 12, 18, 10, 0, 0, DateTimeKind.Utc);
    private readonly SqliteTestDatabase _database = new();
    private readonly User _user = new("price@test.com", "hash", "Price");
    private readonly SportType _sport = new("Pricing");
    private readonly SportType _otherSport = new("Other");
    private readonly SportCenter _center = new("Center", "Lviv", "Street 1");

    public void Dispose() => _database.Dispose();

    private static readonly LoyaltyPricingStrategyResolver Strategies = new(
        [new StandardPricingStrategy(), new PremiumPricingStrategy(), new CorporatePricingStrategy()]);

    private async Task<TimeSlot> SeedAsync(HallType hallType, bool section, params object[] extra)
    {
        var hall = new Hall(_center.Id, _sport.Id, "Hall", hallType, 20, 400m);
        var sectionEntity = section ? new Section(_sport.Id, hall.Id, null, "Section", SkillLevel.Beginner, AgeCategory.Adults, 10, 200m) : null;
        var slot = sectionEntity is null
            ? TimeSlot.ForHall(hall, Now.AddDays(1), Now.AddDays(1).AddHours(1))
            : TimeSlot.ForSection(sectionEntity, Now.AddDays(1), Now.AddDays(1).AddHours(1));

        await using var context = _database.CreateContext();
        context.AddRange(_user, _sport, _otherSport, _center, hall, slot);
        if (sectionEntity is not null)
        {
            context.Add(sectionEntity);
        }

        context.AddRange(extra);
        await context.SaveChangesAsync();

        typeof(TimeSlot).GetProperty(nameof(TimeSlot.Hall))!.SetValue(slot, hall);
        typeof(TimeSlot).GetProperty(nameof(TimeSlot.Section))!.SetValue(slot, sectionEntity);
        return slot;
    }

    private async Task<PriceQuote> QuoteAsync(TimeSlot slot, LoyaltyCardType cardType)
    {
        await using var context = _database.CreateContext();
        var calculator = BookingPriceCalculatorFactory.Create(
            new MembershipRepository(context), Strategies, new Repository<Promotion>(context));
        return await calculator.CalculateAsync(new PricingContext(_user, slot, cardType, Now));
    }

    [Fact]
    public async Task StandardCard_WithoutPromotions_PaysFullPrice()
    {
        var slot = await SeedAsync(HallType.Gym, section: true);

        var quote = await QuoteAsync(slot, LoyaltyCardType.Standard);

        Assert.Equal(200m, quote.FinalPrice);
        Assert.Empty(quote.Adjustments);
    }

    [Fact]
    public async Task LoyaltyAndPromotion_AreAppliedOneAfterAnother()
    {
        var promotion = new Promotion("Promo", "Desc", 20, Now.AddDays(-1), Now.AddDays(5), _sport.Id);
        var ignored = new Promotion("Other sport", "Desc", 50, Now.AddDays(-1), Now.AddDays(5), _otherSport.Id);
        var slot = await SeedAsync(HallType.Gym, section: true, promotion, ignored);

        var quote = await QuoteAsync(slot, LoyaltyCardType.Corporate);

        Assert.Equal(["loyalty", "promotion"], quote.Adjustments.Select(a => a.Code));
        Assert.Equal(30m, quote.Adjustments[0].Amount);
        Assert.Equal(34m, quote.Adjustments[1].Amount);
        Assert.Equal(136m, quote.FinalPrice);
        Assert.Equal(promotion.Id, quote.PromotionId);
    }

    [Fact]
    public async Task PremiumCard_GetsPoolForFree()
    {
        var pool = await SeedAsync(HallType.Pool, section: false);

        var premium = await QuoteAsync(pool, LoyaltyCardType.Premium);
        var standard = await QuoteAsync(pool, LoyaltyCardType.Standard);

        Assert.Equal(0m, premium.FinalPrice);
        Assert.Equal("premium_pool", Assert.Single(premium.Adjustments).Code);
        Assert.Equal(400m, standard.FinalPrice);
    }

    [Fact]
    public async Task PaidMembership_CoversSectionAndStopsFurtherDiscounts()
    {
        var membership = new Membership(_user.Id, MembershipType.Monthly, "Monthly", Now.AddDays(-1), Now.AddDays(29), null, 1500m);
        membership.MarkPaid();
        var unpaid = new Membership(_user.Id, MembershipType.Single, "Single", Now.AddDays(-1), Now.AddDays(29), 1, 250m);
        var promotion = new Promotion("Promo", "Desc", 20, Now.AddDays(-1), Now.AddDays(5));
        var slot = await SeedAsync(HallType.Gym, section: true, membership, unpaid, promotion);

        var quote = await QuoteAsync(slot, LoyaltyCardType.Premium);

        Assert.Equal(0m, quote.FinalPrice);
        Assert.Equal(membership.Id, quote.MembershipId);
        Assert.Equal("membership", Assert.Single(quote.Adjustments).Code);
        Assert.Null(quote.PromotionId);
    }

    [Fact]
    public async Task Membership_DoesNotCoverHallRental()
    {
        var membership = new Membership(_user.Id, MembershipType.Monthly, "Monthly", Now.AddDays(-1), Now.AddDays(29), null, 1500m);
        membership.MarkPaid();
        var slot = await SeedAsync(HallType.Court, section: false, membership);

        var quote = await QuoteAsync(slot, LoyaltyCardType.Standard);

        Assert.Equal(400m, quote.FinalPrice);
        Assert.Null(quote.MembershipId);
    }

    [Theory]
    [InlineData(LoyaltyCardType.Standard, 0, 35, 10)]
    [InlineData(LoyaltyCardType.Premium, 50, 70, 20)]
    [InlineData(LoyaltyCardType.Corporate, 75, 30, 15)]
    public void Strategies_DefineDiscountAndBonus(LoyaltyCardType type, int discount, int bonusFor500, int bonusForFree)
    {
        var strategy = Strategies.Resolve(type);

        Assert.Equal(discount, strategy.CalculateDiscount(500m)?.Amount ?? 0m);
        Assert.Equal(bonusFor500, strategy.CalculateBonusPoints(500m));
        Assert.Equal(bonusForFree, strategy.CalculateBonusPoints(0m));
    }

    [Fact]
    public async Task BonusPoints_AreCappedByBalanceAndShareOfPrice()
    {
        var slot = await SeedAsync(HallType.Gym, section: true);
        await using var context = _database.CreateContext();
        var calculator = BookingPriceCalculatorFactory.Create(
            new MembershipRepository(context), Strategies, new Repository<Promotion>(context), 50);

        var capped = await calculator.CalculateAsync(new PricingContext(_user, slot, LoyaltyCardType.Standard, Now, 500, 300));
        var byBalance = await calculator.CalculateAsync(new PricingContext(_user, slot, LoyaltyCardType.Standard, Now, 40, 300));

        Assert.Equal(100, capped.BonusPointsUsed);
        Assert.Equal(100m, capped.FinalPrice);
        Assert.Equal(40, byBalance.BonusPointsUsed);
        Assert.Equal(160m, byBalance.FinalPrice);
    }

    [Fact]
    public void PriceQuote_NeverGoesBelowZero()
    {
        var quote = PriceQuote.Full(100m)
            .With(new PriceAdjustment("a", "A", 70m))
            .With(new PriceAdjustment("b", "B", 70m))
            .With(new PriceAdjustment("c", "C", 10m));

        Assert.Equal(0m, quote.FinalPrice);
        Assert.Equal([70m, 30m], quote.Adjustments.Select(a => a.Amount));
    }

    [Fact]
    public void MembershipFactories_CreateEachType()
    {
        var provider = new MembershipFactoryProvider(Options.Create(new MembershipOptions()));

        var single = provider.Get(MembershipType.Single).Create(_user.Id, Now, null);
        var monthly = provider.Get(MembershipType.Monthly).Create(_user.Id, Now, null);
        var corporate = provider.Get(MembershipType.Corporate).Create(_user.Id, Now, " ТОВ Спорт ");

        Assert.Equal(1, single.VisitsLeft);
        Assert.True(monthly.IsUnlimited);
        Assert.Equal(Now.AddDays(30), monthly.ExpiresAt);
        Assert.Equal("ТОВ Спорт", corporate.CompanyName);
        Assert.Contains("ТОВ Спорт", corporate.Title);
        Assert.False(single.IsPaid);
        Assert.Equal(3, provider.All.Count);
        Assert.True(provider.Get(MembershipType.Corporate).Describe().RequiresCompany);
        Assert.Throws<ValidationException>(() => provider.Get((MembershipType)99));
    }
}
