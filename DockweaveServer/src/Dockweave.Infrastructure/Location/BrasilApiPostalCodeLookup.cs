using System.Text.Json;
using Dockweave.Application.Common.Exceptions;
using Dockweave.Application.Interfaces;
using Dockweave.Application.Location.Dtos;
using Dockweave.Infrastructure.Http;

namespace Dockweave.Infrastructure.Location;

public sealed class BrasilApiPostalCodeLookup(IHttpClientFactory httpClientFactory) : IPostalCodeLookup
{
    public async Task<PostalCodeDto?> FindAsync(string postalCode, CancellationToken cancellationToken)
    {
        var client = httpClientFactory.CreateClient(HttpClientNames.BrasilApi);

        try
        {
            using var response = await client.GetAsync($"api/cep/v2/{postalCode}", cancellationToken);

            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                return null;
            }

            if (!response.IsSuccessStatusCode)
            {
                throw new ServiceUnavailableException("postal_code_provider_unavailable");
            }

            await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
            using var document = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);
            var root = document.RootElement;

            double? latitude = null;
            double? longitude = null;
            if (root.TryGetProperty("location", out var location)
                && location.TryGetProperty("coordinates", out var coordinates))
            {
                latitude = coordinates.GetDoubleOrNull("latitude");
                longitude = coordinates.GetDoubleOrNull("longitude");
            }

            return new PostalCodeDto(
                root.GetStringOrNull("cep") ?? postalCode,
                root.GetStringOrNull("street") ?? string.Empty,
                root.GetStringOrNull("neighborhood") ?? string.Empty,
                root.GetStringOrNull("city") ?? string.Empty,
                root.GetStringOrNull("state") ?? string.Empty,
                latitude,
                longitude);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException && !cancellationToken.IsCancellationRequested)
        {
            throw new ServiceUnavailableException("postal_code_provider_unavailable");
        }
    }
}
