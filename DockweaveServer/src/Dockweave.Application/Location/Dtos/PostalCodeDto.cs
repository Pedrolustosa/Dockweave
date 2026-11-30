namespace Dockweave.Application.Location.Dtos;

public sealed record PostalCodeDto(
    string PostalCode,
    string Street,
    string Neighborhood,
    string City,
    string State,
    double? Latitude,
    double? Longitude);
