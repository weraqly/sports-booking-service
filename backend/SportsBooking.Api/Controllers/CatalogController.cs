using Microsoft.AspNetCore.Mvc;
using SportsBooking.Application.Catalog;

namespace SportsBooking.Api.Controllers;

[ApiController]
[Route("api")]
public class CatalogController(ICatalogQueries queries) : ControllerBase
{
    [HttpGet("catalog/filters")]
    public Task<CatalogFiltersDto> Filters(CancellationToken cancellationToken) =>
        queries.GetFiltersAsync(cancellationToken);

    [HttpGet("sport-types")]
    public Task<IReadOnlyList<SportTypeDto>> SportTypes(CancellationToken cancellationToken) =>
        queries.ListSportTypesAsync(cancellationToken);

    [HttpGet("centers")]
    public Task<IReadOnlyList<SportCenterDto>> Centers([FromQuery] string? city, CancellationToken cancellationToken) =>
        queries.ListCentersAsync(city, cancellationToken);

    [HttpGet("centers/{id:guid}")]
    public Task<SportCenterDetailsDto> Center(Guid id, CancellationToken cancellationToken) =>
        queries.GetCenterAsync(id, false, cancellationToken);

    [HttpGet("halls")]
    public Task<IReadOnlyList<HallDto>> Halls([FromQuery] HallFilter filter, CancellationToken cancellationToken) =>
        queries.ListHallsAsync(filter with { IncludeInactive = false }, cancellationToken);

    [HttpGet("halls/{id:guid}")]
    public Task<HallDto> Hall(Guid id, CancellationToken cancellationToken) =>
        queries.GetHallAsync(id, false, cancellationToken);

    [HttpGet("trainers")]
    public Task<IReadOnlyList<TrainerDto>> Trainers([FromQuery] TrainerFilter filter, CancellationToken cancellationToken) =>
        queries.ListTrainersAsync(filter, cancellationToken);

    [HttpGet("trainers/{id:guid}")]
    public Task<TrainerDetailsDto> Trainer(Guid id, CancellationToken cancellationToken) =>
        queries.GetTrainerAsync(id, false, cancellationToken);

    [HttpGet("sections")]
    public Task<IReadOnlyList<SectionDto>> Sections([FromQuery] SectionFilter filter, CancellationToken cancellationToken) =>
        queries.ListSectionsAsync(filter with { IncludeInactive = false }, cancellationToken);

    [HttpGet("sections/{id:guid}")]
    public Task<SectionDetailsDto> Section(Guid id, CancellationToken cancellationToken) =>
        queries.GetSectionAsync(id, false, cancellationToken);

    [HttpGet("slots")]
    public Task<IReadOnlyList<TimeSlotDto>> Slots([FromQuery] TimeSlotFilter filter, CancellationToken cancellationToken) =>
        queries.ListTimeSlotsAsync(filter with { IncludeInactive = false }, cancellationToken);

    [HttpGet("slots/{id:guid}")]
    public Task<TimeSlotDto> Slot(Guid id, CancellationToken cancellationToken) =>
        queries.GetTimeSlotAsync(id, cancellationToken);
}
