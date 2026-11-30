using Dockweave.API.Contracts.Responses.Users;
using Dockweave.Application.Users.Dtos;

namespace Dockweave.API.Mappings;

public static class UserMappings
{
    public static UserListItemResponse ToResponse(this UserListItemDto dto)
    {
        return new UserListItemResponse(dto.Id, dto.Email, dto.DisplayName, dto.Status, dto.EmailConfirmed, dto.CreatedAtUtc, dto.Roles);
    }
}
