namespace Dockweave.Application.Common.Exceptions;

public sealed class BadGatewayException(string code, string? message = null)
    : AppException(502, code, message ?? code);
