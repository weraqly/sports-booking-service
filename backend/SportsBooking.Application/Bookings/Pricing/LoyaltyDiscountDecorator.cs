using SportsBooking.Application.Bookings.Pricing.Strategies;

namespace SportsBooking.Application.Bookings.Pricing;

public sealed class LoyaltyDiscountDecorator(IBookingPriceCalculator inner, ILoyaltyPricingStrategyResolver strategies)
    : PriceCalculatorDecorator(inner)
{
    protected override Task<PriceQuote> AdjustAsync(PriceQuote quote, PricingContext context, CancellationToken cancellationToken)
    {
        var discount = strategies.Resolve(context.CardType).CalculateDiscount(quote.FinalPrice);
        return Task.FromResult(discount is null ? quote : quote.With(discount));
    }
}
