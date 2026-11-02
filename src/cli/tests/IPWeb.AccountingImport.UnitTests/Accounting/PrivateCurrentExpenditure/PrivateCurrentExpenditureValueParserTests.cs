using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class PrivateCurrentExpenditureValueParserTests
{
    [Fact]
    public void Parse_amount_supports_parentheses_negative_and_thousands_separator()
    {
        Assert.Equal(-1234.5m, PrivateCurrentExpenditureValueParser.ParseAmount("(1,234.5)", 2, PrivateCurrentExpenditureField.TotalAmount));
    }

    [Fact]
    public void Parse_percent_rounds_to_two_decimals_like_legacy_import_excel()
    {
        Assert.Equal(58.33m, PrivateCurrentExpenditureValueParser.ParsePercent("58.330000000000002", 2, PrivateCurrentExpenditureField.PersonnelPercent));
        Assert.Equal(100m, PrivateCurrentExpenditureValueParser.ParsePercent("100.00000000000001", 2, PrivateCurrentExpenditureField.TotalPercent));
    }

    /// <summary>C15：使用者核准正負中點恢復 legacy ToEven。</summary>
    [Theory]
    [InlineData("1.225", "1.22")]
    [InlineData("-1.225", "-1.22")]
    [InlineData("1.235", "1.24")]
    [InlineData("-1.235", "-1.24")]
    public void Percent_midpoints_match_legacy_to_even(string input, string expected)
        => Assert.Equal(decimal.Parse(expected, System.Globalization.CultureInfo.InvariantCulture),
            PrivateCurrentExpenditureValueParser.ParsePercent(input, 2, PrivateCurrentExpenditureField.TotalPercent));

    [Fact]
    public void Amount_preserves_fifth_decimal()
        => Assert.Equal(1.23456m, PrivateCurrentExpenditureValueParser.ParseAmount("1.23456", 2, PrivateCurrentExpenditureField.TotalAmount));

    [Fact]
    public void Parse_percent_rejects_invalid_value()
    {
        var exception = Assert.Throws<AccountingImportException>(() =>
            PrivateCurrentExpenditureValueParser.ParsePercent("not-percent", 2, PrivateCurrentExpenditureField.TotalPercent));

        Assert.Contains(exception.Issues, issue => issue.Code == "InvalidPercent");
    }
}
