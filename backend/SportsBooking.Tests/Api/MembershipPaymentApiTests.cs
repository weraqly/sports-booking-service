using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using SportsBooking.Application.Bookings;
using SportsBooking.Application.Bookings.Pricing;
using SportsBooking.Application.Catalog;
using SportsBooking.Application.Memberships;
using SportsBooking.Application.Payments;
using SportsBooking.Domain.Enums;

namespace SportsBooking.Tests.Api;

public class MembershipPaymentApiTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private static async Task<T> ReadAsync<T>(HttpResponseMessage response)
    {
        Assert.True(response.IsSuccessStatusCode, await response.Content.ReadAsStringAsync());
        return (await response.Content.ReadFromJsonAsync<T>(JsonDefaults.Options))!;
    }

    private static async Task<string?> ErrorCodeAsync(HttpResponseMessage response)
    {
        using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        return document.RootElement.TryGetProperty("code", out var code) ? code.GetString() : null;
    }

    private async Task<TimeSlotDto> AdultSectionSlotAsync(int skip)
    {
        var client = factory.CreateClient();
        var sections = await client.GetFromJsonAsync<List<SectionDto>>("/api/sections?ageCategory=Adults", JsonDefaults.Options);
        var ids = sections!.Select(s => s.Id).ToHashSet();
        var slots = await client.GetFromJsonAsync<List<TimeSlotDto>>("/api/slots?type=Section&onlyAvailable=true", JsonDefaults.Options);
        return slots!.Where(s => ids.Contains(s.SectionId!.Value)).Skip(skip).First();
    }

    [Fact]
    public async Task Plans_ArePublic()
    {
        var plans = await factory.CreateClient().GetFromJsonAsync<List<MembershipPlanDto>>("/api/memberships/plans", JsonDefaults.Options);

        Assert.Equal([MembershipType.Single, MembershipType.Monthly, MembershipType.Corporate], plans!.Select(p => p.Type));
        Assert.Equal(1500m, plans![1].Price);
    }

    [Fact]
    public async Task SingleMembership_PaidAndUsedForBooking_ReturnsVisitOnCancel()
    {
        var client = await factory.RegisterClientAsync();

        var membership = await ReadAsync<MembershipDto>(await client.PostAsJsonAsync("/api/memberships", new PurchaseMembershipRequest(MembershipType.Single, null, null)));
        Assert.False(membership.IsActive);

        var declined = await client.PostAsJsonAsync($"/api/memberships/{membership.Id}/pay", new PayRequest("tok_insufficient_funds"));
        Assert.Equal(HttpStatusCode.PaymentRequired, declined.StatusCode);
        Assert.Equal("insufficient_funds", await ErrorCodeAsync(declined));

        var paid = await ReadAsync<MembershipPaymentResult>(await client.PostAsJsonAsync($"/api/memberships/{membership.Id}/pay", new PayRequest("tok_visa")));
        Assert.True(paid.Membership.IsActive);
        Assert.Equal(250m, paid.Payment.Amount);

        var slot = await AdultSectionSlotAsync(5);
        var quote = await client.GetFromJsonAsync<PriceQuoteDto>($"/api/bookings/quote?timeSlotId={slot.Id}", JsonDefaults.Options);
        Assert.Equal(0m, quote!.FinalPrice);
        Assert.Equal(membership.Id, quote.MembershipId);

        var booking = await ReadAsync<BookingDto>(await client.PostAsJsonAsync("/api/bookings", new CreateBookingRequest(slot.Id, null)));
        Assert.Equal(0m, booking.FinalPrice);
        Assert.Equal(membership.Id, booking.MembershipId);

        var confirmed = await ReadAsync<BookingDto>(await client.PostAsync($"/api/bookings/{booking.Id}/confirm", null));
        Assert.Equal(BookingStatus.Confirmed, confirmed.Status);

        var mine = await client.GetFromJsonAsync<List<MembershipDto>>("/api/memberships", JsonDefaults.Options);
        Assert.Equal(0, Assert.Single(mine!).VisitsLeft);

        await ReadAsync<BookingDto>(await client.PostAsJsonAsync($"/api/bookings/{booking.Id}/cancel", new CancelBookingRequest(null)));
        mine = await client.GetFromJsonAsync<List<MembershipDto>>("/api/memberships", JsonDefaults.Options);
        Assert.Equal(1, Assert.Single(mine!).VisitsLeft);

        var payments = await client.GetFromJsonAsync<List<PaymentDto>>("/api/payments", JsonDefaults.Options);
        Assert.Equal([PaymentStatus.Succeeded, PaymentStatus.Failed], payments!.OrderByDescending(p => p.Status == PaymentStatus.Succeeded).Select(p => p.Status));
    }

    [Fact]
    public async Task CorporateMembership_RequiresCompany_AndUnpaidCanBeCancelled()
    {
        var client = await factory.RegisterClientAsync();

        var invalid = await client.PostAsJsonAsync("/api/memberships", new PurchaseMembershipRequest(MembershipType.Corporate, null, null));
        Assert.Equal(HttpStatusCode.BadRequest, invalid.StatusCode);

        var past = await client.PostAsJsonAsync("/api/memberships", new PurchaseMembershipRequest(MembershipType.Monthly, DateOnly.FromDateTime(DateTime.UtcNow).AddDays(-3), null));
        Assert.Equal(HttpStatusCode.BadRequest, past.StatusCode);

        var corporate = await ReadAsync<MembershipDto>(await client.PostAsJsonAsync("/api/memberships", new PurchaseMembershipRequest(MembershipType.Corporate, null, "ТОВ Рух")));
        Assert.Equal("ТОВ Рух", corporate.CompanyName);
        Assert.Null(corporate.VisitsLeft);

        var cancelled = await ReadAsync<MembershipDto>(await client.PostAsync($"/api/memberships/{corporate.Id}/cancel", null));
        Assert.True(cancelled.IsCancelled);
        Assert.Equal(HttpStatusCode.Conflict, (await client.PostAsJsonAsync($"/api/memberships/{corporate.Id}/pay", new PayRequest("tok_visa"))).StatusCode);
    }

    [Fact]
    public async Task DeclinedBookingPayment_KeepsBookingPending_AndAdminSeesPayments()
    {
        var client = await factory.RegisterClientAsync();
        var slot = await AdultSectionSlotAsync(6);
        var booking = await ReadAsync<BookingDto>(await client.PostAsJsonAsync("/api/bookings", new CreateBookingRequest(slot.Id, null)));

        var declined = await client.PostAsJsonAsync($"/api/bookings/{booking.Id}/pay", new PayRequest("tok_declined"));
        Assert.Equal(HttpStatusCode.PaymentRequired, declined.StatusCode);
        Assert.Equal("card_declined", await ErrorCodeAsync(declined));
        Assert.Equal(BookingStatus.Pending, (await client.GetFromJsonAsync<BookingDto>($"/api/bookings/{booking.Id}", JsonDefaults.Options))!.Status);

        var stranger = await factory.RegisterClientAsync();
        Assert.Equal(HttpStatusCode.NotFound, (await stranger.PostAsJsonAsync($"/api/bookings/{booking.Id}/pay", new PayRequest("tok_visa"))).StatusCode);

        var admin = await factory.CreateAuthorizedClientAsync(ApiFactory.AdminEmail, ApiFactory.AdminPassword);
        var failed = await admin.GetFromJsonAsync<List<PaymentDto>>("/api/admin/payments?status=Failed", JsonDefaults.Options);
        Assert.Contains(failed!, p => p.BookingId == booking.Id);
        Assert.Equal(HttpStatusCode.Forbidden, (await client.GetAsync("/api/admin/payments")).StatusCode);
    }
}
