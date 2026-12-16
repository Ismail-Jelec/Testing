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

    // Väljer auktioner utifrån ?status= i URL:en.
    // null eller "active": pågående, den som slutar först först.
    // "ended": avslutade, den som slutade senast först.
    // Okänd status: null, så att endpointen kan svara 400.
    public static List<Auction>? ByStatus(IEnumerable<Auction> auctions, string? status, DateTimeOffset now)
    {
        return status switch
        {
            null or "active" => ActiveSorted(auctions, now),
            "ended" => auctions
                .Where(auction => auction.EndTime <= now)
                .OrderByDescending(auction => auction.EndTime)
                .ToList(),
            _ => null,
        };
    }

    public static List<Auction> ByCategory(IEnumerable<Auction> auctions, string? category)
    {
        if (string.IsNullOrWhiteSpace(category))
            return auctions.ToList();

        return auctions
            .Where(auction => string.Equals(auction.Category, category, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }
}