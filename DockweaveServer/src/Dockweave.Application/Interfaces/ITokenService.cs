using Dockweave.Application.Auth.Dtos;

namespace Dockweave.Application.Interfaces;

public interface ITokenService
{
    TokenResultDto CreateToken(AuthUserDto user);
}
