using System.Text.Json;
using IPWeb.AccountingImport.Cli.CommandLine;

namespace IPWeb.AccountingImport.FunctionalTests;

public sealed class SirdJointDualDegreeStudentsStatisticsCommandTests
{
    /// <summary>
    /// 測試目標：invalid university lookup mode 會回傳結構化失敗結果。
    /// </summary>
    [Fact]
    public void Invalid_university_lookup_mode_returns_structured_failure()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
            "高教學6.xlsx",
            "工作表1",
            [
                ["學年度", "學期", "學校代碼", "學院名稱", "單位代碼", "單位名稱", "學制名稱", "國別代碼", "國別名稱", "中文名稱", "英文名稱", "授予學位", "修讀本國男", "修讀本國女", "修讀對方男", "修讀對方女", "累計本國男", "累計本國女", "累計對方男", "累計對方女"],
                ["113", "1", "0001", "文學院", "02322008", "中國文學系", "學士班", "425", "美國", "加州州立大學溪口分校", "CALIFORNIA STATE UNIVERSITY, CHICO", "4", "1", "2", "3", "4", "5", "6", "7", "8"],
            ]);
        using var output = new StringWriter();
        using var error = new StringWriter();
        var artifactPath = Path.Combine(Path.GetTempPath(), $"student-sird-jointdual-{Guid.NewGuid():N}.json");

        var exitCode = SirdJointDualDegreeStudentsStatisticsCommand.Run(
            ["student-sird-joint-dual-degree-students-statistics", "import", "--file", path, "--sheet", "工作表1", "--target", "json", "--output", artifactPath, "--university-lookup", "invalid"],
            output,
            error);

        Assert.Equal(2, exitCode);
        Assert.Equal(string.Empty, error.ToString());

        using var document = JsonDocument.Parse(output.ToString());
        var root = document.RootElement;
        Assert.False(root.GetProperty("success").GetBoolean());
        Assert.Equal("InvalidUniversityLookupMode", root.GetProperty("issues")[0].GetProperty("code").GetString());
    }

    /// <summary>
    /// 測試目標：dry-run 不允許與 mssql target 併用，以避免資料庫 side effects。
    /// </summary>
    [Fact]
    public void Dry_run_rejects_mssql_target_to_prevent_database_side_effects()
    {
        using var output = new StringWriter();
        using var error = new StringWriter();

        var exitCode = SirdJointDualDegreeStudentsStatisticsCommand.Run(
            ["student-sird-joint-dual-degree-students-statistics", "import", "--file", "not-read.xlsx", "--target", "mssql", "--dry-run"],
            output,
            error);

        Assert.Equal(2, exitCode);
        Assert.Equal(string.Empty, error.ToString());

        using var document = JsonDocument.Parse(output.ToString());
        var root = document.RootElement;
        Assert.False(root.GetProperty("success").GetBoolean());
        Assert.Equal("DryRunTargetConflict", root.GetProperty("issues")[0].GetProperty("code").GetString());
    }

    /// <summary>
    /// 測試目標：json target 缺少 output 路徑時會回傳結構化失敗結果。
    /// </summary>
    [Fact]
    public void Json_target_without_output_returns_structured_failure()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
            "高教學6.xlsx",
            "工作表1",
            [
                ["學年度", "學期", "學校代碼", "學院名稱", "單位代碼", "單位名稱", "學制名稱", "國別代碼", "國別名稱", "中文名稱", "英文名稱", "授予學位", "修讀本國男", "修讀本國女", "修讀對方男", "修讀對方女", "累計本國男", "累計本國女", "累計對方男", "累計對方女"],
                ["113", "1", "0001", "文學院", "02322008", "中國文學系", "學士班", "425", "美國", "加州州立大學溪口分校", "CALIFORNIA STATE UNIVERSITY, CHICO", "4", "1", "2", "3", "4", "5", "6", "7", "8"],
            ]);
        using var output = new StringWriter();
        using var error = new StringWriter();

        var exitCode = SirdJointDualDegreeStudentsStatisticsCommand.Run(
            ["student-sird-joint-dual-degree-students-statistics", "import", "--file", path, "--sheet", "工作表1", "--target", "json"],
            output,
            error);

        Assert.Equal(2, exitCode);
        Assert.Equal(string.Empty, error.ToString());

        using var document = JsonDocument.Parse(output.ToString());
        var root = document.RootElement;
        Assert.False(root.GetProperty("success").GetBoolean());
        Assert.Equal("SIRD_JOINT_DUAL_DEGREE_STUDENTS_STATISTICS", root.GetProperty("tableName").GetString());
        Assert.Equal("MissingOutputPath", root.GetProperty("issues")[0].GetProperty("code").GetString());
    }
}
