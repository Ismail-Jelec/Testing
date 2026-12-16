using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using NSubstitute;
using SimpleAuctions.Endpoints;
using SimpleAuctions.Models;
using SimpleAuctions.Repositories;

namespace SimpleAuctions.UnitTests.Endpoints;

public class ListAuctionsEndpointTests
{
    [Fact]
    public async Task ListAuctions_UnknownStatus_ReturnsBadRequest()
    {
        var repository = Substitute.For<IAuctionRepository>();

        IResult result = await AuctionEndpoints.ListAuctionsAsync("banan", repository);

        var status = Assert.IsAssignableFrom<IStatusCodeHttpResult>(result);
        Assert.Equal(StatusCodes.Status400BadRequest, status.StatusCode);
    }

    [Fact]
    public async Task ListAuctions_StatusEnded_ReturnsOnlyEndedAuctions()
    {
        var ended  = new Auction(1, "Avslutad", DateTimeOffset.UtcNow.AddDays(-1), 1);
        var active = new Auction(2, "Pågående", DateTimeOffset.UtcNow.AddDays(1), 1);
        var repository = Substitute.For<IAuctionRepository>();
        repository.GetAll().Returns([ended, active]);

        IResult result = await AuctionEndpoints.ListAuctionsAsync("ended", repository);

        var ok = Assert.IsType<Ok<List<Auction>>>(result);
        Assert.Equal([ended], ok.Value);
    }
}