namespace Dockweave.Application.Auth.Dtos;

public sealed record TokenResultDto(string Token, DateTime ExpiresAtUtc);
