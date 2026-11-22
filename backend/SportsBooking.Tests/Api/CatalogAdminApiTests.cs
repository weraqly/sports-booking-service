using System.Net;
using System.Net.Http.Json;
using SportsBooking.Application.Catalog;
using SportsBooking.Application.Catalog.Admin;
using SportsBooking.Domain.Enums;

namespace SportsBooking.Tests.Api;

public class CatalogAdminApiTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private static async Task<T> ReadAsync<T>(HttpResponseMessage response)
    {
        Assert.True(response.IsSuccessStatusCode, await response.Content.ReadAsStringAsync());
        return (await response.Content.ReadFromJsonAsync<T>(JsonDefaults.Options))!;
    }

    [Fact]
    public async Task AdminEndpoints_RequireAdminRole()
    {
        var request = new SportTypeRequest("Бокс", null);
        var anonymous = factory.CreateClient();
        var user = await factory.CreateAuthorizedClientAsync(ApiFactory.UserEmail, ApiFactory.UserPassword);

        Assert.Equal(HttpStatusCode.Unauthorized, (await anonymous.PostAsJsonAsync("/api/admin/sport-types", request)).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await user.PostAsJsonAsync("/api/admin/sport-types", request)).StatusCode);
    }

    [Fact]
    public async Task Admin_ManagesCatalogAndSchedule()
    {
        var admin = await factory.CreateAuthorizedClientAsync(ApiFactory.AdminEmail, ApiFactory.AdminPassword);
        var publicClient = factory.CreateClient();

        var sport = await ReadAsync<SportTypeDto>(await admin.PostAsJsonAsync("/api/admin/sport-types", new SportTypeRequest("Волейбол", "Командна гра")));
        var duplicate = await admin.PostAsJsonAsync("/api/admin/sport-types", new SportTypeRequest("Волейбол", null));
        Assert.Equal(HttpStatusCode.Conflict, duplicate.StatusCode);

        var center = await ReadAsync<SportCenterDetailsDto>(await admin.PostAsJsonAsync("/api/admin/centers",
            new SportCenterRequest("SportLife Тест", "Київ", "вул. Тестова, 1", null, null)));
        var hall = await ReadAsync<HallDto>(await admin.PostAsJsonAsync("/api/admin/halls",
            new CreateHallRequest(center.Center.Id, sport.Id, "Волейбольний зал", HallType.Court, 24, 800m, null, null)));
        var trainer = await ReadAsync<TrainerDetailsDto>(await admin.PostAsJsonAsync("/api/admin/trainers",
            new TrainerRequest(sport.Id, "Петро Волейболіст", 7, null, null)));
        var section = await ReadAsync<SectionDetailsDto>(await admin.PostAsJsonAsync("/api/admin/sections",
            new SectionRequest(sport.Id, hall.Id, trainer.Trainer.Id, "Волейбол для дорослих", SkillLevel.Beginner, AgeCategory.Adults, 12, 210m, null)));

        Assert.Equal("Київ", hall.City);
        Assert.Equal("Петро Волейболіст", section.Section.TrainerName);

        var nextWeek = DateOnly.FromDateTime(DateTime.UtcNow).AddDays(7);
        var generateRequest = new GenerateTimeSlotsRequest(null, section.Section.Id, nextWeek, nextWeek.AddDays(13),
            [DayOfWeek.Monday, DayOfWeek.Wednesday], new TimeOnly(18, 30), 90);

        var generated = await ReadAsync<GeneratedSlotsDto>(await admin.PostAsJsonAsync("/api/admin/slots/generate", generateRequest));
        Assert.Equal(4, generated.Created);
        Assert.All(generated.Slots, s => Assert.Equal(12, s.Capacity));

        var again = await ReadAsync<GeneratedSlotsDto>(await admin.PostAsJsonAsync("/api/admin/slots/generate", generateRequest));
        Assert.Equal(0, again.Created);
        Assert.Equal(4, again.Skipped);

        var first = generated.Slots[0];
        var overlap = await admin.PostAsJsonAsync("/api/admin/slots", new CreateTimeSlotRequest(hall.Id, null, first.StartsAt.AddMinutes(30), first.EndsAt.AddMinutes(30)));
        Assert.Equal(HttpStatusCode.Conflict, overlap.StatusCode);

        var hallSlot = await ReadAsync<TimeSlotDto>(await admin.PostAsJsonAsync("/api/admin/slots",
            new CreateTimeSlotRequest(hall.Id, null, first.EndsAt, first.EndsAt.AddHours(1))));
        Assert.Equal(800m, hallSlot.Price);
        Assert.Equal(BookingType.Hall, hallSlot.Type);

        var moved = await ReadAsync<TimeSlotDto>(await admin.PutAsJsonAsync($"/api/admin/slots/{hallSlot.Id}",
            new RescheduleTimeSlotRequest(hallSlot.StartsAt.AddHours(1), hallSlot.EndsAt.AddHours(1))));
        Assert.Equal(hallSlot.StartsAt.AddHours(1), moved.StartsAt);
        Assert.Equal(HttpStatusCode.NoContent, (await admin.DeleteAsync($"/api/admin/slots/{hallSlot.Id}")).StatusCode);

        Assert.Equal(HttpStatusCode.Conflict, (await admin.DeleteAsync($"/api/admin/sections/{section.Section.Id}")).StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, (await admin.DeleteAsync($"/api/admin/sport-types/{sport.Id}")).StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, (await admin.DeleteAsync($"/api/admin/centers/{center.Center.Id}")).StatusCode);

        var publicSections = await publicClient.GetFromJsonAsync<List<SectionDto>>($"/api/sections?sportTypeId={sport.Id}", JsonDefaults.Options);
        Assert.Single(publicSections!);

        await ReadAsync<SectionDetailsDto>(await admin.PutAsJsonAsync($"/api/admin/sections/{section.Section.Id}",
            new SectionRequest(sport.Id, hall.Id, trainer.Trainer.Id, "Волейбол для дорослих", SkillLevel.Beginner, AgeCategory.Adults, 12, 210m, null, IsActive: false)));

        publicSections = await publicClient.GetFromJsonAsync<List<SectionDto>>($"/api/sections?sportTypeId={sport.Id}", JsonDefaults.Options);
        var adminSections = await admin.GetFromJsonAsync<List<SectionDto>>($"/api/admin/sections?sportTypeId={sport.Id}", JsonDefaults.Options);
        Assert.Empty(publicSections!);
        Assert.Single(adminSections!);
        Assert.Equal(HttpStatusCode.NotFound, (await publicClient.GetAsync($"/api/sections/{section.Section.Id}")).StatusCode);

        Assert.Equal(HttpStatusCode.NoContent, (await admin.DeleteAsync($"/api/admin/trainers/{trainer.Trainer.Id}")).StatusCode);
        var afterTrainerDelete = await admin.GetFromJsonAsync<SectionDetailsDto>($"/api/admin/sections/{section.Section.Id}", JsonDefaults.Options);
        Assert.Null(afterTrainerDelete!.Section.TrainerId);
    }

    [Fact]
    public async Task Admin_InvalidSlotRequests_ReturnBadRequest()
    {
        var admin = await factory.CreateAuthorizedClientAsync(ApiFactory.AdminEmail, ApiFactory.AdminPassword);
        var halls = await admin.GetFromJsonAsync<List<HallDto>>("/api/admin/halls", JsonDefaults.Options);
        var sections = await admin.GetFromJsonAsync<List<SectionDto>>("/api/admin/sections", JsonDefaults.Options);
        var start = DateTime.UtcNow.AddDays(40);

        var both = await admin.PostAsJsonAsync("/api/admin/slots", new CreateTimeSlotRequest(halls![0].Id, sections![0].Id, start, start.AddHours(1)));
        var past = await admin.PostAsJsonAsync("/api/admin/slots", new CreateTimeSlotRequest(halls[0].Id, null, DateTime.UtcNow.AddDays(-1), DateTime.UtcNow.AddDays(-1).AddHours(1)));
        var unknownHall = await admin.PostAsJsonAsync("/api/admin/slots", new CreateTimeSlotRequest(Guid.NewGuid(), null, start, start.AddHours(1)));

        Assert.Equal(HttpStatusCode.BadRequest, both.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, past.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, unknownHall.StatusCode);
    }
}
