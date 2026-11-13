using SportsBooking.Domain.Common;
using SportsBooking.Domain.Enums;

namespace SportsBooking.Domain.Entities;

public class Notification : Entity
{
    private Notification()
    {
    }

    public Notification(Guid userId, NotificationType type, string title, string message, DateTime createdAt, Guid? relatedEntityId = null)
    {
        UserId = userId;
        Type = type;
        Title = Guard.NotEmpty(title, nameof(Title));
        Message = Guard.NotEmpty(message, nameof(Message));
        CreatedAt = createdAt;
        RelatedEntityId = relatedEntityId;
    }

    public Guid UserId { get; private set; }
    public NotificationType Type { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string Message { get; private set; } = string.Empty;
    public Guid? RelatedEntityId { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public bool IsRead { get; private set; }
    public DateTime? ReadAt { get; private set; }

    public void MarkAsRead(DateTime now)
    {
        if (IsRead)
        {
            return;
        }

        IsRead = true;
        ReadAt = now;
    }
}
