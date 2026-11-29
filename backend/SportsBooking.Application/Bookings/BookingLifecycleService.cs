using Microsoft.Extensions.Options;
using SportsBooking.Application.Abstractions.Persistence;
using SportsBooking.Application.Abstractions.Time;

namespace SportsBooking.Application.Bookings;

public class BookingLifecycleService(
    IBookingRepository bookings,
    IUnitOfWork unitOfWork,
    IDateTimeProvider clock,
    IOptions<BookingOptions> options) : IBookingLifecycleService
{
    public const string ExpiredReason = "Not confirmed in time";

    public async Task<BookingLifecycleResult> ProcessAsync(CancellationToken cancellationToken = default)
    {
        var now = clock.UtcNow;
        var expired = await bookings.ListPendingCreatedBeforeAsync(now.AddMinutes(-options.Value.PendingExpirationMinutes), cancellationToken);

        foreach (var booking in expired)
        {
            booking.Cancel(now, ExpiredReason);
            booking.TimeSlot!.Release();
            booking.Membership?.ReturnVisit();
        }

        var finished = await bookings.ListConfirmedEndedBeforeAsync(now, cancellationToken);

        foreach (var booking in finished)
        {
            booking.Complete(now);
        }

        if (expired.Count + finished.Count > 0)
        {
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }

        return new BookingLifecycleResult(expired.Count, finished.Count);
    }
}
