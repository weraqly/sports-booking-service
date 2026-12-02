using SportsBooking.Application.Abstractions.Events;
using SportsBooking.Domain.Events;

namespace SportsBooking.Application.Loyalty.Handlers;

public sealed class IssueLoyaltyCardOnUserRegistered(ILoyaltyCardIssuer issuer) : IDomainEventHandler<UserRegisteredEvent>
{
    public Task HandleAsync(UserRegisteredEvent domainEvent, CancellationToken cancellationToken) =>
        issuer.GetOrIssueAsync(domainEvent.UserId, cancellationToken);
}
