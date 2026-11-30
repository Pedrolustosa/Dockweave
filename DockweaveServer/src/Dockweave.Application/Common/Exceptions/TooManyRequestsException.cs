namespace Dockweave.Application.Common.Exceptions;

public sealed class TooManyRequestsException(int retryAfterSeconds, string code = "too_many_requests")
    : AppException(429, code, code)
{
    public int RetryAfterSeconds { get; } = retryAfterSeconds;
}
