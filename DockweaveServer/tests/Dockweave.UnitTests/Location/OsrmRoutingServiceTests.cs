using System.Net;
using System.Text;
using Dockweave.Application.Common.Exceptions;
using Dockweave.Application.Enums;
using Dockweave.Application.Location.Dtos;
using Dockweave.Application.Settings;
using Dockweave.Infrastructure.Http;
using Dockweave.Infrastructure.Location.Routing;
using Dockweave.UnitTests.Support;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace Dockweave.UnitTests.Location;

public class OsrmRoutingServiceTests
{
    private const string OkBody =
        "{\"code\":\"Ok\",\"routes\":[{\"distance\":1234.5,\"duration\":120.2,\"geometry\":{\"type\":\"LineString\",\"coordinates\":[[-46.63,-23.55],[-46.64,-23.56],[-46.65,-23.57]]}}]}";

    private static readonly CoordinateDto Origin = new(-23.55, -46.63);
    private static readonly CoordinateDto Destination = new(-23.57, -46.65);

    private static HttpResponseMessage Json(HttpStatusCode status, string body)
    {
        return new HttpResponseMessage(status) { Content = new StringContent(body, Encoding.UTF8, "application/json") };
    }

    private static OsrmRoutingService Create(StubHttpMessageHandler handler)
    {
        var settings = new RoutingSettings { RoutingFallbackBaseUrls = ["https://a.test/", "https://b.test/routed-car/"] };
        return new OsrmRoutingService(new StubHttpClientFactory(handler), Options.Create(settings), NullLogger<OsrmRoutingService>.Instance);
    }

    [Fact]
    public async Task Calculate_FirstHostForbidden_UsesSecondHostAndReturnsRoadGeometry()
    {
        var handler = new StubHttpMessageHandler(request => request.RequestUri!.Host == "a.test"
            ? Json(HttpStatusCode.Forbidden, "{}")
            : Json(HttpStatusCode.OK, OkBody));

        var route = await Create(handler).CalculateAsync(Origin, Destination, TransportMode.Car, CancellationToken.None);

        Assert.Equal(2, handler.Requests.Count);
        Assert.Equal(3, route.Geometry.Count);
        Assert.Equal(new CoordinateDto(-23.55, -46.63), route.Geometry[0]);
        Assert.Equal(1234.5, route.DistanceMeters);
        Assert.Equal(120.2, route.DurationSeconds);
        Assert.Contains("b.test", route.Provider);
    }

    [Fact]
    public async Task Calculate_RequestsFullGeoJsonGeometryWithLonLatOrder()
    {
        var handler = new StubHttpMessageHandler(_ => Json(HttpStatusCode.OK, OkBody));

        await Create(handler).CalculateAsync(Origin, Destination, TransportMode.Car, CancellationToken.None);

        var uri = handler.Requests[0].ToString();
        Assert.Contains("overview=full", uri);
        Assert.Contains("geometries=geojson", uri);
        Assert.Contains("route/v1/driving/-46.63,-23.55;-46.65,-23.57", uri);
    }

    [Fact]
    public async Task Calculate_SecondHostPathPrefixIsPreserved()
    {
        var handler = new StubHttpMessageHandler(request => request.RequestUri!.Host == "a.test"
            ? Json(HttpStatusCode.TooManyRequests, "{}")
            : Json(HttpStatusCode.OK, OkBody));

        await Create(handler).CalculateAsync(Origin, Destination, TransportMode.Car, CancellationToken.None);

        Assert.StartsWith("https://b.test/routed-car/route/v1/driving/", handler.Requests[1].ToString());
    }

    [Fact]
    public async Task Calculate_AllHostsFail_ThrowsRoutingProviderUnavailable()
    {
        var handler = new StubHttpMessageHandler(_ => Json(HttpStatusCode.ServiceUnavailable, "{}"));

        var ex = await Assert.ThrowsAsync<ServiceUnavailableException>(
            () => Create(handler).CalculateAsync(Origin, Destination, TransportMode.Car, CancellationToken.None));

        Assert.Equal("routing_provider_unavailable", ex.Code);
        Assert.Equal(2, handler.Requests.Count);
    }

    [Fact]
    public async Task Calculate_NoRoute_ThrowsRouteNotFound()
    {
        var handler = new StubHttpMessageHandler(_ => Json(HttpStatusCode.OK, "{\"code\":\"NoRoute\"}"));

        var ex = await Assert.ThrowsAsync<DomainException>(
            () => Create(handler).CalculateAsync(Origin, Destination, TransportMode.Car, CancellationToken.None));

        Assert.Equal("route_not_found", ex.Code);
    }

    [Fact]
    public void UserAgentBuilder_ProducesNonEmptyAgentWithProjectName()
    {
        var agent = UserAgentBuilder.Build(new ProjectSettings { Name = "Dockweave" });

        Assert.False(string.IsNullOrWhiteSpace(agent));
        Assert.StartsWith("Dockweave/", agent);
    }
}
