namespace Dockweave.Application.Common.Exceptions;

public sealed class ConflictException(string code, string? message = null)
    : AppException(409, code, message ?? code);
