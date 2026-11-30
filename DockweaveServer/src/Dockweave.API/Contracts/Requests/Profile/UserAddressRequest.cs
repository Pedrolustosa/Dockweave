namespace Dockweave.API.Contracts.Requests.Profile;

public sealed record UserAddressRequest(
    string PostalCode,
    string Street,
    string Number,
    string? Complement,
    string Neighborhood,
    string City,
    string State,
    string Country,
    string? IbgeStateCode,
    string? IbgeMunicipalityCode,
    double? Latitude,
    double? Longitude);
