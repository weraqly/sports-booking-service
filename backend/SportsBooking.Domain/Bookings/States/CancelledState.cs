using SportsBooking.Domain.Enums;

namespace SportsBooking.Domain.Bookings.States;

public sealed class CancelledState : BookingState
{
    public override BookingStatus Status => BookingStatus.Cancelled;
}
