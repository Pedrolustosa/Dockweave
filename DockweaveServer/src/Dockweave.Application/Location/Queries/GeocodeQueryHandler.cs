using Dockweave.Application.Interfaces;
using Dockweave.Application.Interfaces.Messaging;
using Dockweave.Application.Location.Dtos;

namespace Dockweave.Application.Location.Queries;

public sealed class GeocodeQueryHandler(IGeocodingService geocoding)
    : IRequestHandler<GeocodeQuery, IReadOnlyList<GeocodeResultDto>>
{
    public async Task<IReadOnlyList<GeocodeResultDto>> Handle(GeocodeQuery request, CancellationToken cancellationToken)
    {
        return await geocoding.SearchAsync(request.Query.Trim(), cancellationToken);
    }
}
