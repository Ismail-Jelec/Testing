using MySqlConnector;

namespace SimpleAuctions.Repositories;

// Riktig databasåtkomst för regel A4 (admins) och R6 (auction_cancellations).
public class CancellationRepository(IConfiguration configuration) : ICancellationRepository
{
    private readonly string connectionString = configuration.GetConnectionString("AuctionDatabase")
        ?? throw new InvalidOperationException("Missing ConnectionStrings:AuctionDatabase.");

    public async Task<bool> IsAdmin(int userId)
    {
        await using var connection = new MySqlConnection(connectionString);
        await connection.OpenAsync();
        await using var command = new MySqlCommand(
            "SELECT COUNT(*) FROM admins WHERE user_id = @id;", connection);
        command.Parameters.AddWithValue("@id", userId);
        return Convert.ToInt32(await command.ExecuteScalarAsync()) > 0;
    }

    public async Task<bool> IsCancelled(int auctionId)
    {
        await using var connection = new MySqlConnection(connectionString);
        await connection.OpenAsync();
        await using var command = new MySqlCommand(
            "SELECT COUNT(*) FROM auction_cancellations WHERE auction_id = @id;", connection);
        command.Parameters.AddWithValue("@id", auctionId);
        return Convert.ToInt32(await command.ExecuteScalarAsync()) > 0;
    }

    public async Task Cancel(int auctionId, int adminId, DateTimeOffset cancelledAt)
    {
        await using var connection = new MySqlConnection(connectionString);
        await connection.OpenAsync();
        await using var command = new MySqlCommand("""
            INSERT INTO auction_cancellations (auction_id, cancelled_at, cancelled_by)
            VALUES (@auction, @at, @admin);
            """, connection);
        command.Parameters.AddWithValue("@auction", auctionId);
        command.Parameters.AddWithValue("@at", cancelledAt.UtcDateTime);
        command.Parameters.AddWithValue("@admin", adminId);
        await command.ExecuteNonQueryAsync();
    }
}