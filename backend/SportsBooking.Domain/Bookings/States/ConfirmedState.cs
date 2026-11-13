using SportsBooking.Domain.Entities;
using SportsBooking.Domain.Enums;

namespace SportsBooking.Domain.Bookings.States;

public sealed class ConfirmedState : BookingState
{
    public override BookingStatus Status => BookingStatus.Confirmed;

    public override bool CanBeCancelled => true;

    public override void Cancel(Booking booking, DateTime now, string? reason) => booking.MoveToCancelled(now, reason);

    public override void Complete(Booking booking, DateTime now) => booking.MoveToCompleted(now);
}
