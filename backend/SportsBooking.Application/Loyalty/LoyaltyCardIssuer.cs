using Microsoft.Extensions.Options;
using SportsBooking.Application.Abstractions.Persistence;
using SportsBooking.Application.Abstractions.Time;
using SportsBooking.Domain.Entities;
using SportsBooking.Domain.Enums;

namespace SportsBooking.Application.Loyalty;

public interface ILoyaltyCardIssuer
{
    Task<LoyaltyCard> GetOrIssueAsync(Guid userId, CancellationToken cancellationToken = default);
}

public class LoyaltyCardIssuer(
    ILoyaltyCardRepository cards,
    IDateTimeProvider clock,
    IOptions<LoyaltyOptions> options) : ILoyaltyCardIssuer
{
    public const string WelcomeDescription = "Вітальний бонус";

    public async Task<LoyaltyCard> GetOrIssueAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var existing = await cards.GetByUserIdAsync(userId, cancellationToken);

        if (existing is not null)
        {
            return existing;
        }

        var now = clock.UtcNow;
        var card = new LoyaltyCard(userId, LoyaltyCardNumber.Generate(), LoyaltyCardType.Standard, now);

        if (options.Value.WelcomeBonus > 0)
        {
            card.Adjust(options.Value.WelcomeBonus, WelcomeDescription, now);
        }

        await cards.AddAsync(card, cancellationToken);
        return card;
    }
}
