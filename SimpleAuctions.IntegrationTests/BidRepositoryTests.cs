using Microsoft.Extensions.Configuration;
using SimpleAuctions.Repositories;

namespace SimpleAuctions.IntegrationTests;

// Integrationstester: riktig BidRepository mot riktig MySQL-testdatabas.
// Säljare har id 1 och köpare id 2 (se TestDatabaseFixture.ResetAsync).
[Collection("Database")]
public class BidRepositoryTests(TestDatabaseFixture database) : IAsyncLifetime
{
    private readonly IConfiguration configuration = new ConfigurationBuilder()
        .AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["ConnectionStrings:AuctionDatabase"] = database.ConnectionString
        })
        .Build();

    private static readonly DateTimeOffset FutureEndTime = new(2030, 1, 1, 12, 0, 0, TimeSpan.Zero);

    public Task InitializeAsync() => database.ResetAsync();
    public Task DisposeAsync() => Task.CompletedTask;

    // Regel B2 i API:et: ett lägre bud än högsta bud ska nekas och inte sparas.
    [Fact]
    public async Task Create_ReturnsError_WhenAmountIsNotHigherThanHighestBid()
    {
        var auction = await new AuctionRepository(configuration).Create("Gammal synt", FutureEndTime, sellerId: 1);
        var bids = new BidRepository(configuration);
        await bids.Create(auction.Id, 100, buyerId: 2);

        var result = await bids.Create(auction.Id, 50, buyerId: 2);

        Assert.True(result.Found);
        Assert.NotNull(result.Error);
        Assert.Null(result.Bid);
        Assert.Single(await bids.GetByAuction(auction.Id));
    }

    [Fact]
    public async Task Create_SavesBid_WhenAmountIsHigherThanHighestBid()
    {
        var auction = await new AuctionRepository(configuration).Create("Gammal synt", FutureEndTime, sellerId: 1);
        var bids = new BidRepository(configuration);
        await bids.Create(auction.Id, 100, buyerId: 2);

        var result = await bids.Create(auction.Id, 150, buyerId: 2);

        Assert.Null(result.Error);
        Assert.NotNull(result.Bid);
        Assert.Equal(2, (await bids.GetByAuction(auction.Id)).Count);
    }

    // Regel B4 i API:et: säljaren (id 1) får inte buda på sin egen auktion.
    [Fact]
    public async Task Create_ReturnsError_WhenBuyerIsSeller()
    {
        var auction = await new AuctionRepository(configuration).Create("Gammal synt", FutureEndTime, sellerId: 1);
        var bids = new BidRepository(configuration);

        var result = await bids.Create(auction.Id, 100, buyerId: 1);

        Assert.True(result.Found);
        Assert.NotNull(result.Error);
        Assert.Empty(await bids.GetByAuction(auction.Id));
    }

    // Regel B6 i API:et: bud på en avslutad auktion nekas och sparas inte.
    [Fact]
    public async Task Create_ReturnsError_WhenAuctionHasEnded()
    {
        var pastEndTime = new DateTimeOffset(2020, 1, 1, 12, 0, 0, TimeSpan.Zero);
        var auction = await new AuctionRepository(configuration).Create("Avslutad auktion", pastEndTime, sellerId: 1);
        var bids = new BidRepository(configuration);

        var result = await bids.Create(auction.Id, 100, buyerId: 2);

        Assert.True(result.Found);
        Assert.NotNull(result.Error);
        Assert.Empty(await bids.GetByAuction(auction.Id));
    
    // M1: GetByBuyer hämtar bara den angivna köparens bud, från rätt auktion.
    [Fact]
    public async Task GetByBuyer_ReturnsOnlyThatBuyersBids()
    {
        var auctions = new AuctionRepository(configuration);
        var auctionA = await auctions.Create("Auktion A", FutureEndTime, sellerId: 1);
        var auctionB = await auctions.Create("Auktion B", FutureEndTime, sellerId: 2);
        var bids = new BidRepository(configuration);
        await bids.Create(auctionA.Id, 100, buyerId: 2);
        await bids.Create(auctionA.Id, 150, buyerId: 2);
        await bids.Create(auctionB.Id, 200, buyerId: 1);

        var result = await bids.GetByBuyer(2);

        Assert.Equal(2, result.Count);
        Assert.All(result, bid => Assert.Equal(2, bid.BuyerId));
        Assert.All(result, bid => Assert.Equal(auctionA.Id, bid.AuctionId));
    }

    // M1: en köpare utan bud får en tom lista.
    [Fact]
    public async Task GetByBuyer_ReturnsEmpty_WhenBuyerHasNoBids()
    {
        var result = await new BidRepository(configuration).GetByBuyer(2);

        Assert.Empty(result);
    }
   }
}
