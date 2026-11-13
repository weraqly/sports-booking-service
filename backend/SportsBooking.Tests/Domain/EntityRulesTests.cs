using SportsBooking.Domain.Common;
using SportsBooking.Domain.Entities;
using SportsBooking.Domain.Enums;
using SportsBooking.Domain.Events;

namespace SportsBooking.Tests.Domain;

public class EntityRulesTests
{
    private static readonly DateTime Now = new(2026, 12, 18, 10, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void TimeSlot_ForHall_CalculatesPriceAndHasSinglePlace()
    {
        var hall = new Hall(Guid.NewGuid(), Guid.NewGuid(), "Main", HallType.Court, 20, 400m);

        var slot = TimeSlot.ForHall(hall, Now, Now.AddMinutes(90));

        Assert.Equal(600m, slot.Price);
        Assert.Equal(1, slot.Capacity);
        Assert.Equal(BookingType.Hall, slot.BookingType);
    }

    [Fact]
    public void TimeSlot_Reserve_WhenFull_Throws()
    {
        var hall = new Hall(Guid.NewGuid(), Guid.NewGuid(), "Main", HallType.Court, 20, 400m);
        var slot = TimeSlot.ForHall(hall, Now, Now.AddHours(1));

        slot.Reserve();

        Assert.False(slot.HasFreePlaces);
        Assert.Throws<DomainException>(slot.Reserve);
        slot.Release();
        Assert.True(slot.HasFreePlaces);
    }

    [Fact]
    public void Membership_WithVisits_DecrementsAndExpires()
    {
        var membership = new Membership(Guid.NewGuid(), MembershipType.Single, "One visit", Now, Now.AddDays(30), 1, 150m);
        membership.MarkPaid();

        Assert.True(membership.IsValidAt(Now.AddDays(1)));
        membership.UseVisit(Now.AddDays(1));

        Assert.Equal(0, membership.VisitsLeft);
        Assert.False(membership.IsValidAt(Now.AddDays(2)));
        Assert.Throws<DomainException>(() => membership.UseVisit(Now.AddDays(2)));
    }

    [Fact]
    public void Membership_Unpaid_IsNotValid()
    {
        var membership = new Membership(Guid.NewGuid(), MembershipType.Monthly, "Month", Now, Now.AddDays(30), null, 900m);

        Assert.False(membership.IsValidAt(Now.AddDays(1)));
    }

    [Fact]
    public void Membership_Corporate_RequiresCompany()
    {
        Assert.Throws<DomainException>(() =>
            new Membership(Guid.NewGuid(), MembershipType.Corporate, "Corp", Now, Now.AddDays(30), null, 500m));
    }

    [Fact]
    public void LoyaltyCard_AccrueAndRedeem_TracksBalance()
    {
        var card = new LoyaltyCard(Guid.NewGuid(), "SB-0001", LoyaltyCardType.Standard, Now);

        card.Accrue(50, "Booking", Now);
        card.Redeem(20, "Discount", Now);

        Assert.Equal(30, card.BonusBalance);
        Assert.Equal(50, card.TotalEarned);
        Assert.Equal(2, card.Transactions.Count);
        Assert.Contains(card.DomainEvents, e => e is BonusPointsAccruedEvent);
        Assert.Throws<DomainException>(() => card.Redeem(100, "Too much", Now));
    }

    [Fact]
    public void Promotion_AppliesOnlyInPeriodAndSport()
    {
        var sportId = Guid.NewGuid();
        var promotion = new Promotion("Winter", "Winter sale", 20, Now, Now.AddDays(10), sportId);

        Assert.True(promotion.IsApplicable(Now.AddDays(1), sportId));
        Assert.False(promotion.IsApplicable(Now.AddDays(1), Guid.NewGuid()));
        Assert.False(promotion.IsApplicable(Now.AddDays(11), sportId));
        Assert.Equal(40m, promotion.DiscountFor(200m));
    }

    [Fact]
    public void User_AgeAt_AccountsForBirthday()
    {
        var user = new User("A@Mail.com", "hash", "Test User");
        user.UpdateProfile("Test User", null, new DateOnly(2000, 12, 20), null);

        Assert.Equal("a@mail.com", user.Email);
        Assert.Equal(25, user.AgeAt(new DateOnly(2026, 12, 18)));
        Assert.Equal(26, user.AgeAt(new DateOnly(2026, 12, 20)));
    }
}
