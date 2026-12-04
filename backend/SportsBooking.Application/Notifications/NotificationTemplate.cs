using SportsBooking.Domain.Entities;
using SportsBooking.Domain.Enums;

namespace SportsBooking.Application.Notifications;

public abstract class NotificationTemplate<TContext>(NotificationTemplateServices services)
{
    protected NotificationTemplateServices Services { get; } = services;

    protected abstract NotificationType Type { get; }

    public async Task<int> SendAsync(TContext context, CancellationToken cancellationToken = default)
    {
        var recipients = await ResolveRecipientsAsync(context, cancellationToken);
        var title = BuildTitle(context);
        var now = Services.Clock.UtcNow;
        var sent = 0;

        foreach (var recipient in recipients)
        {
            if (!await ShouldNotifyAsync(recipient, context, cancellationToken))
            {
                continue;
            }

            var notification = new Notification(recipient.UserId, Type, title, BuildMessage(recipient, context), now, RelatedEntityId(context));
            await Services.Notifications.AddAsync(notification, cancellationToken);

            foreach (var channel in Services.Channels)
            {
                await channel.DeliverAsync(recipient, notification, cancellationToken);
            }

            sent++;
        }

        return sent;
    }

    protected abstract Task<IReadOnlyList<NotificationRecipient>> ResolveRecipientsAsync(TContext context, CancellationToken cancellationToken);

    protected abstract string BuildTitle(TContext context);

    protected abstract string BuildMessage(NotificationRecipient recipient, TContext context);

    protected virtual Guid? RelatedEntityId(TContext context) => null;

    protected virtual Task<bool> ShouldNotifyAsync(NotificationRecipient recipient, TContext context, CancellationToken cancellationToken) =>
        Task.FromResult(true);
}
