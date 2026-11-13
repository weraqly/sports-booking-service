using SportsBooking.Domain.Entities;
using SportsBooking.Domain.Enums;

namespace SportsBooking.Domain.Bookings.States;

public sealed class PendingState : BookingState
{
    public override BookingStatus Status => BookingStatus.Pending;

    public override bool CanBeCancelled => true;

    public override void Confirm(Booking booking, DateTime now) => booking.MoveToConfirmed(now);

    public override void Cancel(Booking booking, DateTime now, string? reason) => booking.MoveToCancelled(now, reason);
}
