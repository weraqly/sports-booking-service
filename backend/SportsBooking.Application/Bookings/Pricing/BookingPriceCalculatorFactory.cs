using SportsBooking.Application.Abstractions.Persistence;
using SportsBooking.Application.Bookings.Pricing.Strategies;
using SportsBooking.Domain.Entities;

namespace SportsBooking.Application.Bookings.Pricing;

public static class BookingPriceCalculatorFactory
{
    public static IBookingPriceCalculator Create(
        IMembershipRepository memberships,
        ILoyaltyPricingStrategyResolver strategies,
        IRepository<Promotion> promotions,
        int maxBonusSharePercent = 50)
    {
        IBookingPriceCalculator calculator = new BasePriceCalculator();
        calculator = new MembershipCoverageDecorator(calculator, memberships);
        calculator = new PremiumPoolAccessDecorator(calculator);
        calculator = new LoyaltyDiscountDecorator(calculator, strategies);
        calculator = new PromotionDiscountDecorator(calculator, promotions);
        calculator = new BonusPointsDecorator(calculator, maxBonusSharePercent);
        return calculator;
    }
}
