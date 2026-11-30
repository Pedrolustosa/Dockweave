using Dockweave.Application.Common.Exceptions;
using Dockweave.Application.Interfaces;
using Dockweave.Application.Location.Dtos;
using Dockweave.Application.Location.Queries;
using NSubstitute;

namespace Dockweave.UnitTests.Handlers;

public class GetPostalCodeQueryHandlerTests
{
    private readonly IPostalCodeLookup _lookup = Substitute.For<IPostalCodeLookup>();

    [Fact]
    public async Task Handle_PostalCodeWithWrongLength_ThrowsInvalidPostalCode()
    {
        var handler = new GetPostalCodeQueryHandler(_lookup);

        var ex = await Assert.ThrowsAsync<BadRequestException>(
            () => handler.Handle(new GetPostalCodeQuery("1234-567"), CancellationToken.None));

        Assert.Equal("invalid_postal_code", ex.Code);
    }

    [Fact]
    public async Task Handle_UnknownPostalCode_ThrowsNotFound()
    {
        _lookup.FindAsync("01310100", Arg.Any<CancellationToken>()).Returns((PostalCodeDto?)null);
        var handler = new GetPostalCodeQueryHandler(_lookup);

        var ex = await Assert.ThrowsAsync<NotFoundException>(
            () => handler.Handle(new GetPostalCodeQuery("01310-100"), CancellationToken.None));

        Assert.Equal("postal_code_not_found", ex.Code);
    }

    [Fact]
    public async Task Handle_KnownPostalCode_ReturnsLookupResult()
    {
        var expected = new PostalCodeDto("01310100", "Avenida Paulista", "Bela Vista", "Sao Paulo", "SP", null, null);
        _lookup.FindAsync("01310100", Arg.Any<CancellationToken>()).Returns(expected);
        var handler = new GetPostalCodeQueryHandler(_lookup);

        var result = await handler.Handle(new GetPostalCodeQuery("01310-100"), CancellationToken.None);

        Assert.Equal(expected, result);
    }
}
