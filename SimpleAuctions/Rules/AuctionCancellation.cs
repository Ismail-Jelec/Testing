using SimpleAuctions.Models;

namespace SimpleAuctions.Rules;

public static class AuctionCancellation
{
        public static string? Validate(bool isAdmin, Auction auction, DateTimeOffset now)
    {
        if (!isAdmin)
            return "Only admins can cancel auctions.";

        if (auction.EndTime <= now)
            return "Auction has already ended.";

        return null;
    }
}