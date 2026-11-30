using Dockweave.API.Contracts.Requests.Location;
using Dockweave.API.Contracts.Responses.Location;
using Dockweave.API.Mappings;
using Dockweave.Application.Interfaces.Messaging;
using Dockweave.Application.Location.Queries;
using Dockweave.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Dockweave.API.Controllers;

[ApiController]
[Route("api/location")]
public class LocationController(IDispatcher dispatcher) : ControllerBase
{
    [HttpGet("cep/{cep}")]
    [Authorize(Policy = AppPermissions.LocationSearch)]
    public async Task<ActionResult<PostalCodeResponse>> GetPostalCode(string cep, CancellationToken cancellationToken)
    {
        var result = await dispatcher.Send(new GetPostalCodeQuery(cep), cancellationToken);
        return Ok(result.ToResponse());
    }

    [HttpGet("states")]
    [Authorize(Policy = AppPermissions.LocationSearch)]
    public async Task<ActionResult<IReadOnlyList<StateResponse>>> ListStates(CancellationToken cancellationToken)
    {
        var result = await dispatcher.Send(new ListStatesQuery(), cancellationToken);
        return Ok(result.Select(s => s.ToResponse()).ToList());
    }

    [HttpGet("states/{stateCode}/municipalities")]
    [Authorize(Policy = AppPermissions.LocationSearch)]
    public async Task<ActionResult<IReadOnlyList<MunicipalityResponse>>> ListMunicipalities(string stateCode, CancellationToken cancellationToken)
    {
        var result = await dispatcher.Send(new ListMunicipalitiesQuery(stateCode), cancellationToken);
        return Ok(result.Select(m => m.ToResponse()).ToList());
    }

    [HttpPost("geocode")]
    [Authorize(Policy = AppPermissions.LocationSearch)]
    public async Task<ActionResult<IReadOnlyList<GeocodeResultResponse>>> Geocode([FromBody] GeocodeRequest request, CancellationToken cancellationToken)
    {
        var result = await dispatcher.Send(new GeocodeQuery(request.Query), cancellationToken);
        return Ok(result.Select(r => r.ToResponse()).ToList());
    }

    [HttpPost("reverse-geocode")]
    [Authorize(Policy = AppPermissions.LocationSearch)]
    public async Task<ActionResult<GeocodeResultResponse>> ReverseGeocode([FromBody] ReverseGeocodeRequest request, CancellationToken cancellationToken)
    {
        var result = await dispatcher.Send(new ReverseGeocodeQuery(request.Latitude, request.Longitude), cancellationToken);
        return Ok(result.ToResponse());
    }

    [HttpPost("routes")]
    [Authorize(Policy = AppPermissions.LocationRoute)]
    public async Task<ActionResult<RouteResponse>> CalculateRoute([FromBody] RouteRequest request, CancellationToken cancellationToken)
    {
        var query = new CalculateRouteQuery(request.Origin?.ToDto()!, request.Destination?.ToDto()!, request.Mode);
        var result = await dispatcher.Send(query, cancellationToken);
        return Ok(result.ToResponse());
    }

    [HttpGet("transport-modes")]
    [Authorize(Policy = AppPermissions.LocationView)]
    public async Task<ActionResult<IReadOnlyList<TransportModeResponse>>> ListTransportModes(CancellationToken cancellationToken)
    {
        var result = await dispatcher.Send(new ListTransportModesQuery(), cancellationToken);
        return Ok(result.Select(m => m.ToResponse()).ToList());
    }
}
