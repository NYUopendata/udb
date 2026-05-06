using System.Text.Json;
using IPWeb.AccountingImport.Cli.CommandLine;

namespace IPWeb.AccountingImport.FunctionalTests;

public sealed class RelatedRatioCommandTests
{
    [Fact]
    public void Json_target_without_output_returns_structured_failure()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
            "會計國立財1-5.normalized.xlsx",
            "財1-5",
            [
                ["年度", "學校代碼", "學雜費收入占總收入比率(%)", "負債占資產比率(%)", "速動比率(%)", "營運活動淨現金流量占流動負債比率(%)"],
                ["113", "1", "25", "50", "75", "100"],
            ]);
        using var output = new StringWriter();
        using var error = new StringWriter();

        var exitCode = RelatedRatioCommand.Run(
            ["related-ratio", "import", "--file", path, "--sheet", "財1-5", "--target", "json"],
            output,
            error);

        Assert.Equal(2, exitCode);
        Assert.Equal(string.Empty, error.ToString());

        using var document = JsonDocument.Parse(output.ToString());
        var root = document.RootElement;
        Assert.False(root.GetProperty("success").GetBoolean());
        Assert.Equal("ACCOUNTING_RELATED_RATIO", root.GetProperty("tableName").GetString());
        Assert.Equal("MissingOutputPath", root.GetProperty("issues")[0].GetProperty("code").GetString());
    }
}
