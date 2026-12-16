using MySqlConnector;
using SimpleAuctions.Models;

namespace SimpleAuctions.Repositories;

public class AuctionRepository(IConfiguration configuration) : IAuctionRepository
{
    private readonly string connectionString = configuration.GetConnectionString("AuctionDatabase")
        ?? throw new InvalidOperationException("Missing ConnectionStrings:AuctionDatabase.");

    public async Task<List<Auction>> GetAll()
    {
        await using var connection = new MySqlConnection(connectionString);
        await connection.OpenAsync();
        await using var command = new MySqlCommand(
            "SELECT id, name, end_time, seller_id, category, description, start_price FROM auctions ORDER BY id;", connection);
        await using var reader = await command.ExecuteReaderAsync();
        List<Auction> auctions = [];
        while (await reader.ReadAsync())
            auctions.Add(ReadAuction(reader));
        return auctions;
    }

    public async Task<Auction?> GetById(int id)
    {
        await using var connection = new MySqlConnection(connectionString);
        await connection.OpenAsync();
        await using var command = new MySqlCommand(
            "SELECT id, name, end_time, seller_id, category, description, start_price FROM auctions WHERE id = @id;", connection);
        command.Parameters.AddWithValue("@id", id);
        await using var reader = await command.ExecuteReaderAsync();
        return await reader.ReadAsync() ? ReadAuction(reader) : null;
    }

    // Regel S2: alla auktioner där användaren är säljare, även avslutade.
    public async Task<List<Auction>> GetBySeller(int sellerId)
    {
        await using var connection = new MySqlConnection(connectionString);
        await connection.OpenAsync();
        await using var command = new MySqlCommand(
            "SELECT id, name, end_time, seller_id, category, description, start_price FROM auctions WHERE seller_id = @seller ORDER BY id;", connection);
        command.Parameters.AddWithValue("@seller", sellerId);
        await using var reader = await command.ExecuteReaderAsync();
        List<Auction> auctions = [];
        while (await reader.ReadAsync())
            auctions.Add(ReadAuction(reader));
        return auctions;
    }

    public async Task<Auction> Create(string name, DateTimeOffset endTime, int sellerId, string category = "Övrigt",
        string description = "", decimal startPrice = 0)
    {
        await using var connection = new MySqlConnection(connectionString);
        await connection.OpenAsync();
        await using var command = new MySqlCommand("""
            INSERT INTO auctions (name, end_time, seller_id, category, description, start_price)
            VALUES (@name, @end, @seller, @category, @description, @startPrice);
            """, connection);
        command.Parameters.AddWithValue("@name", name);
        command.Parameters.AddWithValue("@end", endTime.UtcDateTime);
        command.Parameters.AddWithValue("@seller", sellerId);
        command.Parameters.AddWithValue("@category", category);
        command.Parameters.AddWithValue("@description", description);
        command.Parameters.AddWithValue("@startPrice", startPrice);
        await command.ExecuteNonQueryAsync();
        return new Auction(checked((int)command.LastInsertedId), name, endTime.ToUniversalTime(), sellerId, category,
            description, startPrice);
    }

    private static Auction ReadAuction(MySqlDataReader reader) => new(
        reader.GetInt32("id"), reader.GetString("name"),
        new DateTimeOffset(DateTime.SpecifyKind(reader.GetDateTime("end_time"), DateTimeKind.Utc)),
        reader.GetInt32("seller_id"), reader.GetString("category"),
        reader.GetString("description"), reader.GetDecimal("start_price"));
}
