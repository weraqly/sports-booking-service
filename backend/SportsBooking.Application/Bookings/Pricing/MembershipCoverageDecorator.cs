using SportsBooking.Application.Abstractions.Persistence;

namespace SportsBooking.Application.Bookings.Pricing;

public sealed class MembershipCoverageDecorator(IBookingPriceCalculator inner, IMembershipRepository memberships)
    : PriceCalculatorDecorator(inner)
{
    protected override async Task<PriceQuote> AdjustAsync(PriceQuote quote, PricingContext context, CancellationToken cancellationToken)
    {
        if (context.Slot.SectionId is null)
        {
            return quote;
        }

        var valid = await memberships.ListValidForUserAsync(context.User.Id, context.Slot.StartsAt, cancellationToken);
        var membership = valid.OrderByDescending(m => m.IsUnlimited).ThenBy(m => m.ExpiresAt).FirstOrDefault();

        return membership is null
            ? quote
            : quote.CoverFully("membership", $"Абонемент «{membership.Title}»") with { MembershipId = membership.Id };
    }
}
