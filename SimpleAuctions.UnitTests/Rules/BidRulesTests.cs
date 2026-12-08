using SimpleAuctions.Rules;

namespace SimpleAuctions.UnitTests.Rules;

// Första testerna mot startprojektets befintliga budregel.
// Nya regler (högre än högsta bud, minsta höjning m.m.) läggs till med TDD:
// skriv ett test som misslyckas först, implementera sedan regeln i BidRules.
public class BidRulesTests
{
    [Theory]
    [InlineData(100)]
    [InlineData(100.5)]
    [InlineData(100.55)]
    public void Validate_ReturnsNull_WhenAmountHasAtMostTwoDecimals(decimal amount)
    {
        string? error = BidRules.Validate(amount);

        Assert.Null(error);
    }

    [Theory]
    [InlineData(100.555)]
    [InlineData(0.001)]
    public void Validate_ReturnsError_WhenAmountHasMoreThanTwoDecimals(decimal amount)
    {
        string? error = BidRules.Validate(amount);

        Assert.NotNull(error);
    }
}
