using System.ComponentModel.DataAnnotations;
using SportsBooking.Domain.Entities;
using SportsBooking.Domain.Enums;

namespace SportsBooking.Application.Notifications;

public sealed record NotificationDto(
    Guid Id,
    NotificationType Type,
    string Title,
    string Message,
    Guid? RelatedEntityId,
    DateTime CreatedAt,
    bool IsRead,
    DateTime? ReadAt);

public sealed record NotificationFilter
{
    public bool? UnreadOnly { get; init; }
    public NotificationType? Type { get; init; }

    [Range(1, 200)]
    public int? Take { get; init; }
}

public sealed record UnreadCountDto(int Count);

public sealed record AnnouncementRequest(
    [Required, StringLength(200, MinimumLength = 3)] string Title,
    [Required, StringLength(2000, MinimumLength = 3)] string Message);

public sealed record NotificationsSentDto(int Sent);

public static class NotificationMappings
{
    public static NotificationDto ToDto(this Notification notification) => new(
        notification.Id, notification.Type, notification.Title, notification.Message,
        notification.RelatedEntityId, notification.CreatedAt, notification.IsRead, notification.ReadAt);
}
