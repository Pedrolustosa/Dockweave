using System.Net;
using System.Net.Http.Json;
using Dockweave.IntegrationTests.Support;

namespace Dockweave.IntegrationTests.Location;

public class LocationMapsTests(DockweaveFactory factory) : IClassFixture<DockweaveFactory>
{
    private Task<HttpClient> UserClientAsync()
    {
        return factory.CreateAuthenticatedClientAsync(DockweaveFactory.SeedUserEmail, DockweaveFactory.SeedUserPassword);
    }

    [Fact]
    public async Task Geocode_WithoutApiKey_Returns200WithDemoResults()
    {
        var client = await UserClientAsync();

        var response = await client.PostAsJsonAsync("/api/location/geocode", new { query = "Avenida Paulista" });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var results = await response.ReadJsonAsync();
        Assert.True(results.GetArrayLength() > 0);
        Assert.True(results[0].TryGetProperty("latitude", out _));
    }

    [Fact]
    public async Task Geocode_TooShortQuery_Returns400()
    {
        var client = await UserClientAsync();

        var response = await client.PostAsJsonAsync("/api/location/geocode", new { query = "a" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task ReverseGeocode_Returns200()
    {
        var client = await UserClientAsync();

        var response = await client.PostAsJsonAsync("/api/location/reverse-geocode", new { latitude = -23.55, longitude = -46.63 });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Routes_WithoutApiKey_Returns200AndNotProviderError()
    {
        var client = await UserClientAsync();

        var response = await client.PostAsJsonAsync("/api/location/routes", new
        {
            origin = new { latitude = -23.55, longitude = -46.63 },
            destination = new { latitude = -23.60, longitude = -46.70 },
            mode = "Car"
        });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.ReadJsonAsync();
        Assert.True(body.GetProperty("geometry").GetArrayLength() >= 2);
        Assert.True(body.GetProperty("distanceMeters").GetDouble() > 0);
    }

    [Fact]
    public async Task Routes_PublicTransit_Returns422Unsupported()
    {
        var client = await UserClientAsync();

        var response = await client.PostAsJsonAsync("/api/location/routes", new
        {
            origin = new { latitude = -23.55, longitude = -46.63 },
            destination = new { latitude = -23.60, longitude = -46.70 },
            mode = "PublicTransit"
        });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Equal("transport_mode_not_supported", (await response.ReadJsonAsync()).GetProperty("code").GetString());
    }

    [Fact]
    public async Task TransportModes_ListsThreeModes()
    {
        var client = await UserClientAsync();

        var modes = await (await client.GetAsync("/api/location/transport-modes")).ReadJsonAsync();

        Assert.Equal(3, modes.GetArrayLength());
    }

    [Fact]
    public async Task PostalCode_InvalidFormat_Returns400InvalidPostalCode()
    {
        var client = await UserClientAsync();

        var response = await client.GetAsync("/api/location/cep/123");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("invalid_postal_code", (await response.ReadJsonAsync()).GetProperty("code").GetString());
    }

    [Fact]
    public async Task Location_WithoutToken_Returns401()
    {
        var response = await factory.CreateClient().PostAsJsonAsync("/api/location/geocode", new { query = "Paulista" });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}
