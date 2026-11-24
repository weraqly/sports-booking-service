namespace SportsBooking.Application.Bookings.Pricing;

public sealed record PriceQuote(decimal BasePrice, decimal DiscountAmount, Guid? PromotionId = null, Guid? MembershipId = null)
{
    public decimal FinalPrice => Math.Max(0, BasePrice - DiscountAmount);

    public static PriceQuote Full(decimal price) => new(price, 0m);
}
