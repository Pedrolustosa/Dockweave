using Dockweave.Application.Common.Exceptions;
using Dockweave.Application.Enums;
using Dockweave.Application.Interfaces;
using Dockweave.Application.Location.Dtos;
using Dockweave.Application.Location.Queries;
using NSubstitute;

namespace Dockweave.UnitTests.Handlers;

public class CalculateRouteQueryHandlerTests
{
    private readonly IRoutingService _routing = Substitute.For<IRoutingService>();
    private readonly CoordinateDto _origin = new(-23.55, -46.63);
    private readonly CoordinateDto _destination = new(-23.56, -46.65);

    public CalculateRouteQueryHandlerTests()
    {
        IReadOnlyList<TransportModeDto> modes =
        [
            new TransportModeDto(TransportMode.Car, true),
            new TransportModeDto(TransportMode.PublicTransit, false)
        ];

        _routing.GetTransportModes().Returns(modes);
    }

    [Fact]
    public async Task Handle_UnsupportedMode_ThrowsDomainException()
    {
        var handler = new CalculateRouteQueryHandler(_routing);

        var ex = await Assert.ThrowsAsync<DomainException>(
            () => handler.Handle(new CalculateRouteQuery(_origin, _destination, TransportMode.PublicTransit), CancellationToken.None));

        Assert.Equal("transport_mode_not_supported", ex.Code);
    }

    [Fact]
    public async Task Handle_SupportedMode_DelegatesToRoutingService()
    {
        var route = new RouteDto(100, 10, new List<CoordinateDto> { _origin, _destination }, TransportMode.Car, "test");
        _routing.CalculateAsync(_origin, _destination, TransportMode.Car, Arg.Any<CancellationToken>()).Returns(route);
        var handler = new CalculateRouteQueryHandler(_routing);

        var result = await handler.Handle(new CalculateRouteQuery(_origin, _destination, TransportMode.Car), CancellationToken.None);

        Assert.Same(route, result);
    }
}
