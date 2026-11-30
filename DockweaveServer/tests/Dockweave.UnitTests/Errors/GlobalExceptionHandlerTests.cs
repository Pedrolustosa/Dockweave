using Dockweave.API.Errors;
using Dockweave.Application.Common.Exceptions;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;

namespace Dockweave.UnitTests.Errors;

public class GlobalExceptionHandlerTests
{
    private static DefaultHttpContext CreateContext()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddOptions();
        services.AddProblemDetails();

        var context = new DefaultHttpContext { RequestServices = services.BuildServiceProvider() };
        context.Response.Body = new MemoryStream();
        return context;
    }

    private static async Task<string> ReadBodyAsync(DefaultHttpContext context)
    {
        context.Response.Body.Position = 0;
        return await new StreamReader(context.Response.Body).ReadToEndAsync();
    }

    private static GlobalExceptionHandler CreateHandler() => new(NullLogger<GlobalExceptionHandler>.Instance);

    [Fact]
    public async Task TryHandle_NotFoundException_Writes404WithCode()
    {
        var context = CreateContext();

        var handled = await CreateHandler().TryHandleAsync(context, new NotFoundException("user_not_found"), CancellationToken.None);

        Assert.True(handled);
        Assert.Equal(404, context.Response.StatusCode);
        Assert.Contains("\"code\":\"user_not_found\"", await ReadBodyAsync(context));
    }

    [Fact]
    public async Task TryHandle_TooManyRequests_WritesRetryAfterHeaderAndSeconds()
    {
        var context = CreateContext();

        await CreateHandler().TryHandleAsync(context, new TooManyRequestsException(42), CancellationToken.None);

        Assert.Equal(429, context.Response.StatusCode);
        Assert.Equal("42", context.Response.Headers.RetryAfter.ToString());
        Assert.Contains("\"retryAfterSeconds\":42", await ReadBodyAsync(context));
    }

    [Fact]
    public async Task TryHandle_ValidationException_Writes400WithCamelCasePaths()
    {
        var context = CreateContext();
        var failure = new ValidationFailure("Address.PostalCode", "Must not be empty.") { ErrorCode = "NotEmptyValidator" };

        await CreateHandler().TryHandleAsync(context, new ValidationException([failure]), CancellationToken.None);

        var body = await ReadBodyAsync(context);
        Assert.Equal(400, context.Response.StatusCode);
        Assert.Contains("\"code\":\"validation_failed\"", body);
        Assert.Contains("address.postalCode", body);
        Assert.Contains("NotEmptyValidator", body);
    }

    [Fact]
    public async Task TryHandle_UnexpectedException_Writes500InternalError()
    {
        var context = CreateContext();

        await CreateHandler().TryHandleAsync(context, new InvalidOperationException("boom"), CancellationToken.None);

        var body = await ReadBodyAsync(context);
        Assert.Equal(500, context.Response.StatusCode);
        Assert.Contains("\"code\":\"internal_error\"", body);
        Assert.DoesNotContain("boom", body);
    }
}
