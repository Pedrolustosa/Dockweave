using Dockweave.Application.Enums;
using Dockweave.Application.Location.Dtos;

namespace Dockweave.Infrastructure.Location.Routing;

public static class TransportModeCatalog
{
    public static IReadOnlyList<TransportModeDto> Default()
    {
        return
        [
            new TransportModeDto(TransportMode.Car, true),
            new TransportModeDto(TransportMode.Motorcycle, true),
            new TransportModeDto(TransportMode.PublicTransit, false)
        ];
    }
}
