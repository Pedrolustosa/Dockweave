using Dockweave.Application.Enums;
using Dockweave.Application.Location.Dtos;
using Dockweave.Infrastructure.Location.Routing;

namespace Dockweave.UnitTests.Location;

public class DemoRoutingServiceTests
{
    private readonly DemoRoutingService _service = new();

    [Fact]
    public async Task Calculate_ReturnsPolylineBetweenOriginAndDestination()
    {
        var origin = new CoordinateDto(-23.55, -46.63);
        var destination = new CoordinateDto(-23.60, -46.70);

        var route = await _service.CalculateAsync(origin, destination, TransportMode.Car, CancellationToken.None);

        Assert.True(route.Geometry.Count > 2);
        Assert.Equal(origin, route.Geometry[0]);
        Assert.Equal(destination.Latitude, route.Geometry[route.Geometry.Count - 1].Latitude, 6);
        Assert.True(route.DistanceMeters > 0);
        Assert.Equal("demo", route.Provider);
    }

    [Fact]
    public void GetTransportModes_MarksPublicTransitUnsupported()
    {
        var modes = _service.GetTransportModes();

        Assert.Contains(modes, m => m.Mode == TransportMode.Car && m.Supported);
        Assert.Contains(modes, m => m.Mode == TransportMode.PublicTransit && !m.Supported);
    }
}
