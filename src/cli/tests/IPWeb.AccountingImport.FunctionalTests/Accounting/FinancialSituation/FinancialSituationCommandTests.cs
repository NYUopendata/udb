using System.Text.Json;
using IPWeb.AccountingImport.Cli.CommandLine;

namespace IPWeb.AccountingImport.FunctionalTests;

public sealed class FinancialSituationCommandTests
{
    [Fact]
    public void Json_target_without_output_returns_structured_failure()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
            "會計處國立財1-6.normalized.xlsx",
            "財1-6-113年度查核(已更新至115年3月)",
            [
                ["查核年度", "學校代碼", "受查範圍(年度)", "未發現重大異常情形", "建議改進事項(件)", "更正事項(件)", "收回事項(件)", "查明事項(件)", "其他事項(件)", "本部持續追蹤改善結果說明", "備註"],
                ["113", "1", "112、113", "", "6", "", "2", "5", "", "已改善完畢", ""],
            ]);
        using var output = new StringWriter();
        using var error = new StringWriter();

        var exitCode = FinancialSituationCommand.Run(
            ["financial-situation", "import", "--file", path, "--sheet", "財1-6-113年度查核(已更新至115年3月)", "--target", "json"],
            output,
            error);

        Assert.Equal(2, exitCode);
        Assert.Equal(string.Empty, error.ToString());

        using var document = JsonDocument.Parse(output.ToString());
        var root = document.RootElement;
        Assert.False(root.GetProperty("success").GetBoolean());
        Assert.Equal("ACCOUNTING_FINANCIAL_SITUATION", root.GetProperty("tableName").GetString());
        Assert.Equal("MissingOutputPath", root.GetProperty("issues")[0].GetProperty("code").GetString());
    }
}
