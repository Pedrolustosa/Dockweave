using System.Globalization;
using Microsoft.AspNetCore.Mvc;

namespace Dockweave.API.Errors;

public static class ProblemResponseWriter
{
    public static async ValueTask<bool> WriteAsync(
        HttpContext context,
        int status,
        string code,
        IReadOnlyDictionary<string, string[]>? errors = null,
        int? retryAfterSeconds = null,
        Exception? exception = null)
    {
        context.Response.StatusCode = status;

        var problem = new ProblemDetails { Status = status };
        problem.Extensions["code"] = code;

        if (errors is not null)
        {
            problem.Extensions["errors"] = errors;
        }

        if (retryAfterSeconds is { } retry)
        {
            context.Response.Headers.RetryAfter = retry.ToString(CultureInfo.InvariantCulture);
            problem.Extensions["retryAfterSeconds"] = retry;
        }

        var service = context.RequestServices.GetRequiredService<IProblemDetailsService>();
        return await service.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = context,
            ProblemDetails = problem,
            Exception = exception
        });
    }
}
