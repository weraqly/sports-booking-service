namespace SportsBooking.Application.Bookings.Pricing;

public sealed class BasePriceCalculator : IBookingPriceCalculator
{
    public Task<PriceQuote> CalculateAsync(PricingContext context, CancellationToken cancellationToken = default) =>
        Task.FromResult(PriceQuote.Full(context.Slot.Price));
}
