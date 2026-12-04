using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SportsBooking.Application.Notifications;

namespace SportsBooking.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/notifications")]
public class NotificationsController(INotificationService notifications) : ControllerBase
{
    [HttpGet]
    public Task<IReadOnlyList<NotificationDto>> List([FromQuery] NotificationFilter filter, CancellationToken cancellationToken) =>
        notifications.ListMineAsync(filter, cancellationToken);

    [HttpGet("unread-count")]
    public Task<UnreadCountDto> UnreadCount(CancellationToken cancellationToken) => notifications.CountUnreadAsync(cancellationToken);

    [HttpPost("{id:guid}/read")]
    public Task<NotificationDto> Read(Guid id, CancellationToken cancellationToken) => notifications.MarkAsReadAsync(id, cancellationToken);

    [HttpPost("read-all")]
    public Task<UnreadCountDto> ReadAll(CancellationToken cancellationToken) => notifications.MarkAllAsReadAsync(cancellationToken);

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await notifications.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}
