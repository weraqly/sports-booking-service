using SportsBooking.Domain.Common;
using SportsBooking.Domain.Enums;

namespace SportsBooking.Domain.Entities;

public class Payment : Entity
{
    private Payment()
    {
    }

    private Payment(Guid userId, PaymentPurpose purpose, Guid? bookingId, Guid? membershipId, decimal amount, DateTime createdAt)
    {
        UserId = userId;
        Purpose = purpose;
        BookingId = bookingId;
        MembershipId = membershipId;
        Amount = Guard.NotNegative(amount, nameof(Amount));
        Status = PaymentStatus.Pending;
        CreatedAt = createdAt;
    }

    public Guid UserId { get; private set; }
    public PaymentPurpose Purpose { get; private set; }
    public Guid? BookingId { get; private set; }
    public Guid? MembershipId { get; private set; }
    public decimal Amount { get; private set; }
    public PaymentStatus Status { get; private set; }
    public string? Provider { get; private set; }
    public string? ExternalTransactionId { get; private set; }
    public string? FailureReason { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? CompletedAt { get; private set; }

    public static Payment ForBooking(Booking booking, DateTime now) =>
        new(booking.UserId, PaymentPurpose.Booking, booking.Id, null, booking.FinalPrice, now);

    public static Payment ForMembership(Membership membership, DateTime now) =>
        new(membership.UserId, PaymentPurpose.Membership, null, membership.Id, membership.Price, now);

    public void MarkSucceeded(string provider, string transactionId, DateTime now)
    {
        EnsureStatus(PaymentStatus.Pending);
        Status = PaymentStatus.Succeeded;
        Provider = provider;
        ExternalTransactionId = transactionId;
        CompletedAt = now;
    }

    public void MarkFailed(string provider, string reason, DateTime now)
    {
        EnsureStatus(PaymentStatus.Pending);
        Status = PaymentStatus.Failed;
        Provider = provider;
        FailureReason = reason;
        CompletedAt = now;
    }

    public void MarkRefunded(DateTime now)
    {
        EnsureStatus(PaymentStatus.Succeeded);
        Status = PaymentStatus.Refunded;
        CompletedAt = now;
    }

    private void EnsureStatus(PaymentStatus expected)
    {
        if (Status != expected)
        {
            throw new DomainException($"Payment must be {expected}, but it is {Status}.");
        }
    }
}
