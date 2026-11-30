using System.Text.RegularExpressions;
using Dockweave.Application.Common.Exceptions;
using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;

namespace Dockweave.API.Errors;

public sealed partial class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        switch (exception)
        {
            case ValidationException validation:
                return await ProblemResponseWriter.WriteAsync(
                    httpContext, 400, "validation_failed", ToErrors(validation), exception: exception);

            case TooManyRequestsException tooMany:
                return await ProblemResponseWriter.WriteAsync(
                    httpContext, tooMany.StatusCode, tooMany.Code, retryAfterSeconds: tooMany.RetryAfterSeconds, exception: exception);

            case AppException app:
                return await ProblemResponseWriter.WriteAsync(
                    httpContext, app.StatusCode, app.Code, app.Errors, exception: exception);

            case BadHttpRequestException badRequest:
                return await ProblemResponseWriter.WriteAsync(httpContext, 400, "invalid_request", exception: badRequest);

            default:
                logger.LogError(exception, "Unhandled exception for {Path}", httpContext.Request.Path);
                return await ProblemResponseWriter.WriteAsync(httpContext, 500, "internal_error", exception: exception);
        }
    }

    private static Dictionary<string, string[]> ToErrors(ValidationException validation)
    {
        return validation.Errors
            .GroupBy(e => ToCamelPath(e.PropertyName))
            .ToDictionary(
                g => g.Key,
                g => g.Select(ToCode).Distinct().ToArray());
    }

    private static string ToCode(FluentValidation.Results.ValidationFailure failure)
    {
        return SnakeCode().IsMatch(failure.ErrorMessage) ? failure.ErrorMessage : failure.ErrorCode;
    }

    private static string ToCamelPath(string propertyName)
    {
        var segments = propertyName
            .Split('.', StringSplitOptions.RemoveEmptyEntries)
            .Select(s => s.Length == 0 ? s : char.ToLowerInvariant(s[0]) + s[1..]);

        return string.Join('.', segments);
    }

    [GeneratedRegex("^[a-z][a-z0-9_]*$")]
    private static partial Regex SnakeCode();
}
