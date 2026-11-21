using Microsoft.EntityFrameworkCore;
using SportsBooking.Application.Abstractions.Time;
using SportsBooking.Application.Catalog;
using SportsBooking.Application.Common.Exceptions;
using SportsBooking.Domain.Entities;
using SportsBooking.Domain.Enums;
using SportsBooking.Infrastructure.Persistence;

namespace SportsBooking.Infrastructure.Queries;

public class CatalogQueries(AppDbContext context, IDateTimeProvider clock) : ICatalogQueries
{
    private const int DefaultSlotRangeDays = 14;
    private const int MaxSlotRangeDays = 92;
    private const int UpcomingSlotsLimit = 20;

    public async Task<CatalogFiltersDto> GetFiltersAsync(CancellationToken cancellationToken = default)
    {
        var sportTypes = await ListSportTypesAsync(cancellationToken);
        var cities = await context.SportCenters.AsNoTracking()
            .Select(c => c.City)
            .Distinct()
            .OrderBy(c => c)
            .ToListAsync(cancellationToken);

        return new CatalogFiltersDto(
            sportTypes,
            cities,
            Enum.GetValues<SkillLevel>(),
            Enum.GetValues<AgeCategory>(),
            Enum.GetValues<HallType>());
    }

    public async Task<IReadOnlyList<SportTypeDto>> ListSportTypesAsync(CancellationToken cancellationToken = default) =>
        await context.SportTypes.AsNoTracking()
            .OrderBy(s => s.Name)
            .Select(CatalogProjections.SportType)
            .ToListAsync(cancellationToken);

    public async Task<SportTypeDto> GetSportTypeAsync(Guid id, CancellationToken cancellationToken = default) =>
        await context.SportTypes.AsNoTracking()
            .Where(s => s.Id == id)
            .Select(CatalogProjections.SportType)
            .FirstOrDefaultAsync(cancellationToken)
        ?? throw new NotFoundException(nameof(SportType), id);

    public async Task<IReadOnlyList<SportCenterDto>> ListCentersAsync(string? city, CancellationToken cancellationToken = default)
    {
        var query = context.SportCenters.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(city))
        {
            query = query.Where(c => c.City == city.Trim());
        }

