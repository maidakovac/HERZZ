using Herzz.Model.Notifications;
using Herzz.Model.Paging;
using Herzz.Services.Notifications;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Herzz.API.Controllers;

[ApiController]
[Authorize]
[Route("notifications")]
public class NotificationsController(NotificationService notificationService) : ControllerBase
{
    [HttpGet]
    public Task<PagedResult<NotificationResponse>> Search(
        [FromQuery] NotificationSearch search, CancellationToken cancellationToken) =>
        notificationService.SearchAsync(search, cancellationToken);

    [HttpGet("unread-count")]
    public Task<UnreadCountResponse> GetUnreadCount(CancellationToken cancellationToken) =>
        notificationService.GetUnreadCountAsync(cancellationToken);

    [HttpPut("{id:int}/read")]
    public async Task<IActionResult> MarkAsRead(int id, CancellationToken cancellationToken)
    {
        await notificationService.MarkAsReadAsync(id, cancellationToken);
        return NoContent();
    }

    [HttpPut("read-all")]
    public async Task<IActionResult> MarkAllAsRead(CancellationToken cancellationToken)
    {
        await notificationService.MarkAllAsReadAsync(cancellationToken);
        return NoContent();
    }
}
