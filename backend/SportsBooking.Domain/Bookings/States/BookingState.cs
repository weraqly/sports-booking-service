using SportsBooking.Domain.Common;
using SportsBooking.Domain.Entities;
using SportsBooking.Domain.Enums;

namespace SportsBooking.Domain.Bookings.States;

public abstract class BookingState : IBookingState
{
    public abstract BookingStatus Status { get; }

    public virtual bool CanBeCancelled => false;

    public virtual void Confirm(Booking booking, DateTime now) => throw Forbidden("confirm");

    public virtual void Cancel(Booking booking, DateTime now, string? reason) => throw Forbidden("cancel");

    public virtual void Complete(Booking booking, DateTime now) => throw Forbidden("complete");

    private DomainException Forbidden(string action) =>
        new($"Cannot {action} a booking in status {Status}.");
}
