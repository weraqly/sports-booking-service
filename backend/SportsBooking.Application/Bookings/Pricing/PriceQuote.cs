namespace SportsBooking.Application.Bookings.Pricing;

public sealed record PriceAdjustment(string Code, string Description, decimal Amount);

public sealed record PriceQuote(
    decimal BasePrice,
    IReadOnlyList<PriceAdjustment> Adjustments,
    Guid? PromotionId = null,
    Guid? MembershipId = null,
    int BonusPointsUsed = 0)
{
    public decimal DiscountAmount => Math.Min(BasePrice, Adjustments.Sum(a => a.Amount));

    public decimal FinalPrice => BasePrice - DiscountAmount;

    public bool IsFree => FinalPrice == 0;

    public static PriceQuote Full(decimal price) => new(price, []);

    public PriceQuote With(PriceAdjustment adjustment)
    {
        var amount = Math.Round(Math.Min(adjustment.Amount, FinalPrice), 2);
        return amount <= 0 ? this : this with { Adjustments = [.. Adjustments, adjustment with { Amount = amount }] };
    }

    public PriceQuote CoverFully(string code, string description) => With(new PriceAdjustment(code, description, FinalPrice));
}
