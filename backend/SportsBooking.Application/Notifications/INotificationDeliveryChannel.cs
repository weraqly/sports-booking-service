using SportsBooking.Domain.Entities;

namespace SportsBooking.Application.Notifications;

public interface INotificationDeliveryChannel
{
    Task DeliverAsync(NotificationRecipient recipient, Notification notification, CancellationToken cancellationToken = default);
}
