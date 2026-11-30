using System.Net;
using System.Text.Json;
using Dockweave.Application.Common.Exceptions;
using Dockweave.Application.Enums;
using Dockweave.Application.Interfaces;
using Dockweave.Application.Location.Dtos;
using Dockweave.Application.Settings;
using Dockweave.Infrastructure.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Dockweave.Infrastructure.Location.Routing;

public sealed class OsrmRoutingService(
    IHttpClientFactory httpClientFactory,
    IOptions<RoutingSettings> options,
    ILogger<OsrmRoutingService> logger) : IRoutingService
{
    public async Task<RouteDto> CalculateAsync(CoordinateDto origin, CoordinateDto destination, TransportMode mode, CancellationToken cancellationToken)
    {
        var client = httpClientFactory.CreateClient(HttpClientNames.Osrm);
        var path = FormattableString.Invariant(
            $"route/v1/driving/{origin.Longitude},{origin.Latitude};{destination.Longitude},{destination.Latitude}?overview=full&geometries=geojson");

        foreach (var baseUrl in ResolveBaseUrls())
        {
            var uri = new Uri(baseUrl.ToBaseUri(), path);

            try
            {
                using var response = await client.GetAsync(uri, cancellationToken);

                if (IsRetryable(response.StatusCode))
                {
                    logger.LogWarning("OSRM host {Host} answered {Status}; trying next provider.", uri.Host, (int)response.StatusCode);
                    continue;
                }

                if (!response.IsSuccessStatusCode && response.StatusCode != HttpStatusCode.BadRequest)
                {
                    logger.LogWarning("OSRM host {Host} answered {Status}; trying next provider.", uri.Host, (int)response.StatusCode);
                    continue;
                }

                await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
                using var document = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);
                var root = document.RootElement;
                var code = root.GetStringOrNull("code");

                if (code == "NoRoute")
                {
                    throw new DomainException("route_not_found");
                }

                if (code != "Ok" || !TryReadRoute(root, mode, uri.Host, out var route))
                {
                    continue;
                }

                return route;
            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException && !cancellationToken.IsCancellationRequested)
            {
                logger.LogWarning(ex, "OSRM host {Host} failed; trying next provider.", uri.Host);
            }
        }

        throw new ServiceUnavailableException("routing_provider_unavailable");
    }

    public IReadOnlyList<TransportModeDto> GetTransportModes()
    {
        return TransportModeCatalog.Default();
    }

    private IEnumerable<string> ResolveBaseUrls()
    {
        var settings = options.Value;
        var urls = settings.RoutingFallbackBaseUrls.Where(u => !string.IsNullOrWhiteSpace(u)).ToList();

        if (urls.Count == 0 && !string.IsNullOrWhiteSpace(settings.RoutingFallbackBaseUrl))
        {
            urls.Add(settings.RoutingFallbackBaseUrl);
        }

        return urls;
    }

    private static bool IsRetryable(HttpStatusCode status)
    {
        return status is HttpStatusCode.Forbidden or HttpStatusCode.TooManyRequests || (int)status >= 500;
    }

    private static bool TryReadRoute(JsonElement root, TransportMode mode, string provider, out RouteDto route)
    {
        route = null!;

        if (!root.TryGetProperty("routes", out var routes) || routes.ValueKind != JsonValueKind.Array || routes.GetArrayLength() == 0)
        {
            return false;
        }

        var first = routes[0];
        if (!first.TryGetProperty("geometry", out var geometry)
            || !geometry.TryGetProperty("coordinates", out var coordinates)
            || coordinates.ValueKind != JsonValueKind.Array)
        {
            return false;
        }

        var points = new List<CoordinateDto>();
        foreach (var coordinate in coordinates.EnumerateArray())
        {
            points.Add(new CoordinateDto(coordinate[1].GetDouble(), coordinate[0].GetDouble()));
        }

        if (points.Count < 2)
        {
            return false;
        }

        route = new RouteDto(
            first.GetDoubleOrNull("distance") ?? 0,
            first.GetDoubleOrNull("duration") ?? 0,
            points,
            mode,
            $"osrm:{provider}");

        return true;
    }
}
