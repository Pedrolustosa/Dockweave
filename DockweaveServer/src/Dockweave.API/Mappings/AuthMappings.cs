using Dockweave.API.Contracts.Responses.Auth;
using Dockweave.Application.Auth.Dtos;

namespace Dockweave.API.Mappings;

public static class AuthMappings
{
    public static AuthResponse ToResponse(this AuthResultDto dto)
    {
        return new AuthResponse(dto.Token, dto.ExpiresAtUtc, dto.User.ToResponse());
    }

    public static AuthUserResponse ToResponse(this AuthUserDto dto)
    {
        return new AuthUserResponse(dto.Id, dto.Email, dto.DisplayName, dto.DateOfBirth, dto.Roles, dto.Permissions);
    }
}
