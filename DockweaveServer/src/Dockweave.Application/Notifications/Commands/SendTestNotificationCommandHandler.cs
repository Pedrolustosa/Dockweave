using Dockweave.Application.Interfaces;
using Dockweave.Application.Interfaces.Messaging;
using Dockweave.Application.Notifications.Dtos;

namespace Dockweave.Application.Notifications.Commands;

public sealed class SendTestNotificationCommandHandler(
    INotificationPublisher publisher,
    ICurrentUser currentUser,
    TimeProvider timeProvider) : IRequestHandler<SendTestNotificationCommand, NotificationDto>
{
    public async Task<NotificationDto> Handle(SendTestNotificationCommand request, CancellationToken cancellationToken)
    {
        var notification = new NotificationDto(
            Guid.NewGuid(),
            "test",
            "Test notification",
            "Real-time notifications are working.",
            timeProvider.GetUtcNow().UtcDateTime);

        await publisher.PublishAsync(currentUser.GetUserId(), notification, cancellationToken);
        return notification;
    }
}
