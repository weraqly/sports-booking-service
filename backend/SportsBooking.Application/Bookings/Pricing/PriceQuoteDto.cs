namespace SportsBooking.Application.Bookings.Pricing;

public sealed record PriceQuoteDto(
    Guid TimeSlotId,
    decimal BasePrice,
    decimal DiscountAmount,
    decimal FinalPrice,
    IReadOnlyList<PriceAdjustment> Adjustments,
    Guid? MembershipId,
    Guid? PromotionId,
    int BonusPointsUsed)
{
    public static PriceQuoteDto From(Guid timeSlotId, PriceQuote quote) =>
        new(timeSlotId, quote.BasePrice, quote.DiscountAmount, quote.FinalPrice, quote.Adjustments, quote.MembershipId, quote.PromotionId, quote.BonusPointsUsed);
}
