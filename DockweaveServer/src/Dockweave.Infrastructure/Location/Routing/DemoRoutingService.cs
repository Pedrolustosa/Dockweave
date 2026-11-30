using Dockweave.Application.Enums;
using Dockweave.Application.Interfaces;
using Dockweave.Application.Location.Dtos;

namespace Dockweave.Infrastructure.Location.Routing;

public sealed class DemoRoutingService : IRoutingService
{
    private const int Segments = 20;
    private const double EarthRadiusMeters = 6371000d;

    public Task<RouteDto> CalculateAsync(CoordinateDto origin, CoordinateDto destination, TransportMode mode, CancellationToken cancellationToken)
    {
        var geometry = Enumerable.Range(0, Segments + 1)
            .Select(i =>
            {
                var t = i / (double)Segments;
                return new CoordinateDto(
                    origin.Latitude + ((destination.Latitude - origin.Latitude) * t),
                    origin.Longitude + ((destination.Longitude - origin.Longitude) * t));
            })
            .ToList();

        var distance = Haversine(origin, destination);
        var route = new RouteDto(distance, distance / 11.1d, geometry, mode, "demo");
        return Task.FromResult(route);
    }

    public IReadOnlyList<TransportModeDto> GetTransportModes()
    {
        return TransportModeCatalog.Default();
    }

    private static double Haversine(CoordinateDto a, CoordinateDto b)
    {
        var dLat = ToRadians(b.Latitude - a.Latitude);
        var dLon = ToRadians(b.Longitude - a.Longitude);
        var h = Math.Pow(Math.Sin(dLat / 2), 2)
            + (Math.Cos(ToRadians(a.Latitude)) * Math.Cos(ToRadians(b.Latitude)) * Math.Pow(Math.Sin(dLon / 2), 2));

        return 2 * EarthRadiusMeters * Math.Asin(Math.Sqrt(h));
    }

    private static double ToRadians(double degrees)
    {
        return degrees * Math.PI / 180d;
    }
}
