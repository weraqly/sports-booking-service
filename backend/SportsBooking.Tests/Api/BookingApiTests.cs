using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using SportsBooking.Application.Bookings;
using SportsBooking.Application.Bookings.Pricing;
using SportsBooking.Application.Catalog;
using SportsBooking.Application.Catalog.Admin;
using SportsBooking.Application.Payments;
using SportsBooking.Domain.Enums;

namespace SportsBooking.Tests.Api;

public class BookingApiTests(ApiFactory factory) : IClassFixture<ApiFactory>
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

    private async Task<List<TimeSlotDto>> SlotsAsync(string query)
    {
        var client = factory.CreateClient();
        return (await client.GetFromJsonAsync<List<TimeSlotDto>>($"/api/slots?{query}", JsonDefaults.Options))!;
    }

    private async Task<TimeSlotDto> AdultSectionSlotAsync(int skip = 0)
    {
        var sections = await factory.CreateClient().GetFromJsonAsync<List<SectionDto>>("/api/sections?ageCategory=Adults", JsonDefaults.Options);
        var adultSectionIds = sections!.Select(s => s.Id).ToHashSet();
        var slots = await SlotsAsync("type=Section&onlyAvailable=true");
        return slots.Where(s => adultSectionIds.Contains(s.SectionId!.Value)).Skip(skip).First();
    }

    [Fact]
    public async Task Booking_CreateConfirmListAndCancel()
    {
        var client = await factory.RegisterClientAsync();
        var slot = await AdultSectionSlotAsync();

        var quote = await client.GetFromJsonAsync<PriceQuoteDto>($"/api/bookings/quote?timeSlotId={slot.Id}", JsonDefaults.Options);
        Assert.Equal(slot.Price, quote!.BasePrice);

        var created = await client.PostAsJsonAsync("/api/bookings", new CreateBookingRequest(slot.Id, "Перше заняття"));
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        var booking = await ReadAsync<BookingDto>(created);
        Assert.Equal(BookingStatus.Pending, booking.Status);
        Assert.Equal(quote.FinalPrice, booking.FinalPrice);
        Assert.Equal(slot.BookedCount + 1, booking.Slot.BookedCount);
        Assert.True(booking.CanCancel);

        var duplicate = await client.PostAsJsonAsync("/api/bookings", new CreateBookingRequest(slot.Id, null));
        Assert.Equal(HttpStatusCode.Conflict, duplicate.StatusCode);
        Assert.Equal("already_booked", await ErrorCodeAsync(duplicate));

        var confirmWithoutPayment = await client.PostAsync($"/api/bookings/{booking.Id}/confirm", null);
        Assert.Equal("payment_required", await ErrorCodeAsync(confirmWithoutPayment));

        var paid = await ReadAsync<BookingPaymentResult>(await client.PostAsJsonAsync($"/api/bookings/{booking.Id}/pay", new PayRequest("tok_visa")));
        var confirmed = paid.Booking;
        Assert.Equal(BookingStatus.Confirmed, confirmed.Status);
        Assert.Equal(PaymentStatus.Succeeded, paid.Payment.Status);
        Assert.NotNull(confirmed.ConfirmedAt);

        var upcoming = await client.GetFromJsonAsync<List<BookingDto>>("/api/bookings?upcoming=true", JsonDefaults.Options);
        Assert.Contains(upcoming!, b => b.Id == booking.Id);

        var cancelled = await ReadAsync<BookingDto>(await client.PostAsJsonAsync($"/api/bookings/{booking.Id}/cancel", new CancelBookingRequest("Змінились плани")));
        Assert.Equal(BookingStatus.Cancelled, cancelled.Status);
        Assert.Equal("Змінились плани", cancelled.CancellationReason);
        Assert.Equal(slot.BookedCount, cancelled.Slot.BookedCount);

        var payments = await client.GetFromJsonAsync<List<PaymentDto>>("/api/payments", JsonDefaults.Options);
        Assert.Equal(PaymentStatus.Refunded, Assert.Single(payments!).Status);

        var again = await client.PostAsJsonAsync($"/api/bookings/{booking.Id}/pay", new PayRequest("tok_visa"));
        Assert.Equal(HttpStatusCode.Conflict, again.StatusCode);
    }

    [Fact]
    public async Task HallSlot_SecondUserGetsSlotFull()
    {
        var first = await factory.RegisterClientAsync();
        var second = await factory.RegisterClientAsync();
        var slot = (await SlotsAsync("type=Hall&onlyAvailable=true")).Last();

        await ReadAsync<BookingDto>(await first.PostAsJsonAsync("/api/bookings", new CreateBookingRequest(slot.Id, null)));
        var rejected = await second.PostAsJsonAsync("/api/bookings", new CreateBookingRequest(slot.Id, null));

        Assert.Equal(HttpStatusCode.Conflict, rejected.StatusCode);
        Assert.Equal("slot_full", await ErrorCodeAsync(rejected));
    }

    [Fact]
    public async Task ChildCannotBookAdultSection()
    {
        var child = await factory.RegisterClientAsync(DateOnly.FromDateTime(DateTime.UtcNow).AddYears(-9));
        var slot = await AdultSectionSlotAsync(1);

        var rejected = await child.PostAsJsonAsync("/api/bookings", new CreateBookingRequest(slot.Id, null));

        Assert.Equal(HttpStatusCode.Conflict, rejected.StatusCode);
        Assert.Equal("age_mismatch", await ErrorCodeAsync(rejected));
    }

    [Fact]
    public async Task DailyLimit_RejectsFourthBookingOnSameDay()
    {
        var client = await factory.RegisterClientAsync();
        var slots = await SlotsAsync("type=Hall&onlyAvailable=true");
        var sameDay = slots
            .GroupBy(s => s.StartsAt.Date)
            .First(g => g.Count() >= 4)
            .Take(4)
            .ToList();

        for (var i = 0; i < 3; i++)
        {
            await ReadAsync<BookingDto>(await client.PostAsJsonAsync("/api/bookings", new CreateBookingRequest(sameDay[i].Id, null)));
        }

        var rejected = await client.PostAsJsonAsync("/api/bookings", new CreateBookingRequest(sameDay[3].Id, null));
        Assert.Equal(HttpStatusCode.Conflict, rejected.StatusCode);
        Assert.Equal("daily_limit", await ErrorCodeAsync(rejected));
    }

    [Fact]
    public async Task OtherUsers_CannotSeeOrCancelBooking()
    {
        var owner = await factory.RegisterClientAsync();
        var stranger = await factory.RegisterClientAsync();
        var slot = await AdultSectionSlotAsync(2);
        var booking = await ReadAsync<BookingDto>(await owner.PostAsJsonAsync("/api/bookings", new CreateBookingRequest(slot.Id, null)));

        Assert.Equal(HttpStatusCode.NotFound, (await stranger.GetAsync($"/api/bookings/{booking.Id}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await stranger.PostAsJsonAsync($"/api/bookings/{booking.Id}/cancel", new CancelBookingRequest(null))).StatusCode);
        Assert.Empty((await stranger.GetFromJsonAsync<List<BookingDto>>("/api/bookings", JsonDefaults.Options))!);
    }

    [Fact]
    public async Task CancellationDeadline_AppliesToUsersButNotAdmins()
    {
        var admin = await factory.CreateAuthorizedClientAsync(ApiFactory.AdminEmail, ApiFactory.AdminPassword);
        var user = await factory.RegisterClientAsync();
        var halls = await admin.GetFromJsonAsync<List<HallDto>>("/api/admin/halls?type=Gym", JsonDefaults.Options);
        var start = DateTime.UtcNow.AddMinutes(70);
        var soonSlot = await ReadAsync<TimeSlotDto>(await admin.PostAsJsonAsync("/api/admin/slots",
            new CreateTimeSlotRequest(halls![0].Id, null, start, start.AddMinutes(30))));

        var booking = await ReadAsync<BookingDto>(await user.PostAsJsonAsync("/api/bookings", new CreateBookingRequest(soonSlot.Id, null)));
        Assert.False(booking.CanCancel);

        var rejected = await user.PostAsJsonAsync($"/api/bookings/{booking.Id}/cancel", new CancelBookingRequest(null));
        Assert.Equal(HttpStatusCode.Conflict, rejected.StatusCode);
        Assert.Equal("cancellation_deadline", await ErrorCodeAsync(rejected));

        var cancelled = await ReadAsync<BookingDto>(await admin.PostAsJsonAsync($"/api/admin/bookings/{booking.Id}/cancel", new CancelBookingRequest("Технічні роботи")));
        Assert.Equal(BookingStatus.Cancelled, cancelled.Status);
    }

    [Fact]
    public async Task Admin_ListsAndCompletesBookings()
    {
        var admin = await factory.CreateAuthorizedClientAsync(ApiFactory.AdminEmail, ApiFactory.AdminPassword);
        var user = await factory.RegisterClientAsync();
        var slot = await AdultSectionSlotAsync(3);
        var booking = await ReadAsync<BookingDto>(await user.PostAsJsonAsync("/api/bookings", new CreateBookingRequest(slot.Id, null)));

        Assert.Equal(HttpStatusCode.Forbidden, (await user.GetAsync("/api/admin/bookings")).StatusCode);
        var pendingTooEarly = await admin.PostAsync($"/api/admin/bookings/{booking.Id}/complete", null);
        Assert.Equal(HttpStatusCode.BadRequest, pendingTooEarly.StatusCode);

        await ReadAsync<BookingPaymentResult>(await user.PostAsJsonAsync($"/api/bookings/{booking.Id}/pay", new PayRequest("tok_visa")));
        var all = await admin.GetFromJsonAsync<List<BookingDto>>($"/api/admin/bookings?status=Confirmed", JsonDefaults.Options);
        var listed = Assert.Single(all!, b => b.Id == booking.Id);
        Assert.Equal("Test User", listed.UserFullName);

        var completed = await ReadAsync<BookingDto>(await admin.PostAsync($"/api/admin/bookings/{booking.Id}/complete", null));
        Assert.Equal(BookingStatus.Completed, completed.Status);
        Assert.False(completed.CanCancel);
    }
}
