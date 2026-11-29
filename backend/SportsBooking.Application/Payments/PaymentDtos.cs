using System.ComponentModel.DataAnnotations;
using SportsBooking.Application.Bookings;
using SportsBooking.Application.Memberships;
using SportsBooking.Domain.Entities;
using SportsBooking.Domain.Enums;

namespace SportsBooking.Application.Payments;

public sealed record PayRequest([Required, StringLength(100, MinimumLength = 4)] string CardToken);

public sealed record PaymentDto(
    Guid Id,
    Guid UserId,
    PaymentPurpose Purpose,
    Guid? BookingId,
    Guid? MembershipId,
    decimal Amount,
    PaymentStatus Status,
    string? Provider,
    string? ExternalTransactionId,
    string? FailureReason,
    DateTime CreatedAt,
    DateTime? CompletedAt);

public sealed record BookingPaymentResult(PaymentDto Payment, BookingDto Booking);

public sealed record MembershipPaymentResult(PaymentDto Payment, MembershipDto Membership);

public static class PaymentMappings
{
    public static PaymentDto ToDto(this Payment payment) => new(
        payment.Id,
        payment.UserId,
        payment.Purpose,
        payment.BookingId,
        payment.MembershipId,
        payment.Amount,
        payment.Status,
        payment.Provider,
        payment.ExternalTransactionId,
        payment.FailureReason,
        payment.CreatedAt,
        payment.CompletedAt);
}
