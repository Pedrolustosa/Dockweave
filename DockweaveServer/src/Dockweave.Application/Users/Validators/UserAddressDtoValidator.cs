using Dockweave.Application.Users.Dtos;
using FluentValidation;

namespace Dockweave.Application.Users.Validators;

public sealed class UserAddressDtoValidator : AbstractValidator<UserAddressDto>
{
    public UserAddressDtoValidator()
    {
        RuleFor(x => x.Country).NotEmpty().Matches("^[A-Za-z]{2}$");
        RuleFor(x => x.PostalCode).NotEmpty().MaximumLength(20);
        RuleFor(x => x.Street).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Number).NotEmpty().MaximumLength(20);
        RuleFor(x => x.Complement).MaximumLength(100);
        RuleFor(x => x.Neighborhood).NotEmpty().MaximumLength(100);
        RuleFor(x => x.City).NotEmpty().MaximumLength(100);
        RuleFor(x => x.State).NotEmpty().MaximumLength(100);
        RuleFor(x => x.IbgeStateCode).MaximumLength(10);
        RuleFor(x => x.IbgeMunicipalityCode).MaximumLength(10);
        RuleFor(x => x.Latitude).InclusiveBetween(-90d, 90d).When(x => x.Latitude.HasValue);
        RuleFor(x => x.Longitude).InclusiveBetween(-180d, 180d).When(x => x.Longitude.HasValue);
    }
}
