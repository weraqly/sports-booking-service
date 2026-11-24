using Microsoft.EntityFrameworkCore;
using SportsBooking.Application.Abstractions.Persistence;
using SportsBooking.Domain.Entities;

namespace SportsBooking.Infrastructure.Persistence.Repositories;

public class TimeSlotRepository(AppDbContext context) : Repository<TimeSlot>(context), ITimeSlotRepository
{
    public Task<TimeSlot?> GetWithDetailsAsync(Guid id, CancellationToken cancellationToken = default) =>
        Set.Include(t => t.Hall)
            .Include(t => t.Section)
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);

    public Task<bool> HasOverlapAsync(Guid hallId, DateTime startsAt, DateTime endsAt, Guid? excludeId = null, CancellationToken cancellationToken = default) =>
        Set.AnyAsync(
            t => t.HallId == hallId
                && t.Id != excludeId
                && t.StartsAt < endsAt
                && t.EndsAt > startsAt,
            cancellationToken);

    public async Task<IReadOnlyList<TimeSlot>> ListForHallAsync(Guid hallId, DateTime from, DateTime to, CancellationToken cancellationToken = default) =>
        await Set.Where(t => t.HallId == hallId && t.StartsAt < to && t.EndsAt > from).ToListAsync(cancellationToken);
}
