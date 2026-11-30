using System.Globalization;
using System.Text.Json;
using Dockweave.Application.Common.Exceptions;
using Dockweave.Application.Interfaces;
using Dockweave.Application.Location.Dtos;
using Dockweave.Infrastructure.Http;

namespace Dockweave.Infrastructure.Location.Geocoding;

public sealed class NominatimGeocodingService(IHttpClientFactory httpClientFactory) : IGeocodingService
{
    public async Task<IReadOnlyList<GeocodeResultDto>> SearchAsync(string query, CancellationToken cancellationToken)
    {
        var url = $"search?q={Uri.EscapeDataString(query)}&format=jsonv2&limit=5";
        var root = await FetchAsync(url, cancellationToken);

        if (root.ValueKind != JsonValueKind.Array)
        {
            return [];
        }

        return root.EnumerateArray()
            .Select(ToResult)
            .Where(r => r is not null)
            .Select(r => r!)
            .ToList();
    }

    public async Task<GeocodeResultDto?> ReverseAsync(double latitude, double longitude, CancellationToken cancellationToken)
    {
        var lat = latitude.ToString(CultureInfo.InvariantCulture);
        var lon = longitude.ToString(CultureInfo.InvariantCulture);
        var root = await FetchAsync($"reverse?lat={lat}&lon={lon}&format=jsonv2", cancellationToken);

        return root.ValueKind == JsonValueKind.Object ? ToResult(root) : null;
    }

    private static GeocodeResultDto? ToResult(JsonElement element)
    {
        var lat = element.GetDoubleOrNull("lat");
        var lon = element.GetDoubleOrNull("lon");
        var label = element.GetStringOrNull("display_name");

        return lat is null || lon is null || string.IsNullOrWhiteSpace(label)
            ? null
            : new GeocodeResultDto(label, lat.Value, lon.Value);
    }

    private async Task<JsonElement> FetchAsync(string relativeUrl, CancellationToken cancellationToken)
    {
        var client = httpClientFactory.CreateClient(HttpClientNames.Nominatim);

        try
        {
            using var response = await client.GetAsync(relativeUrl, cancellationToken);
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
