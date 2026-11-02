using System.Text.Json;
using IPWeb.AccountingImport.Cli.CommandLine;

namespace IPWeb.AccountingImport.FunctionalTests;

public sealed class BalanceSheetCommandTests
{
    [Fact]
    public void Json_target_without_output_returns_structured_failure()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
            "會計處私校財2-3.normalized.xlsx",
            "財2-3",
            [
                ["學年度", "設立別", "學校類別", "學校代碼", "學校名稱", "負債金額", "資產金額", "負債占資產比率%"],
                ["113", "私立", "一般大學", "1", "測試大學", "1,000", "2,000", "50"],
            ]);
        using var output = new StringWriter();
        using var error = new StringWriter();

        var exitCode = BalanceSheetCommand.Run(
            ["balance-sheet", "import", "--file", path, "--sheet", "財2-3", "--target", "json"],
            output,
            error);

        Assert.Equal(2, exitCode);
        Assert.Equal(string.Empty, error.ToString());

        using var document = JsonDocument.Parse(output.ToString());
        var root = document.RootElement;
        Assert.False(root.GetProperty("success").GetBoolean());
        Assert.Equal("ACCOUNTING_BALANCE_SHEET", root.GetProperty("tableName").GetString());
        Assert.Equal("MissingOutputPath", root.GetProperty("issues")[0].GetProperty("code").GetString());
    }
}
