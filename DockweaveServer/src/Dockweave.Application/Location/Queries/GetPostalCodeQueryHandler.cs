using Dockweave.Application.Common.Exceptions;
using Dockweave.Application.Interfaces;
using Dockweave.Application.Interfaces.Messaging;
using Dockweave.Application.Location.Dtos;

namespace Dockweave.Application.Location.Queries;

public sealed class GetPostalCodeQueryHandler(IPostalCodeLookup lookup)
    : IRequestHandler<GetPostalCodeQuery, PostalCodeDto>
{
    public async Task<PostalCodeDto> Handle(GetPostalCodeQuery request, CancellationToken cancellationToken)
    {
        var digits = new string(request.PostalCode.Where(char.IsDigit).ToArray());
        if (digits.Length != 8)
        {
            throw new BadRequestException("invalid_postal_code");
        }

        var result = await lookup.FindAsync(digits, cancellationToken);
        return result ?? throw new NotFoundException("postal_code_not_found");
    }
}
