using Dockweave.API.Contracts.Responses.Notifications;
using Dockweave.API.Mappings;
using Dockweave.Application.Interfaces.Messaging;
using Dockweave.Application.Notifications.Commands;
using Dockweave.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Dockweave.API.Controllers;

[ApiController]
[Route("api/notifications")]
public class NotificationsController(IDispatcher dispatcher) : ControllerBase
{
    [HttpPost("test")]
    [Authorize(Policy = AppPermissions.ProfileView)]
    public async Task<ActionResult<NotificationResponse>> SendTest(CancellationToken cancellationToken)
    {
        var notification = await dispatcher.Send(new SendTestNotificationCommand(), cancellationToken);
        return Accepted(notification.ToResponse());
    }
}
