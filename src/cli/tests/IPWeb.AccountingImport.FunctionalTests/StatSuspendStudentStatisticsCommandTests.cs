using System.Text.Json;
using IPWeb.AccountingImport.Cli.CommandLine;

namespace IPWeb.AccountingImport.FunctionalTests;

public sealed class StatSuspendStudentStatisticsCommandTests
{
    /// <summary>
    /// 測試目標：invalid university lookup mode 會回傳結構化失敗結果。
    /// </summary>
    [Fact]
    public void Invalid_university_lookup_mode_returns_structured_failure()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
            "統計處學生類學13.normalized.xlsx",
            "學13",
        [
            SuspendHeaders(),
            SuspendRow(),
        ]);
        using var output = new StringWriter();
        using var error = new StringWriter();
        var artifactPath = Path.Combine(Path.GetTempPath(), $"stat-suspend-student-{Guid.NewGuid():N}.json");

        var exitCode = StatSuspendStudentStatisticsCommand.Run(
            ["student-stat-suspend-student-statistics", "import", "--file", path, "--sheet", "學13", "--target", "json", "--output", artifactPath, "--university-lookup", "invalid"],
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

        var exitCode = StatSuspendStudentStatisticsCommand.Run(
            ["student-stat-suspend-student-statistics", "import", "--file", "not-read.xlsx", "--target", "mssql", "--dry-run"],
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
            "統計處學生類學13.normalized.xlsx",
            "學13",
        [
            SuspendHeaders(),
            SuspendRow(),
        ]);
        using var output = new StringWriter();
        using var error = new StringWriter();

        var exitCode = StatSuspendStudentStatisticsCommand.Run(
            ["student-stat-suspend-student-statistics", "import", "--file", path, "--sheet", "學13", "--target", "json"],
            output,
            error);

        Assert.Equal(2, exitCode);
        Assert.Equal(string.Empty, error.ToString());

        using var document = JsonDocument.Parse(output.ToString());
        var root = document.RootElement;
        Assert.False(root.GetProperty("success").GetBoolean());
        Assert.Equal("STAT_SUSPEND_STUDENT_STATISTICS", root.GetProperty("tableName").GetString());
        Assert.Equal("MissingOutputPath", root.GetProperty("issues")[0].GetProperty("code").GetString());
    }

    private static string[] SuspendHeaders()
        =>
        [
            "學年度", "設立別", "學校類別", "學校名稱", "科系名稱", "日間/進修", "等級別", "性別", "學生總人數",
            "於學期底處於休學狀態之人數總計", "學生自請休學原因傷病", "學生自請休學原因經濟困難", "學生自請休學原因就讀學校、科系不符期待",
            "學生自請休學原因學業成績不佳", "學生自請休學原因工作", "學生自請休學原因懷孕", "學生自請休學原因育嬰",
            "學生自請休學原因兵役", "學生自請休學原因出國", "學生自請休學原因論文撰寫", "學生自請休學原因就學環境",
            "學生自請休學原因家務或家人照顧", "學生自請休學原因考試訓練", "學生自請休學原因其他", "學校勒令休學原因違反校規",
            "學校勒令休學原因其他", "學校代碼", "科系代碼",
        ];

    private static string[] SuspendRow()
        =>
        [
            "114", "公立", "一般大學", "國立政治大學", "教育學系", "D", "D", "女",
            "49", "8", "0", "0", "0", "0", "6", "0", "1", "0", "0", "0", "0", "0", "0", "0", "1", "0", "0001", "01111001",
        ];
}
