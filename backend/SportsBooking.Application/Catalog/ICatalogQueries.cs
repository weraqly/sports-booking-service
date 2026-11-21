namespace SportsBooking.Application.Catalog;

public interface ICatalogQueries
{
    Task<CatalogFiltersDto> GetFiltersAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<SportTypeDto>> ListSportTypesAsync(CancellationToken cancellationToken = default);
    Task<SportTypeDto> GetSportTypeAsync(Guid id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<SportCenterDto>> ListCentersAsync(string? city, CancellationToken cancellationToken = default);
    Task<SportCenterDetailsDto> GetCenterAsync(Guid id, bool includeInactive, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<HallDto>> ListHallsAsync(HallFilter filter, CancellationToken cancellationToken = default);
    Task<HallDto> GetHallAsync(Guid id, bool includeInactive, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<TrainerDto>> ListTrainersAsync(TrainerFilter filter, CancellationToken cancellationToken = default);
    Task<TrainerDetailsDto> GetTrainerAsync(Guid id, bool includeInactive, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<SectionDto>> ListSectionsAsync(SectionFilter filter, CancellationToken cancellationToken = default);
    Task<SectionDetailsDto> GetSectionAsync(Guid id, bool includeInactive, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<TimeSlotDto>> ListTimeSlotsAsync(TimeSlotFilter filter, CancellationToken cancellationToken = default);
    Task<TimeSlotDto> GetTimeSlotAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<TimeSlotDto>> GetTimeSlotsAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken = default);
}
