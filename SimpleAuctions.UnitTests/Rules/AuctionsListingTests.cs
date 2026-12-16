using SimpleAuctions.Models;
using SimpleAuctions.Rules;

namespace SimpleAuctions.UnitTests.Rules;

public class AuctionListingTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 14, 12, 0, 0, TimeSpan.Zero);

    [Fact]
    public void ActiveSorted_RemovesEndedAuctions()
    {
        var ended = new Auction(1, "Avslutad", Now.AddHours(-1), 1);
        var active = new Auction(2, "Pågående", Now.AddHours(1), 1);
    
        var result = AuctionListing.ActiveSorted([ended, active], Now);

        Assert.Equal([active], result);
    }

    [Fact]
    public void ByStatus_Ended_ReturnsOnlyEndedAuctions_LatestEndedFirst()
    {
        var endedLongAgo = new Auction(1, "Slutade för länge sen", Now.AddDays(-5), 1);
        var active       = new Auction(2, "Pågående", Now.AddHours(1), 1);
        var endedRecently = new Auction(3, "Slutade nyss", Now.AddMinutes(-10), 1);

        var result = AuctionListing.ByStatus([endedLongAgo, active, endedRecently], "ended", Now);

        Assert.Equal([endedRecently, endedLongAgo], result);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("active")]
    public void ByStatus_ActiveOrMissing_ReturnsActiveSoonestFirst(string? status)
    {
        var ended  = new Auction(1, "Avslutad", Now.AddHours(-1), 1);
        var later  = new Auction(2, "Slutar sent", Now.AddDays(2), 1);
        var sooner = new Auction(3, "Slutar snart", Now.AddHours(1), 1);

        var result = AuctionListing.ByStatus([ended, later, sooner], status, Now);

        Assert.Equal([sooner, later], result);
    }

    [Fact]
    public void ByStatus_UnknownStatus_ReturnsNull()
    {
        var result = AuctionListing.ByStatus([], "banan", Now);

        Assert.Null(result);
    }

        [Fact]
    public void ActiveSorted_SortsBySoonestEndTimeFirst()
    {
        var later  = new Auction(1, "Slutar sent", Now.AddDays(2), 1);
        var sooner = new Auction(2, "Slutar snart", Now.AddHours(1), 1);

        var result = AuctionListing.ActiveSorted([later, sooner], Now);

        Assert.Equal([sooner, later], result);
    }
}