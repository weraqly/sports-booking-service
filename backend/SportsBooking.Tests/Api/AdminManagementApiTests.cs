using System.Net;
using System.Net.Http.Json;
using SportsBooking.Application.Bookings;
using SportsBooking.Application.Catalog;
using SportsBooking.Application.Catalog.Admin;
using SportsBooking.Application.Memberships;
using SportsBooking.Application.Payments;
using SportsBooking.Application.Promotions;
using SportsBooking.Application.Users;
using SportsBooking.Domain.Enums;

namespace SportsBooking.Tests.Api;

public class AdminManagementApiTests(ApiFactory factory) : IClassFixture<ApiFactory>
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

    [Fact]
    public async Task Hall_UpdateDeactivateAndDelete()
    {
        var admin = await AdminAsync();
        var sport = await ReadAsync<SportTypeDto>(await admin.PostAsJsonAsync("/api/admin/sport-types", new SportTypeRequest("Сквош", null)));
        var center = await ReadAsync<SportCenterDetailsDto>(await admin.PostAsJsonAsync("/api/admin/centers",
            new SportCenterRequest("Сквош-клуб", "Одеса", "вул. Морська, 5", null, null)));
        var hall = await ReadAsync<HallDto>(await admin.PostAsJsonAsync("/api/admin/halls",
            new CreateHallRequest(center.Center.Id, sport.Id, "Корт 1", HallType.Court, 4, 400m, null, null)));

        var updated = await ReadAsync<HallDto>(await admin.PutAsJsonAsync($"/api/admin/halls/{hall.Id}",
            new UpdateHallRequest(sport.Id, "Корт №1", HallType.Court, 6, 450m, "Скляні стіни", null, false)));

        Assert.Equal("Корт №1", updated.Name);
        Assert.Equal(6, updated.Capacity);
        Assert.Equal(450m, updated.PricePerHour);
        Assert.False(updated.IsActive);

        var publicHalls = await factory.CreateClient().GetFromJsonAsync<List<HallDto>>($"/api/halls?sportCenterId={center.Center.Id}", JsonDefaults.Options);
        var adminHalls = await admin.GetFromJsonAsync<List<HallDto>>($"/api/admin/halls?sportCenterId={center.Center.Id}&includeInactive=true", JsonDefaults.Options);
        Assert.Empty(publicHalls!);
        Assert.Single(adminHalls!);

        var reactivated = await ReadAsync<HallDto>(await admin.PutAsJsonAsync($"/api/admin/halls/{hall.Id}",
            new UpdateHallRequest(sport.Id, "Корт №1", HallType.Court, 6, 450m, null, null, true)));
        Assert.True(reactivated.IsActive);

        var unknownSport = await admin.PutAsJsonAsync($"/api/admin/halls/{hall.Id}",
            new UpdateHallRequest(Guid.NewGuid(), "Корт №1", HallType.Court, 6, 450m, null, null, true));
        Assert.Equal(HttpStatusCode.BadRequest, unknownSport.StatusCode);

        Assert.Equal(HttpStatusCode.NoContent, (await admin.DeleteAsync($"/api/admin/halls/{hall.Id}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await admin.GetAsync($"/api/admin/halls/{hall.Id}")).StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, (await admin.DeleteAsync($"/api/admin/centers/{center.Center.Id}")).StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, (await admin.DeleteAsync($"/api/admin/sport-types/{sport.Id}")).StatusCode);
    }

    [Fact]
    public async Task SportType_RenameKeepsNamesUnique()
    {
        var admin = await AdminAsync();
        var first = await ReadAsync<SportTypeDto>(await admin.PostAsJsonAsync("/api/admin/sport-types", new SportTypeRequest("Бадмінтон", null)));
        var second = await ReadAsync<SportTypeDto>(await admin.PostAsJsonAsync("/api/admin/sport-types", new SportTypeRequest("Пінг-понг", null)));

        var renamed = await ReadAsync<SportTypeDto>(await admin.PutAsJsonAsync($"/api/admin/sport-types/{second.Id}", new SportTypeRequest("Настільний теніс", "Ракетки й стіл")));
        Assert.Equal("Настільний теніс", renamed.Name);
        Assert.Equal("Ракетки й стіл", renamed.Description);

        var clash = await admin.PutAsJsonAsync($"/api/admin/sport-types/{second.Id}", new SportTypeRequest("Бадмінтон", null));
        Assert.Equal(HttpStatusCode.Conflict, clash.StatusCode);

        var sameName = await admin.PutAsJsonAsync($"/api/admin/sport-types/{first.Id}", new SportTypeRequest("Бадмінтон", "Без змін у назві"));
        Assert.True(sameName.IsSuccessStatusCode);

        Assert.Equal(HttpStatusCode.NotFound, (await admin.DeleteAsync($"/api/admin/sport-types/{Guid.NewGuid()}")).StatusCode);
    }

    [Fact]
    public async Task Section_CannotMoveToAnotherHallWhileScheduled()
    {
        var admin = await AdminAsync();
        var sport = await ReadAsync<SportTypeDto>(await admin.PostAsJsonAsync("/api/admin/sport-types", new SportTypeRequest("Карате", null)));
        var center = await ReadAsync<SportCenterDetailsDto>(await admin.PostAsJsonAsync("/api/admin/centers",
            new SportCenterRequest("Додзьо", "Дніпро", "просп. Яворницького, 10", null, null)));
        var hallA = await ReadAsync<HallDto>(await admin.PostAsJsonAsync("/api/admin/halls",
            new CreateHallRequest(center.Center.Id, sport.Id, "Татамі A", HallType.Studio, 20, 300m, null, null)));
        var hallB = await ReadAsync<HallDto>(await admin.PostAsJsonAsync("/api/admin/halls",
            new CreateHallRequest(center.Center.Id, sport.Id, "Татамі B", HallType.Studio, 20, 300m, null, null)));
        var section = await ReadAsync<SectionDetailsDto>(await admin.PostAsJsonAsync("/api/admin/sections",
            new SectionRequest(sport.Id, hallA.Id, null, "Карате для дітей", SkillLevel.Beginner, AgeCategory.Kids, 10, 200m, null)));

        var moved = await ReadAsync<SectionDetailsDto>(await admin.PutAsJsonAsync($"/api/admin/sections/{section.Section.Id}",
            new SectionRequest(sport.Id, hallB.Id, null, "Карате для дітей", SkillLevel.Beginner, AgeCategory.Kids, 10, 200m, null)));
        Assert.Equal(hallB.Id, moved.Section.HallId);

        var start = DateTime.UtcNow.Date.AddDays(20).AddHours(15);
        await ReadAsync<TimeSlotDto>(await admin.PostAsJsonAsync("/api/admin/slots", new CreateTimeSlotRequest(null, section.Section.Id, start, start.AddHours(1))));

        var blocked = await admin.PutAsJsonAsync($"/api/admin/sections/{section.Section.Id}",
            new SectionRequest(sport.Id, hallA.Id, null, "Карате для дітей", SkillLevel.Beginner, AgeCategory.Kids, 10, 200m, null));
        Assert.Equal(HttpStatusCode.Conflict, blocked.StatusCode);

        var unknownTrainer = await admin.PutAsJsonAsync($"/api/admin/sections/{section.Section.Id}",
            new SectionRequest(sport.Id, hallB.Id, Guid.NewGuid(), "Карате для дітей", SkillLevel.Beginner, AgeCategory.Kids, 10, 200m, null));
        Assert.Equal(HttpStatusCode.BadRequest, unknownTrainer.StatusCode);

        Assert.Equal(HttpStatusCode.Conflict, (await admin.DeleteAsync($"/api/admin/halls/{hallB.Id}")).StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, (await admin.DeleteAsync($"/api/admin/halls/{hallA.Id}")).StatusCode);
    }

    [Fact]
    public async Task Schedule_RejectsInvalidGenerationAndChangesToBookedSlots()
    {
        var admin = await AdminAsync();
        var sections = await admin.GetFromJsonAsync<List<SectionDto>>("/api/admin/sections", JsonDefaults.Options);
        var sectionId = sections![0].Id;
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        var reversed = await admin.PostAsJsonAsync("/api/admin/slots/generate",
            new GenerateTimeSlotsRequest(null, sectionId, today.AddDays(10), today.AddDays(5), [DayOfWeek.Monday], new TimeOnly(9, 0), 60));
        var tooLong = await admin.PostAsJsonAsync("/api/admin/slots/generate",
            new GenerateTimeSlotsRequest(null, sectionId, today.AddDays(1), today.AddDays(120), [DayOfWeek.Monday], new TimeOnly(9, 0), 60));
        Assert.Equal(HttpStatusCode.BadRequest, reversed.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, tooLong.StatusCode);

        var slot = await AdultSectionSlotAsync(0);
        var client = await factory.RegisterClientAsync();
        await ReadAsync<BookingDto>(await client.PostAsJsonAsync("/api/bookings", new CreateBookingRequest(slot.Id, null)));

        var reschedule = await admin.PutAsJsonAsync($"/api/admin/slots/{slot.Id}", new RescheduleTimeSlotRequest(slot.StartsAt.AddDays(1), slot.EndsAt.AddDays(1)));
        Assert.Equal(HttpStatusCode.Conflict, reschedule.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, (await admin.DeleteAsync($"/api/admin/slots/{slot.Id}")).StatusCode);

        var backwards = await admin.PutAsJsonAsync($"/api/admin/slots/{slot.Id}", new RescheduleTimeSlotRequest(slot.EndsAt, slot.StartsAt));
        Assert.Equal(HttpStatusCode.BadRequest, backwards.StatusCode);
    }

    [Fact]
    public async Task Users_RoleChangesAreValidated()
    {
        var admin = await AdminAsync();
        var client = await factory.RegisterClientAsync();
        var me = (await client.GetFromJsonAsync<UserDto>("/api/auth/me", JsonDefaults.Options))!;
        var self = (await admin.GetFromJsonAsync<UserDto>("/api/auth/me", JsonDefaults.Options))!;

        var promoted = await ReadAsync<UserDto>(await admin.PutAsJsonAsync($"/api/admin/users/{me.Id}/role", new ChangeRoleRequest("admin")));
        Assert.Equal(UserRole.Admin, promoted.Role);

        var demoted = await ReadAsync<UserDto>(await admin.PutAsJsonAsync($"/api/admin/users/{me.Id}/role", new ChangeRoleRequest("User")));
        Assert.Equal(UserRole.User, demoted.Role);

        Assert.Equal(HttpStatusCode.BadRequest, (await admin.PutAsJsonAsync($"/api/admin/users/{me.Id}/role", new ChangeRoleRequest("Owner"))).StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, (await admin.PutAsJsonAsync($"/api/admin/users/{self.Id}/role", new ChangeRoleRequest("User"))).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await admin.PutAsJsonAsync($"/api/admin/users/{Guid.NewGuid()}/role", new ChangeRoleRequest("User"))).StatusCode);

        var found = await admin.GetFromJsonAsync<List<UserDto>>($"/api/admin/users?search={Uri.EscapeDataString(me.Email[..12])}", JsonDefaults.Options);
        Assert.Contains(found!, u => u.Id == me.Id);
    }

    [Fact]
    public async Task Promotions_UpdateToggleFilterAndDelete()
    {
        var admin = await AdminAsync();
        var start = DateTime.UtcNow.AddDays(30);
        var request = new PromotionRequest("Весняний марафон", "Знижка на всі заняття", 5, start, start.AddDays(10), null);

        var created = await ReadAsync<PromotionDto>(await admin.PostAsJsonAsync("/api/admin/promotions", request));
        Assert.True(created.IsActive);
        Assert.False(created.IsRunning);

        var updated = await ReadAsync<PromotionDto>(await admin.PutAsJsonAsync($"/api/admin/promotions/{created.Id}", request with { DiscountPercent = 7, Title = "Весняний марафон+" }));
        Assert.Equal(7, updated.DiscountPercent);
        Assert.Equal("Весняний марафон+", updated.Title);

        var off = await ReadAsync<PromotionDto>(await admin.PostAsync($"/api/admin/promotions/{created.Id}/deactivate", null));
        Assert.False(off.IsActive);

        var inactive = await admin.GetFromJsonAsync<List<PromotionDto>>("/api/admin/promotions?isActive=false", JsonDefaults.Options);
        var current = await factory.CreateClient().GetFromJsonAsync<List<PromotionDto>>("/api/promotions", JsonDefaults.Options);
        Assert.Contains(inactive!, p => p.Id == created.Id);
        Assert.DoesNotContain(current!, p => p.Id == created.Id);

        var on = await ReadAsync<PromotionDto>(await admin.PostAsync($"/api/admin/promotions/{created.Id}/activate", null));
        Assert.True(on.IsActive);

        var invalidPeriod = await admin.PutAsJsonAsync($"/api/admin/promotions/{created.Id}", request with { EndsAt = start.AddDays(-1) });
        var unknownSport = await admin.PostAsJsonAsync("/api/admin/promotions", request with { SportTypeId = Guid.NewGuid() });
        Assert.Equal(HttpStatusCode.BadRequest, invalidPeriod.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, unknownSport.StatusCode);

        Assert.Equal(HttpStatusCode.NoContent, (await admin.DeleteAsync($"/api/admin/promotions/{created.Id}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await admin.GetAsync($"/api/admin/promotions/{created.Id}")).StatusCode);
    }

    [Fact]
    public async Task Payments_RejectFreeAndAlreadyPaidBookings()
    {
        var client = await factory.RegisterClientAsync();

        var paidSlot = await AdultSectionSlotAsync(1);
        var booking = await ReadAsync<BookingDto>(await client.PostAsJsonAsync("/api/bookings", new CreateBookingRequest(paidSlot.Id, null)));
        await ReadAsync<BookingPaymentResult>(await client.PostAsJsonAsync($"/api/bookings/{booking.Id}/pay", new PayRequest("tok_visa")));
        var payAgain = await client.PostAsJsonAsync($"/api/bookings/{booking.Id}/pay", new PayRequest("tok_visa"));
        Assert.Equal(HttpStatusCode.Conflict, payAgain.StatusCode);

        var membership = await ReadAsync<MembershipDto>(await client.PostAsJsonAsync("/api/memberships", new PurchaseMembershipRequest(MembershipType.Monthly, null, null)));
        await ReadAsync<MembershipPaymentResult>(await client.PostAsJsonAsync($"/api/memberships/{membership.Id}/pay", new PayRequest("tok_visa")));
        Assert.Equal(HttpStatusCode.Conflict, (await client.PostAsJsonAsync($"/api/memberships/{membership.Id}/pay", new PayRequest("tok_visa"))).StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, (await client.PostAsync($"/api/memberships/{membership.Id}/cancel", null)).StatusCode);

        var freeSlot = await AdultSectionSlotAsync(2);
        var free = await ReadAsync<BookingDto>(await client.PostAsJsonAsync("/api/bookings", new CreateBookingRequest(freeSlot.Id, null)));
        Assert.Equal(0m, free.FinalPrice);
        Assert.False(free.RequiresPayment);
        Assert.Equal(HttpStatusCode.Conflict, (await client.PostAsJsonAsync($"/api/bookings/{free.Id}/pay", new PayRequest("tok_visa"))).StatusCode);

        var other = await factory.RegisterClientAsync();
        Assert.Equal(HttpStatusCode.NotFound, (await other.PostAsJsonAsync($"/api/memberships/{membership.Id}/pay", new PayRequest("tok_visa"))).StatusCode);

        var payments = await client.GetFromJsonAsync<List<PaymentDto>>("/api/payments", JsonDefaults.Options);
        Assert.Equal(2, payments!.Count(p => p.Status == PaymentStatus.Succeeded));
    }
}
