using Microsoft.AspNetCore.Http;
using NSubstitute;
using SimpleAuctions.Endpoints;
using SimpleAuctions.Models;
using SimpleAuctions.Repositories;

namespace SimpleAuctions.UnitTests.Endpoints;

// Regel M1 i docs/rules.md: GET /api/users/me/bids.
// Repositories ersätts med NSubstitute så att ingen databas behövs.
public class MyBidsEndpointTests
{
    // M1: inte inloggad → 401, och databasen frågas aldrig.
    [Fact]
    public async Task GetMyBids_ReturnsUnauthorized_WhenNotLoggedIn()
    {
        var auctions = Substitute.For<IAuctionRepository>();
        var bids = Substitute.For<IBidRepository>();

        IResult result = await BidEndpoints.GetMyBidsAsync(null, auctions, bids);

        var status = Assert.IsAssignableFrom<IStatusCodeHttpResult>(result);
        Assert.Equal(StatusCodes.Status401Unauthorized, status.StatusCode);
        await bids.DidNotReceive().GetByBuyer(Arg.Any<int>());
    }

    // M1–M3: inloggad → 200 med en rad per auktion jag budat på.
    [Fact]
    public async Task GetMyBids_ReturnsOk_WithAuctionsIBidOn()
    {
        var auctions = Substitute.For<IAuctionRepository>();
        var bids = Substitute.For<IBidRepository>();
        var auction = new Auction(1, "Gammal synt", DateTimeOffset.UtcNow.AddDays(1), 1);
        var myBid = new Bid(10, 100m, DateTimeOffset.UtcNow, 2, 1);
        bids.GetByBuyer(2).Returns(Task.FromResult(new List<Bid> { myBid }));
        auctions.GetById(1).Returns(Task.FromResult<Auction?>(auction));
        bids.GetByAuction(1).Returns(Task.FromResult(new List<Bid> { myBid }));

        IResult result = await BidEndpoints.GetMyBidsAsync(2, auctions, bids);

        var status = Assert.IsAssignableFrom<IStatusCodeHttpResult>(result);
        Assert.Equal(StatusCodes.Status200OK, status.StatusCode);
        var value = Assert.IsAssignableFrom<IValueHttpResult>(result).Value;
        var rows = Assert.IsAssignableFrom<IEnumerable<MyBidSummary>>(value);
        var row = Assert.Single(rows);
        Assert.Equal(1, row.AuctionId);
        Assert.Equal("Leading", row.Status);
    }
}