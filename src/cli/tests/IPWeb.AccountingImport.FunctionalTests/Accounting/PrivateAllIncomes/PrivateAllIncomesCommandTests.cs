using System.Text.Json;
using IPWeb.AccountingImport.Cli.CommandLine;

namespace IPWeb.AccountingImport.FunctionalTests;

public sealed class PrivateAllIncomesCommandTests
{
    [Fact]
    public void Json_target_without_output_returns_structured_failure()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
            "會計私立財2-6.normalized.xlsx",
            "財2-6",
            [
                ["學年度", "學校代碼", "學雜費收入金額", "學雜費收入%", "推廣及產學收入金額", "推廣及產學收入%", "補助收入金額", "補助收入%", "受贈收入金額", "受贈收入%", "利息收入金額", "利息收入%", "投資、基金及附屬機構收益金額", "投資、基金及附屬機構收益%", "其他收入金額", "其他收入%", "合計金額", "合計%"],
                ["113", "1", "100", "10", "90", "9", "80", "8", "70", "7", "60", "6", "50", "5", "40", "4", "490", "49"],
            ]);
        using var output = new StringWriter();
        using var error = new StringWriter();

        var exitCode = PrivateAllIncomesCommand.Run(
            ["private-all-incomes", "import", "--file", path, "--sheet", "財2-6", "--target", "json"],
            output,
            error);

        Assert.Equal(2, exitCode);
        Assert.Equal(string.Empty, error.ToString());

        using var document = JsonDocument.Parse(output.ToString());
        var root = document.RootElement;
        Assert.False(root.GetProperty("success").GetBoolean());
        Assert.Equal("ACCOUNTING_PRIVATE_ALL_INCOMES", root.GetProperty("tableName").GetString());
        Assert.Equal("MissingOutputPath", root.GetProperty("issues")[0].GetProperty("code").GetString());
    }
}
