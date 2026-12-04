using System.ComponentModel.DataAnnotations;

namespace SportsBooking.Application.Promotions;

public sealed record PromotionDto(
    Guid Id,
    string Title,
    string Description,
    int DiscountPercent,
    DateTime StartsAt,
    DateTime EndsAt,
    Guid? SportTypeId,
    string? SportTypeName,
    bool IsActive,
    bool IsRunning);

public sealed record PromotionRequest(
    [Required, StringLength(200, MinimumLength = 3)] string Title,
    [Required, StringLength(2000, MinimumLength = 3)] string Description,
    [Range(1, 100)] int DiscountPercent,
    DateTime StartsAt,
    DateTime EndsAt,
    Guid? SportTypeId);

public sealed record PromotionFilter
{
    public bool? IsActive { get; init; }
    public Guid? SportTypeId { get; init; }
}
