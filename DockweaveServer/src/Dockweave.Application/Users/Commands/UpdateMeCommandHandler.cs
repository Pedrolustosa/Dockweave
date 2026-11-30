using Dockweave.Application.Interfaces;
using Dockweave.Application.Interfaces.Messaging;
using Dockweave.Application.Users.Dtos;

namespace Dockweave.Application.Users.Commands;

public sealed class UpdateMeCommandHandler(IUserProfileService profileService, ICurrentUser currentUser)
    : IRequestHandler<UpdateMeCommand, UserProfileDto>
{
    public async Task<UserProfileDto> Handle(UpdateMeCommand request, CancellationToken cancellationToken)
    {
        var address = request.Address is null
            ? null
            : request.Address with
            {
                PostalCode = request.Address.PostalCode.Trim(),
                Street = request.Address.Street.Trim(),
                Number = request.Address.Number.Trim(),
                Complement = Clean(request.Address.Complement),
                Neighborhood = request.Address.Neighborhood.Trim(),
                City = request.Address.City.Trim(),
                State = request.Address.State.Trim(),
                Country = request.Address.Country.Trim().ToUpperInvariant(),
                IbgeStateCode = Clean(request.Address.IbgeStateCode),
                IbgeMunicipalityCode = Clean(request.Address.IbgeMunicipalityCode)
            };

        var dto = new UpdateProfileDto(
            request.DisplayName.Trim(),
            request.DateOfBirth,
            Clean(request.PhoneNumber),
            Clean(request.ProfilePictureUrl),
            address);

        return await profileService.UpdateAsync(currentUser.GetUserId(), dto, cancellationToken);
    }

    private static string? Clean(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}
