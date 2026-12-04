using SportsBooking.Application.Abstractions.Persistence;
using SportsBooking.Application.Abstractions.Security;
using SportsBooking.Application.Abstractions.Time;
using SportsBooking.Application.Common.Exceptions;
using SportsBooking.Application.Notifications.Templates;
using SportsBooking.Domain.Entities;

namespace SportsBooking.Application.Notifications;

public interface INotificationService
{
    Task<IReadOnlyList<NotificationDto>> ListMineAsync(NotificationFilter filter, CancellationToken cancellationToken = default);
    Task<UnreadCountDto> CountUnreadAsync(CancellationToken cancellationToken = default);
    Task<NotificationDto> MarkAsReadAsync(Guid id, CancellationToken cancellationToken = default);
    Task<UnreadCountDto> MarkAllAsReadAsync(CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<NotificationsSentDto> AnnounceAsync(AnnouncementRequest request, CancellationToken cancellationToken = default);
}

public class NotificationService(
    IRepository<Notification> notifications,
    AnnouncementNotification announcement,
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser,
    IDateTimeProvider clock) : INotificationService
{
    private const int DefaultTake = 50;

    public async Task<IReadOnlyList<NotificationDto>> ListMineAsync(NotificationFilter filter, CancellationToken cancellationToken = default)
    {
        var userId = currentUser.RequiredId;
        var unreadOnly = filter.UnreadOnly == true;
        var list = await notifications.ListAsync(
            n => n.UserId == userId && (!unreadOnly || !n.IsRead) && (filter.Type == null || n.Type == filter.Type),
            cancellationToken);

        return list.OrderByDescending(n => n.CreatedAt).Take(filter.Take ?? DefaultTake).Select(n => n.ToDto()).ToList();
    }

    public async Task<UnreadCountDto> CountUnreadAsync(CancellationToken cancellationToken = default)
    {
        var userId = currentUser.RequiredId;
        return new UnreadCountDto(await notifications.CountAsync(n => n.UserId == userId && !n.IsRead, cancellationToken));
    }

    public async Task<NotificationDto> MarkAsReadAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var notification = await LoadOwnAsync(id, cancellationToken);
        notification.MarkAsRead(clock.UtcNow);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return notification.ToDto();
    }

    public async Task<UnreadCountDto> MarkAllAsReadAsync(CancellationToken cancellationToken = default)
    {
        var userId = currentUser.RequiredId;
        var now = clock.UtcNow;

        foreach (var notification in await notifications.ListAsync(n => n.UserId == userId && !n.IsRead, cancellationToken))
        {
            notification.MarkAsRead(now);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return new UnreadCountDto(0);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        notifications.Remove(await LoadOwnAsync(id, cancellationToken));
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task<NotificationsSentDto> AnnounceAsync(AnnouncementRequest request, CancellationToken cancellationToken = default)
    {
        var sent = await announcement.SendAsync(new AnnouncementContext(request.Title.Trim(), request.Message.Trim()), cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return new NotificationsSentDto(sent);
    }

    private async Task<Notification> LoadOwnAsync(Guid id, CancellationToken cancellationToken)
    {
        var notification = await notifications.GetByIdAsync(id, cancellationToken);
        return notification is not null && notification.UserId == currentUser.RequiredId
            ? notification
            : throw new NotFoundException(nameof(Notification), id);
    }
}
