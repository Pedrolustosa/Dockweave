using Dockweave.Application.Interfaces.Messaging;
using Dockweave.Application.Notifications.Dtos;

namespace Dockweave.Application.Notifications.Commands;

public sealed record SendTestNotificationCommand : ICommand<NotificationDto>;
