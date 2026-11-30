using Dockweave.Application.Enums;

namespace Dockweave.Application.Location.Dtos;

public sealed record RouteDto(
    double DistanceMeters,
    double DurationSeconds,
    IReadOnlyList<CoordinateDto> Geometry,
    TransportMode Mode,
    string Provider);
