using SportsBooking.Domain.Enums;

namespace SportsBooking.Application.Bookings.Pricing.Strategies;

public interface ILoyaltyPricingStrategy
{
    LoyaltyCardType CardType { get; }
    decimal DiscountPercent { get; }
    decimal BonusPercent { get; }
    int PointsPerBooking { get; }
    PriceAdjustment? CalculateDiscount(decimal price);
    int CalculateBonusPoints(decimal paidAmount);
}
