using SportsBooking.Application.Abstractions.Persistence;
using SportsBooking.Domain.Enums;
using SportsBooking.Domain.Events;

namespace SportsBooking.Application.Notifications.Templates;

public sealed class BonusAccruedNotification(NotificationTemplateServices services, IUserRepository users)
    : PersonalNotificationTemplate<BonusPointsAccruedEvent>(services, users)
{
    protected override NotificationType Type => NotificationType.BonusAccrued;

    protected override Guid RecipientId(BonusPointsAccruedEvent context) => context.UserId;

    protected override Guid? RelatedEntityId(BonusPointsAccruedEvent context) => context.BookingId;

    protected override string BuildTitle(BonusPointsAccruedEvent context) => $"Нараховано {context.Points} бонусних балів";

    protected override string BuildMessage(NotificationRecipient recipient, BonusPointsAccruedEvent context)
    {
        var reason = context.BookingId is null ? "Бали зараховано на вашу картку." : "Дякуємо за відвідане заняття!";
        return $"{reason} Поточний баланс: {context.Balance} балів. Ними можна оплатити частину наступного бронювання.";
    }
}

public sealed class CardUpgradedNotification(NotificationTemplateServices services, IUserRepository users)
    : PersonalNotificationTemplate<LoyaltyCardUpgradedEvent>(services, users)
{
    protected override NotificationType Type => NotificationType.CardUpgraded;

    protected override Guid RecipientId(LoyaltyCardUpgradedEvent context) => context.UserId;

    protected override string BuildTitle(LoyaltyCardUpgradedEvent context) => $"Ваша картка тепер {context.To}";

    protected override string BuildMessage(NotificationRecipient recipient, LoyaltyCardUpgradedEvent context) => context.To switch
    {
        LoyaltyCardType.Premium => "Вітаємо! Картка Premium дає знижку 10%, більше бонусів і безкоштовне відвідування басейну.",
        LoyaltyCardType.Corporate => "Вам видано корпоративну картку: знижка 15% на всі заняття.",
        _ => "Тип вашої картки лояльності змінено на Standard."
    };
}
