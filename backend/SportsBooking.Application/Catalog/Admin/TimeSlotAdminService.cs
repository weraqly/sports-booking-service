using SportsBooking.Application.Abstractions.Persistence;
using SportsBooking.Application.Abstractions.Time;
using SportsBooking.Application.Common.Exceptions;
using SportsBooking.Domain.Entities;

namespace SportsBooking.Application.Catalog.Admin;

public interface ITimeSlotAdminService
{
    Task<TimeSlotDto> CreateAsync(CreateTimeSlotRequest request, CancellationToken cancellationToken = default);
    Task<GeneratedSlotsDto> GenerateAsync(GenerateTimeSlotsRequest request, CancellationToken cancellationToken = default);
    Task<TimeSlotDto> RescheduleAsync(Guid id, RescheduleTimeSlotRequest request, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}

public class TimeSlotAdminService(
    ITimeSlotRepository timeSlots,
    IRepository<Hall> halls,
    IRepository<Section> sections,
    IRepository<Booking> bookings,
    IUnitOfWork unitOfWork,
    ICatalogQueries queries,
    IDateTimeProvider clock) : ITimeSlotAdminService
{
    private const int MaxGenerationDays = 92;

    public async Task<TimeSlotDto> CreateAsync(CreateTimeSlotRequest request, CancellationToken cancellationToken = default)
    {
        var startsAt = ToUtc(request.StartsAt);
        var endsAt = ToUtc(request.EndsAt);
        ValidatePeriod(startsAt, endsAt);

        var target = await ResolveTargetAsync(request.HallId, request.SectionId, cancellationToken);

        if (await timeSlots.HasOverlapAsync(target.Hall.Id, startsAt, endsAt, null, cancellationToken))
        {
            throw new ConflictException("The hall is already scheduled for this time.");
        }

        var slot = target.Create(startsAt, endsAt);
        await timeSlots.AddAsync(slot, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return await queries.GetTimeSlotAsync(slot.Id, cancellationToken);
    }

    public async Task<GeneratedSlotsDto> GenerateAsync(GenerateTimeSlotsRequest request, CancellationToken cancellationToken = default)
    {
        if (request.ToDate < request.FromDate)
        {
            throw new ValidationException(nameof(request.ToDate), "The end date must not be earlier than the start date.");
        }

        if (request.ToDate.DayNumber - request.FromDate.DayNumber > MaxGenerationDays)
        {
            throw new ValidationException(nameof(request.ToDate), $"The period cannot be longer than {MaxGenerationDays} days.");
        }

        var target = await ResolveTargetAsync(request.HallId, request.SectionId, cancellationToken);
        var now = clock.UtcNow;
        var days = request.DaysOfWeek.ToHashSet();
        var periodStart = clock.ToUtc(request.FromDate, TimeOnly.MinValue);
        var periodEnd = clock.ToUtc(request.ToDate.AddDays(1), TimeOnly.MinValue).AddMinutes(request.DurationMinutes);
        var occupied = (await timeSlots.ListForHallAsync(target.Hall.Id, periodStart, periodEnd, cancellationToken))
            .Select(t => (t.StartsAt, t.EndsAt))
            .ToList();

        var created = new List<TimeSlot>();
        var skipped = 0;

        for (var day = request.FromDate; day <= request.ToDate; day = day.AddDays(1))
        {
            if (!days.Contains(day.DayOfWeek))
            {
                continue;
            }

            var startsAt = clock.ToUtc(day, request.StartTime);
            var endsAt = startsAt.AddMinutes(request.DurationMinutes);

            if (startsAt <= now || occupied.Any(o => o.StartsAt < endsAt && o.EndsAt > startsAt))
            {
                skipped++;
                continue;
            }

            var slot = target.Create(startsAt, endsAt);
            created.Add(slot);
            occupied.Add((startsAt, endsAt));
            await timeSlots.AddAsync(slot, cancellationToken);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        var dtos = await queries.GetTimeSlotsAsync(created.Select(s => s.Id).ToList(), cancellationToken);
        return new GeneratedSlotsDto(created.Count, skipped, dtos);
    }

    public async Task<TimeSlotDto> RescheduleAsync(Guid id, RescheduleTimeSlotRequest request, CancellationToken cancellationToken = default)
    {
        var slot = await ReferenceGuard.FindAsync(timeSlots, id, cancellationToken);
        var startsAt = ToUtc(request.StartsAt);
        var endsAt = ToUtc(request.EndsAt);
        ValidatePeriod(startsAt, endsAt);

        if (slot.BookedCount > 0)
        {
            throw new ConflictException("A time slot with bookings cannot be rescheduled.");
        }

        if (await timeSlots.HasOverlapAsync(slot.HallId, startsAt, endsAt, id, cancellationToken))
        {
            throw new ConflictException("The hall is already scheduled for this time.");
        }

        slot.Reschedule(startsAt, endsAt);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return await queries.GetTimeSlotAsync(id, cancellationToken);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var slot = await ReferenceGuard.FindAsync(timeSlots, id, cancellationToken);

        if (slot.BookedCount > 0 || await bookings.ExistsAsync(b => b.TimeSlotId == id, cancellationToken))
        {
            throw new ConflictException("A time slot with bookings cannot be deleted.");
        }

        timeSlots.Remove(slot);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private void ValidatePeriod(DateTime startsAt, DateTime endsAt)
    {
        if (endsAt <= startsAt)
        {
            throw new ValidationException(nameof(CreateTimeSlotRequest.EndsAt), "The end must be later than the start.");
        }

        if (startsAt <= clock.UtcNow)
        {
            throw new ValidationException(nameof(CreateTimeSlotRequest.StartsAt), "The time slot must start in the future.");
        }
    }

    private async Task<SlotTarget> ResolveTargetAsync(Guid? hallId, Guid? sectionId, CancellationToken cancellationToken)
    {
        if (hallId.HasValue == sectionId.HasValue)
        {
            throw new ValidationException(nameof(CreateTimeSlotRequest.HallId), "Specify either a hall or a section.");
        }

        if (sectionId is { } id)
        {
            var section = await ReferenceGuard.RequireAsync(sections, id, nameof(CreateTimeSlotRequest.SectionId), cancellationToken);
            var sectionHall = await ReferenceGuard.RequireAsync(halls, section.HallId, nameof(CreateTimeSlotRequest.SectionId), cancellationToken);
            return new SlotTarget(sectionHall, section);
        }

        var hall = await ReferenceGuard.RequireAsync(halls, hallId!.Value, nameof(CreateTimeSlotRequest.HallId), cancellationToken);
        return new SlotTarget(hall, null);
    }

    private static DateTime ToUtc(DateTime value) => value.Kind switch
    {
        DateTimeKind.Utc => value,
        DateTimeKind.Local => value.ToUniversalTime(),
        _ => DateTime.SpecifyKind(value, DateTimeKind.Utc)
    };

    private sealed record SlotTarget(Hall Hall, Section? Section)
    {
        public TimeSlot Create(DateTime startsAt, DateTime endsAt) =>
            Section is null ? TimeSlot.ForHall(Hall, startsAt, endsAt) : TimeSlot.ForSection(Section, startsAt, endsAt);
    }
}
