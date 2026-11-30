namespace Dockweave.Application.Common.Exceptions;

public sealed class IdentityOperationException(IReadOnlyDictionary<string, string[]> errors)
    : AppException(400, "identity_error", "identity_error", errors);
