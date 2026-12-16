using SimpleAuctions.Models;
using SimpleAuctions.Rules;

namespace SimpleAuctions.UnitTests.Rules;

// Regler M2–M6 i docs/rules.md: "Auktioner jag budat på".
public class MyBidsTests
{
    private const int Me = 2;
    private const int Other = 3;
    private static readonly DateTimeOffset Now = new(2026, 12, 16, 12, 0, 0, TimeSpan.Zero);

    private static Auction Active(int id) => new(id, $"Auktion {id}", Now.AddHours(id), 1);
    private static Auction Ended(int id) => new(id, $"Auktion {id}", Now.AddHours(-id), 1);
    private static Bid BidBy(int buyerId, int auctionId, decimal amount) =>
        new(0, amount, Now.AddHours(-10), buyerId, auctionId);

    // M2, M3: flera bud på samma auktion blir en rad med mitt högsta bud.
    [Fact]
    public void Summarize_ReturnsOneRowPerAuction_WithMyHighestBid()
    {
        var bids = new[] { BidBy(Me, 1, 100m), BidBy(Me, 1, 150m) };

        var result = MyBids.Summarize(Me, [Active(1)], bids, Now);

        var row = Assert.Single(result);
        Assert.Equal(150m, row.MyHighestBid);
    }

    // M2: auktioner där jag inte budat ska inte vara med.
    [Fact]
    public void Summarize_ExcludesAuctionsWithoutMyBids()
    {
        var bids = new[] { BidBy(Me, 1, 100m), BidBy(Other, 2, 100m) };

        var result = MyBids.Summarize(Me, [Active(1), Active(2)], bids, Now);

        var row = Assert.Single(result);
        Assert.Equal(1, row.AuctionId);
    }
    // M2: Om bara andra har budat ska min lista vara tom.
    [Fact]
    public void Summarize_ReturnsEmpty_WhenOnlyOtherHasBids()
    {
        // Arrange: en aktiv auktion där bara någon annan har budat
        var bids = new[] { BidBy(Other, 1, 100m) };

        // Act
        var result = MyBids.Summarize(Me, [Active(1)], bids, Now);

        // Assert
        Assert.Empty(result);
    }
    // M4: de fyra statusvärdena.
    [Fact]
    public void Summarize_IsLeading_WhenActiveAndMyBidIsHighest()
    {
        var bids = new[] { BidBy(Other, 1, 100m), BidBy(Me, 1, 150m) };

        var row = Assert.Single(MyBids.Summarize(Me, [Active(1)], bids, Now));

        Assert.Equal("Leading", row.Status);
    }


    [Fact]
    public void Summarize_IsOutbid_WhenActiveAndOtherBidIsHigher()
    {
        var bids = new[] { BidBy(Me, 1, 100m), BidBy(Other, 1, 150m) };

        var row = Assert.Single(MyBids.Summarize(Me, [Active(1)], bids, Now));

        Assert.Equal("Outbid", row.Status);
        Assert.Equal(150m, row.HighestBid);
    }

    [Fact]
    public void Summarize_IsWon_WhenEndedAndMyBidIsHighest()
    {
        var bids = new[] { BidBy(Other, 1, 100m), BidBy(Me, 1, 150m) };

        var row = Assert.Single(MyBids.Summarize(Me, [Ended(1)], bids, Now));

        Assert.Equal("Won", row.Status);
    }

    [Fact]
    public void Summarize_IsLost_WhenEndedAndOtherBidIsHigher()
    {
        var bids = new[] { BidBy(Me, 1, 100m), BidBy(Other, 1, 150m) };

        var row = Assert.Single(MyBids.Summarize(Me, [Ended(1)], bids, Now));

        Assert.Equal("Lost", row.Status);
    }

    // M5: gränsvärde – sluttid exakt nu räknas som avslutad.
    [Fact]
    public void Summarize_CountsAuctionAsEnded_WhenEndTimeEqualsNow()
    {
        var auction = new Auction(1, "Slutar nu", Now, 1);
        var bids = new[] { BidBy(Me, 1, 100m) };

        var row = Assert.Single(MyBids.Summarize(Me, [auction], bids, Now));

        Assert.True(row.Ended);
        Assert.Equal("Won", row.Status);
    }

    // M6: den som slutar först ska stå överst.
    [Fact]
    public void Summarize_SortsBySoonestEndTimeFirst()
    {
        var bids = new[] { BidBy(Me, 3, 100m), BidBy(Me, 1, 100m) };

        var result = MyBids.Summarize(Me, [Active(3), Active(1)], bids, Now);

        Assert.Equal([1, 3], result.Select(row => row.AuctionId));
    }
}
