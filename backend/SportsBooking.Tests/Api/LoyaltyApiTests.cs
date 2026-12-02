using System.Net;
using System.Net.Http.Json;
using SportsBooking.Application.Bookings;
using SportsBooking.Application.Bookings.Pricing;
using SportsBooking.Application.Catalog;
using SportsBooking.Application.Loyalty;
using SportsBooking.Application.Memberships;
using SportsBooking.Application.Payments;
using SportsBooking.Domain.Enums;

namespace SportsBooking.Tests.Api;

public class LoyaltyApiTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private static async Task<T> ReadAsync<T>(HttpResponseMessage response)
    {
        Assert.True(response.IsSuccessStatusCode, await response.Content.ReadAsStringAsync());
        return (await response.Content.ReadFromJsonAsync<T>(JsonDefaults.Options))!;
    }

    private Task<HttpClient> AdminAsync() => factory.CreateAuthorizedClientAsync(ApiFactory.AdminEmail, ApiFactory.AdminPassword);

    private async Task<TimeSlotDto> AdultSectionSlotAsync(int skip)
    {
        var client = factory.CreateClient();
        var sections = await client.GetFromJsonAsync<List<SectionDto>>("/api/sections?ageCategory=Adults", JsonDefaults.Options);
        var ids = sections!.Select(s => s.Id).ToHashSet();
        var slots = await client.GetFromJsonAsync<List<TimeSlotDto>>("/api/slots?type=Section&onlyAvailable=true", JsonDefaults.Options);
        return slots!.Where(s => ids.Contains(s.SectionId!.Value)).Skip(skip).First();
    }

    private static Task<LoyaltyCardDto?> CardAsync(HttpClient client) =>
        client.GetFromJsonAsync<LoyaltyCardDto>("/api/loyalty/card", JsonDefaults.Options);

    [Fact]
    public async Task NewUser_GetsStandardCardWithWelcomeBonus()
    {
        var client = await factory.RegisterClientAsync();

        var card = (await CardAsync(client))!;

        Assert.Equal(LoyaltyCardType.Standard, card.Type);
        Assert.Matches(@"^SB-\d{4}-\d{4}-\d{4}$", card.Number);
        Assert.Equal(50, card.BonusBalance);
        Assert.Equal(450, card.PointsToPremium);
        Assert.False(card.Benefits.FreePoolAccess);
        Assert.Equal(BonusTransactionType.Adjustment, Assert.Single(card.RecentTransactions).Type);

        var benefits = await factory.CreateClient().GetFromJsonAsync<Dictionary<LoyaltyCardType, LoyaltyBenefitsDto>>("/api/loyalty/benefits", JsonDefaults.Options);
        Assert.True(benefits![LoyaltyCardType.Premium].FreePoolAccess);
    }

    [Fact]
    public async Task BonusPoints_PayPartOfBooking_AndReturnOnCancel()
    {
        var client = await factory.RegisterClientAsync();
        var slot = await AdultSectionSlotAsync(8);

        var quote = await client.GetFromJsonAsync<PriceQuoteDto>($"/api/bookings/quote?timeSlotId={slot.Id}&bonusPoints=1000", JsonDefaults.Options);
        Assert.Equal(50, quote!.BonusPointsUsed);

        var booking = await ReadAsync<BookingDto>(await client.PostAsJsonAsync("/api/bookings", new CreateBookingRequest(slot.Id, null, 30)));
        Assert.Equal(30, booking.BonusPointsUsed);
        Assert.Equal(booking.BasePrice - booking.DiscountAmount, booking.FinalPrice);
        Assert.Equal(20, (await CardAsync(client))!.BonusBalance);

        await ReadAsync<BookingDto>(await client.PostAsJsonAsync($"/api/bookings/{booking.Id}/cancel", new CancelBookingRequest(null)));

        var transactions = await client.GetFromJsonAsync<List<BonusTransactionDto>>("/api/loyalty/transactions", JsonDefaults.Options);
        Assert.Equal(50, (await CardAsync(client))!.BonusBalance);
        Assert.Contains(transactions!, t => t is { Type: BonusTransactionType.Redemption, Points: -30 });
        Assert.Contains(transactions!, t => t is { Type: BonusTransactionType.Refund, Points: 30 });
    }

    [Fact]
    public async Task CompletedBooking_AccruesBonusOnce()
    {
        var client = await factory.RegisterClientAsync();
        var admin = await AdminAsync();
        var slot = await AdultSectionSlotAsync(9);
        var booking = await ReadAsync<BookingDto>(await client.PostAsJsonAsync("/api/bookings", new CreateBookingRequest(slot.Id, null)));
        await ReadAsync<BookingPaymentResult>(await client.PostAsJsonAsync($"/api/bookings/{booking.Id}/pay", new PayRequest("tok_visa")));

        var completed = await ReadAsync<BookingDto>(await admin.PostAsync($"/api/admin/bookings/{booking.Id}/complete", null));

        var expected = 10 + (int)Math.Floor(booking.FinalPrice * 0.05m);
        Assert.Equal(expected, completed.BonusPointsEarned);
        var card = (await CardAsync(client))!;
        Assert.Equal(50 + expected, card.BonusBalance);
        Assert.Equal(booking.Id, card.RecentTransactions.First(t => t.Type == BonusTransactionType.Accrual).BookingId);
    }

    [Fact]
    public async Task ReachingThreshold_UpgradesToPremium_WithFreePool()
    {
        var client = await factory.RegisterClientAsync();
        var admin = await AdminAsync();
        var cardId = (await CardAsync(client))!.Id;

        var upgraded = await ReadAsync<LoyaltyCardDto>(await admin.PostAsJsonAsync($"/api/admin/loyalty-cards/{cardId}/bonus", new AdjustBonusRequest(450, "Компенсація")));

        Assert.Equal(LoyaltyCardType.Premium, upgraded.Type);
        Assert.Null(upgraded.PointsToPremium);
        Assert.Equal(10m, upgraded.Benefits.DiscountPercent);

        var pool = (await factory.CreateClient().GetFromJsonAsync<List<TimeSlotDto>>("/api/slots?type=Hall&onlyAvailable=true", JsonDefaults.Options))!
            .First(s => s.HallName.Contains("асейн"));
        var quote = await client.GetFromJsonAsync<PriceQuoteDto>($"/api/bookings/quote?timeSlotId={pool.Id}", JsonDefaults.Options);
        Assert.Equal(0m, quote!.FinalPrice);
        Assert.Equal("premium_pool", Assert.Single(quote.Adjustments).Code);
    }

    [Fact]
    public async Task PaidCorporateMembership_SwitchesCardToCorporate()
    {
        var client = await factory.RegisterClientAsync();
        var membership = await ReadAsync<MembershipDto>(await client.PostAsJsonAsync("/api/memberships", new PurchaseMembershipRequest(MembershipType.Corporate, null, "ТОВ Рух")));

        Assert.Equal(LoyaltyCardType.Standard, (await CardAsync(client))!.Type);
        await ReadAsync<MembershipPaymentResult>(await client.PostAsJsonAsync($"/api/memberships/{membership.Id}/pay", new PayRequest("tok_visa")));

        Assert.Equal(LoyaltyCardType.Corporate, (await CardAsync(client))!.Type);
    }

    [Fact]
    public async Task Admin_ManagesCards()
    {
        var client = await factory.RegisterClientAsync();
        var admin = await AdminAsync();
        var card = (await CardAsync(client))!;

        Assert.Equal(HttpStatusCode.Forbidden, (await client.GetAsync("/api/admin/loyalty-cards")).StatusCode);

        var found = await admin.GetFromJsonAsync<List<AdminLoyaltyCardDto>>($"/api/admin/loyalty-cards?search={card.Number}", JsonDefaults.Options);
        Assert.Equal("Test User", Assert.Single(found!).UserFullName);

        var changed = await ReadAsync<LoyaltyCardDto>(await admin.PutAsJsonAsync($"/api/admin/loyalty-cards/{card.Id}/type", new ChangeCardTypeRequest(LoyaltyCardType.Corporate)));
        Assert.Equal(LoyaltyCardType.Corporate, changed.Type);

        var corporate = await admin.GetFromJsonAsync<List<AdminLoyaltyCardDto>>("/api/admin/loyalty-cards?type=Corporate", JsonDefaults.Options);
        Assert.Contains(corporate!, c => c.Id == card.Id);

        var tooMuch = await admin.PostAsJsonAsync($"/api/admin/loyalty-cards/{card.Id}/bonus", new AdjustBonusRequest(-1000, "Списання"));
        Assert.Equal(HttpStatusCode.BadRequest, tooMuch.StatusCode);

        var reduced = await ReadAsync<LoyaltyCardDto>(await admin.PostAsJsonAsync($"/api/admin/loyalty-cards/{card.Id}/bonus", new AdjustBonusRequest(-20, "Коригування")));
        Assert.Equal(30, reduced.BonusBalance);
        Assert.Equal(50, reduced.TotalEarned);
    }

    [Fact]
    public async Task DemoUser_HasSeededCard()
    {
        var demo = await factory.CreateAuthorizedClientAsync(ApiFactory.UserEmail, ApiFactory.UserPassword);

        var card = (await CardAsync(demo))!;

        Assert.Equal(LoyaltyCardType.Standard, card.Type);
        Assert.True(card.BonusBalance >= 0);
        Assert.True(card.TotalEarned >= 150);
    }
}
