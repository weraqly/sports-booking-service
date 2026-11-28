using SportsBooking.Domain.Enums;

namespace SportsBooking.Application.Bookings.Pricing.Strategies;

public interface ILoyaltyPricingStrategyResolver
{
    ILoyaltyPricingStrategy Resolve(LoyaltyCardType cardType);
}

public sealed class LoyaltyPricingStrategyResolver(IEnumerable<ILoyaltyPricingStrategy> strategies) : ILoyaltyPricingStrategyResolver
{
    private readonly Dictionary<LoyaltyCardType, ILoyaltyPricingStrategy> _strategies = strategies.ToDictionary(s => s.CardType);

    public ILoyaltyPricingStrategy Resolve(LoyaltyCardType cardType) =>
        _strategies.TryGetValue(cardType, out var strategy) ? strategy : _strategies[LoyaltyCardType.Standard];
}
