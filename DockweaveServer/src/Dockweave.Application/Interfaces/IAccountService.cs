using Dockweave.Application.Auth.Dtos;

namespace Dockweave.Application.Interfaces;

public interface IAccountService
{
    Task RegisterAsync(RegisterAccountDto dto, CancellationToken cancellationToken);
    Task<AuthResultDto> LoginAsync(string email, string password, CancellationToken cancellationToken);
    Task ConfirmEmailAsync(Guid userId, string token, CancellationToken cancellationToken);
    Task ResendConfirmationAsync(string email, CancellationToken cancellationToken);
}
