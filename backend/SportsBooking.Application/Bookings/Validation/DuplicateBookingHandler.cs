using SportsBooking.Application.Abstractions.Persistence;

namespace SportsBooking.Application.Bookings.Validation;

public sealed class DuplicateBookingHandler(IBookingRepository bookings) : BookingValidationHandler
{
    protected override async Task CheckAsync(BookingValidationContext context, CancellationToken cancellationToken)
    {
        if (await bookings.HasActiveBookingForSlotAsync(context.User.Id, context.Slot.Id, cancellationToken))
        {
            throw Reject("already_booked", "You already have a booking for this time slot.");
        }
    }
}
