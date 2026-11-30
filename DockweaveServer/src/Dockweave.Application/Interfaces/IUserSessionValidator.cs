namespace Dockweave.Application.Interfaces;

public interface IUserSessionValidator
{
    Task<bool> IsSessionValidAsync(Guid userId, CancellationToken cancellationToken);
}
