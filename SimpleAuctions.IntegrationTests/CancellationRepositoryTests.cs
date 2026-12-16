using Microsoft.Extensions.Configuration;
using MySqlConnector;
using SimpleAuctions.Repositories;

namespace SimpleAuctions.IntegrationTests;

// Integrationstester: riktig CancellationRepository mot riktig MySQL-testdatabas (regel A4 och R6).
// Databasen återställs före varje test.
[Collection("Database")]
public class CancellationRepositoryTests(TestDatabaseFixture database) : IAsyncLifetime
{
    private readonly IConfiguration configuration = new ConfigurationBuilder()
        .AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["ConnectionStrings:AuctionDatabase"] = database.ConnectionString
        })
        .Build();

    private CancellationRepository Cancellations => new(configuration);
    private AuctionRepository Auctions => new(configuration);

    public Task InitializeAsync() => database.ResetAsync();
    public Task DisposeAsync() => Task.CompletedTask;

    // Regel A4: admin skapas med SQL, det finns inget API för det.
    private async Task MakeAdmin(int userId)
    {
        await using var connection = new MySqlConnection(database.ConnectionString);
        await connection.OpenAsync();
        await using var command = new MySqlCommand("INSERT INTO admins (user_id) VALUES (@id);", connection);
        command.Parameters.AddWithValue("@id", userId);
        await command.ExecuteNonQueryAsync();
    }

    [Fact]
    public async Task IsAdmin_ReturnsTrueOnlyForUsersInAdminsTable()
    {
        await MakeAdmin(1);

        Assert.True(await Cancellations.IsAdmin(1));
        Assert.False(await Cancellations.IsAdmin(2));
    }

    [Fact]
    public async Task Cancel_ThenIsCancelled_ReturnsTrueOnlyForThatAuction()
    {
        var endTime = new DateTimeOffset(2030, 1, 1, 12, 0, 0, TimeSpan.Zero);
        var toCancel = await Auctions.Create("Avbryts", endTime, sellerId: 1);
        var other = await Auctions.Create("Pågår", endTime, sellerId: 1);
        await MakeAdmin(2);

        await Cancellations.Cancel(toCancel.Id, adminId: 2, endTime.AddDays(-1));

        Assert.True(await Cancellations.IsCancelled(toCancel.Id));
        Assert.False(await Cancellations.IsCancelled(other.Id));
    }
}