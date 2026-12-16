using MySqlConnector;

namespace SimpleAuctions.IntegrationTests;

// Skapar en separat testdatabas från Database/script.sql och återställer den till känd testdata.
// Anslutning tas från miljövariabeln TEST_DB_CONNECTION, annars lokal Docker-MySQL (root/root).
public class TestDatabaseFixture : IAsyncLifetime
{
    public string ConnectionString { get; } =
        Environment.GetEnvironmentVariable("TEST_DB_CONNECTION")
        ?? "Server=localhost;Port=3306;Database=simple_auctions_test;User ID=root;Password=root;";

    public async Task InitializeAsync()
    {
        var builder = new MySqlConnectionStringBuilder(ConnectionString);
        string database = builder.Database;
        // Skydd: testerna tömmer tabeller, så de får aldrig köras mot utvecklings- eller produktionsdatabasen.
        if (!database.EndsWith("_test"))
            throw new InvalidOperationException($"Test database name must end with _test (was '{database}').");

        // Skriptets egna CREATE DATABASE/USE-rader byts mot testdatabasen, så att bara tabellerna återanvänds.
        var tableStatements = (await File.ReadAllLinesAsync(FindScript()))
            .Where(line => !line.TrimStart().StartsWith("CREATE DATABASE", StringComparison.OrdinalIgnoreCase)
                        && !line.TrimStart().StartsWith("USE ", StringComparison.OrdinalIgnoreCase));
        string script = $"CREATE DATABASE IF NOT EXISTS `{database}`;\nUSE `{database}`;\n" + string.Join('\n', tableStatements);
        builder.Database = "";
        await using var connection = new MySqlConnection(builder.ConnectionString);
        await connection.OpenAsync();
        await using var command = new MySqlCommand(script, connection);
        await command.ExecuteNonQueryAsync();
    }

    public Task DisposeAsync() => Task.CompletedTask;

    // Tömmer alla tabeller och lägger in en känd säljare (id 1) och köpare (id 2).
    public async Task ResetAsync()
    {
        await using var connection = new MySqlConnection(ConnectionString);
        await connection.OpenAsync();
        await using var command = new MySqlCommand("""
            SET FOREIGN_KEY_CHECKS = 0;
            TRUNCATE TABLE auction_cancellations;
            TRUNCATE TABLE admins;
            TRUNCATE TABLE bids;
            TRUNCATE TABLE auctions;
            TRUNCATE TABLE users;
            SET FOREIGN_KEY_CHECKS = 1;
            INSERT INTO users (id, email, password_hash) VALUES
                (1, 'seller@test.se', 'not-a-real-hash'),
                (2, 'buyer@test.se', 'not-a-real-hash');
            """, connection);
        await command.ExecuteNonQueryAsync();
    }

    private static string FindScript()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null)
        {
            string candidate = Path.Combine(directory.FullName, "Database", "script.sql");
            if (File.Exists(candidate)) return candidate;
            directory = directory.Parent;
        }
        throw new FileNotFoundException("Could not find Database/script.sql.");
    }
}

[CollectionDefinition("Database")]
public class DatabaseCollection : ICollectionFixture<TestDatabaseFixture>;
