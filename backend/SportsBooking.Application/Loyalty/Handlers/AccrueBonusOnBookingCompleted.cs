using SportsBooking.Application.Abstractions.Events;
using SportsBooking.Application.Abstractions.Persistence;
using SportsBooking.Application.Abstractions.Time;
using SportsBooking.Application.Bookings.Pricing.Strategies;
using SportsBooking.Domain.Events;

namespace SportsBooking.Application.Loyalty.Handlers;

public sealed class AccrueBonusOnBookingCompleted(
    IBookingRepository bookings,
    ILoyaltyCardIssuer issuer,
    ILoyaltyPricingStrategyResolver strategies,
    IDateTimeProvider clock) : IDomainEventHandler<BookingCompletedEvent>
{
    public async Task HandleAsync(BookingCompletedEvent domainEvent, CancellationToken cancellationToken)
    {
        var booking = await bookings.GetByIdAsync(domainEvent.BookingId, cancellationToken);

        if (booking is null || booking.BonusPointsEarned > 0)
        {
            return;
        }

        var card = await issuer.GetOrIssueAsync(booking.UserId, cancellationToken);
        var points = strategies.Resolve(card.Type).CalculateBonusPoints(booking.FinalPrice);

        if (points <= 0)
        {
            return;
        }

        card.Accrue(points, "Бонус за відвідане заняття", clock.UtcNow, booking.Id);
        booking.RecordEarnedBonus(points);
    }
}
