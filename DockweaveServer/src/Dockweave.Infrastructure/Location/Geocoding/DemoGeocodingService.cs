using Dockweave.Application.Interfaces;
using Dockweave.Application.Location.Dtos;

namespace Dockweave.Infrastructure.Location.Geocoding;

public sealed class DemoGeocodingService : IGeocodingService
{
    private const double BaseLatitude = -23.55;
    private const double BaseLongitude = -46.63;

    public Task<IReadOnlyList<GeocodeResultDto>> SearchAsync(string query, CancellationToken cancellationToken)
    {
        var seed = StableHash(query);

        IReadOnlyList<GeocodeResultDto> results = Enumerable.Range(0, 3)
            .Select(i => new GeocodeResultDto(
                $"{query.Trim()} - Demo {i + 1}",
                BaseLatitude + ((seed % 100) + (i * 7)) / 1000d,
                BaseLongitude + (((seed / 100) % 100) + (i * 5)) / 1000d))
            .ToList();

        return Task.FromResult(results);
    }

    public Task<GeocodeResultDto?> ReverseAsync(double latitude, double longitude, CancellationToken cancellationToken)
    {
        var result = new GeocodeResultDto($"Demo location ({latitude:F4}, {longitude:F4})", latitude, longitude);
        return Task.FromResult<GeocodeResultDto?>(result);
    }

    private static int StableHash(string value)
    {
        var hash = 17;
        foreach (var c in value.Trim().ToLowerInvariant())
        {
            hash = unchecked((hash * 31) + c);
        }

        return Math.Abs(hash % 10000);
    }
}
