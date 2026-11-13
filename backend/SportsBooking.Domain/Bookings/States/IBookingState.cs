using SportsBooking.Domain.Entities;
using SportsBooking.Domain.Enums;

namespace SportsBooking.Domain.Bookings.States;

public interface IBookingState
{
    BookingStatus Status { get; }
    bool CanBeCancelled { get; }
    void Confirm(Booking booking, DateTime now);
    void Cancel(Booking booking, DateTime now, string? reason);
    void Complete(Booking booking, DateTime now);
}
