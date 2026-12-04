using SportsBooking.Application.Abstractions.Persistence;

namespace SportsBooking.Application.Notifications.Templates;

public abstract class PersonalNotificationTemplate<TContext>(NotificationTemplateServices services, IUserRepository users)
    : NotificationTemplate<TContext>(services)
{
    protected abstract Guid RecipientId(TContext context);

    protected override async Task<IReadOnlyList<NotificationRecipient>> ResolveRecipientsAsync(TContext context, CancellationToken cancellationToken)
    {
        var user = await users.GetByIdAsync(RecipientId(context), cancellationToken);
        return user is null ? [] : [NotificationRecipient.From(user)];
    }
}
