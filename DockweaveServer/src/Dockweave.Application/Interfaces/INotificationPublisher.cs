using Dockweave.Application.Notifications.Dtos;

namespace Dockweave.Application.Interfaces;

public interface INotificationPublisher
{
    Task PublishAsync(Guid userId, NotificationDto notification, CancellationToken cancellationToken);
}
