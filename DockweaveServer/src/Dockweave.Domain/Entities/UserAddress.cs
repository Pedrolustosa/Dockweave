using Dockweave.Domain.Common;

namespace Dockweave.Domain.Entities;

public class UserAddress : Entity
{
    public Guid UserId { get; set; }
    public string PostalCode { get; set; } = string.Empty;
    public string Street { get; set; } = string.Empty;
    public string Number { get; set; } = string.Empty;
    public string? Complement { get; set; }
    public string Neighborhood { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string Country { get; set; } = "BR";
    public string? IbgeStateCode { get; set; }
    public string? IbgeMunicipalityCode { get; set; }
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
}
