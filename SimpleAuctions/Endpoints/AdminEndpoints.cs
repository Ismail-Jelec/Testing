using SimpleAuctions.Repositories;

namespace SimpleAuctions.Endpoints;

public static class AdminEndpoints
{
    // Regel R6: admin avbryter en pågående auktion.
    // Utbruten till en namngiven metod så att den kan enhetstestas med mockade repositories.
    public static Task<IResult> CancelAuctionAsync(int id, int? userId, IAuctionRepository auctions,
        ICancellationRepository cancellations, DateTimeOffset now)
    {
        return Task.FromResult(Results.Ok());
    }
}