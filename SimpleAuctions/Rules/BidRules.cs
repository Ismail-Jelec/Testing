namespace SimpleAuctions.Rules;

public static class BidRules
{
    public static string? Validate(decimal amount)
    {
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
}
