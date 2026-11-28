namespace SportsBooking.Application.Bookings.Pricing;

public interface IBookingPriceCalculator
{
    Task<PriceQuote> CalculateAsync(PricingContext context, CancellationToken cancellationToken = default);
}
