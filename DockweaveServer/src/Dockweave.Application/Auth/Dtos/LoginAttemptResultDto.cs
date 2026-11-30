namespace Dockweave.Application.Auth.Dtos;

public sealed record LoginAttemptResultDto(bool IsAllowed, int RetryAfterSeconds);
