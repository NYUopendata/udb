using System.Text.Json;
using IPWeb.AccountingImport.Cli.CommandLine;

namespace IPWeb.AccountingImport.FunctionalTests;

public sealed class BalanceOfPaymentsCommandTests
{
    [Fact]
    public void Json_target_without_output_returns_structured_failure()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
            "會計私立財2-10.normalized.xlsx",
            "財2-10",
            [
                ["學年度", "學校代碼", "各項收入", "各項支出", "本期餘絀", "累積餘絀"],
                ["113", "1", "1000", "900", "100", "500"],
            ]);
        using var output = new StringWriter();
        using var error = new StringWriter();

        var exitCode = BalanceOfPaymentsCommand.Run(
            ["balance-of-payments", "import", "--file", path, "--sheet", "財2-10", "--target", "json"],
            output,
            error);

        Assert.Equal(2, exitCode);
        Assert.Equal(string.Empty, error.ToString());

        using var document = JsonDocument.Parse(output.ToString());
        var root = document.RootElement;
        Assert.False(root.GetProperty("success").GetBoolean());
        Assert.Equal("ACCOUNTING_BALANCE_OF_PAYMENTS", root.GetProperty("tableName").GetString());
        Assert.Equal("MissingOutputPath", root.GetProperty("issues")[0].GetProperty("code").GetString());
    }
}
