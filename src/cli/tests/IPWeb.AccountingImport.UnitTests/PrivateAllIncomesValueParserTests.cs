using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class PrivateAllIncomesValueParserTests
{
    [Fact]
    public void Parse_amount_supports_parentheses_negative_and_thousands_separator()
    {
        Assert.Equal(-1234.5m, PrivateAllIncomesValueParser.ParseAmount("(1,234.5)", 2, PrivateAllIncomesField.TotalAmount));
    }

    [Fact]
    public void Parse_percent_rounds_to_two_decimals_like_legacy_import_excel()
    {
        Assert.Equal(16.69m, PrivateAllIncomesValueParser.ParsePercent("16.690000000000001", 2, PrivateAllIncomesField.TuitionPercent));
        Assert.Equal(100m, PrivateAllIncomesValueParser.ParsePercent("100.00000000000001", 2, PrivateAllIncomesField.TotalPercent));
    }

    [Fact]
    public void Parse_percent_rejects_invalid_value()
    {
        var exception = Assert.Throws<AccountingImportException>(() =>
            PrivateAllIncomesValueParser.ParsePercent("not-percent", 2, PrivateAllIncomesField.TotalPercent));

        Assert.Contains(exception.Issues, issue => issue.Code == "InvalidPercent");
    }
}
