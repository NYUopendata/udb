using IPWeb.AccountingImport.Cli.Accounting;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class WebAddressValueParserTests
{
    [Fact]
    public void Parse_year_rejects_missing_source_year()
    {
        var exception = Assert.Throws<AccountingImportException>(() => WebAddressValueParser.ParseYear("", 2));

        Assert.Contains(exception.Issues, issue => issue.Code == "MissingYear" && issue.Field == "Year");
    }

    [Fact]
    public void Parse_year_accepts_legacy_year_text()
    {
        Assert.Equal(113, WebAddressValueParser.ParseYear("113學年度", 2));
    }

    [Fact]
    public void Infer_data_source_returns_not_available_when_legacy_tokens_are_absent()
    {
        Assert.Equal("N/A", WebAddressValueParser.InferDataSource("會計國立財1-4.normalized.xlsx"));
    }
}
