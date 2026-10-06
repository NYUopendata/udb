using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class CashFlowsValueParserTests
{
    [Theory]
    [InlineData("(1,234.50)", "-1234.50")]
    [InlineData("-1,234", "-1234")]
    [InlineData("1234.25", "1234.25")]
    [InlineData(" 1，234 ", "1234")]
    [InlineData("−12", "-12")]
    public void ParseAmount_supports_legacy_number_styles(string rawValue, string expected)
    {
        var amount = CashFlowsValueParser.ParseAmount(rawValue, 2, CashFlowsField.Total);

        Assert.Equal(decimal.Parse(expected), amount);
    }

    [Fact]
    public void ParseAmount_rejects_non_numeric_amounts()
    {
        var exception = Assert.Throws<AccountingImportException>(() =>
            CashFlowsValueParser.ParseAmount("not-a-number", 2, CashFlowsField.Total));

        Assert.Contains(exception.Issues, issue => issue.Code == "InvalidAmount" && issue.Field == CashFlowsField.Total.ToString());
    }

    [Theory]
    [InlineData("113學年度", 113)]
    [InlineData(" 114 ", 114)]
    public void ParseYear_accepts_legacy_year_text(string rawValue, int expected)
    {
        var year = CashFlowsValueParser.ParseYear(rawValue, 2);

        Assert.Equal(expected, year);
    }

    [Fact]
    public void ParseYear_rejects_non_year_text()
    {
        var exception = Assert.Throws<AccountingImportException>(() =>
            CashFlowsValueParser.ParseYear("民國一一三年", 2));

        Assert.Contains(exception.Issues, issue => issue.Code == "InvalidYear" && issue.Field == CashFlowsField.Year.ToString());
    }

    [Fact]
    public void NormalizeUniversityId_left_pads_numeric_codes_to_four_digits()
    {
        Assert.Equal("0007", CashFlowsValueParser.NormalizeUniversityId("7", 3));
    }

    [Fact]
    public void NormalizeUniversityId_keeps_non_numeric_legacy_codes()
    {
        Assert.Equal("A001", CashFlowsValueParser.NormalizeUniversityId(" A001 ", 3));
    }

    [Fact]
    public void NormalizeUniversityId_rejects_blank_code()
    {
        var exception = Assert.Throws<AccountingImportException>(() =>
            CashFlowsValueParser.NormalizeUniversityId(" ", 3));

        Assert.Contains(exception.Issues, issue => issue.Code == "MissingUniversityId");
    }

    [Fact]
    public void InferYearType_uses_legacy_file_name_only_rules()
    {
        var yearType = CashFlowsValueParser.InferYearType("私立", "會計處公校.xlsx", ["學年度"]);

        Assert.Equal("FY", yearType);
    }

    [Fact]
    public void InferYearType_private_school_file_name_returns_academic_year()
    {
        var yearType = CashFlowsValueParser.InferYearType("公立", "會計處私校.xlsx", ["年度"]);

        Assert.Equal("SY", yearType);
    }

    [Fact]
    public void InferDataSource_unknown_file_name_returns_not_available()
    {
        var dataSource = CashFlowsValueParser.InferDataSource("財2-1.normalized.xlsx");

        Assert.Equal("N/A", dataSource);
    }

    [Theory]
    [InlineData("教育部財2-1.xlsx", "MOE")]
    [InlineData("高教財2-1.xlsx", "HEDB")]
    [InlineData("技專財2-1.xlsx", "TVEDB")]
    [InlineData("統計處財2-1.xlsx", "STAT")]
    [InlineData("會計處財2-1.xlsx", "ACCOUNTING")]
    public void InferDataSource_uses_legacy_file_name_tokens(string fileName, string expected)
    {
        var dataSource = CashFlowsValueParser.InferDataSource(fileName);

        Assert.Equal(expected, dataSource);
    }
}
