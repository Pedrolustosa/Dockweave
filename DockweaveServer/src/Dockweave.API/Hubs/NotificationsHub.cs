using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace Dockweave.API.Hubs;

[Authorize]
public sealed class NotificationsHub : Hub;
