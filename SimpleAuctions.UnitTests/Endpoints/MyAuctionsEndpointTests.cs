using Microsoft.AspNetCore.Http;
using NSubstitute;
using SimpleAuctions.Endpoints;
using SimpleAuctions.Models;
using SimpleAuctions.Repositories;

namespace SimpleAuctions.UnitTests.Endpoints;

// Regel S1 i docs/rules.md: GET /api/users/me/auctions.
// Repositories ersätts med NSubstitute så att ingen databas behövs.
public class MyAuctionsEndpointTests
{
    // S1: inte inloggad → 401, och databasen frågas aldrig.
    [Fact]
    public async Task GetMyAuctions_ReturnsUnauthorized_WhenNotLoggedIn()
    {
        var auctions = Substitute.For<IAuctionRepository>();
        var bids = Substitute.For<IBidRepository>();

        IResult result = await AuctionEndpoints.GetMyAuctionsAsync(null, auctions, bids);

        var status = Assert.IsAssignableFrom<IStatusCodeHttpResult>(result);
        Assert.Equal(StatusCodes.Status401Unauthorized, status.StatusCode);
        await auctions.DidNotReceive().GetBySeller(Arg.Any<int>());
    }

    // S1–S3: inloggad → 200 med mina auktioner, även utan bud.
    [Fact]
    public async Task GetMyAuctions_ReturnsOk_WithMyAuctions()
    {
        var auctions = Substitute.For<IAuctionRepository>();
        var bids = Substitute.For<IBidRepository>();
        var auction = new Auction(1, "Gammal synt", DateTimeOffset.UtcNow.AddDays(1), 1);
        auctions.GetBySeller(1).Returns(Task.FromResult(new List<Auction> { auction }));
        bids.GetByAuction(1).Returns(Task.FromResult(new List<Bid>()));

        IResult result = await AuctionEndpoints.GetMyAuctionsAsync(1, auctions, bids);

        var status = Assert.IsAssignableFrom<IStatusCodeHttpResult>(result);
        Assert.Equal(StatusCodes.Status200OK, status.StatusCode);
        var value = Assert.IsAssignableFrom<IValueHttpResult>(result).Value;
        var row = Assert.Single(Assert.IsAssignableFrom<IEnumerable<MyAuctionSummary>>(value));
        Assert.Equal(1, row.AuctionId);
        Assert.Equal(0, row.BidCount);
    }
}
