using SimpleAuctions.Rules;

namespace SimpleAuctions.UnitTests.Rules;

// Första testerna mot startprojektets befintliga budregel.
// Nya regler (högre än högsta bud, minsta höjning m.m.) läggs till med TDD:
// skriv ett test som misslyckas först, implementera sedan regeln i BidRules.
public class BidRulesTests
{
    [Theory]
    [InlineData(100)]
    [InlineData(100.5)]
    [InlineData(100.55)]
    public void Validate_ReturnsNull_WhenAmountHasAtMostTwoDecimals(decimal amount)
    {
        string? error = BidRules.Validate(amount);

        Assert.Null(error);
    }

    [Theory]
    [InlineData(100.555)]
    [InlineData(0.001)]
    public void Validate_ReturnsError_WhenAmountHasMoreThanTwoDecimals(decimal amount)
    {
        string? error = BidRules.Validate(amount);

        Assert.NotNull(error);
    }

    // Regel B2: ett bud måste vara högre än nuvarande högsta bud.
    [Theory]
    [InlineData(100, 100)]  // lika med högsta bud
    [InlineData(50, 100)]   // lägre än högsta bud
    public void Validate_ReturnsError_WhenAmountIsNotHigherThanHighestBid(decimal amount, decimal highestBid)
    {
        string? error = BidRules.Validate(amount, highestBid);

        Assert.NotNull(error);
    }

    [Fact]
    public void Validate_ReturnsNull_WhenAmountIsHigherThanHighestBid()
    {
        string? error = BidRules.Validate(101, highestBid: 100);

        Assert.Null(error);
    }

    [Fact]
    public void Validate_ReturnsNull_WhenAuctionHasNoBids()
    {
        string? error = BidRules.Validate(100, highestBid: null);

        Assert.Null(error);
    }

    // Regel B4: säljaren får inte buda på sin egen auktion.
    [Fact]
    public void Validate_ReturnsError_WhenBuyerIsSeller()
    {
        string? error = BidRules.Validate(100, highestBid: null, sellerId: 1, buyerId: 1);

        Assert.NotNull(error);
    }

    [Fact]
    public void Validate_ReturnsNull_WhenBuyerIsNotSeller()
    {
        string? error = BidRules.Validate(100, highestBid: null, sellerId: 1, buyerId: 2);

        Assert.Null(error);
    }

    // Regel B3: beloppet måste vara större än 0.
    [Theory]
    [InlineData(0)]
    [InlineData(-50)]
    public void Validate_ReturnsError_WhenAmountIsNotPositive(decimal amount)
    {
        string? error = BidRules.Validate(amount);

        Assert.NotNull(error);
    }

    // Regel B5 och B6: inga bud exakt vid eller efter sluttiden.
    private static readonly DateTimeOffset EndTime = new(2030, 1, 1, 12, 0, 0, TimeSpan.Zero);

    [Fact]
    public void Validate_ReturnsError_WhenBidArrivesExactlyAtEndTime()
    {
        string? error = BidRules.Validate(100, null, sellerId: 1, buyerId: 2, endTime: EndTime, now: EndTime);

        Assert.NotNull(error);
    }

    [Fact]
    public void Validate_ReturnsError_WhenAuctionHasEnded()
    {
        string? error = BidRules.Validate(100, null, sellerId: 1, buyerId: 2, endTime: EndTime, now: EndTime.AddMinutes(1));

        Assert.NotNull(error);
    }

    [Fact]
    public void Validate_ReturnsNull_WhenBidArrivesJustBeforeEndTime()
    {
        string? error = BidRules.Validate(100, null, sellerId: 1, buyerId: 2, endTime: EndTime, now: EndTime.AddSeconds(-1));

        Assert.Null(error);
    }
}
