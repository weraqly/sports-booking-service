namespace SportsBooking.Application.Bookings.Pricing;

public abstract class PriceCalculatorDecorator(IBookingPriceCalculator inner) : IBookingPriceCalculator
{
    public async Task<PriceQuote> CalculateAsync(PricingContext context, CancellationToken cancellationToken = default)
    {
        var quote = await inner.CalculateAsync(context, cancellationToken);
        return quote.IsFree ? quote : await AdjustAsync(quote, context, cancellationToken);
    }

    protected abstract Task<PriceQuote> AdjustAsync(PriceQuote quote, PricingContext context, CancellationToken cancellationToken);
}
