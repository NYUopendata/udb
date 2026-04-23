using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class CashFlowsValueParserTests
{
    [Theory]
    [InlineData("(1,234.50)", "-1234.50")]
    [InlineData("-1,234", "-1234")]
    [InlineData("1234.25", "1234.25")]
    public void ParseAmount_supports_legacy_number_styles(string rawValue, string expected)
    {
        var amount = CashFlowsValueParser.ParseAmount(rawValue, 2, CashFlowsField.Total);

        Assert.Equal(decimal.Parse(expected), amount);
    }

    [Fact]
    public void NormalizeUniversityId_left_pads_numeric_codes_to_four_digits()
    {
        Assert.Equal("0007", CashFlowsValueParser.NormalizeUniversityId("7", 3));
    }

    [Fact]
    public void InferYearType_prefers_establishment_type()
    {
        var yearType = CashFlowsValueParser.InferYearType("私立", "會計處公校.xlsx", ["學年度"]);

        Assert.Equal("SY", yearType);
    }

    [Fact]
    public void InferDataSource_defaults_to_accounting_for_this_prototype()
    {
        var dataSource = CashFlowsValueParser.InferDataSource("財2-1.normalized.xlsx");

        Assert.Equal("ACCOUNTING", dataSource);
    }
}
