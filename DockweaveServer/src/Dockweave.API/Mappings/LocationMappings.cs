using Dockweave.API.Contracts.Requests.Location;
using Dockweave.API.Contracts.Responses.Location;
using Dockweave.Application.Location.Dtos;

namespace Dockweave.API.Mappings;

public static class LocationMappings
{
    public static CoordinateDto ToDto(this CoordinateRequest request)
    {
        return new CoordinateDto(request.Latitude, request.Longitude);
    }

    public static PostalCodeResponse ToResponse(this PostalCodeDto dto)
    {
        return new PostalCodeResponse(dto.PostalCode, dto.Street, dto.Neighborhood, dto.City, dto.State, dto.Latitude, dto.Longitude);
    }

    public static StateResponse ToResponse(this StateDto dto)
    {
        return new StateResponse(dto.Code, dto.Abbreviation, dto.Name);
    }

    public static MunicipalityResponse ToResponse(this MunicipalityDto dto)
    {
        return new MunicipalityResponse(dto.Code, dto.Name);
    }

    public static GeocodeResultResponse ToResponse(this GeocodeResultDto dto)
    {
        return new GeocodeResultResponse(dto.Label, dto.Latitude, dto.Longitude);
    }

    public static RouteResponse ToResponse(this RouteDto dto)
    {
        return new RouteResponse(
            dto.DistanceMeters,
            dto.DurationSeconds,
            dto.Geometry.Select(c => new CoordinateResponse(c.Latitude, c.Longitude)).ToList(),
            dto.Mode,
            dto.Provider);
    }

    public static TransportModeResponse ToResponse(this TransportModeDto dto)
    {
        return new TransportModeResponse(dto.Mode, dto.Supported);
    }
}
