using SportsBooking.Application.Bookings.Validation;

namespace SportsBooking.Application.Bookings.Pricing;

public sealed class SlotPriceCalculator : IBookingPriceCalculator
{
    public Task<PriceQuote> CalculateAsync(BookingValidationContext context, CancellationToken cancellationToken = default) =>
        Task.FromResult(PriceQuote.Full(context.Slot.Price));
}
