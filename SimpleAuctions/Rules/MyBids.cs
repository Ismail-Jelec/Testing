using SimpleAuctions.Models;

namespace SimpleAuctions.Rules;

// Regler M2–M6 i docs/rules.md: sammanställer de auktioner en användare har budat på.
public static class MyBids
{
    public static List<MyBidSummary> Summarize(
        int userId, IEnumerable<Auction> auctions, IEnumerable<Bid> bids, DateTimeOffset now)
    {
        var bidsByAuction = bids.ToLookup(bid => bid.AuctionId);

        return auctions
            // M2: bara auktioner där användaren har minst ett bud.
            .Where(auction => bidsByAuction[auction.Id].Any(bid => bid.BuyerId == userId))
            .Select(auction =>
            {
                var auctionBids = bidsByAuction[auction.Id];
                decimal myHighest = auctionBids.Where(bid => bid.BuyerId == userId).Max(bid => bid.Amount);
                decimal highest = auctionBids.Max(bid => bid.Amount);

                // M5: avslutad när nu är lika med eller efter sluttiden.
                bool ended = now >= auction.EndTime;
                bool iAmHighest = myHighest == highest;

                // M4: fyra möjliga statusvärden.
                string status = (ended, iAmHighest) switch
                {
                    (false, true) => "Leading",
                    (false, false) => "Outbid",
                    (true, true) => "Won",
                    (true, false) => "Lost",
                };

                return new MyBidSummary(auction.Id, auction.Name, auction.EndTime,
                    ended, myHighest, highest, status);
            })
            // M6: den som slutar först överst.
            .OrderBy(summary => summary.EndTime)
            .ToList();
    }
}