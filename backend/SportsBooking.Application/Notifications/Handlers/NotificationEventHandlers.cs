using SportsBooking.Application.Abstractions.Events;
using SportsBooking.Application.Bookings;
using SportsBooking.Application.Catalog;
using SportsBooking.Application.Notifications.Templates;
using SportsBooking.Application.Promotions;
using SportsBooking.Domain.Events;

namespace SportsBooking.Application.Notifications.Handlers;

public sealed class NotifyOnBookingConfirmed(IBookingQueries bookings, BookingConfirmedNotification notification)
    : IDomainEventHandler<BookingConfirmedEvent>
{
    public async Task HandleAsync(BookingConfirmedEvent domainEvent, CancellationToken cancellationToken) =>
        await notification.SendAsync(new BookingNotificationContext(await bookings.GetAsync(domainEvent.BookingId, null, cancellationToken)), cancellationToken);
}

public sealed class NotifyOnBookingCancelled(IBookingQueries bookings, BookingCancelledNotification notification)
    : IDomainEventHandler<BookingCancelledEvent>
{
    public async Task HandleAsync(BookingCancelledEvent domainEvent, CancellationToken cancellationToken)
    {
        var booking = await bookings.GetAsync(domainEvent.BookingId, null, cancellationToken);
        await notification.SendAsync(new BookingNotificationContext(booking, domainEvent.Reason), cancellationToken);
    }
}

public sealed class NotifyOnBonusAccrued(BonusAccruedNotification notification) : IDomainEventHandler<BonusPointsAccruedEvent>
{
    public Task HandleAsync(BonusPointsAccruedEvent domainEvent, CancellationToken cancellationToken) =>
        notification.SendAsync(domainEvent, cancellationToken);
}

public sealed class NotifyOnCardUpgraded(CardUpgradedNotification notification) : IDomainEventHandler<LoyaltyCardUpgradedEvent>
{
    public Task HandleAsync(LoyaltyCardUpgradedEvent domainEvent, CancellationToken cancellationToken) =>
        notification.SendAsync(domainEvent, cancellationToken);
}

public sealed class NotifyOnSectionCreated(ICatalogQueries catalog, NewSectionNotification notification)
    : IDomainEventHandler<SectionCreatedEvent>
{
    public async Task HandleAsync(SectionCreatedEvent domainEvent, CancellationToken cancellationToken)
    {
        var details = await catalog.GetSectionAsync(domainEvent.SectionId, true, cancellationToken);

        if (details.Section.IsActive)
        {
            await notification.SendAsync(details.Section, cancellationToken);
        }
    }
}

public sealed class NotifyOnPromotionStarted(IPromotionService promotions, PromotionNotification notification)
    : IDomainEventHandler<PromotionStartedEvent>
{
    public async Task HandleAsync(PromotionStartedEvent domainEvent, CancellationToken cancellationToken) =>
        await notification.SendAsync(await promotions.GetAsync(domainEvent.PromotionId, cancellationToken), cancellationToken);
}
