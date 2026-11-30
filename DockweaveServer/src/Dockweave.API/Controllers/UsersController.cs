using Dockweave.API.Contracts.Requests.Users;
using Dockweave.API.Contracts.Responses.Users;
using Dockweave.API.Mappings;
using Dockweave.Application.Interfaces.Messaging;
using Dockweave.Application.Users.Commands;
using Dockweave.Application.Users.Queries;
using Dockweave.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Dockweave.API.Controllers;

[ApiController]
[Route("api/users")]
public class UsersController(IDispatcher dispatcher) : ControllerBase
{
    [HttpGet]
    [Authorize(Policy = AppPermissions.UsersView)]
    public async Task<ActionResult<IReadOnlyList<UserListItemResponse>>> List(CancellationToken cancellationToken)
    {
        var users = await dispatcher.Send(new ListUsersQuery(), cancellationToken);
        return Ok(users.Select(u => u.ToResponse()).ToList());
    }

    [HttpPut("{id:guid}/status")]
    [Authorize(Policy = AppPermissions.UsersUpdate)]
    public async Task<IActionResult> SetStatus(Guid id, [FromBody] SetUserStatusRequest request, CancellationToken cancellationToken)
    {
        await dispatcher.Send(new SetUserStatusCommand(id, request.Status), cancellationToken);
        return NoContent();
    }
}
