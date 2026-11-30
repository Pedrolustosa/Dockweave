namespace Dockweave.Application.Common.Exceptions;

public sealed class ForbiddenException(string code, string? message = null)
    : AppException(403, code, message ?? code);
