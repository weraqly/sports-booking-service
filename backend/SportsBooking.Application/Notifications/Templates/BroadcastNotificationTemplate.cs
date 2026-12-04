using SportsBooking.Application.Abstractions.Persistence;
using SportsBooking.Domain.Enums;

namespace SportsBooking.Application.Notifications.Templates;

public abstract class BroadcastNotificationTemplate<TContext>(NotificationTemplateServices services, IUserRepository users)
    : NotificationTemplate<TContext>(services)
{
    protected override async Task<IReadOnlyList<NotificationRecipient>> ResolveRecipientsAsync(TContext context, CancellationToken cancellationToken)
    {
        var all = await users.ListAsync(u => u.Role == UserRole.User, cancellationToken);
        return all.Select(NotificationRecipient.From).ToList();
    }
}
