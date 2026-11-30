namespace Dockweave.Application.Common.Exceptions;

public sealed class BadRequestException(string code, string? message = null)
    : AppException(400, code, message ?? code);
