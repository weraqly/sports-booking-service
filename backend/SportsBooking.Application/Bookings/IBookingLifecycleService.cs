namespace SportsBooking.Application.Bookings;

public interface IBookingLifecycleService
{
    Task<BookingLifecycleResult> ProcessAsync(CancellationToken cancellationToken = default);
}
