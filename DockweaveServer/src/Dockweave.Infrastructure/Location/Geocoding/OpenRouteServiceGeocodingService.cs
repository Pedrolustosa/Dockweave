using System.Globalization;
using System.Text.Json;
using Dockweave.Application.Common.Exceptions;
using Dockweave.Application.Interfaces;
using Dockweave.Application.Location.Dtos;
using Dockweave.Application.Settings;
using Dockweave.Infrastructure.Http;
using Microsoft.Extensions.Options;

namespace Dockweave.Infrastructure.Location.Geocoding;

public sealed class OpenRouteServiceGeocodingService(
    IHttpClientFactory httpClientFactory,
    IOptions<RoutingSettings> options) : IGeocodingService
{
    public async Task<IReadOnlyList<GeocodeResultDto>> SearchAsync(string query, CancellationToken cancellationToken)
    {
        var root = await FetchAsync($"geocode/search?api_key={Key}&text={Uri.EscapeDataString(query)}&size=5", cancellationToken);
        return ToResults(root);
    }

    public async Task<GeocodeResultDto?> ReverseAsync(double latitude, double longitude, CancellationToken cancellationToken)
    {
        var lat = latitude.ToString(CultureInfo.InvariantCulture);
        var lon = longitude.ToString(CultureInfo.InvariantCulture);
        var root = await FetchAsync($"geocode/reverse?api_key={Key}&point.lat={lat}&point.lon={lon}&size=1", cancellationToken);
        return ToResults(root).FirstOrDefault();
    }

    private string Key => Uri.EscapeDataString(options.Value.ApiKey);

    private static IReadOnlyList<GeocodeResultDto> ToResults(JsonElement root)
    {
        if (!root.TryGetProperty("features", out var features) || features.ValueKind != JsonValueKind.Array)
        {
            return [];
        }

        var results = new List<GeocodeResultDto>();
        foreach (var feature in features.EnumerateArray())
        {
            if (!feature.TryGetProperty("geometry", out var geometry)
                || !geometry.TryGetProperty("coordinates", out var coordinates)
                || coordinates.GetArrayLength() < 2)
            {
                continue;
            }

            var label = feature.TryGetProperty("properties", out var properties) ? properties.GetStringOrNull("label") : null;
            if (string.IsNullOrWhiteSpace(label))
            {
                continue;
            }

            results.Add(new GeocodeResultDto(label, coordinates[1].GetDouble(), coordinates[0].GetDouble()));
        }

        return results;
    }

    private async Task<JsonElement> FetchAsync(string relativeUrl, CancellationToken cancellationToken)
    {
        var client = httpClientFactory.CreateClient(HttpClientNames.OpenRouteService);

        try
        {
            using var response = await client.GetAsync(relativeUrl, cancellationToken);

            if (response.StatusCode is System.Net.HttpStatusCode.Unauthorized or System.Net.HttpStatusCode.Forbidden)
            {
                throw new ServiceUnavailableException("routing_provider_not_configured");
            }

            if (!response.IsSuccessStatusCode)
            {
                throw new ServiceUnavailableException("geocoding_provider_unavailable");
            }

            await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
            using var document = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);
            return document.RootElement.Clone();
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException && !cancellationToken.IsCancellationRequested)
        {
            throw new ServiceUnavailableException("geocoding_provider_unavailable");
        }
    }
}
