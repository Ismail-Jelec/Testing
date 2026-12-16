namespace SimpleAuctions.Rules;

public static class BidRules
{
    // Regel B3: positivt belopp med högst två decimaler.
    public static string? Validate(decimal amount)
    {
        if (amount <= 0)
            return "Amount must be greater than zero.";
        if (decimal.Round(amount, 2) != amount)
            return "Amount must have at most two decimal places.";
        return null;
    }

    // Regel B2: ett bud måste vara högre än nuvarande högsta bud.
    // highestBid är null när auktionen saknar bud.
    public static string? Validate(decimal amount, decimal? highestBid)
    {
        string? error = Validate(amount);
        if (error is not null)
            return error;

        if (highestBid is not null && amount <= highestBid)
            return "Bid must be higher than the current highest bid.";

        return null;
    }

    // Regel B2 + B4: högre än högsta bud, och säljaren får inte buda på sin egen auktion.
    public static string? Validate(decimal amount, decimal? highestBid, int sellerId, int buyerId)
    {
        if (buyerId == sellerId)
            return "Seller cannot bid on their own auction.";

        return Validate(amount, highestBid);
    }

    // Regel B5 + B6: inga bud exakt vid eller efter sluttiden. Kör därefter B2, B3 och B4.
    public static string? Validate(decimal amount, decimal? highestBid, int sellerId, int buyerId,
        DateTimeOffset endTime, DateTimeOffset now)
    {
        if (now >= endTime)
            return "Auction has ended.";

        return Validate(amount, highestBid, sellerId, buyerId);
    }
}
