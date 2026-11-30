namespace Dockweave.API.Contracts.Responses.Profile;

public sealed record UserAddressResponse(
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
