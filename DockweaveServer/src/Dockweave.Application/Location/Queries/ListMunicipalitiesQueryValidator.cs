using FluentValidation;

namespace Dockweave.Application.Location.Queries;

public sealed class ListMunicipalitiesQueryValidator : AbstractValidator<ListMunicipalitiesQuery>
{
    public ListMunicipalitiesQueryValidator()
    {
        RuleFor(x => x.StateCode).NotEmpty().MaximumLength(10).Matches("^[A-Za-z0-9]+$");
    }
}
