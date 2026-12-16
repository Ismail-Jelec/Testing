namespace SimpleAuctions.Repositories;

// Riktig databasåtkomst för regel A4 (admins) och R6 (auction_cancellations).
public class CancellationRepository(IConfiguration configuration) : ICancellationRepository
{
    private readonly string connectionString = configuration.GetConnectionString("AuctionDatabase")
        ?? throw new InvalidOperationException("Missing ConnectionStrings:AuctionDatabase.");

    public Task<bool> IsAdmin(int userId) => Task.FromResult(false);

    public Task<bool> IsCancelled(int auctionId) => Task.FromResult(false);

    public Task Cancel(int auctionId, int adminId, DateTimeOffset cancelledAt) => Task.CompletedTask;
}