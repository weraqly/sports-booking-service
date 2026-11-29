using SportsBooking.Application.Abstractions.Persistence;
using SportsBooking.Application.Abstractions.Security;
using SportsBooking.Application.Abstractions.Time;
using SportsBooking.Application.Bookings;
using SportsBooking.Application.Common.Exceptions;
using SportsBooking.Application.Memberships;
using SportsBooking.Domain.Entities;
using SportsBooking.Domain.Enums;

namespace SportsBooking.Application.Payments;

public interface IPaymentService
{
    Task<BookingPaymentResult> PayForBookingAsync(Guid bookingId, PayRequest request, CancellationToken cancellationToken = default);
    Task<MembershipPaymentResult> PayForMembershipAsync(Guid membershipId, PayRequest request, CancellationToken cancellationToken = default);
    Task RefundBookingAsync(Booking booking, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<PaymentDto>> ListMineAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<PaymentDto>> ListAllAsync(PaymentStatus? status, CancellationToken cancellationToken = default);
}

public class PaymentService(
    IRepository<Payment> payments,
    IBookingRepository bookings,
    IMembershipRepository memberships,
    IPaymentGateway gateway,
    IBookingQueries bookingQueries,
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser,
    IDateTimeProvider clock) : IPaymentService
{
    public async Task<BookingPaymentResult> PayForBookingAsync(Guid bookingId, PayRequest request, CancellationToken cancellationToken = default)
    {
        var booking = await bookings.GetWithSlotAsync(bookingId, cancellationToken);

        if (booking is null || booking.UserId != currentUser.RequiredId)
        {
            throw new NotFoundException(nameof(Booking), bookingId);
        }

        if (booking.Status != BookingStatus.Pending)
        {
            throw new ConflictException("Only a pending booking can be paid.");
        }

        if (booking.FinalPrice == 0)
        {
            throw new ConflictException("This booking is free. Confirm it without payment.");
        }

        var now = clock.UtcNow;

        if (booking.TimeSlot!.IsInPast(now))
        {
            throw new BookingRejectedException("slot_started", "This time slot has already started.");
        }

        var payment = Payment.ForBooking(booking, now);
        await payments.AddAsync(payment, cancellationToken);

        var result = await gateway.ChargeAsync(
            new PaymentCharge(payment.Id, payment.Amount, $"Booking {booking.Id}", request.CardToken),
            cancellationToken);

        if (result.Succeeded)
        {
            payment.MarkSucceeded(result.Provider, result.TransactionId!, now);
            booking.Confirm(now);
        }
        else
        {
            payment.MarkFailed(result.Provider, result.ErrorMessage ?? "Payment declined", now);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        ThrowIfDeclined(result);

        return new BookingPaymentResult(payment.ToDto(), await bookingQueries.GetAsync(booking.Id, booking.UserId, cancellationToken));
    }

    public async Task<MembershipPaymentResult> PayForMembershipAsync(Guid membershipId, PayRequest request, CancellationToken cancellationToken = default)
    {
        var membership = await memberships.GetByIdAsync(membershipId, cancellationToken);

        if (membership is null || membership.UserId != currentUser.RequiredId)
        {
            throw new NotFoundException(nameof(Membership), membershipId);
        }

        if (membership.IsPaid || membership.IsCancelled)
        {
            throw new ConflictException("This membership cannot be paid.");
        }

        var now = clock.UtcNow;
        var payment = Payment.ForMembership(membership, now);
        await payments.AddAsync(payment, cancellationToken);

        var result = await gateway.ChargeAsync(
            new PaymentCharge(payment.Id, payment.Amount, $"Membership {membership.Title}", request.CardToken),
            cancellationToken);

        if (result.Succeeded)
        {
            payment.MarkSucceeded(result.Provider, result.TransactionId!, now);
            membership.MarkPaid();
        }
        else
        {
            payment.MarkFailed(result.Provider, result.ErrorMessage ?? "Payment declined", now);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        ThrowIfDeclined(result);

        return new MembershipPaymentResult(payment.ToDto(), membership.ToDto(now));
    }

    public async Task RefundBookingAsync(Booking booking, CancellationToken cancellationToken = default)
    {
        var paid = await payments.ListAsync(p => p.BookingId == booking.Id && p.Status == PaymentStatus.Succeeded, cancellationToken);

        foreach (var payment in paid)
        {
            var result = await gateway.RefundAsync(payment.ExternalTransactionId!, payment.Amount, cancellationToken);

            if (!result.Succeeded)
            {
                throw new ConflictException($"The refund failed: {result.ErrorMessage}");
            }

            payment.MarkRefunded(clock.UtcNow);
        }
    }

    public async Task<IReadOnlyList<PaymentDto>> ListMineAsync(CancellationToken cancellationToken = default)
    {
        var userId = currentUser.RequiredId;
        var list = await payments.ListAsync(p => p.UserId == userId, cancellationToken);
        return list.OrderByDescending(p => p.CreatedAt).Select(p => p.ToDto()).ToList();
    }

    public async Task<IReadOnlyList<PaymentDto>> ListAllAsync(PaymentStatus? status, CancellationToken cancellationToken = default)
    {
        var list = status is { } value
            ? await payments.ListAsync(p => p.Status == value, cancellationToken)
            : await payments.ListAsync(cancellationToken);

        return list.OrderByDescending(p => p.CreatedAt).Select(p => p.ToDto()).ToList();
    }

    private static void ThrowIfDeclined(PaymentGatewayResult result)
    {
        if (!result.Succeeded)
        {
            throw new PaymentDeclinedException(result.ErrorCode ?? "payment_declined", result.ErrorMessage ?? "The payment was declined.");
        }
    }
}
