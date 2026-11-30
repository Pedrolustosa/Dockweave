using FluentValidation;

namespace Dockweave.Application.Location.Queries;

public sealed class GeocodeQueryValidator : AbstractValidator<GeocodeQuery>
{
    public GeocodeQueryValidator()
    {
        RuleFor(x => x.Query).NotEmpty().MinimumLength(2).MaximumLength(200);
    }
}
