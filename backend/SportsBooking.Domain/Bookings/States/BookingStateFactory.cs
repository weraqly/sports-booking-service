using SportsBooking.Domain.Enums;

namespace SportsBooking.Domain.Bookings.States;

public static class BookingStateFactory
{
    private static readonly IReadOnlyDictionary<BookingStatus, IBookingState> States =
        new Dictionary<BookingStatus, IBookingState>
        {
            [BookingStatus.Pending] = new PendingState(),
            [BookingStatus.Confirmed] = new ConfirmedState(),
            [BookingStatus.Completed] = new CompletedState(),
            [BookingStatus.Cancelled] = new CancelledState()
        };

    public static IBookingState For(BookingStatus status) => States[status];
}
