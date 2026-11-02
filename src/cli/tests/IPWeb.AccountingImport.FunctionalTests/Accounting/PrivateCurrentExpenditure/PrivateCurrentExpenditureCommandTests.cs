using System.Text.Json;
using IPWeb.AccountingImport.Cli.CommandLine;

namespace IPWeb.AccountingImport.FunctionalTests;

public sealed class PrivateCurrentExpenditureCommandTests
{
    [Fact]
    public void Json_target_without_output_returns_structured_failure()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
            "會計私立財2-7.normalized.xlsx",
            "財2-7",
            [
                ["學年度", "學校代碼", "人事費支出(含退休撫卹+超額年金)金額", "人事費支出(含退休撫卹+超額年金)%", "業務費(不含折舊及攤銷)金額", "業務費(不含折舊及攤銷)%", "折舊及攤銷金額", "折舊及攤銷%", "獎學金支出金額", "獎學金支出%", "補助弱勢清寒學生之助學性支出金額", "補助弱勢清寒學生之助學性支出%", "建築物及設備之維護費用金額", "建築物及設備之維護費用%", "利息費用金額", "利息費用%", "各項投資、基金及附屬機構損失金額", "各項投資、基金及附屬機構損失%", "其他校務支出金額", "其他校務支出%", "合計金額", "合計%"],
                ["113", "1", "100", "10", "90", "9", "80", "8", "70", "7", "60", "6", "50", "5", "40", "4", "30", "3", "20", "2", "540", "54"],
            ]);
        using var output = new StringWriter();
        using var error = new StringWriter();

        var exitCode = PrivateCurrentExpenditureCommand.Run(
            ["private-current-expenditure", "import", "--file", path, "--sheet", "財2-7", "--target", "json"],
            output,
            error);

        Assert.Equal(2, exitCode);
        Assert.Equal(string.Empty, error.ToString());

        using var document = JsonDocument.Parse(output.ToString());
        var root = document.RootElement;
        Assert.False(root.GetProperty("success").GetBoolean());
        Assert.Equal("ACCOUNTING_PRIVATE_CURRENT_EXPENDITURE", root.GetProperty("tableName").GetString());
        Assert.Equal("MissingOutputPath", root.GetProperty("issues")[0].GetProperty("code").GetString());
    }
}
