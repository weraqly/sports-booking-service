using SportsBooking.Domain.Enums;

namespace SportsBooking.Application.Bookings.Pricing.Strategies;

public abstract class LoyaltyPricingStrategy : ILoyaltyPricingStrategy
{
    public abstract LoyaltyCardType CardType { get; }
    public abstract decimal DiscountPercent { get; }
    public abstract decimal BonusPercent { get; }
    public abstract int PointsPerBooking { get; }

    public PriceAdjustment? CalculateDiscount(decimal price) =>
        DiscountPercent <= 0 || price <= 0
            ? null
            : new PriceAdjustment("loyalty", $"Знижка картки {CardType} {DiscountPercent:0.#}%", Math.Round(price * DiscountPercent / 100m, 2));

    public int CalculateBonusPoints(decimal paidAmount) =>
        PointsPerBooking + (paidAmount <= 0 ? 0 : (int)Math.Floor(paidAmount * BonusPercent / 100m));
}

public sealed class StandardPricingStrategy : LoyaltyPricingStrategy
{
    public override LoyaltyCardType CardType => LoyaltyCardType.Standard;
    public override decimal DiscountPercent => 0m;
    public override decimal BonusPercent => 5m;
    public override int PointsPerBooking => 10;
}

public sealed class PremiumPricingStrategy : LoyaltyPricingStrategy
{
    public override LoyaltyCardType CardType => LoyaltyCardType.Premium;
    public override decimal DiscountPercent => 10m;
    public override decimal BonusPercent => 10m;
    public override int PointsPerBooking => 20;
}

public sealed class CorporatePricingStrategy : LoyaltyPricingStrategy
{
    public override LoyaltyCardType CardType => LoyaltyCardType.Corporate;
    public override decimal DiscountPercent => 15m;
    public override decimal BonusPercent => 3m;
    public override int PointsPerBooking => 15;
}
