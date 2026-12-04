using SportsBooking.Domain.Entities;

namespace SportsBooking.Application.Notifications;

public sealed record NotificationRecipient(Guid UserId, string FullName, string Email)
{
    public static NotificationRecipient From(User user) => new(user.Id, user.FullName, user.Email);
}
