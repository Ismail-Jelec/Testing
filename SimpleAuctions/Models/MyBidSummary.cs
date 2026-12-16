namespace SimpleAuctions.Models;

// En rad i "auktioner jag budat på" (regel M3).
public record MyBidSummary(
    int AuctionId,
    string Name,
    DateTimeOffset EndTime,
    bool Ended,
    decimal MyHighestBid,
    decimal HighestBid,
    string Status);