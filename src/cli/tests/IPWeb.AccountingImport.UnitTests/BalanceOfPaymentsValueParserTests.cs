using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class BalanceOfPaymentsValueParserTests
{
    [Fact]
    public void Parse_amount_supports_leading_negative_sign()
    {
        Assert.Equal(-1234.5m, BalanceOfPaymentsValueParser.ParseAmount("-1234.5", 2, BalanceOfPaymentsField.SurplusOrDeficit));
    }

    [Fact]
    public void Parse_amount_rejects_thousands_separator_to_match_legacy_currency_parse()
    {
        var exception = Assert.Throws<AccountingImportException>(() =>
            BalanceOfPaymentsValueParser.ParseAmount("1,234.5", 2, BalanceOfPaymentsField.Income));

        Assert.Contains(exception.Issues, issue => issue.Code == "InvalidAmount");
    }
}
