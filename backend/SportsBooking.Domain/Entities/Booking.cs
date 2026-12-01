using SportsBooking.Domain.Bookings.States;
using SportsBooking.Domain.Common;
using SportsBooking.Domain.Enums;
using SportsBooking.Domain.Events;

namespace SportsBooking.Domain.Entities;

public class Booking : AggregateRoot
{
    private Booking()
    {
    }

    public Booking(
        Guid userId,
        Guid timeSlotId,
        BookingType type,
        decimal basePrice,
        decimal discountAmount,
        Guid? membershipId,
        Guid? promotionId,
        string? notes,
        DateTime createdAt,
        int bonusPointsUsed = 0)
    {
        UserId = userId;
        TimeSlotId = timeSlotId;
        Type = type;
        BasePrice = Guard.NotNegative(basePrice, nameof(BasePrice));
        DiscountAmount = Math.Min(Guard.NotNegative(discountAmount, nameof(DiscountAmount)), BasePrice);
        FinalPrice = BasePrice - DiscountAmount;
        BonusPointsUsed = Math.Max(0, bonusPointsUsed);
        MembershipId = membershipId;
        PromotionId = promotionId;
        Notes = notes;
        Status = BookingStatus.Pending;
        CreatedAt = createdAt;
        AddDomainEvent(new BookingCreatedEvent(Id, UserId, TimeSlotId));
    }

    public Guid UserId { get; private set; }
    public Guid TimeSlotId { get; private set; }
    public Guid? MembershipId { get; private set; }
    public Guid? PromotionId { get; private set; }
    public BookingType Type { get; private set; }
    public BookingStatus Status { get; private set; }
    public decimal BasePrice { get; private set; }
    public decimal DiscountAmount { get; private set; }
    public decimal FinalPrice { get; private set; }
    public int BonusPointsEarned { get; private set; }
    public int BonusPointsUsed { get; private set; }
    public string? Notes { get; private set; }
    public string? CancellationReason { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? ConfirmedAt { get; private set; }
    public DateTime? CancelledAt { get; private set; }
    public DateTime? CompletedAt { get; private set; }
    public DateTime? ReminderSentAt { get; private set; }

    public User? User { get; private set; }
    public TimeSlot? TimeSlot { get; private set; }
    public Membership? Membership { get; private set; }

    public IBookingState State => BookingStateFactory.For(Status);
    public bool CanBeCancelled => State.CanBeCancelled;
    public bool IsActive => Status is BookingStatus.Pending or BookingStatus.Confirmed;

    public void Confirm(DateTime now) => State.Confirm(this, now);

    public void Cancel(DateTime now, string? reason = null) => State.Cancel(this, now, reason);

    public void Complete(DateTime now) => State.Complete(this, now);

    public void RecordEarnedBonus(int points) => BonusPointsEarned = Math.Max(0, points);

    public void MarkReminderSent(DateTime now) => ReminderSentAt = now;

    internal void MoveToConfirmed(DateTime now)
    {
        Status = BookingStatus.Confirmed;
        ConfirmedAt = now;
        AddDomainEvent(new BookingConfirmedEvent(Id, UserId, FinalPrice));
    }

    internal void MoveToCancelled(DateTime now, string? reason)
    {
        Status = BookingStatus.Cancelled;
        CancelledAt = now;
        CancellationReason = reason;
        AddDomainEvent(new BookingCancelledEvent(Id, UserId, TimeSlotId, reason));
    }

    internal void MoveToCompleted(DateTime now)
    {
        Status = BookingStatus.Completed;
        CompletedAt = now;
        AddDomainEvent(new BookingCompletedEvent(Id, UserId));
    }
}
