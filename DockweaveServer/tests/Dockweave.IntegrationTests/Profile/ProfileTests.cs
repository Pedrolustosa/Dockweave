using System.Net;
using System.Net.Http.Json;
using Dockweave.IntegrationTests.Support;

namespace Dockweave.IntegrationTests.Profile;

public class ProfileTests(DockweaveFactory factory) : IClassFixture<DockweaveFactory>
{
    private static object ValidAddress() => new
    {
        postalCode = "01310100",
        street = "Avenida Paulista",
        number = "1000",
        complement = (string?)null,
        neighborhood = "Bela Vista",
        city = "Sao Paulo",
        state = "SP",
        country = "BR",
        ibgeStateCode = "35",
        ibgeMunicipalityCode = "3550308",
        latitude = (double?)null,
        longitude = (double?)null
    };

    private async Task<HttpClient> NewUserClientAsync()
    {
        var email = await factory.CreateConfirmedUserAsync();
        return await factory.CreateAuthenticatedClientAsync(email, TestApi.StrongPassword);
    }

    [Fact]
    public async Task GetMe_ReturnsProfileWithoutAddress()
    {
        var client = await NewUserClientAsync();

        var response = await client.GetAsync("/api/auth/me");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.ReadJsonAsync();
        Assert.Equal("Active", body.GetProperty("status").GetString());
        Assert.True(body.GetProperty("emailConfirmed").GetBoolean());
        Assert.Equal(System.Text.Json.JsonValueKind.Null, body.GetProperty("address").ValueKind);
    }

    [Fact]
    public async Task UpdateMe_WithAddress_PersistsAndReturnsIt()
    {
        var client = await NewUserClientAsync();

        var update = await client.PutAsJsonAsync("/api/auth/me", new
        {
            displayName = "Renamed Person",
            dateOfBirth = "1985-03-10",
            phoneNumber = "+5511988887777",
            profilePictureUrl = "https://example.com/p.png",
            address = ValidAddress()
        });

        Assert.Equal(HttpStatusCode.OK, update.StatusCode);
        var me = await (await client.GetAsync("/api/auth/me")).ReadJsonAsync();
        Assert.Equal("Renamed Person", me.GetProperty("displayName").GetString());
        Assert.Equal("Avenida Paulista", me.GetProperty("address").GetProperty("street").GetString());
        Assert.Equal("1985-03-10", me.GetProperty("dateOfBirth").GetString());
    }

    [Fact]
    public async Task UpdateMe_TwiceWithAddress_UpdatesInsteadOfDuplicating()
    {
        var client = await NewUserClientAsync();
        var payload = new { displayName = "Person", dateOfBirth = "1985-03-10", phoneNumber = (string?)null, profilePictureUrl = (string?)null, address = ValidAddress() };

        (await client.PutAsJsonAsync("/api/auth/me", payload)).EnsureSuccessStatusCode();
        var second = await client.PutAsJsonAsync("/api/auth/me", payload);

        Assert.Equal(HttpStatusCode.OK, second.StatusCode);
    }

    [Fact]
    public async Task UpdateMe_NullAddress_RemovesExistingAddress()
    {
        var client = await NewUserClientAsync();
        (await client.PutAsJsonAsync("/api/auth/me", new { displayName = "Person", dateOfBirth = "1985-03-10", address = ValidAddress() })).EnsureSuccessStatusCode();

        var removal = await client.PutAsJsonAsync("/api/auth/me", new { displayName = "Person", dateOfBirth = "1985-03-10", address = (object?)null });

        Assert.Equal(HttpStatusCode.OK, removal.StatusCode);
        var me = await (await client.GetAsync("/api/auth/me")).ReadJsonAsync();
        Assert.Equal(System.Text.Json.JsonValueKind.Null, me.GetProperty("address").ValueKind);
    }

    [Fact]
    public async Task UpdateMe_AddressMissingStreet_Returns400WithNestedFieldError()
    {
        var client = await NewUserClientAsync();

        var response = await client.PutAsJsonAsync("/api/auth/me", new
        {
            displayName = "Person",
            dateOfBirth = "1985-03-10",
            address = new { postalCode = "01310100", street = "", number = "1", neighborhood = "Centro", city = "Sao Paulo", state = "SP", country = "BR" }
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.True((await response.ReadJsonAsync()).GetProperty("errors").TryGetProperty("address.street", out _));
    }
}
