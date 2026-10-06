using System.Text.Json;
using IPWeb.AccountingImport.Cli.CommandLine;

namespace IPWeb.AccountingImport.FunctionalTests;

public sealed class StatDropOutStudentStatisticsCommandTests
{
    /// <summary>
    /// 測試目標：invalid university lookup mode 會回傳結構化失敗結果。
    /// </summary>
    [Fact]
    public void Invalid_university_lookup_mode_returns_structured_failure()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
            "統計處學生類學14.normalized.xlsx",
            "學14",
        [
            DropOutHeaders(),
            DropOutRow(),
        ]);
        using var output = new StringWriter();
        using var error = new StringWriter();
        var artifactPath = Path.Combine(Path.GetTempPath(), $"stat-drop-out-student-{Guid.NewGuid():N}.json");

        var exitCode = StatDropOutStudentStatisticsCommand.Run(
            ["student-stat-drop-out-student-statistics", "import", "--file", path, "--sheet", "學14", "--target", "json", "--output", artifactPath, "--university-lookup", "invalid"],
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

        var exitCode = StatDropOutStudentStatisticsCommand.Run(
            ["student-stat-drop-out-student-statistics", "import", "--file", "not-read.xlsx", "--target", "mssql", "--dry-run"],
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
            "統計處學生類學14.normalized.xlsx",
            "學14",
        [
            DropOutHeaders(),
            DropOutRow(),
        ]);
        using var output = new StringWriter();
        using var error = new StringWriter();

        var exitCode = StatDropOutStudentStatisticsCommand.Run(
            ["student-stat-drop-out-student-statistics", "import", "--file", path, "--sheet", "學14", "--target", "json"],
            output,
            error);

        Assert.Equal(2, exitCode);
        Assert.Equal(string.Empty, error.ToString());

        using var document = JsonDocument.Parse(output.ToString());
        var root = document.RootElement;
        Assert.False(root.GetProperty("success").GetBoolean());
        Assert.Equal("STAT_DROP_OUT_STUDENT_STATISTICS", root.GetProperty("tableName").GetString());
        Assert.Equal("MissingOutputPath", root.GetProperty("issues")[0].GetProperty("code").GetString());
    }

    private static string[] DropOutHeaders()
        =>
        [
            "學年度", "學期", "設立別", "學校類別", "學校名稱", "科系名稱", "班次", "日夜別", "等級別", "性別",
            "學生總人數", "學期間退學人數總計", "學生自請退學小計", "學生自請退學原因就讀學校、科系不符期待",
            "學生自請退學原因懷孕", "學生自請退學原因育嬰", "學生自請退學原因傷病", "學生自請退學原因經濟困難",
            "學生自請退學原因工作", "學生自請退學原因其他(不含死亡)", "學校勒令退學小計",
            "學校勒令退學原因成績不佳或曠課時數過多", "學校勒令退學原因操行成績低於標準",
            "學校勒令退學原因逾期未註冊", "學校勒令退學原因休學逾期未復學",
            "學校勒令退學原因其他(不含開除學籍及死亡)", "學校代碼", "科系代碼",
        ];

    private static string[] DropOutRow()
        =>
        [
            "113", "2", "公立", "一般大學", "國立政治大學", "教育學系", "學士班", "D", "B", "女",
            "49", "8", "7", "0", "0", "1", "0", "0", "6", "0", "1", "1", "0", "0", "0", "0", "0001", "01111001",
        ];
}
