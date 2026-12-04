using Microsoft.EntityFrameworkCore;
using SportsBooking.Application.Abstractions.Persistence;
using SportsBooking.Domain.Entities;
using SportsBooking.Domain.Enums;

namespace SportsBooking.Infrastructure.Persistence.Repositories;

public class BookingRepository(AppDbContext context) : Repository<Booking>(context), IBookingRepository
{
    public Task<Booking?> GetWithSlotAsync(Guid id, CancellationToken cancellationToken = default) =>
        Set.Include(b => b.TimeSlot).Include(b => b.Membership).FirstOrDefaultAsync(b => b.Id == id, cancellationToken);

    public Task<bool> HasActiveBookingForSlotAsync(Guid userId, Guid timeSlotId, CancellationToken cancellationToken = default) =>
        Set.AnyAsync(
            b => b.UserId == userId
                && b.TimeSlotId == timeSlotId
                && (b.Status == BookingStatus.Pending || b.Status == BookingStatus.Confirmed),
            cancellationToken);

    public Task<int> CountActiveForUserBetweenAsync(Guid userId, DateTime from, DateTime to, CancellationToken cancellationToken = default) =>
        Set.CountAsync(
            b => b.UserId == userId
                && (b.Status == BookingStatus.Pending || b.Status == BookingStatus.Confirmed)
                && b.TimeSlot!.StartsAt >= from
                && b.TimeSlot.StartsAt < to,
            cancellationToken);

    public async Task<IReadOnlyList<Booking>> ListPendingCreatedBeforeAsync(DateTime threshold, CancellationToken cancellationToken = default) =>
        await Set.Include(b => b.TimeSlot)
            .Include(b => b.Membership)
            .Where(b => b.Status == BookingStatus.Pending && b.CreatedAt < threshold)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Booking>> ListConfirmedEndedBeforeAsync(DateTime moment, CancellationToken cancellationToken = default) =>
        await Set.Include(b => b.TimeSlot)
            .Include(b => b.Membership)
            .Where(b => b.Status == BookingStatus.Confirmed && b.TimeSlot!.EndsAt <= moment)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Booking>> ListConfirmedWithoutReminderStartingBetweenAsync(DateTime from, DateTime to, CancellationToken cancellationToken = default) =>
        await Set.Include(b => b.TimeSlot)
            .Where(b => b.Status == BookingStatus.Confirmed
                && b.ReminderSentAt == null
                && b.TimeSlot!.StartsAt > from
                && b.TimeSlot.StartsAt <= to)
            .ToListAsync(cancellationToken);
}
