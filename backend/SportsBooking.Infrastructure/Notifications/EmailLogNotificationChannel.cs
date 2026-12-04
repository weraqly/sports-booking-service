using Microsoft.Extensions.Logging;
using SportsBooking.Application.Notifications;
using SportsBooking.Domain.Entities;

namespace SportsBooking.Infrastructure.Notifications;

public sealed class EmailLogNotificationChannel(ILogger<EmailLogNotificationChannel> logger) : INotificationDeliveryChannel
{
    public Task DeliverAsync(NotificationRecipient recipient, Notification notification, CancellationToken cancellationToken = default)
    {
        logger.LogInformation("Email to {Email}: {Title}", recipient.Email, notification.Title);
        return Task.CompletedTask;
    }
}
