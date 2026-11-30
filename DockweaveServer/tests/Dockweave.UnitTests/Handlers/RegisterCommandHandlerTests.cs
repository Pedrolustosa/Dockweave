using Dockweave.Application.Auth.Commands;
using Dockweave.Application.Auth.Dtos;
using Dockweave.Application.Interfaces;
using NSubstitute;

namespace Dockweave.UnitTests.Handlers;

public class RegisterCommandHandlerTests
{
    [Fact]
    public async Task Handle_ValidCommand_NormalizesEmailAndCallsAccountService()
    {
        var service = Substitute.For<IAccountService>();
        var handler = new RegisterCommandHandler(service);
        var command = new RegisterCommand("  Person@Example.COM ", "Strong#Pass1", " Person ", new DateOnly(1990, 1, 1), " ", true);

        await handler.Handle(command, CancellationToken.None);

        await service.Received(1).RegisterAsync(
            Arg.Is<RegisterAccountDto>(d => d.Email == "person@example.com" && d.DisplayName == "Person" && d.PhoneNumber == null),
            Arg.Any<CancellationToken>());
    }
}
