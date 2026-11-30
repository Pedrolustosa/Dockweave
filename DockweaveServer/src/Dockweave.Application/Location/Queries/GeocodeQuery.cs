using Dockweave.Application.Interfaces.Messaging;
using Dockweave.Application.Location.Dtos;

namespace Dockweave.Application.Location.Queries;

public sealed record GeocodeQuery(string Query) : IQuery<IReadOnlyList<GeocodeResultDto>>;
