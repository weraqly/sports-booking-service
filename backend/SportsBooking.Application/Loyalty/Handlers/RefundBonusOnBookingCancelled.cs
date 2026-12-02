using SportsBooking.Application.Abstractions.Events;
using SportsBooking.Application.Abstractions.Persistence;
using SportsBooking.Application.Abstractions.Time;
using SportsBooking.Domain.Events;

namespace SportsBooking.Application.Loyalty.Handlers;

public sealed class RefundBonusOnBookingCancelled(
    IBookingRepository bookings,
    ILoyaltyCardRepository cards,
    IDateTimeProvider clock) : IDomainEventHandler<BookingCancelledEvent>
{
    public async Task HandleAsync(BookingCancelledEvent domainEvent, CancellationToken cancellationToken)
    {
        var booking = await bookings.GetByIdAsync(domainEvent.BookingId, cancellationToken);

        if (booking is not { BonusPointsUsed: > 0 })
        {
            return;
        }

        var card = await cards.GetByUserIdAsync(booking.UserId, cancellationToken);
        card?.Refund(booking.BonusPointsUsed, "Повернення балів за скасоване бронювання", clock.UtcNow, booking.Id);
    }
}
