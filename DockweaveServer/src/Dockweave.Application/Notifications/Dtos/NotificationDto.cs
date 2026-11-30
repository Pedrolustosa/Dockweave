namespace Dockweave.Application.Notifications.Dtos;

public sealed record NotificationDto(Guid Id, string Code, string Title, string Message, DateTime CreatedAtUtc);
