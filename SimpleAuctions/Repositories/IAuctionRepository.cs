using SimpleAuctions.Models;

namespace SimpleAuctions.Repositories;

public interface IAuctionRepository
{
    Task<List<Auction>> GetAll();
    Task<Auction?> GetById(int id);
    Task<List<Auction>> GetBySeller(int sellerId);
    Task<Auction> Create(string name, DateTimeOffset endTime, int sellerId, string category = "Övrigt",
        string description = "", decimal startPrice = 0);
}
