using Xunit;

public class InvoiceRulesTests
{
    [Theory]
    [InlineData(100, true)]
    [InlineData(0, false)]
    [InlineData(-1, false)]
    public void Checks_amount(int amount, bool expected)
    {
        Assert.Equal(expected, InvoiceRules.IsValidAmount(amount));
    }
}