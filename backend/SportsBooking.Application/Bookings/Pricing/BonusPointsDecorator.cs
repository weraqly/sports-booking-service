namespace SportsBooking.Application.Bookings.Pricing;

public sealed class BonusPointsDecorator(IBookingPriceCalculator inner, int maxSharePercent) : PriceCalculatorDecorator(inner)
{
    protected override Task<PriceQuote> AdjustAsync(PriceQuote quote, PricingContext context, CancellationToken cancellationToken)
    {
        var limit = (int)Math.Floor(quote.FinalPrice * maxSharePercent / 100m);
        var points = Math.Min(Math.Min(context.BonusPointsRequested, context.BonusBalance), limit);

        if (points <= 0)
        {
            return Task.FromResult(quote);
        }

        var adjusted = quote.With(new PriceAdjustment("bonus", $"Оплата бонусами: {points} балів", points)) with { BonusPointsUsed = points };
        return Task.FromResult(adjusted);
    }
}
