using Microsoft.Extensions.Configuration;
using SimpleAuctions.Repositories;

namespace SimpleAuctions.IntegrationTests;

// Integrationstester: riktig AuctionRepository mot riktig MySQL-testdatabas.
// Databasen återställs före varje test (InitializeAsync körs per test).
[Collection("Database")]
public class AuctionRepositoryTests(TestDatabaseFixture database) : IAsyncLifetime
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
    public async Task Create_ThenGetById_ReturnsSavedAuction()
    {
        var endTime = new DateTimeOffset(2030, 1, 1, 12, 0, 0, TimeSpan.Zero);

        var created = await repository.Create("Gammal synt", endTime, sellerId: 1);
        var fetched = await repository.GetById(created.Id);

        Assert.NotNull(fetched);
        Assert.Equal(created, fetched);
    }

    [Fact]
    public async Task GetById_ReturnsNull_WhenAuctionDoesNotExist()
    {
        var fetched = await repository.GetById(999);

        Assert.Null(fetched);
    }
}
