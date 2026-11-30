using Dockweave.Application.Common;
using Dockweave.Application.Interfaces.Messaging;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace Dockweave.UnitTests.Messaging;

public class DispatcherTests
{
    public sealed record PingQuery(string Name) : IQuery<string>;

    public sealed class PingQueryValidator : AbstractValidator<PingQuery>
    {
        public PingQueryValidator()
        {
            RuleFor(x => x.Name).NotEmpty();
        }
    }

    public sealed class PingQueryHandler : IRequestHandler<PingQuery, string>
    {
        public int Calls { get; private set; }

        public Task<string> Handle(PingQuery request, CancellationToken cancellationToken)
        {
            Calls++;
            return Task.FromResult($"pong {request.Name}");
        }
    }

    private static (IDispatcher Dispatcher, PingQueryHandler Handler) Build()
    {
        var handler = new PingQueryHandler();
        var services = new ServiceCollection();
        services.AddSingleton<IRequestHandler<PingQuery, string>>(handler);
        services.AddSingleton<IValidator<PingQuery>, PingQueryValidator>();
        services.AddSingleton<IDispatcher, Dispatcher>();
        return (services.BuildServiceProvider().GetRequiredService<IDispatcher>(), handler);
    }

    [Fact]
    public async Task Send_ValidRequest_ReturnsHandlerResult()
    {
        var (dispatcher, _) = Build();

        var result = await dispatcher.Send(new PingQuery("dock"));

        Assert.Equal("pong dock", result);
    }

    [Fact]
    public async Task Send_InvalidRequest_ThrowsValidationExceptionWithoutCallingHandler()
    {
        var (dispatcher, handler) = Build();

        await Assert.ThrowsAsync<ValidationException>(() => dispatcher.Send(new PingQuery("")));

        Assert.Equal(0, handler.Calls);
    }

    [Fact]
    public async Task Send_MissingHandler_ThrowsInvalidOperationException()
    {
        var provider = new ServiceCollection().BuildServiceProvider();
        var dispatcher = new Dispatcher(provider);

        await Assert.ThrowsAsync<InvalidOperationException>(() => dispatcher.Send(new PingQuery("x")));
    }
}
