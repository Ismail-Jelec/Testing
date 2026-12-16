using SimpleAuctions.Models;

namespace SimpleAuctions.Repositories;

public interface IBidRepository
{
    Task<List<Bid>> GetByAuction(int auctionId);
    Task<List<Bid>> GetByBuyer(int buyerId);
    Task<(Bid? Bid, string? Error, bool Found)> Create(int auctionId, decimal amount, int buyerId);
}