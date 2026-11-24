using SportsBooking.Application.Bookings.Validation;

namespace SportsBooking.Application.Bookings.Pricing;

public interface IBookingPriceCalculator
{
    Task<PriceQuote> CalculateAsync(BookingValidationContext context, CancellationToken cancellationToken = default);
}
