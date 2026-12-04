using SportsBooking.Domain.Entities;

namespace SportsBooking.Application.Abstractions.Persistence;

public interface IBookingRepository : IRepository<Booking>
{
    Task<Booking?> GetWithSlotAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> HasActiveBookingForSlotAsync(Guid userId, Guid timeSlotId, CancellationToken cancellationToken = default);
    Task<int> CountActiveForUserBetweenAsync(Guid userId, DateTime from, DateTime to, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Booking>> ListPendingCreatedBeforeAsync(DateTime threshold, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Booking>> ListConfirmedEndedBeforeAsync(DateTime moment, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Booking>> ListConfirmedWithoutReminderStartingBetweenAsync(DateTime from, DateTime to, CancellationToken cancellationToken = default);
}
