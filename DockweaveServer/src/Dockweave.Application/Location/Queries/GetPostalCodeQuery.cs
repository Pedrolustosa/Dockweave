using Dockweave.Application.Interfaces.Messaging;
using Dockweave.Application.Location.Dtos;

namespace Dockweave.Application.Location.Queries;

public sealed record GetPostalCodeQuery(string PostalCode) : IQuery<PostalCodeDto>;
