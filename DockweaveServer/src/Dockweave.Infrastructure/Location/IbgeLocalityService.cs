using System.Text.Json;
using Dockweave.Application.Common.Exceptions;
using Dockweave.Application.Interfaces;
using Dockweave.Application.Location.Dtos;
using Dockweave.Application.Settings;
using Dockweave.Infrastructure.Http;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;

namespace Dockweave.Infrastructure.Location;

public sealed class IbgeLocalityService(
    IHttpClientFactory httpClientFactory,
    IMemoryCache cache,
    IOptions<IbgeSettings> options) : IIbgeLocalityService
{
    public async Task<IReadOnlyList<StateDto>> GetStatesAsync(CancellationToken cancellationToken)
    {
        var cached = await cache.GetOrCreateAsync("ibge:states", async entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(options.Value.CacheHours);
            var root = await FetchAsync("api/v1/localidades/estados?orderBy=nome", cancellationToken);
            return (IReadOnlyList<StateDto>)root
                .EnumerateArray()
                .Select(e => new StateDto(
                    e.GetStringOrNull("id") ?? string.Empty,
                    e.GetStringOrNull("sigla") ?? string.Empty,
                    e.GetStringOrNull("nome") ?? string.Empty))
                .ToList();
        });

        return cached ?? [];
    }

    public async Task<IReadOnlyList<MunicipalityDto>> GetMunicipalitiesAsync(string stateCode, CancellationToken cancellationToken)
    {
        var cached = await cache.GetOrCreateAsync($"ibge:municipalities:{stateCode}", async entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(options.Value.CacheHours);
            var root = await FetchAsync($"api/v1/localidades/estados/{Uri.EscapeDataString(stateCode)}/municipios?orderBy=nome", cancellationToken);
            return (IReadOnlyList<MunicipalityDto>)root
                .EnumerateArray()
                .Select(e => new MunicipalityDto(
                    e.GetStringOrNull("id") ?? string.Empty,
                    e.GetStringOrNull("nome") ?? string.Empty))
                .ToList();
        });

        return cached ?? [];
    }

    private async Task<JsonElement> FetchAsync(string relativeUrl, CancellationToken cancellationToken)
    {
        var client = httpClientFactory.CreateClient(HttpClientNames.Ibge);

        try
        {
            using var response = await client.GetAsync(relativeUrl, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                throw new ServiceUnavailableException("locality_provider_unavailable");
            }

            await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
            using var document = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);
            if (document.RootElement.ValueKind != JsonValueKind.Array)
            {
                throw new ServiceUnavailableException("locality_provider_unavailable");
            }

            return document.RootElement.Clone();
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException && !cancellationToken.IsCancellationRequested)
        {
            throw new ServiceUnavailableException("locality_provider_unavailable");
        }
    }
}
