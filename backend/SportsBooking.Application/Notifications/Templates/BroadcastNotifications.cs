using SportsBooking.Application.Abstractions.Persistence;
using SportsBooking.Application.Catalog;
using SportsBooking.Application.Promotions;
using SportsBooking.Domain.Enums;

namespace SportsBooking.Application.Notifications.Templates;

public sealed class NewSectionNotification(NotificationTemplateServices services, IUserRepository users)
    : BroadcastNotificationTemplate<SectionDto>(services, users)
{
    protected override NotificationType Type => NotificationType.NewSection;

    protected override Guid? RelatedEntityId(SectionDto context) => context.Id;

    protected override string BuildTitle(SectionDto context) => $"Нова секція: {context.Name}";

    protected override string BuildMessage(NotificationRecipient recipient, SectionDto context)
    {
        var trainer = context.TrainerName is { } name ? $", тренер {name}" : string.Empty;
        return $"{context.SportTypeName} у {context.SportCenterName}{trainer}. Рівень: {context.Level}, вікова група: {context.AgeCategory}. " +
               $"Ціна відвідування: {context.PricePerVisit:0.##} грн.";
    }
}

public sealed class PromotionNotification(NotificationTemplateServices services, IUserRepository users)
    : BroadcastNotificationTemplate<PromotionDto>(services, users)
{
    protected override NotificationType Type => NotificationType.Promotion;

    protected override Guid? RelatedEntityId(PromotionDto context) => context.Id;

    protected override string BuildTitle(PromotionDto context) => $"Акція: {context.Title} −{context.DiscountPercent}%";

    protected override string BuildMessage(NotificationRecipient recipient, PromotionDto context)
    {
        var scope = context.SportTypeName is { } sport ? $"на {sport}" : "на всі заняття";
        return $"{context.Description} Знижка {context.DiscountPercent}% {scope} " +
               $"з {Services.FormatLocal(context.StartsAt)} до {Services.FormatLocal(context.EndsAt)}.";
    }
}

public sealed record AnnouncementContext(string Title, string Message);

public sealed class AnnouncementNotification(NotificationTemplateServices services, IUserRepository users)
    : BroadcastNotificationTemplate<AnnouncementContext>(services, users)
{
    protected override NotificationType Type => NotificationType.Announcement;

    protected override string BuildTitle(AnnouncementContext context) => context.Title;

    protected override string BuildMessage(NotificationRecipient recipient, AnnouncementContext context) => context.Message;
}
