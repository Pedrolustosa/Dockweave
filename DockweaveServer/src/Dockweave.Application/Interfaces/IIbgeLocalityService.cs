using Dockweave.Application.Location.Dtos;

namespace Dockweave.Application.Interfaces;

public interface IIbgeLocalityService
{
    Task<IReadOnlyList<StateDto>> GetStatesAsync(CancellationToken cancellationToken);
    Task<IReadOnlyList<MunicipalityDto>> GetMunicipalitiesAsync(string stateCode, CancellationToken cancellationToken);
}
