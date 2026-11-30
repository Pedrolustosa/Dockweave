using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Dockweave.Application.Common.Exceptions;
using Dockweave.Application.Enums;
using Dockweave.Application.Interfaces;
using Dockweave.Application.Location.Dtos;
using Dockweave.Application.Settings;
using Dockweave.Infrastructure.Http;
using Microsoft.Extensions.Options;

namespace Dockweave.Infrastructure.Location.Routing;

public sealed class OpenRouteServiceRoutingService(
    IHttpClientFactory httpClientFactory,
    IOptions<RoutingSettings> options) : IRoutingService
{
    public async Task<RouteDto> CalculateAsync(CoordinateDto origin, CoordinateDto destination, TransportMode mode, CancellationToken cancellationToken)
    {
        var client = httpClientFactory.CreateClient(HttpClientNames.OpenRouteService);
        var body = new
        {
            coordinates = new[]
            {
                new[] { origin.Longitude, origin.Latitude },
                new[] { destination.Longitude, destination.Latitude }
            }
        };

        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Post, "v2/directions/driving-car/geojson")
            {
                Content = JsonContent.Create(body)
            };
            request.Headers.TryAddWithoutValidation("Authorization", options.Value.ApiKey);

            using var response = await client.SendAsync(request, cancellationToken);

            if (response.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden)
            {
                throw new ServiceUnavailableException("routing_provider_not_configured");
            }

            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                throw new DomainException("route_not_found");
            }

            if (!response.IsSuccessStatusCode)
            {
                throw new ServiceUnavailableException("routing_provider_unavailable");
            }

            await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
            using var document = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);

            var feature = document.RootElement.GetProperty("features")[0];
            var summary = feature.GetProperty("properties").GetProperty("summary");
            var points = feature.GetProperty("geometry").GetProperty("coordinates")
                .EnumerateArray()
                .Select(c => new CoordinateDto(c[1].GetDouble(), c[0].GetDouble()))
                .ToList();

            return new RouteDto(
                summary.GetDoubleOrNull("distance") ?? 0,
                summary.GetDoubleOrNull("duration") ?? 0,
                points,
                mode,
                "openrouteservice");
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException or KeyNotFoundException or InvalidOperationException && !cancellationToken.IsCancellationRequested)
        {
            throw new ServiceUnavailableException("routing_provider_unavailable");
        }
    }

    public IReadOnlyList<TransportModeDto> GetTransportModes()
    {
        return TransportModeCatalog.Default();
    }
}
