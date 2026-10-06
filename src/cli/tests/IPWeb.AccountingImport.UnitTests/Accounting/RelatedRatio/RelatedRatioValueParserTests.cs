using IPWeb.AccountingImport.Cli.Accounting;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class RelatedRatioValueParserTests
{
    [Fact]
    public void Parse_percent_with_normal_header_does_not_multiply_by_100()
    {
        Assert.Equal(25, RelatedRatioValueParser.ParsePercent("25", multiplyBy100: false, 2));
        Assert.Equal(0.25m, RelatedRatioValueParser.ParsePercent("0.25", multiplyBy100: false, 2));
    }

    [Fact]
    public void Parse_percent_with_legacy_100_header_multiplies_by_100()
    {
        Assert.Equal(25, RelatedRatioValueParser.ParsePercent("0.25", multiplyBy100: true, 2));
    }

    [Fact]
    public void Parse_percent_rejects_invalid_value()
    {
        var exception = Assert.Throws<AccountingImportException>(() =>
            RelatedRatioValueParser.ParsePercent("not-percent", multiplyBy100: false, 2));

        Assert.Contains(exception.Issues, issue => issue.Code == "InvalidPercent");
    }
}
