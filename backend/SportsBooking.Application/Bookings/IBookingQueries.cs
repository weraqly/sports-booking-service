namespace SportsBooking.Application.Bookings;

public interface IBookingQueries
{
    Task<BookingDto> GetAsync(Guid id, Guid? ownerId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<BookingDto>> ListAsync(BookingFilter filter, CancellationToken cancellationToken = default);
}
