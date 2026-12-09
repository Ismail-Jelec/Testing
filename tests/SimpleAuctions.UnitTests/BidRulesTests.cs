using SimpleAuctions.Rules;
namespace SimpleAuctions.UnitTests;

public class BudRulesTests
{
    [Fact]
    public void Validate_TreDecimaler_GerFel()
    {
        Assert.NotNull(BidRules.Validate(10.555m));
    }
}