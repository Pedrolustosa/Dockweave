using Dockweave.Application.Location.Dtos;

namespace Dockweave.Application.Interfaces;

public interface IGeocodingService
{
    Task<IReadOnlyList<GeocodeResultDto>> SearchAsync(string query, CancellationToken cancellationToken);
    Task<GeocodeResultDto?> ReverseAsync(double latitude, double longitude, CancellationToken cancellationToken);
}
