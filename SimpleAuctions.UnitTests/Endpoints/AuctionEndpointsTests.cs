using Microsoft.AspNetCore.Http;
using NSubstitute;
using SimpleAuctions.Endpoints;
using SimpleAuctions.Models;
using SimpleAuctions.Repositories;

namespace SimpleAuctions.UnitTests.Endpoints;

// Enhetstester av handlern GET /api/auctions/{id}.
// Repositories ersätts med NSubstitute så att ingen databas behövs.
public class AuctionEndpointsTests
{
    [Fact]
    public async Task GetAuctionById_ReturnsNotFound_WhenAuctionDoesNotExist()
    {
        // Arrange
        var auctions = Substitute.For<IAuctionRepository>();
        var bids = Substitute.For<IBidRepository>();
        auctions.GetById(99).Returns(Task.FromResult<Auction?>(null));

        // Act
        IResult result = await AuctionEndpoints.GetAuctionByIdAsync(99, auctions, bids);

        // Assert
        var status = Assert.IsAssignableFrom<IStatusCodeHttpResult>(result);
        Assert.Equal(StatusCodes.Status404NotFound, status.StatusCode);
        await bids.DidNotReceive().GetByAuction(Arg.Any<int>());
    }

    [Fact]
    public async Task GetAuctionById_ReturnsOk_WhenAuctionExists()
    {
        // Arrange
        var auctions = Substitute.For<IAuctionRepository>();
        var bids = Substitute.For<IBidRepository>();
        var auction = new Auction(1, "Gammal synt", DateTimeOffset.UtcNow.AddDays(1), 1);
        auctions.GetById(1).Returns(Task.FromResult<Auction?>(auction));
        bids.GetByAuction(1).Returns(Task.FromResult(new List<Bid>()));

        // Act
        IResult result = await AuctionEndpoints.GetAuctionByIdAsync(1, auctions, bids);

        // Assert
        var status = Assert.IsAssignableFrom<IStatusCodeHttpResult>(result);
        Assert.Equal(StatusCodes.Status200OK, status.StatusCode);
        await bids.Received(1).GetByAuction(1);
    }
}
