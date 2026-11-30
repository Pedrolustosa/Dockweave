using Dockweave.Application.Common.Exceptions;
using Dockweave.Application.Interfaces;
using Dockweave.Application.Interfaces.Messaging;
using Dockweave.Application.Location.Dtos;

namespace Dockweave.Application.Location.Queries;

public sealed class ReverseGeocodeQueryHandler(IGeocodingService geocoding)
    : IRequestHandler<ReverseGeocodeQuery, GeocodeResultDto>
{
    public async Task<GeocodeResultDto> Handle(ReverseGeocodeQuery request, CancellationToken cancellationToken)
    {
        var result = await geocoding.ReverseAsync(request.Latitude, request.Longitude, cancellationToken);
        return result ?? throw new NotFoundException("geocode_not_found");
    }
}
