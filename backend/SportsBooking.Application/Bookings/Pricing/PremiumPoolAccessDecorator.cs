using SportsBooking.Domain.Enums;

namespace SportsBooking.Application.Bookings.Pricing;

public sealed class PremiumPoolAccessDecorator(IBookingPriceCalculator inner) : PriceCalculatorDecorator(inner)
{
    protected override Task<PriceQuote> AdjustAsync(PriceQuote quote, PricingContext context, CancellationToken cancellationToken)
    {
        var isPool = context.Slot.Hall?.IsPool == true;
        var result = context.CardType == LoyaltyCardType.Premium && isPool
            ? quote.CoverFully("premium_pool", "Безкоштовний басейн для картки Premium")
            : quote;

        return Task.FromResult(result);
    }
}
