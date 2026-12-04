using SportsBooking.Application.Abstractions.Persistence;
using SportsBooking.Application.Bookings;
using SportsBooking.Domain.Enums;

namespace SportsBooking.Application.Notifications.Templates;

public sealed record BookingNotificationContext(BookingDto Booking, string? Reason = null)
{
    public string ActivityName => Booking.Slot.SectionName ?? $"Оренда: {Booking.Slot.HallName}";
}

public abstract class BookingNotificationTemplate(NotificationTemplateServices services, IUserRepository users)
    : PersonalNotificationTemplate<BookingNotificationContext>(services, users)
{
    protected override Guid RecipientId(BookingNotificationContext context) => context.Booking.UserId;

    protected override Guid? RelatedEntityId(BookingNotificationContext context) => context.Booking.Id;

    protected string Describe(BookingNotificationContext context) =>
        $"«{context.ActivityName}», {context.Booking.Slot.SportCenterName}, {Services.FormatLocal(context.Booking.Slot.StartsAt)}";
}

public sealed class BookingConfirmedNotification(NotificationTemplateServices services, IUserRepository users)
    : BookingNotificationTemplate(services, users)
{
    protected override NotificationType Type => NotificationType.BookingConfirmed;

    protected override string BuildTitle(BookingNotificationContext context) => "Бронювання підтверджено";

    protected override string BuildMessage(NotificationRecipient recipient, BookingNotificationContext context) =>
        $"{recipient.FullName}, ваше бронювання {Describe(context)} підтверджено. До сплати: {context.Booking.FinalPrice:0.##} грн.";
}

public sealed class BookingCancelledNotification(NotificationTemplateServices services, IUserRepository users)
    : BookingNotificationTemplate(services, users)
{
    protected override NotificationType Type => NotificationType.BookingCancelled;

    protected override string BuildTitle(BookingNotificationContext context) => "Бронювання скасовано";

    protected override string BuildMessage(NotificationRecipient recipient, BookingNotificationContext context)
    {
        var reason = string.IsNullOrWhiteSpace(context.Reason) ? string.Empty : $" Причина: {context.Reason}.";
        return $"Бронювання {Describe(context)} скасовано.{reason}";
    }
}

public sealed class TrainingReminderNotification(NotificationTemplateServices services, IUserRepository users)
    : BookingNotificationTemplate(services, users)
{
    protected override NotificationType Type => NotificationType.TrainingReminder;

    protected override string BuildTitle(BookingNotificationContext context) => "Нагадування про тренування";

    protected override string BuildMessage(NotificationRecipient recipient, BookingNotificationContext context)
    {
        var trainer = context.Booking.Slot.TrainerName is { } name ? $" Тренер: {name}." : string.Empty;
        return $"{recipient.FullName}, нагадуємо про заняття {Describe(context)}.{trainer} Будь ласка, приходьте за 10 хвилин до початку.";
    }

    protected override async Task<bool> ShouldNotifyAsync(NotificationRecipient recipient, BookingNotificationContext context, CancellationToken cancellationToken) =>
        !await Services.Notifications.ExistsAsync(
            n => n.UserId == recipient.UserId && n.Type == NotificationType.TrainingReminder && n.RelatedEntityId == context.Booking.Id,
            cancellationToken);
}
