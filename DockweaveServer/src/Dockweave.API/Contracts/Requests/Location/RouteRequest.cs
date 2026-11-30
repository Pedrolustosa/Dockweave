using Dockweave.Application.Enums;

namespace Dockweave.API.Contracts.Requests.Location;

public sealed record RouteRequest(CoordinateRequest Origin, CoordinateRequest Destination, TransportMode Mode);