        return await query.OrderBy(c => c.Name).Select(CatalogProjections.SportCenter).ToListAsync(cancellationToken);
    }

    public async Task<SportCenterDetailsDto> GetCenterAsync(Guid id, bool includeInactive, CancellationToken cancellationToken = default)
    {
        var center = await context.SportCenters.AsNoTracking()
            .Where(c => c.Id == id)
            .Select(CatalogProjections.SportCenter)
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw new NotFoundException(nameof(SportCenter), id);

        var halls = await ListHallsAsync(new HallFilter { SportCenterId = id, IncludeInactive = includeInactive }, cancellationToken);
        return new SportCenterDetailsDto(center, halls);
    }

    public async Task<IReadOnlyList<HallDto>> ListHallsAsync(HallFilter filter, CancellationToken cancellationToken = default)
    {
        var query = context.Halls.AsNoTracking();

        if (!filter.IncludeInactive)
        {
            query = query.Where(h => h.IsActive);
        }

        if (filter.SportTypeId is { } sportTypeId)
        {
            query = query.Where(h => h.SportTypeId == sportTypeId);
        }

        if (filter.SportCenterId is { } centerId)
        {
            query = query.Where(h => h.SportCenterId == centerId);
        }

        if (filter.Type is { } type)
        {
            query = query.Where(h => h.Type == type);
        }

        if (!string.IsNullOrWhiteSpace(filter.City))
        {
            var city = filter.City.Trim();
            query = query.Where(h => h.SportCenter!.City == city);
        }

        return await query
            .OrderBy(h => h.SportCenter!.Name)
            .ThenBy(h => h.Name)
            .Select(CatalogProjections.Hall)
            .ToListAsync(cancellationToken);
    }

    public async Task<HallDto> GetHallAsync(Guid id, bool includeInactive, CancellationToken cancellationToken = default) =>
        await context.Halls.AsNoTracking()
            .Where(h => h.Id == id && (includeInactive || h.IsActive))
            .Select(CatalogProjections.Hall)
            .FirstOrDefaultAsync(cancellationToken)
        ?? throw new NotFoundException(nameof(Hall), id);

    public async Task<IReadOnlyList<TrainerDto>> ListTrainersAsync(TrainerFilter filter, CancellationToken cancellationToken = default)
    {
        var query = context.Trainers.AsNoTracking();

        if (filter.SportTypeId is { } sportTypeId)
        {
            query = query.Where(t => t.SportTypeId == sportTypeId);
        }

        var trainers = await query.OrderBy(t => t.FullName).Select(CatalogProjections.Trainer).ToListAsync(cancellationToken);
        return trainers.Where(t => Matches(filter.Search, t.FullName, t.SportTypeName)).ToList();
    }

    public async Task<TrainerDetailsDto> GetTrainerAsync(Guid id, bool includeInactive, CancellationToken cancellationToken = default)
    {
        var trainer = await context.Trainers.AsNoTracking()
            .Where(t => t.Id == id)
            .Select(CatalogProjections.Trainer)
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw new NotFoundException(nameof(Trainer), id);

        var sections = await ListSectionsAsync(new SectionFilter { TrainerId = id, IncludeInactive = includeInactive }, cancellationToken);
        return new TrainerDetailsDto(trainer, sections);
    }

    public async Task<IReadOnlyList<SectionDto>> ListSectionsAsync(SectionFilter filter, CancellationToken cancellationToken = default)
    {
        var query = context.Sections.AsNoTracking();

        if (!filter.IncludeInactive)
        {
            query = query.Where(s => s.IsActive && s.Hall!.IsActive);
        }

        if (filter.SportTypeId is { } sportTypeId)
        {
            query = query.Where(s => s.SportTypeId == sportTypeId);
        }

        if (filter.Level is { } level)
        {
            query = query.Where(s => s.Level == level);
        }

        if (filter.AgeCategory is { } ageCategory)
        {
            query = query.Where(s => s.AgeCategory == ageCategory);
        }

        if (filter.SportCenterId is { } centerId)
        {
            query = query.Where(s => s.Hall!.SportCenterId == centerId);
        }

        if (filter.TrainerId is { } trainerId)
        {
            query = query.Where(s => s.TrainerId == trainerId);
        }

        if (!string.IsNullOrWhiteSpace(filter.City))
        {
            var city = filter.City.Trim();
            query = query.Where(s => s.Hall!.SportCenter!.City == city);
        }

        var sections = await query
            .OrderBy(s => s.SportType!.Name)
            .ThenBy(s => s.Name)
            .Select(CatalogProjections.Section(clock.UtcNow))
            .ToListAsync(cancellationToken);

        return sections
            .Where(s => Matches(filter.Search, s.Name, s.Description, s.SportTypeName, s.TrainerName))
            .ToList();
    }

    public async Task<SectionDetailsDto> GetSectionAsync(Guid id, bool includeInactive, CancellationToken cancellationToken = default)
    {
        var now = clock.UtcNow;
        var section = await context.Sections.AsNoTracking()
            .Where(s => s.Id == id && (includeInactive || (s.IsActive && s.Hall!.IsActive)))
            .Select(CatalogProjections.Section(now))
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw new NotFoundException(nameof(Section), id);

        var slots = await context.TimeSlots.AsNoTracking()
            .Where(t => t.SectionId == id && t.StartsAt > now)
            .OrderBy(t => t.StartsAt)
            .Take(UpcomingSlotsLimit)
            .Select(CatalogProjections.TimeSlot)
            .ToListAsync(cancellationToken);

        return new SectionDetailsDto(section, slots);
    }

    public async Task<IReadOnlyList<TimeSlotDto>> ListTimeSlotsAsync(TimeSlotFilter filter, CancellationToken cancellationToken = default)
    {
        var now = clock.UtcNow;
        var from = filter.From is { } requestedFrom && (filter.IncludeInactive || requestedFrom > now) ? requestedFrom : now;
        var to = filter.To ?? from.AddDays(DefaultSlotRangeDays);

        if (to <= from)
        {
            throw new ValidationException(nameof(filter.To), "The end of the period must be later than its start.");
        }

        if ((to - from).TotalDays > MaxSlotRangeDays)
        {
            throw new ValidationException(nameof(filter.To), $"The period cannot be longer than {MaxSlotRangeDays} days.");
        }

        var query = context.TimeSlots.AsNoTracking().Where(t => t.StartsAt >= from && t.StartsAt < to);

        if (!filter.IncludeInactive)
        {
            query = query.Where(t => t.Hall!.IsActive && (t.Section == null || t.Section.IsActive));
        }

        if (filter.HallId is { } hallId)
        {
            query = query.Where(t => t.HallId == hallId);
        }

        if (filter.SectionId is { } sectionId)
        {
            query = query.Where(t => t.SectionId == sectionId);
        }

        if (filter.SportCenterId is { } centerId)
        {
            query = query.Where(t => t.Hall!.SportCenterId == centerId);
        }

        if (filter.SportTypeId is { } sportTypeId)
        {
            query = query.Where(t => t.Section != null ? t.Section.SportTypeId == sportTypeId : t.Hall!.SportTypeId == sportTypeId);
        }

        if (filter.Type == BookingType.Hall)
        {
            query = query.Where(t => t.SectionId == null);
        }
        else if (filter.Type == BookingType.Section)
        {
            query = query.Where(t => t.SectionId != null);
        }

        if (filter.OnlyAvailable)
        {
            query = query.Where(t => t.BookedCount < t.Capacity);
        }

        return await query.OrderBy(t => t.StartsAt).Select(CatalogProjections.TimeSlot).ToListAsync(cancellationToken);
    }

    public async Task<TimeSlotDto> GetTimeSlotAsync(Guid id, CancellationToken cancellationToken = default) =>
        await context.TimeSlots.AsNoTracking()
            .Where(t => t.Id == id)
            .Select(CatalogProjections.TimeSlot)
            .FirstOrDefaultAsync(cancellationToken)
        ?? throw new NotFoundException(nameof(TimeSlot), id);

    public async Task<IReadOnlyList<TimeSlotDto>> GetTimeSlotsAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken = default) =>
        await context.TimeSlots.AsNoTracking()
            .Where(t => ids.Contains(t.Id))
            .OrderBy(t => t.StartsAt)
            .Select(CatalogProjections.TimeSlot)
            .ToListAsync(cancellationToken);

    private static bool Matches(string? search, params string?[] values) =>
        string.IsNullOrWhiteSpace(search)
        || values.Any(value => value?.Contains(search.Trim(), StringComparison.CurrentCultureIgnoreCase) == true);
}
