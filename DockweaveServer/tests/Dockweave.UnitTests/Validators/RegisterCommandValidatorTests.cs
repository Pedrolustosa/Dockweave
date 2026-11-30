using Dockweave.Application.Auth.Commands;

namespace Dockweave.UnitTests.Validators;

public class RegisterCommandValidatorTests
{
    private readonly RegisterCommandValidator _validator = new(TimeProvider.System);

    private static RegisterCommand Valid() => new(
        "person@example.com",
        "Strong#Pass1",
        "Person Name",
        new DateOnly(1990, 5, 20),
        "+5511999998888",
        true);

    [Fact]
    public void Validate_ValidCommand_Passes()
    {
        Assert.True(_validator.Validate(Valid()).IsValid);
    }

    [Fact]
    public void Validate_PasswordWithoutUppercase_Fails()
    {
        var result = _validator.Validate(Valid() with { Password = "weakpass1" });

        Assert.Contains(result.Errors, e => e.PropertyName == "Password" && e.ErrorMessage == "password_requires_uppercase");
    }

    [Fact]
    public void Validate_FutureDateOfBirth_Fails()
    {
        var future = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(10));

        var result = _validator.Validate(Valid() with { DateOfBirth = future });

        Assert.Contains(result.Errors, e => e.PropertyName == "DateOfBirth");
    }

    [Fact]
    public void Validate_MissingDateOfBirth_Fails()
    {
        var result = _validator.Validate(Valid() with { DateOfBirth = null });

        Assert.Contains(result.Errors, e => e.PropertyName == "DateOfBirth");
    }

    [Fact]
    public void Validate_TermsNotAccepted_Fails()
    {
        var result = _validator.Validate(Valid() with { TermsAccepted = false });

        Assert.Contains(result.Errors, e => e.PropertyName == "TermsAccepted");
    }

    [Fact]
    public void Validate_InvalidPhone_Fails()
    {
        var result = _validator.Validate(Valid() with { PhoneNumber = "11999998888" });

        Assert.Contains(result.Errors, e => e.PropertyName == "PhoneNumber");
    }

    [Fact]
    public void Validate_OptionalPhoneOmitted_Passes()
    {
        Assert.True(_validator.Validate(Valid() with { PhoneNumber = null }).IsValid);
    }

    [Fact]
    public void Validate_InvalidEmail_Fails()
    {
        var result = _validator.Validate(Valid() with { Email = "not-an-email" });

        Assert.Contains(result.Errors, e => e.PropertyName == "Email");
    }
}
