using IPWeb.AccountingImport.Cli.Accounting;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class WebAddressValueParserTests
{
    [Fact]
    public void Parse_optional_year_returns_null_for_missing_source_year()
    {
        Assert.Null(WebAddressValueParser.ParseOptionalYear(null, 2));
        Assert.Null(WebAddressValueParser.ParseOptionalYear("", 2));
    }

    [Fact]
    public void Parse_optional_year_accepts_legacy_year_text()
    {
        Assert.Equal(113, WebAddressValueParser.ParseOptionalYear("113學年度", 2));
    }

    [Fact]
    public void Infer_data_source_returns_not_available_when_legacy_tokens_are_absent()
    {
        Assert.Equal("N/A", WebAddressValueParser.InferDataSource("會計國立財1-4.normalized.xlsx"));
    }
}
