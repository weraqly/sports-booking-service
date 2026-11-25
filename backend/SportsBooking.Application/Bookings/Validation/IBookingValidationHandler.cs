namespace SportsBooking.Application.Bookings.Validation;

public interface IBookingValidationHandler
{
    IBookingValidationHandler SetNext(IBookingValidationHandler next);
    Task HandleAsync(BookingValidationContext context, CancellationToken cancellationToken);
}
