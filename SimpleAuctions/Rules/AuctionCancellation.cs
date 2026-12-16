using SimpleAuctions.Models;

namespace SimpleAuctions.Rules;

public static class AuctionCancellation
{
    public static string? Validate(bool isAdmin, Auction auction, DateTimeOffset now)
    {
        return null;
    }
}