using SportsBooking.Domain.Common;
using SportsBooking.Domain.Enums;

namespace SportsBooking.Domain.Events;

public abstract record DomainEvent : IDomainEvent
{
    public DateTime OccurredAt { get; init; } = DateTime.UtcNow;
}

public sealed record UserRegisteredEvent(Guid UserId, string Email) : DomainEvent;

public sealed record MembershipPaidEvent(Guid MembershipId, Guid UserId, MembershipType Type) : DomainEvent;

public sealed record BookingCreatedEvent(Guid BookingId, Guid UserId, Guid TimeSlotId) : DomainEvent;

public sealed record BookingConfirmedEvent(Guid BookingId, Guid UserId, decimal FinalPrice) : DomainEvent;

public sealed record BookingCancelledEvent(Guid BookingId, Guid UserId, Guid TimeSlotId, string? Reason) : DomainEvent;

public sealed record BookingCompletedEvent(Guid BookingId, Guid UserId) : DomainEvent;

public sealed record BonusPointsAccruedEvent(Guid UserId, int Points, int Balance, Guid? BookingId) : DomainEvent;

public sealed record LoyaltyCardUpgradedEvent(Guid UserId, LoyaltyCardType From, LoyaltyCardType To) : DomainEvent;

public sealed record SectionCreatedEvent(Guid SectionId, string Name, Guid SportTypeId) : DomainEvent;

public sealed record PromotionStartedEvent(Guid PromotionId, string Title, int DiscountPercent) : DomainEvent;
