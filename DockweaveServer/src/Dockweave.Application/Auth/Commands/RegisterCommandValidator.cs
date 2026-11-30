using FluentValidation;

namespace Dockweave.Application.Auth.Commands;

public sealed class RegisterCommandValidator : AbstractValidator<RegisterCommand>
{
    public RegisterCommandValidator(TimeProvider timeProvider)
    {
        RuleFor(x => x.Email)
            .NotEmpty()
            .MaximumLength(256)
            .EmailAddress();

        RuleFor(x => x.Password)
            .NotEmpty()
            .MinimumLength(8)
            .MaximumLength(100)
            .Matches("[A-Z]").WithMessage("password_requires_uppercase")
            .Matches("[a-z]").WithMessage("password_requires_lowercase")
            .Matches("[0-9]").WithMessage("password_requires_digit");

        RuleFor(x => x.DisplayName)
            .NotEmpty()
            .MinimumLength(2)
            .MaximumLength(100);

        RuleFor(x => x.DateOfBirth)
            .NotNull()
            .Must(d => d is null || (d.Value <= DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime) && d.Value.Year >= 1900))
            .WithMessage("date_of_birth_invalid");

        RuleFor(x => x.PhoneNumber)
            .Matches(@"^\+[1-9]\d{6,14}$")
            .When(x => !string.IsNullOrWhiteSpace(x.PhoneNumber));

        RuleFor(x => x.TermsAccepted)
            .Equal(true).WithMessage("terms_must_be_accepted");
    }
}
