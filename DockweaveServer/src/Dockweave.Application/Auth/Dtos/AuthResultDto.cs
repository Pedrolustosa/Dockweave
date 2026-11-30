namespace Dockweave.Application.Auth.Dtos;

public sealed record AuthResultDto(string Token, DateTime ExpiresAtUtc, AuthUserDto User);
