using SportsBooking.Domain.Enums;

namespace SportsBooking.Domain.Bookings.States;

public sealed class CompletedState : BookingState
{
    public override BookingStatus Status => BookingStatus.Completed;
}
