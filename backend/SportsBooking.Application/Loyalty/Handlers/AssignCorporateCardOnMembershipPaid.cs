using SportsBooking.Application.Abstractions.Events;
using SportsBooking.Domain.Enums;
using SportsBooking.Domain.Events;

namespace SportsBooking.Application.Loyalty.Handlers;

public sealed class AssignCorporateCardOnMembershipPaid(ILoyaltyCardIssuer issuer) : IDomainEventHandler<MembershipPaidEvent>
{
    public async Task HandleAsync(MembershipPaidEvent domainEvent, CancellationToken cancellationToken)
    {
        if (domainEvent.Type != MembershipType.Corporate)
        {
            return;
        }

        var card = await issuer.GetOrIssueAsync(domainEvent.UserId, cancellationToken);
        card.ChangeType(LoyaltyCardType.Corporate);
    }
}
