namespace Dockweave.Application.Common.Exceptions;

public sealed class ServiceUnavailableException(string code, string? message = null)
    : AppException(503, code, message ?? code);
