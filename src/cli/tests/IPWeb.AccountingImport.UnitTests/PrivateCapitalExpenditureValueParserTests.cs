using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class PrivateCapitalExpenditureValueParserTests
{
    [Fact]
    public void Parse_amount_supports_parentheses_negative_and_thousands_separator()
    {
        Assert.Equal(-1234.5m, PrivateCapitalExpenditureValueParser.ParseAmount("(1,234.5)", 2, PrivateCapitalExpenditureField.TotalAmount));
    }

    [Fact]
    public void Parse_amount_rejects_invalid_value()
    {
        var exception = Assert.Throws<AccountingImportException>(() =>
            PrivateCapitalExpenditureValueParser.ParseAmount("not-amount", 2, PrivateCapitalExpenditureField.TotalAmount));

        Assert.Contains(exception.Issues, issue => issue.Code == "InvalidAmount");
    }
}
