using Dockweave.Application.Location.Dtos;

namespace Dockweave.Application.Interfaces;

public interface IPostalCodeLookup
{
    Task<PostalCodeDto?> FindAsync(string postalCode, CancellationToken cancellationToken);
}
