using Dockweave.Application.Enums;

namespace Dockweave.API.Contracts.Responses.Location;

public sealed record TransportModeResponse(TransportMode Mode, bool Supported);
