using SportsBooking.Domain.Entities;

namespace SportsBooking.Application.Abstractions.Persistence;

public interface ITimeSlotRepository : IRepository<TimeSlot>
{
    Task<TimeSlot?> GetWithDetailsAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> HasOverlapAsync(Guid hallId, DateTime startsAt, DateTime endsAt, Guid? excludeId = null, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<TimeSlot>> ListForHallAsync(Guid hallId, DateTime from, DateTime to, CancellationToken cancellationToken = default);
}
