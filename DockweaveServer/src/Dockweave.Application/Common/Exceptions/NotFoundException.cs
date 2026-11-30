namespace Dockweave.Application.Common.Exceptions;

public sealed class NotFoundException(string code, string? message = null)
    : AppException(404, code, message ?? code);
