using SimpleAuctions.Models;

namespace SimpleAuctions.Rules;

public static class AuctionListing
{
    public static List<Auction> ActiveSorted(IEnumerable<Auction> auctions, DateTimeOffset now)
    {
        return auctions
            .Where(auction => auction.EndTime > now)
            .OrderBy(auction => auction.EndTime)
            .ToList();
    }
}