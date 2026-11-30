namespace Dockweave.Application.Common.Exceptions;

public sealed class DomainException(string code, string? message = null)
    : AppException(422, code, message ?? code);
