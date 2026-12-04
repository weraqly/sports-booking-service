using SportsBooking.Application.Abstractions.Persistence;
using SportsBooking.Application.Abstractions.Time;
using SportsBooking.Domain.Entities;

namespace SportsBooking.Application.Notifications;

public sealed class NotificationTemplateServices(
    IRepository<Notification> notifications,
    IEnumerable<INotificationDeliveryChannel> channels,
    IDateTimeProvider clock)
{
    public IRepository<Notification> Notifications { get; } = notifications;
    public IReadOnlyList<INotificationDeliveryChannel> Channels { get; } = channels.ToList();
    public IDateTimeProvider Clock { get; } = clock;

    public string FormatLocal(DateTime utc) =>
        TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(utc, DateTimeKind.Utc), Clock.LocalTimeZone).ToString("dd.MM.yyyy HH:mm");
}
