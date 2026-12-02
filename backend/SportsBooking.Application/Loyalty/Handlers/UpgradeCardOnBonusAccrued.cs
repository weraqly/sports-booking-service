using Microsoft.Extensions.Options;
using SportsBooking.Application.Abstractions.Events;
using SportsBooking.Application.Abstractions.Persistence;
using SportsBooking.Domain.Enums;
using SportsBooking.Domain.Events;

namespace SportsBooking.Application.Loyalty.Handlers;

public sealed class UpgradeCardOnBonusAccrued(
    ILoyaltyCardRepository cards,
    IOptions<LoyaltyOptions> options) : IDomainEventHandler<BonusPointsAccruedEvent>
{
    public async Task HandleAsync(BonusPointsAccruedEvent domainEvent, CancellationToken cancellationToken)
    {
        var card = await cards.GetByUserIdAsync(domainEvent.UserId, cancellationToken);

        if (card is { Type: LoyaltyCardType.Standard } && card.TotalEarned >= options.Value.PremiumThreshold)
        {
            card.ChangeType(LoyaltyCardType.Premium);
        }
    }
}
