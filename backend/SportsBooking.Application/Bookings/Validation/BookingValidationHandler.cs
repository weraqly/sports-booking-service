using SportsBooking.Application.Common.Exceptions;

namespace SportsBooking.Application.Bookings.Validation;

public abstract class BookingValidationHandler : IBookingValidationHandler
{
    private IBookingValidationHandler? _next;

    public IBookingValidationHandler SetNext(IBookingValidationHandler next)
    {
        _next = next;
        return next;
    }

    public async Task HandleAsync(BookingValidationContext context, CancellationToken cancellationToken)
    {
        await CheckAsync(context, cancellationToken);

        if (_next is not null)
        {
            await _next.HandleAsync(context, cancellationToken);
        }
    }

    protected abstract Task CheckAsync(BookingValidationContext context, CancellationToken cancellationToken);

    protected static BookingRejectedException Reject(string code, string message) => new(code, message);
}
