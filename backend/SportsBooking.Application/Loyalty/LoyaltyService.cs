using Microsoft.Extensions.Options;
using SportsBooking.Application.Abstractions.Persistence;
using SportsBooking.Application.Abstractions.Security;
using SportsBooking.Application.Abstractions.Time;
using SportsBooking.Application.Bookings.Pricing.Strategies;
using SportsBooking.Application.Common.Exceptions;
using SportsBooking.Domain.Entities;
using SportsBooking.Domain.Enums;

namespace SportsBooking.Application.Loyalty;

public interface ILoyaltyService
{
    Task<LoyaltyCardDto> GetMyCardAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<BonusTransactionDto>> ListMyTransactionsAsync(CancellationToken cancellationToken = default);
    IReadOnlyDictionary<LoyaltyCardType, LoyaltyBenefitsDto> ListBenefits();
    Task<IReadOnlyList<AdminLoyaltyCardDto>> ListCardsAsync(LoyaltyCardFilter filter, CancellationToken cancellationToken = default);
    Task<LoyaltyCardDto> GetCardAsync(Guid cardId, CancellationToken cancellationToken = default);
    Task<LoyaltyCardDto> ChangeTypeAsync(Guid cardId, ChangeCardTypeRequest request, CancellationToken cancellationToken = default);
    Task<LoyaltyCardDto> AdjustAsync(Guid cardId, AdjustBonusRequest request, CancellationToken cancellationToken = default);
}

public class LoyaltyService(
    ILoyaltyCardRepository cards,
    IRepository<BonusTransaction> transactions,
    IUserRepository users,
    ILoyaltyCardIssuer issuer,
    ILoyaltyPricingStrategyResolver strategies,
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser,
    IDateTimeProvider clock,
    IOptions<LoyaltyOptions> options) : ILoyaltyService
{
    private const int RecentCount = 10;

    public async Task<LoyaltyCardDto> GetMyCardAsync(CancellationToken cancellationToken = default)
    {
        var card = await issuer.GetOrIssueAsync(currentUser.RequiredId, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return await ToDtoAsync(card, cancellationToken);
    }

    public async Task<IReadOnlyList<BonusTransactionDto>> ListMyTransactionsAsync(CancellationToken cancellationToken = default)
    {
        var card = await cards.GetByUserIdAsync(currentUser.RequiredId, cancellationToken);
        return card is null ? [] : await ListTransactionsAsync(card.Id, null, cancellationToken);
    }

    public IReadOnlyDictionary<LoyaltyCardType, LoyaltyBenefitsDto> ListBenefits() =>
        Enum.GetValues<LoyaltyCardType>().ToDictionary(t => t, Benefits);

    public async Task<IReadOnlyList<AdminLoyaltyCardDto>> ListCardsAsync(LoyaltyCardFilter filter, CancellationToken cancellationToken = default)
    {
        var all = filter.Type is { } type
            ? await cards.ListAsync(c => c.Type == type, cancellationToken)
            : await cards.ListAsync(cancellationToken);

        var userIds = all.Select(c => c.UserId).ToHashSet();
        var owners = (await users.ListAsync(u => userIds.Contains(u.Id), cancellationToken)).ToDictionary(u => u.Id);
        var search = filter.Search?.Trim();

        return all
            .Select(c => new AdminLoyaltyCardDto(
                c.Id, c.UserId, owners[c.UserId].FullName, owners[c.UserId].Email,
                c.Number, c.Type, c.BonusBalance, c.TotalEarned, c.IssuedAt))
            .Where(c => string.IsNullOrEmpty(search)
                || c.Number.Contains(search, StringComparison.OrdinalIgnoreCase)
                || c.UserEmail.Contains(search, StringComparison.OrdinalIgnoreCase)
                || c.UserFullName.Contains(search, StringComparison.CurrentCultureIgnoreCase))
            .OrderByDescending(c => c.TotalEarned)
            .ToList();
    }

    public async Task<LoyaltyCardDto> GetCardAsync(Guid cardId, CancellationToken cancellationToken = default) =>
        await ToDtoAsync(await LoadAsync(cardId, cancellationToken), cancellationToken);

    public async Task<LoyaltyCardDto> ChangeTypeAsync(Guid cardId, ChangeCardTypeRequest request, CancellationToken cancellationToken = default)
    {
        if (!Enum.IsDefined(request.Type))
        {
            throw new ValidationException(nameof(request.Type), "Unknown card type.");
        }

        var card = await LoadAsync(cardId, cancellationToken);
        card.ChangeType(request.Type);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return await ToDtoAsync(card, cancellationToken);
    }

    public async Task<LoyaltyCardDto> AdjustAsync(Guid cardId, AdjustBonusRequest request, CancellationToken cancellationToken = default)
    {
        var card = await LoadAsync(cardId, cancellationToken);
        card.Adjust(request.Points, request.Description.Trim(), clock.UtcNow);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return await ToDtoAsync(card, cancellationToken);
    }

    private async Task<LoyaltyCard> LoadAsync(Guid cardId, CancellationToken cancellationToken) =>
        await cards.GetByIdAsync(cardId, cancellationToken) ?? throw new NotFoundException(nameof(LoyaltyCard), cardId);

    private LoyaltyBenefitsDto Benefits(LoyaltyCardType type)
    {
        var strategy = strategies.Resolve(type);
        return new LoyaltyBenefitsDto(strategy.DiscountPercent, strategy.BonusPercent, strategy.PointsPerBooking, type == LoyaltyCardType.Premium);
    }

    private async Task<IReadOnlyList<BonusTransactionDto>> ListTransactionsAsync(Guid cardId, int? take, CancellationToken cancellationToken)
    {
        var list = await transactions.ListAsync(t => t.LoyaltyCardId == cardId, cancellationToken);
        var ordered = list.OrderByDescending(t => t.CreatedAt).Select(t => t.ToDto());
        return (take is { } count ? ordered.Take(count) : ordered).ToList();
    }

    private async Task<LoyaltyCardDto> ToDtoAsync(LoyaltyCard card, CancellationToken cancellationToken)
    {
        int? toPremium = card.Type == LoyaltyCardType.Standard
            ? Math.Max(0, options.Value.PremiumThreshold - card.TotalEarned)
            : null;

        return new LoyaltyCardDto(
            card.Id,
            card.UserId,
            card.Number,
            card.Type,
            card.BonusBalance,
            card.TotalEarned,
            card.IssuedAt,
            Benefits(card.Type),
            toPremium,
            options.Value.MaxBonusSharePercent,
            await ListTransactionsAsync(card.Id, RecentCount, cancellationToken));
    }
}
