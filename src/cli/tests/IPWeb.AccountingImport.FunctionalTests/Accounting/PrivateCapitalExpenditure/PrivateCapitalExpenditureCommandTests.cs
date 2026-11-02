using System.Text.Json;
using IPWeb.AccountingImport.Cli.CommandLine;

namespace IPWeb.AccountingImport.FunctionalTests;

public sealed class PrivateCapitalExpenditureCommandTests
{
    [Fact]
    public void Json_target_without_output_returns_structured_failure()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
            "會計私立財2-8.normalized.xlsx",
            "財2-8",
            [
                ["學年度", "學校代碼", "機械儀器及設備", "圖書及博物", "無形資產", "土地及土地改良物", "房屋及建築", "其他動產及不動產", "合計"],
                ["113", "1", "100", "90", "80", "70", "60", "50", "450"],
            ]);
        using var output = new StringWriter();
        using var error = new StringWriter();

        var exitCode = PrivateCapitalExpenditureCommand.Run(
            ["private-capital-expenditure", "import", "--file", path, "--sheet", "財2-8", "--target", "json"],
            output,
            error);

        Assert.Equal(2, exitCode);
        Assert.Equal(string.Empty, error.ToString());

        using var document = JsonDocument.Parse(output.ToString());
        var root = document.RootElement;
        Assert.False(root.GetProperty("success").GetBoolean());
        Assert.Equal("ACCOUNTING_PRIVATE_CAPITAL_EXPENDITURE", root.GetProperty("tableName").GetString());
        Assert.Equal("MissingOutputPath", root.GetProperty("issues")[0].GetProperty("code").GetString());
    }
}
