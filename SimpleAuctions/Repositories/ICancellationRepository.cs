namespace SimpleAuctions.Repositories;

// Regel A4 och R6: vem som är admin och vilka auktioner som är avbrutna.
// Ligger i egna tabeller (admins, auction_cancellations) så att users och auctions inte behöver ändras.
public interface ICancellationRepository
{
    Task<bool> IsAdmin(int userId);
    Task<bool> IsCancelled(int auctionId);
    Task Cancel(int auctionId, int adminId, DateTimeOffset cancelledAt);
}