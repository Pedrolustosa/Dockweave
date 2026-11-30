using Dockweave.Application.Location.Dtos;
using FluentValidation;

namespace Dockweave.Application.Location.Validators;

public sealed class CoordinateDtoValidator : AbstractValidator<CoordinateDto>
{
    public CoordinateDtoValidator()
    {
        RuleFor(x => x.Latitude).InclusiveBetween(-90d, 90d);
        RuleFor(x => x.Longitude).InclusiveBetween(-180d, 180d);
    }
}
