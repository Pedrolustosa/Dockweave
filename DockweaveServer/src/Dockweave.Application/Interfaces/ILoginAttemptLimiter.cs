using Dockweave.Application.Auth.Dtos;

namespace Dockweave.Application.Interfaces;

public interface ILoginAttemptLimiter
{
    LoginAttemptResultDto Acquire(string ipAddress, string email);
    void Reset(string ipAddress, string email);
}
