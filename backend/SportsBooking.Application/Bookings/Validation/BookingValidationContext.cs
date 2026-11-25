using SportsBooking.Domain.Entities;

namespace SportsBooking.Application.Bookings.Validation;

public sealed record BookingValidationContext(User User, TimeSlot Slot, DateTime Now);
