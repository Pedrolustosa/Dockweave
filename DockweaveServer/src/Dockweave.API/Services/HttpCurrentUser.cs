using Dockweave.Application.Common.Exceptions;
using Dockweave.Application.Interfaces;

namespace Dockweave.API.Services;

public sealed class HttpCurrentUser(IHttpContextAccessor accessor) : ICurrentUser
{
    public Guid GetUserId()
    {
        var value = accessor.HttpContext?.User.FindFirst("sub")?.Value;
        return Guid.TryParse(value, out var id) ? id : throw new UnauthorizedException("unauthorized");
    }
}
