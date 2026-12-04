using System.Net;
using System.Net.Http.Json;
using SportsBooking.Application.Bookings;
using SportsBooking.Application.Catalog;
using SportsBooking.Application.Catalog.Admin;
using SportsBooking.Application.Loyalty;
using SportsBooking.Application.Notifications;
using SportsBooking.Application.Payments;
using SportsBooking.Application.Promotions;
using SportsBooking.Domain.Enums;

namespace SportsBooking.Tests.Api;

public class NotificationApiTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private static async Task<T> ReadAsync<T>(HttpResponseMessage response)
    {
        Assert.True(response.IsSuccessStatusCode, await response.Content.ReadAsStringAsync());
        return (await response.Content.ReadFromJsonAsync<T>(JsonDefaults.Options))!;
    }

    private Task<HttpClient> AdminAsync() => factory.CreateAuthorizedClientAsync(ApiFactory.AdminEmail, ApiFactory.AdminPassword);

    private static async Task<List<NotificationDto>> NotificationsAsync(HttpClient client, NotificationType? type = null) =>
        (await client.GetFromJsonAsync<List<NotificationDto>>($"/api/notifications{(type is null ? "" : $"?type={type}")}", JsonDefaults.Options))!;

    private async Task<TimeSlotDto> AdultSectionSlotAsync(int skip)
    {
        var client = factory.CreateClient();
        var sections = await client.GetFromJsonAsync<List<SectionDto>>("/api/sections?ageCategory=Adults", JsonDefaults.Options);
        var ids = sections!.Select(s => s.Id).ToHashSet();
        var slots = await client.GetFromJsonAsync<List<TimeSlotDto>>("/api/slots?type=Section&onlyAvailable=true", JsonDefaults.Options);
        return slots!.Where(s => ids.Contains(s.SectionId!.Value)).Skip(skip).First();
    }

    [Fact]
    public async Task BookingLifecycle_ProducesNotifications_ThatCanBeReadAndDeleted()
    {
        var client = await factory.RegisterClientAsync();
        var welcome = Assert.Single(await NotificationsAsync(client));
        Assert.Equal(NotificationType.BonusAccrued, welcome.Type);

        var slot = await AdultSectionSlotAsync(10);
        var booking = await ReadAsync<BookingDto>(await client.PostAsJsonAsync("/api/bookings", new CreateBookingRequest(slot.Id, null)));
        await ReadAsync<BookingPaymentResult>(await client.PostAsJsonAsync($"/api/bookings/{booking.Id}/pay", new PayRequest("tok_visa")));
        await ReadAsync<BookingDto>(await client.PostAsJsonAsync($"/api/bookings/{booking.Id}/cancel", new CancelBookingRequest("Захворів")));

        var confirmed = Assert.Single(await NotificationsAsync(client, NotificationType.BookingConfirmed));
        Assert.Contains(slot.SectionName!, confirmed.Message);
        Assert.Equal(booking.Id, confirmed.RelatedEntityId);
        var cancelled = Assert.Single(await NotificationsAsync(client, NotificationType.BookingCancelled));
        Assert.Contains("Захворів", cancelled.Message);

        Assert.Equal(3, (await client.GetFromJsonAsync<UnreadCountDto>("/api/notifications/unread-count", JsonDefaults.Options))!.Count);

        var read = await ReadAsync<NotificationDto>(await client.PostAsync($"/api/notifications/{confirmed.Id}/read", null));
        Assert.True(read.IsRead);
        Assert.Equal(2, (await client.GetFromJsonAsync<List<NotificationDto>>("/api/notifications?unreadOnly=true", JsonDefaults.Options))!.Count);

        var stranger = await factory.RegisterClientAsync();
        Assert.Equal(HttpStatusCode.NotFound, (await stranger.PostAsync($"/api/notifications/{confirmed.Id}/read", null)).StatusCode);

        await ReadAsync<UnreadCountDto>(await client.PostAsync("/api/notifications/read-all", null));
        Assert.Equal(0, (await client.GetFromJsonAsync<UnreadCountDto>("/api/notifications/unread-count", JsonDefaults.Options))!.Count);

        Assert.Equal(HttpStatusCode.NoContent, (await client.DeleteAsync($"/api/notifications/{welcome.Id}")).StatusCode);
        Assert.Equal(2, (await NotificationsAsync(client)).Count);
    }

    [Fact]
    public async Task TrainingReminder_IsSentOncePerBooking()
    {
        var admin = await AdminAsync();
        var client = await factory.RegisterClientAsync();
        var halls = await admin.GetFromJsonAsync<List<HallDto>>("/api/admin/halls?type=Studio", JsonDefaults.Options);
        var start = DateTime.UtcNow.AddHours(3);
        var slot = await ReadAsync<TimeSlotDto>(await admin.PostAsJsonAsync("/api/admin/slots",
            new CreateTimeSlotRequest(halls![0].Id, null, start, start.AddHours(1))));
        var booking = await ReadAsync<BookingDto>(await client.PostAsJsonAsync("/api/bookings", new CreateBookingRequest(slot.Id, null)));
        await ReadAsync<BookingPaymentResult>(await client.PostAsJsonAsync($"/api/bookings/{booking.Id}/pay", new PayRequest("tok_visa")));

        var first = await ReadAsync<NotificationsSentDto>(await admin.PostAsync("/api/admin/notifications/send-reminders", null));
        await ReadAsync<NotificationsSentDto>(await admin.PostAsync("/api/admin/notifications/send-reminders", null));

        Assert.True(first.Sent >= 1);
        var reminder = Assert.Single(await NotificationsAsync(client, NotificationType.TrainingReminder));
        Assert.Equal(booking.Id, reminder.RelatedEntityId);
        Assert.Contains(halls[0].Name, reminder.Message);
        Assert.Equal(HttpStatusCode.Forbidden, (await client.PostAsync("/api/admin/notifications/send-reminders", null)).StatusCode);
    }

    [Fact]
    public async Task NewPromotionAndSection_AreBroadcastToUsers()
    {
        var admin = await AdminAsync();
        var client = await factory.RegisterClientAsync();
        var sportTypes = await factory.CreateClient().GetFromJsonAsync<List<SportTypeDto>>("/api/sport-types", JsonDefaults.Options);
        var sport = sportTypes![0];

        var invalid = await admin.PostAsJsonAsync("/api/admin/promotions",
            new PromotionRequest("Помилка", "Опис акції", 10, DateTime.UtcNow, DateTime.UtcNow.AddDays(-1), null));
        Assert.Equal(HttpStatusCode.BadRequest, invalid.StatusCode);

        var promotion = await ReadAsync<PromotionDto>(await admin.PostAsJsonAsync("/api/admin/promotions",
            new PromotionRequest("Весняний марафон", "Тренуйся більше — плати менше.", 25, DateTime.UtcNow, DateTime.UtcNow.AddDays(10), sport.Id)));
        Assert.True(promotion.IsRunning);
        Assert.Equal(sport.Name, promotion.SportTypeName);

        var promoNotification = Assert.Single(await NotificationsAsync(client, NotificationType.Promotion));
        Assert.Contains("25%", promoNotification.Title);
        Assert.Contains(await factory.CreateClient().GetFromJsonAsync<List<PromotionDto>>("/api/promotions", JsonDefaults.Options) ?? [], p => p.Id == promotion.Id);

        await ReadAsync<PromotionDto>(await admin.PostAsync($"/api/admin/promotions/{promotion.Id}/deactivate", null));
        Assert.DoesNotContain(await factory.CreateClient().GetFromJsonAsync<List<PromotionDto>>("/api/promotions", JsonDefaults.Options) ?? [], p => p.Id == promotion.Id);
        Assert.Equal(HttpStatusCode.NoContent, (await admin.DeleteAsync($"/api/admin/promotions/{promotion.Id}")).StatusCode);

        var halls = await admin.GetFromJsonAsync<List<HallDto>>($"/api/admin/halls?sportTypeId={sport.Id}", JsonDefaults.Options);
        await ReadAsync<SectionDetailsDto>(await admin.PostAsJsonAsync("/api/admin/sections",
            new SectionRequest(sport.Id, halls![0].Id, null, "Ранкова група", SkillLevel.Beginner, AgeCategory.Adults, 12, 180m, null)));

        var section = Assert.Single(await NotificationsAsync(client, NotificationType.NewSection));
        Assert.Equal("Нова секція: Ранкова група", section.Title);
        Assert.Empty(await NotificationsAsync(admin, NotificationType.NewSection));
    }

    [Fact]
    public async Task CardUpgradeAndAnnouncement_NotifyUsers()
    {
        var admin = await AdminAsync();
        var client = await factory.RegisterClientAsync();
        var card = (await client.GetFromJsonAsync<LoyaltyCardDto>("/api/loyalty/card", JsonDefaults.Options))!;

        await ReadAsync<LoyaltyCardDto>(await admin.PostAsJsonAsync($"/api/admin/loyalty-cards/{card.Id}/bonus", new AdjustBonusRequest(500, "Подарунок")));
        Assert.Equal("Ваша картка тепер Premium", Assert.Single(await NotificationsAsync(client, NotificationType.CardUpgraded)).Title);
        Assert.Equal(2, (await NotificationsAsync(client, NotificationType.BonusAccrued)).Count);

        Assert.Equal(HttpStatusCode.Forbidden, (await client.PostAsJsonAsync("/api/admin/notifications/announcements", new AnnouncementRequest("Тест", "Повідомлення"))).StatusCode);
        var result = await ReadAsync<NotificationsSentDto>(await admin.PostAsJsonAsync("/api/admin/notifications/announcements",
            new AnnouncementRequest("Технічна перерва", "У неділю басейн не працює.")));

        Assert.True(result.Sent >= 2);
        Assert.Equal("Технічна перерва", Assert.Single(await NotificationsAsync(client, NotificationType.Announcement)).Title);
    }
}
