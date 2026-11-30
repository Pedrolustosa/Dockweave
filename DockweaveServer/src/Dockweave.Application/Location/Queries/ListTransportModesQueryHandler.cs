using Dockweave.Application.Interfaces;
using Dockweave.Application.Interfaces.Messaging;
using Dockweave.Application.Location.Dtos;

namespace Dockweave.Application.Location.Queries;

public sealed class ListTransportModesQueryHandler(IRoutingService routing)
    : IRequestHandler<ListTransportModesQuery, IReadOnlyList<TransportModeDto>>
{
    public Task<IReadOnlyList<TransportModeDto>> Handle(ListTransportModesQuery request, CancellationToken cancellationToken)
    {
        return Task.FromResult(routing.GetTransportModes());
    }
}
