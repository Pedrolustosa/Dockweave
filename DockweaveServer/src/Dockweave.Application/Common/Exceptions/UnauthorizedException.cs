namespace Dockweave.Application.Common.Exceptions;

public sealed class UnauthorizedException(string code, string? message = null)
    : AppException(401, code, message ?? code);
