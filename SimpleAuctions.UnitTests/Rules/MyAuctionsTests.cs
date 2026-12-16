using SimpleAuctions.Models;
using SimpleAuctions.Rules;

namespace SimpleAuctions.UnitTests.Rules;

// Regler S2–S6 i docs/rules.md: sammanställer användarens egna auktioner.
public class MyAuctionsTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 16, 12, 0, 0, TimeSpan.Zero);

    private static Auction AuctionEnding(int id, int sellerId, DateTimeOffset endTime) =>
        new(id, $"Auktion {id}", endTime, sellerId);

    private static Bid BidOn(int auctionId, int buyerId, decimal amount) =>
        new(auctionId * 100 + buyerId, amount, Now.AddHours(-1), buyerId, auctionId);

    // S2: bara auktioner där användaren är säljare.
    [Fact]
    public void Summarize_ReturnsOnlyAuctionsWhereUserIsSeller()
    {
        var auctions = new[] { AuctionEnding(1, 1, Now.AddDays(1)), AuctionEnding(2, 2, Now.AddDays(1)) };

        var rows = MyAuctions.Summarize(1, auctions, [], Now);

        var row = Assert.Single(rows);
        Assert.Equal(1, row.AuctionId);
    }

    // S2 + S3: en auktion utan bud visas, med 0 bud och utan högsta bud och vinnare.
    [Fact]
    public void Summarize_IncludesAuctionWithoutBids()
    {
        var auctions = new[] { AuctionEnding(1, 1, Now.AddDays(-1)) };

        var row = Assert.Single(MyAuctions.Summarize(1, auctions, [], Now));

        Assert.True(row.Ended);
        Assert.Equal(0, row.BidCount);
        Assert.Null(row.HighestBid);
        Assert.Null(row.WinnerId);
    }

    // S3 + S5: avslutad auktion med bud har en vinnare.
    [Fact]
    public void Summarize_SetsWinner_WhenAuctionHasEndedWithBids()
    {
        var auctions = new[] { AuctionEnding(1, 1, Now.AddDays(-1)) };
        var bids = new[] { BidOn(1, 2, 100), BidOn(1, 3, 150) };

        var row = Assert.Single(MyAuctions.Summarize(1, auctions, bids, Now));

        Assert.True(row.Ended);
        Assert.Equal(2, row.BidCount);
        Assert.Equal(150, row.HighestBid);
        Assert.Equal(3, row.WinnerId);
    }

    // S3: pågående auktion har ingen vinnare än.
    [Fact]
    public void Summarize_HasNoWinner_WhenAuctionIsOngoing()
    {
        var auctions = new[] { AuctionEnding(1, 1, Now.AddDays(1)) };
        var bids = new[] { BidOn(1, 2, 100) };

        var row = Assert.Single(MyAuctions.Summarize(1, auctions, bids, Now));

        Assert.False(row.Ended);
        Assert.Equal(100, row.HighestBid);
        Assert.Null(row.WinnerId);
    }

    // S4: gränsvärdet, exakt vid sluttiden räknas som avslutad.
    [Fact]
    public void Summarize_MarksAuctionAsEnded_ExactlyAtEndTime()
    {
        var auctions = new[] { AuctionEnding(1, 1, Now) };

        var row = Assert.Single(MyAuctions.Summarize(1, auctions, [], Now));

        Assert.True(row.Ended);
    }

    // S6: den som slutar först ligger överst.
    [Fact]
    public void Summarize_SortsByEndTime()
    {
        var auctions = new[] { AuctionEnding(1, 1, Now.AddDays(2)), AuctionEnding(2, 1, Now.AddDays(1)) };

        var rows = MyAuctions.Summarize(1, auctions, [], Now);

        Assert.Equal(new[] { 2, 1 }, rows.Select(row => row.AuctionId));
    }
}
