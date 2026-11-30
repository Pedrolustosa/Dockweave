using Dockweave.API.Contracts.Requests.Profile;
using Dockweave.API.Contracts.Responses.Profile;
using Dockweave.Application.Users.Dtos;

namespace Dockweave.API.Mappings;

public static class ProfileMappings
{
    public static UserAddressDto ToDto(this UserAddressRequest request)
    {
        return new UserAddressDto(
            request.PostalCode,
            request.Street,
            request.Number,
            request.Complement,
            request.Neighborhood,
            request.City,
            request.State,
            request.Country,
            request.IbgeStateCode,
            request.IbgeMunicipalityCode,
            request.Latitude,
            request.Longitude);
    }

    public static UserAddressResponse ToResponse(this UserAddressDto dto)
    {
        return new UserAddressResponse(
            dto.PostalCode,
            dto.Street,
            dto.Number,
            dto.Complement,
            dto.Neighborhood,
            dto.City,
            dto.State,
            dto.Country,
            dto.IbgeStateCode,
            dto.IbgeMunicipalityCode,
            dto.Latitude,
            dto.Longitude);
    }

    public static UserProfileResponse ToResponse(this UserProfileDto dto)
    {
        return new UserProfileResponse(
            dto.Id,
            dto.Email,
            dto.DisplayName,
            dto.DateOfBirth,
            dto.PhoneNumber,
            dto.ProfilePictureUrl,
            dto.Status,
            dto.EmailConfirmed,
            dto.CreatedAtUtc,
            dto.UpdatedAtUtc,
            dto.TermsAcceptedAt,
            dto.PrivacyPolicyAcceptedAt,
            dto.Roles,
            dto.Permissions,
            dto.Address?.ToResponse());
    }
}
