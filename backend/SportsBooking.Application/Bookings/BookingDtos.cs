using System.ComponentModel.DataAnnotations;
using SportsBooking.Application.Catalog;
using SportsBooking.Domain.Enums;

namespace SportsBooking.Application.Bookings;

public sealed record BookingDto(
    Guid Id,
    Guid UserId,
    string UserFullName,
    string UserEmail,
    BookingStatus Status,
    BookingType Type,
    decimal BasePrice,
    decimal DiscountAmount,
    decimal FinalPrice,
    Guid? MembershipId,
    Guid? PromotionId,
    int BonusPointsEarned,
    int BonusPointsUsed,
    string? Notes,
    string? CancellationReason,
    DateTime CreatedAt,
    DateTime? ConfirmedAt,
    DateTime? CancelledAt,
    DateTime? CompletedAt,
    bool CanCancel,
    TimeSlotDto Slot)
{
    public bool RequiresPayment => Status == BookingStatus.Pending && FinalPrice > 0;
}

public sealed record BookingFilter
{
    public BookingStatus? Status { get; init; }
    public bool? Upcoming { get; init; }
    public DateTime? From { get; init; }
    public DateTime? To { get; init; }
    public Guid? UserId { get; init; }
}

public sealed record CreateBookingRequest(
    Guid TimeSlotId,
    [StringLength(1000)] string? Notes,
    [Range(0, 1_000_000)] int? BonusPoints = null);

public sealed record CancelBookingRequest([StringLength(500)] string? Reason);

public sealed record BookingLifecycleResult(int Expired, int Completed);
