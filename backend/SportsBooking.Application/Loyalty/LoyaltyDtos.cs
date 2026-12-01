using System.ComponentModel.DataAnnotations;
using SportsBooking.Domain.Entities;
using SportsBooking.Domain.Enums;

namespace SportsBooking.Application.Loyalty;

public sealed record LoyaltyBenefitsDto(
    decimal DiscountPercent,
    decimal BonusPercent,
    int PointsPerBooking,
    bool FreePoolAccess);

public sealed record BonusTransactionDto(
    Guid Id,
    int Points,
    BonusTransactionType Type,
    string Description,
    Guid? BookingId,
    DateTime CreatedAt);

public sealed record LoyaltyCardDto(
    Guid Id,
    Guid UserId,
    string Number,
    LoyaltyCardType Type,
    int BonusBalance,
    int TotalEarned,
    DateTime IssuedAt,
    LoyaltyBenefitsDto Benefits,
    int? PointsToPremium,
    int MaxBonusSharePercent,
    IReadOnlyList<BonusTransactionDto> RecentTransactions);

public sealed record AdminLoyaltyCardDto(
    Guid Id,
    Guid UserId,
    string UserFullName,
    string UserEmail,
    string Number,
    LoyaltyCardType Type,
    int BonusBalance,
    int TotalEarned,
    DateTime IssuedAt);

public sealed record ChangeCardTypeRequest(LoyaltyCardType Type);

public sealed record AdjustBonusRequest(
    [Range(-100_000, 100_000)] int Points,
    [Required, StringLength(200, MinimumLength = 3)] string Description);

public sealed record LoyaltyCardFilter
{
    public LoyaltyCardType? Type { get; init; }
    public string? Search { get; init; }
}

public static class LoyaltyMappings
{
    public static BonusTransactionDto ToDto(this BonusTransaction transaction) =>
        new(transaction.Id, transaction.Points, transaction.Type, transaction.Description, transaction.BookingId, transaction.CreatedAt);
}
