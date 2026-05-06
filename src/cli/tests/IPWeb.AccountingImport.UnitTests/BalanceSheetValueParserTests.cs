using IPWeb.AccountingImport.Cli.Accounting;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class BalanceSheetValueParserTests
{
    [Fact]
    public void Parse_percent_with_normalized_percent_header_does_not_multiply_by_100()
    {
        Assert.Equal(25, BalanceSheetValueParser.ParsePercent("25", multiplyBy100: false, 2));
        Assert.Equal(0.25m, BalanceSheetValueParser.ParsePercent("0.25", multiplyBy100: false, 2));
        Assert.Equal(0.07m, BalanceSheetValueParser.ParsePercent("7.0000000000000007E-2", multiplyBy100: false, 2));
    }

    [Fact]
    public void Parse_percent_with_legacy_non_percent_header_multiplies_by_100()
    {
        Assert.Equal(25, BalanceSheetValueParser.ParsePercent("0.25", multiplyBy100: true, 2));
    }
}
