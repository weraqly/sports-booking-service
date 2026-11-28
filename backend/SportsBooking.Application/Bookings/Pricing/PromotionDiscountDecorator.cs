using SportsBooking.Application.Abstractions.Persistence;
using SportsBooking.Domain.Entities;

namespace SportsBooking.Application.Bookings.Pricing;

public sealed class PromotionDiscountDecorator(IBookingPriceCalculator inner, IRepository<Promotion> promotions)
    : PriceCalculatorDecorator(inner)
{
    protected override async Task<PriceQuote> AdjustAsync(PriceQuote quote, PricingContext context, CancellationToken cancellationToken)
    {
        var now = context.Now;
        var sportTypeId = context.Slot.Section?.SportTypeId ?? context.Slot.Hall?.SportTypeId;

        if (sportTypeId is not { } sportId)
        {
            return quote;
        }

        var active = await promotions.ListAsync(p => p.IsActive && p.StartsAt <= now && p.EndsAt >= now, cancellationToken);
        var best = active
            .Where(p => p.IsApplicable(now, sportId))
            .OrderByDescending(p => p.DiscountPercent)
            .FirstOrDefault();

        return best is null
            ? quote
            : quote.With(new PriceAdjustment("promotion", $"Акція «{best.Title}» −{best.DiscountPercent}%", best.DiscountFor(quote.FinalPrice)))
                with { PromotionId = best.Id };
    }
}
