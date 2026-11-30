namespace Dockweave.API.Contracts.Responses.Notifications;

public sealed record NotificationResponse(Guid Id, string Code, string Title, string Message, DateTime CreatedAtUtc);
