using Dockweave.Application.Enums;
using Dockweave.Application.Interfaces.Messaging;
using Dockweave.Application.Location.Dtos;

namespace Dockweave.Application.Location.Queries;

public sealed record CalculateRouteQuery(CoordinateDto Origin, CoordinateDto Destination, TransportMode Mode) : IQuery<RouteDto>;
