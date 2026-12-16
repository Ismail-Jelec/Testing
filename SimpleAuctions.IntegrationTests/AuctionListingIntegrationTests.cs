using Microsoft.Extensions.Configuration;
using SimpleAuctions.Repositories;
using SimpleAuctions.Rules;

namespace SimpleAuctions.IntegrationTests;

[Collection("Database")]
public class AuctionListingIntegrationTests(TestDatabaseFixture database) : IAsyncLifetime
{
    private readonly AuctionRepository repository = new(new ConfigurationBuilder()
        .AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["ConnectionStrings:AuctionDatabase"] = database.ConnectionString
        })
        .Build());

    public Task InitializeAsync() => database.ResetAsync();
    public Task DisposeAsync() => Task.CompletedTask;

    [Fact]
    public async Task ActiveSorted_FromDatabase_ReturnsOnlyActiveAuctionsSoonestFirst()
    {
        var now = DateTimeOffset.UtcNow;
        var ended  = await repository.Create("Avslutad", now.AddDays(-1), sellerId: 1);
        var later  = await repository.Create("Slutar sent", now.AddDays(5), sellerId: 1);
        var sooner = await repository.Create("Slutar snart", now.AddHours(2), sellerId: 1);

        var result = AuctionListing.ActiveSorted(await repository.GetAll(), now);

        Assert.Equal([sooner.Id, later.Id], result.Select(auction => auction.Id));
        Assert.DoesNotContain(result, auction => auction.Id == ended.Id);
    }

    [Fact]
    public async Task Create_WithCategory_IsSavedAndReadBack()
    {
        var created = await repository.Create("Telefon", DateTimeOffset.UtcNow.AddDays(1), sellerId: 1, category: "Elektronik");
        var fetched = await repository.GetById(created.Id);
        Assert.Equal("Elektronik", fetched!.Category);
    }

    [Fact]
    public async Task Create_WithDescriptionAndStartPrice_IsSavedAndReadBack()
    {
        var created = await repository.Create("Cykel", DateTimeOffset.UtcNow.AddDays(1), sellerId: 1,
            description: "Röd, nästan ny", startPrice: 500m);
        var fetched = await repository.GetById(created.Id);
        Assert.Equal("Röd, nästan ny", fetched!.Description);
        Assert.Equal(500m, fetched.StartPrice);
    }
}