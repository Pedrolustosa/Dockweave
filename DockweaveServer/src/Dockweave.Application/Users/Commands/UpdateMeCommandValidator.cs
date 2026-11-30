using Dockweave.Application.Users.Validators;
using FluentValidation;

namespace Dockweave.Application.Users.Commands;

public sealed class UpdateMeCommandValidator : AbstractValidator<UpdateMeCommand>
{
    public UpdateMeCommandValidator(TimeProvider timeProvider)
    {
        RuleFor(x => x.DisplayName).NotEmpty().MinimumLength(2).MaximumLength(100);

        RuleFor(x => x.DateOfBirth)
            .Must(d => d is null || (d.Value <= DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime) && d.Value.Year >= 1900))
            .WithMessage("date_of_birth_invalid");

        RuleFor(x => x.PhoneNumber)
            .Matches(@"^\+[1-9]\d{6,14}$")
            .When(x => !string.IsNullOrWhiteSpace(x.PhoneNumber));

        RuleFor(x => x.ProfilePictureUrl)
            .MaximumLength(2048)
            .Must(BeHttpUrl).WithMessage("profile_picture_url_invalid")
            .When(x => !string.IsNullOrWhiteSpace(x.ProfilePictureUrl));

        RuleFor(x => x.Address!)
            .SetValidator(new UserAddressDtoValidator())
            .When(x => x.Address is not null);
    }

    private static bool BeHttpUrl(string? value)
    {
        return Uri.TryCreate(value, UriKind.Absolute, out var uri)
            && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);
    }
}
