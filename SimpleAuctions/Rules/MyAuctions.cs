using SimpleAuctions.Models;

namespace SimpleAuctions.Rules;

// Regler S2–S6 i docs/rules.md: sammanställer de auktioner en användare säljer.
public static class MyAuctions
{
    public static List<MyAuctionSummary> Summarize(
        int userId, IEnumerable<Auction> auctions, IEnumerable<Bid> bids, DateTimeOffset now)
    {
        var bidsByAuction = bids.ToLookup(bid => bid.AuctionId);

        return auctions
            // S2: bara auktioner där användaren är säljare, med eller utan bud.
            .Where(auction => auction.SellerId == userId)
            .Select(auction =>
            {
                var auctionBids = bidsByAuction[auction.Id].ToList();
                // S5: vinnaren är köparen med högsta budet.
                var highest = auctionBids.OrderByDescending(bid => bid.Amount).FirstOrDefault();

                // S4: avslutad när nu är lika med eller efter sluttiden.
                bool ended = now >= auction.EndTime;

                return new MyAuctionSummary(auction.Id, auction.Name, auction.EndTime, ended,
                    auctionBids.Count, highest?.Amount, ended ? highest?.BuyerId : null);
            })
            // S6: den som slutar först överst.
            .OrderBy(summary => summary.EndTime)
            .ToList();
    }
}
