using Dockweave.Application.Location.Validators;
using FluentValidation;

namespace Dockweave.Application.Location.Queries;

public sealed class CalculateRouteQueryValidator : AbstractValidator<CalculateRouteQuery>
{
    public CalculateRouteQueryValidator()
    {
        RuleFor(x => x.Origin).NotNull();
        RuleFor(x => x.Destination).NotNull();
        RuleFor(x => x.Origin).SetValidator(new CoordinateDtoValidator()).When(x => x.Origin is not null);
        RuleFor(x => x.Destination).SetValidator(new CoordinateDtoValidator()).When(x => x.Destination is not null);
        RuleFor(x => x.Mode).IsInEnum();
    }
}
