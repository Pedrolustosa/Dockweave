using Dockweave.Application.Enums;
using Dockweave.Application.Location.Dtos;

namespace Dockweave.Application.Interfaces;

public interface IRoutingService
{
    Task<RouteDto> CalculateAsync(CoordinateDto origin, CoordinateDto destination, TransportMode mode, CancellationToken cancellationToken);
    IReadOnlyList<TransportModeDto> GetTransportModes();
}
