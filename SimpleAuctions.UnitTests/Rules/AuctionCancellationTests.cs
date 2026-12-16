using SimpleAuctions.Models;
using SimpleAuctions.Rules;

namespace SimpleAuctions.UnitTests.Rules;

// Regel R6 / A3: endast admin får avbryta en pågående auktion.
public class AuctionCancellationTests
{
    private static readonly DateTimeOffset Now = new(2030, 1, 1, 12, 0, 0, TimeSpan.Zero);

    [Fact]
    public void Validate_ReturnsError_WhenUserIsNotAdmin()
    {
        var auction = new Auction(1, "Testsak", Now.AddDays(1), SellerId: 2);

        string? error = AuctionCancellation.Validate(isAdmin: false, auction, Now);

        Assert.NotNull(error);
    }

    [Fact]
    public void Validate_ReturnsError_WhenAuctionHasEnded()
    {
        var auction = new Auction(1, "Testsak", Now.AddDays(-1), SellerId: 2);

        string? error = AuctionCancellation.Validate(isAdmin: true, auction, Now);

        Assert.NotNull(error);
    }

    // Gränsvärde: sluttid exakt nu räknas som avslutad (samma gräns som AuctionListing).
    // Tillagt efter avsiktlig feländring som visade att <= → < inte upptäcktes.
    [Fact]
    public void Validate_ReturnsError_WhenAuctionEndsExactlyNow()
    {
        var auction = new Auction(1, "Testsak", Now, SellerId: 2);

        string? error = AuctionCancellation.Validate(isAdmin: true, auction, Now);

        Assert.NotNull(error);
    }
}