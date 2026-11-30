using Dockweave.Application.Common.Exceptions;
using Dockweave.Application.Enums;
using Dockweave.Application.Interfaces;
using Dockweave.Application.Interfaces.Messaging;
using Dockweave.Application.Location.Dtos;

namespace Dockweave.Application.Location.Queries;

public sealed class CalculateRouteQueryHandler(IRoutingService routing)
    : IRequestHandler<CalculateRouteQuery, RouteDto>
{
    public async Task<RouteDto> Handle(CalculateRouteQuery request, CancellationToken cancellationToken)
    {
        var supported = routing.GetTransportModes().Any(m => m.Mode == request.Mode && m.Supported);
        if (!supported)
        {
            throw new DomainException("transport_mode_not_supported");
        }

        return await routing.CalculateAsync(request.Origin, request.Destination, request.Mode, cancellationToken);
    }
}
