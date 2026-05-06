using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class FinancialSituationValueParserTests
{
    [Fact]
    public void Parse_count_with_numeric_value_returns_integer()
    {
        Assert.Equal(6, FinancialSituationValueParser.ParseCount("6", 2, FinancialSituationField.ImproveCount));
        Assert.Equal(0, FinancialSituationValueParser.ParseCount("0", 2, FinancialSituationField.NoneCount));
    }

    [Fact]
    public void Parse_count_rejects_invalid_value()
    {
        var exception = Assert.Throws<AccountingImportException>(() =>
            FinancialSituationValueParser.ParseCount("not-count", 2, FinancialSituationField.ImproveCount));

        Assert.Contains(exception.Issues, issue => issue.Code == "InvalidCount");
    }
}
