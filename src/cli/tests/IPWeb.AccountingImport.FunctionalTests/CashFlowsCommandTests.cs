using System.Text.Json;
using IPWeb.AccountingImport.Cli.CommandLine;

namespace IPWeb.AccountingImport.FunctionalTests;

public sealed class CashFlowsCommandTests
{
    [Fact]
    public void Dapper_university_lookup_without_connection_returns_structured_failure()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
            "會計處私校財2-1.normalized.xlsx",
            "財2-1",
            [
                ["學年度", "設立別", "學校類別", "學校統計處代碼", "學校名稱", "私立學校可用資金(單位：千元)", "營運活動淨現金流入(出)", "投資活動淨現金流入(出)", "籌資活動淨現金流入(出)", "匯率變動影響數", "小計"],
                ["113", "私立", "一般大學", "1", "測試大學", "1,000", "200", "50", "30", "5", "285"],
            ]);
        using var output = new StringWriter();
        using var error = new StringWriter();

        var exitCode = CashFlowsCommand.Run(
            ["cash-flows", "import", "--file", path, "--sheet", "財2-1", "--university-lookup", "dapper"],
            output,
            error);

        Assert.Equal(2, exitCode);
        Assert.Equal(string.Empty, error.ToString());

        using var document = JsonDocument.Parse(output.ToString());
        var root = document.RootElement;
        Assert.False(root.GetProperty("success").GetBoolean());
        Assert.Equal("UniversityLookupUnavailable", root.GetProperty("issues")[0].GetProperty("code").GetString());
        Assert.False(root.TryGetProperty("writePlan", out _));
    }
}
