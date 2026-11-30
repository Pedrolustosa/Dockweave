using Dockweave.API.Mappings;
using Dockweave.Application.Interfaces;
using Dockweave.Application.Notifications.Dtos;
using Microsoft.AspNetCore.SignalR;

namespace Dockweave.API.Hubs;

public sealed class SignalRNotificationPublisher(IHubContext<NotificationsHub> hubContext) : INotificationPublisher
{
    public Task PublishAsync(Guid userId, NotificationDto notification, CancellationToken cancellationToken)
    {
        return hubContext.Clients.User(userId.ToString()).SendAsync("notification", notification.ToResponse(), cancellationToken);
    }
}
