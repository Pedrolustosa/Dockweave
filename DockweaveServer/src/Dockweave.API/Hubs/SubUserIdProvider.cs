using Microsoft.AspNetCore.SignalR;

namespace Dockweave.API.Hubs;

public sealed class SubUserIdProvider : IUserIdProvider
{
    public string? GetUserId(HubConnectionContext connection)
    {
        return connection.User.FindFirst("sub")?.Value;
    }
}
