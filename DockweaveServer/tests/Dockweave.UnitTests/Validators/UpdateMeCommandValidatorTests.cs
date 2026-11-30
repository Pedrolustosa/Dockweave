using Dockweave.Application.Users.Commands;
using Dockweave.Application.Users.Dtos;

namespace Dockweave.UnitTests.Validators;

public class UpdateMeCommandValidatorTests
{
    private readonly UpdateMeCommandValidator _validator = new(TimeProvider.System);

    private static UserAddressDto ValidAddress() => new(
        "01310100", "Avenida Paulista", "1000", null, "Bela Vista", "Sao Paulo", "SP", "BR", "35", "3550308", null, null);

    private static UpdateMeCommand Command(UserAddressDto? address) => new(
        "Person Name", new DateOnly(1990, 1, 1), "+5511999998888", null, address);

    [Fact]
    public void Validate_NullAddress_Passes()
    {
        Assert.True(_validator.Validate(Command(null)).IsValid);
    }

    [Fact]
    public void Validate_CompleteAddress_Passes()
    {
        Assert.True(_validator.Validate(Command(ValidAddress())).IsValid);
    }

    [Fact]
    public void Validate_AddressMissingStreet_Fails()
    {
        var result = _validator.Validate(Command(ValidAddress() with { Street = "" }));

        Assert.Contains(result.Errors, e => e.PropertyName == "Address.Street");
    }

    [Fact]
    public void Validate_InvalidCountry_Fails()
    {
        var result = _validator.Validate(Command(ValidAddress() with { Country = "BRA" }));

        Assert.Contains(result.Errors, e => e.PropertyName == "Address.Country");
    }

    [Fact]
    public void Validate_NonHttpPictureUrl_Fails()
    {
        var result = _validator.Validate(Command(null) with { ProfilePictureUrl = "ftp://host/pic.png" });

        Assert.Contains(result.Errors, e => e.PropertyName == "ProfilePictureUrl");
    }
}
