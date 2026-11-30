using Dockweave.Application.Interfaces;
using Dockweave.Application.Interfaces.Messaging;
using Dockweave.Application.Location.Dtos;

namespace Dockweave.Application.Location.Queries;

public sealed class ListMunicipalitiesQueryHandler(IIbgeLocalityService ibge)
    : IRequestHandler<ListMunicipalitiesQuery, IReadOnlyList<MunicipalityDto>>
{
    public async Task<IReadOnlyList<MunicipalityDto>> Handle(ListMunicipalitiesQuery request, CancellationToken cancellationToken)
    {
        return await ibge.GetMunicipalitiesAsync(request.StateCode.Trim().ToUpperInvariant(), cancellationToken);
    }
}
