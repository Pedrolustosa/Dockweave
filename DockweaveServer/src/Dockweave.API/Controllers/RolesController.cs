using Dockweave.API.Contracts.Requests.Roles;
using Dockweave.API.Contracts.Responses.Roles;
using Dockweave.API.Mappings;
using Dockweave.Application.Interfaces.Messaging;
using Dockweave.Application.Roles.Commands;
using Dockweave.Application.Roles.Queries;
using Dockweave.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Dockweave.API.Controllers;

[ApiController]
[Route("api/roles")]
public class RolesController(IDispatcher dispatcher) : ControllerBase
{
    [HttpGet]
    [Authorize(Policy = AppPermissions.RolesView)]
    public async Task<ActionResult<IReadOnlyList<RoleResponse>>> List(CancellationToken cancellationToken)
    {
        var roles = await dispatcher.Send(new ListRolesQuery(), cancellationToken);
        return Ok(roles.Select(r => r.ToResponse()).ToList());
    }

    [HttpPut("{name}/permissions")]
    [Authorize(Policy = AppPermissions.RolesUpdate)]
    public async Task<ActionResult<RoleResponse>> UpdatePermissions(string name, [FromBody] UpdateRolePermissionsRequest request, CancellationToken cancellationToken)
    {
        var role = await dispatcher.Send(new UpdateRolePermissionsCommand(name, request.Permissions), cancellationToken);
        return Ok(role.ToResponse());
    }
}
