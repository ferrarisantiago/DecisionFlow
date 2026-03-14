using DecisionFlow.Api.Auth;
using DecisionFlow.Api.DTOs.Notifications;
using DecisionFlow.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DecisionFlow.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class NotificationsController(INotificationService notificationService) : ControllerBase
{
    [HttpGet]
    [Authorize(Roles = $"{ApplicationRoles.Admin},{ApplicationRoles.Manager}")]
    [ProducesResponseType(typeof(IEnumerable<NotificationDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<NotificationDto>>> GetNotifications(CancellationToken cancellationToken)
    {
        return Ok(await notificationService.GetTeamNotificationsAsync(cancellationToken));
    }

    [HttpGet("my")]
    [ProducesResponseType(typeof(IEnumerable<NotificationDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<NotificationDto>>> GetMyNotifications(CancellationToken cancellationToken)
    {
        return Ok(await notificationService.GetMyNotificationsAsync(User, cancellationToken));
    }

    [HttpPost("mark-read/{id:guid}")]
    [ProducesResponseType(typeof(NotificationDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<NotificationDto>> MarkRead(Guid id, CancellationToken cancellationToken)
    {
        var notification = await notificationService.MarkReadAsync(id, User, cancellationToken);
        if (notification is null)
        {
            return NotFound();
        }

        return Ok(notification);
    }
}
