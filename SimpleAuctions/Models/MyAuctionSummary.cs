namespace SimpleAuctions.Models;

// En rad i "mina auktioner" (regel S3).
public record MyAuctionSummary(
    int AuctionId,
    string Name,
    DateTimeOffset EndTime,
    bool Ended,
    int BidCount,
    decimal? HighestBid,
    int? WinnerId);
