using IPWeb.AccountingImport.Cli.Accounting;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class TuitionsFeesIncomeValueParserTests
{
    [Fact]
    public void Parse_percent_with_normalized_percent_header_does_not_multiply_by_100()
    {
        Assert.Equal(25, TuitionsFeesIncomeValueParser.ParsePercent("25", multiplyBy100: false, 2));
        Assert.Equal(0.25m, TuitionsFeesIncomeValueParser.ParsePercent("0.25", multiplyBy100: false, 2));
    }

    [Fact]
    public void Parse_percent_with_legacy_non_percent_header_multiplies_by_100()
    {
        Assert.Equal(25, TuitionsFeesIncomeValueParser.ParsePercent("0.25", multiplyBy100: true, 2));
    }

    [Fact]
    public void Parse_percent_rejects_invalid_value()
    {
        var exception = Assert.Throws<AccountingImportException>(() =>
            TuitionsFeesIncomeValueParser.ParsePercent("not-percent", multiplyBy100: false, 2));

        Assert.Contains(exception.Issues, issue => issue.Code == "InvalidPercent");
    }
}
