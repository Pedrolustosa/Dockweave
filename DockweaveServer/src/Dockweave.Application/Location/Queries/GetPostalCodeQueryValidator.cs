using FluentValidation;

namespace Dockweave.Application.Location.Queries;

public sealed class GetPostalCodeQueryValidator : AbstractValidator<GetPostalCodeQuery>
{
    public GetPostalCodeQueryValidator()
    {
        RuleFor(x => x.PostalCode).NotEmpty().MaximumLength(20);
    }
}
