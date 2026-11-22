using System.Net;
using System.Net.Http.Json;
using SportsBooking.Application.Catalog;
using SportsBooking.Domain.Enums;

namespace SportsBooking.Tests.Api;

public class CatalogQueryApiTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    private Task<T?> GetAsync<T>(string url) => _client.GetFromJsonAsync<T>(url, JsonDefaults.Options);

    [Fact]
    public async Task Filters_ReturnSeededValues()
    {
        var filters = await GetAsync<CatalogFiltersDto>("/api/catalog/filters");

        Assert.Equal(6, filters!.SportTypes.Count);
        Assert.Equal(["Львів"], filters.Cities);
        Assert.Contains(SkillLevel.Advanced, filters.Levels);
        Assert.Contains(AgeCategory.Seniors, filters.AgeCategories);
    }

    [Fact]
    public async Task Sections_FilterBySportLevelAgeAndSearch()
    {
        var sportTypes = await GetAsync<List<SportTypeDto>>("/api/sport-types");
        var swimming = sportTypes!.Single(s => s.Name == "Плавання");

        var bySport = await GetAsync<List<SectionDto>>($"/api/sections?sportTypeId={swimming.Id}");
        var advanced = await GetAsync<List<SectionDto>>($"/api/sections?sportTypeId={swimming.Id}&level=Advanced");
        var kids = await GetAsync<List<SectionDto>>("/api/sections?ageCategory=Kids");
        var yoga = await GetAsync<List<SectionDto>>("/api/sections?search=йога");

        Assert.Equal(2, bySport!.Count);
        Assert.Equal("Спортивне плавання", Assert.Single(advanced!).Name);
        Assert.All(kids!, s => Assert.Equal(AgeCategory.Kids, s.AgeCategory));
        Assert.Equal(2, kids!.Count);
        Assert.Equal(2, yoga!.Count);
        Assert.All(bySport, s => Assert.NotNull(s.NextSlotAt));
    }

    [Fact]
    public async Task SectionDetails_ContainUpcomingSlots()
    {
        var sections = await GetAsync<List<SectionDto>>("/api/sections");
        var section = sections!.First();

        var details = await GetAsync<SectionDetailsDto>($"/api/sections/{section.Id}");

        Assert.NotEmpty(details!.UpcomingSlots);
        Assert.All(details.UpcomingSlots, slot =>
        {
            Assert.Equal(section.Id, slot.SectionId);
            Assert.True(slot.StartsAt > DateTime.UtcNow);
        });
    }

    [Fact]
    public async Task Slots_FilterHallSlotsAndValidateRange()
    {
        var hallSlots = await GetAsync<List<TimeSlotDto>>("/api/slots?type=Hall&onlyAvailable=true");

        Assert.NotEmpty(hallSlots!);
        Assert.All(hallSlots!, slot =>
        {
            Assert.Equal(BookingType.Hall, slot.Type);
            Assert.Equal(1, slot.FreePlaces);
            Assert.Null(slot.SectionId);
        });

        var from = DateTime.UtcNow.AddDays(1).ToString("O");
        var to = DateTime.UtcNow.AddDays(200).ToString("O");
        var tooLong = await _client.GetAsync($"/api/slots?from={Uri.EscapeDataString(from)}&to={Uri.EscapeDataString(to)}");
        Assert.Equal(HttpStatusCode.BadRequest, tooLong.StatusCode);
    }

    [Fact]
    public async Task Centers_ListAndDetails()
    {
        var centers = await GetAsync<List<SportCenterDto>>("/api/centers?city=Львів");

        Assert.Equal(2, centers!.Count);
        var details = await GetAsync<SportCenterDetailsDto>($"/api/centers/{centers[0].Id}");
        Assert.Equal(3, details!.Halls.Count);
        Assert.Equal(HttpStatusCode.NotFound, (await _client.GetAsync($"/api/centers/{Guid.NewGuid()}")).StatusCode);
    }

    [Fact]
    public async Task Trainers_SearchAndDetails()
    {
        var trainers = await GetAsync<List<TrainerDto>>("/api/trainers?search=коваль");

        var trainer = Assert.Single(trainers!);
        var details = await GetAsync<TrainerDetailsDto>($"/api/trainers/{trainer.Id}");
        Assert.Equal(2, details!.Sections.Count);
    }
}
