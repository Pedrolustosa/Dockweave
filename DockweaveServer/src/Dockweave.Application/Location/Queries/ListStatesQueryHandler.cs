using Dockweave.Application.Interfaces;
using Dockweave.Application.Interfaces.Messaging;
using Dockweave.Application.Location.Dtos;

namespace Dockweave.Application.Location.Queries;

public sealed class ListStatesQueryHandler(IIbgeLocalityService ibge)
    : IRequestHandler<ListStatesQuery, IReadOnlyList<StateDto>>
{
    public async Task<IReadOnlyList<StateDto>> Handle(ListStatesQuery request, CancellationToken cancellationToken)
    {
        return await ibge.GetStatesAsync(cancellationToken);
    }
}
