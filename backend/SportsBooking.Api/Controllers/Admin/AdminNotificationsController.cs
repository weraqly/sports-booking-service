using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SportsBooking.Api.Security;
using SportsBooking.Application.Notifications;

namespace SportsBooking.Api.Controllers.Admin;

[ApiController]
[Authorize(Roles = Roles.Admin)]
[Route("api/admin/notifications")]
public class AdminNotificationsController(INotificationService notifications, ITrainingReminderService reminders) : ControllerBase
{
    [HttpPost("announcements")]
    public Task<NotificationsSentDto> Announce(AnnouncementRequest request, CancellationToken cancellationToken) =>
        notifications.AnnounceAsync(request, cancellationToken);

    [HttpPost("send-reminders")]
    public Task<NotificationsSentDto> SendReminders(CancellationToken cancellationToken) =>
        reminders.SendDueRemindersAsync(cancellationToken);
}
