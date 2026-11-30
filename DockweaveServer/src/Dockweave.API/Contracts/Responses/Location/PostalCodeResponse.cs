namespace Dockweave.API.Contracts.Responses.Location;

public sealed record PostalCodeResponse(
    string PostalCode,
    string Street,
    string Neighborhood,
    string City,
    string State,
    double? Latitude,
    double? Longitude);
