using Dockweave.Application.Enums;

namespace Dockweave.API.Contracts.Responses.Location;

public sealed record RouteResponse(
    double DistanceMeters,
    double DurationSeconds,
    IReadOnlyList<CoordinateResponse> Geometry,
    TransportMode Mode,
    string Provider);
