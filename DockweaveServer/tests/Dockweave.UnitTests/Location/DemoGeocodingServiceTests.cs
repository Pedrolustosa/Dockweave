using Dockweave.Infrastructure.Location.Geocoding;

namespace Dockweave.UnitTests.Location;

public class DemoGeocodingServiceTests
{
    private readonly DemoGeocodingService _service = new();

    [Fact]
    public async Task Search_SameQuery_ReturnsDeterministicResults()
    {
        var first = await _service.SearchAsync("Rua Augusta", CancellationToken.None);
        var second = await _service.SearchAsync("Rua Augusta", CancellationToken.None);

        Assert.Equal(3, first.Count);
        Assert.Equal(first, second);
    }

    [Fact]
    public async Task Reverse_ReturnsCoordinatesEchoed()
    {
        var result = await _service.ReverseAsync(-23.5, -46.6, CancellationToken.None);

        Assert.NotNull(result);
        Assert.Equal(-23.5, result!.Latitude);
        Assert.Equal(-46.6, result.Longitude);
    }
}
