using System.Text.Json;
using IPWeb.AccountingImport.Cli.CommandLine;

namespace IPWeb.AccountingImport.FunctionalTests;

public sealed class StatStudentRetentionRateStatisticsCommandTests
{
    /// <summary>
    /// 測試目標：invalid university lookup mode 會回傳結構化失敗結果。
    /// </summary>
    [Fact]
    public void Invalid_university_lookup_mode_returns_structured_failure()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
            "學基庫學生類學16.normalized.xlsx",
            "學16.學士班以下就學穩定率",
        [
            CreateHeaders(),
            [
                "114", "1R04", "一貫道天皇學院", "0.87555", "", "", "", "",
                "16", "", "", "", "", "14", "", "", "", "",
            ],
        ]);
        using var output = new StringWriter();
        using var error = new StringWriter();
        var artifactPath = Path.Combine(Path.GetTempPath(), $"stat-student-retention-rate-{Guid.NewGuid():N}.json");

        var exitCode = StatStudentRetentionRateStatisticsCommand.Run(
            ["student-stat-student-retention-rate-statistics", "import", "--file", path, "--sheet", "學16.學士班以下就學穩定率", "--target", "json", "--output", artifactPath, "--university-lookup", "invalid"],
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

        var exitCode = StatStudentRetentionRateStatisticsCommand.Run(
            ["student-stat-student-retention-rate-statistics", "import", "--file", "not-read.xlsx", "--target", "mssql", "--dry-run"],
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
            "學基庫學生類學16.normalized.xlsx",
            "學16.學士班以下就學穩定率",
        [
            CreateHeaders(),
            [
                "114", "0001", "國立政治大學", "0.991", "", "", "", "",
                "100", "", "", "", "", "99", "", "", "", "",
            ],
        ]);
        using var output = new StringWriter();
        using var error = new StringWriter();

        var exitCode = StatStudentRetentionRateStatisticsCommand.Run(
            ["student-stat-student-retention-rate-statistics", "import", "--file", path, "--sheet", "學16.學士班以下就學穩定率", "--target", "json"],
            output,
            error);

        Assert.Equal(2, exitCode);
        Assert.Equal(string.Empty, error.ToString());

        using var document = JsonDocument.Parse(output.ToString());
        var root = document.RootElement;
        Assert.False(root.GetProperty("success").GetBoolean());
        Assert.Equal("STAT_STUDENT_RETENTION_RATE_STATISTICS", root.GetProperty("tableName").GetString());
        Assert.Equal("MissingOutputPath", root.GetProperty("issues")[0].GetProperty("code").GetString());
    }

    private static string[] CreateHeaders()
        =>
        [
            "學年度",
            "學校代碼",
            "學校名稱",
            "前一學年度就學穩定率學士班(日間)",
            "前一學年度就學穩定率學士班(進修)",
            "前一學年度就學穩定率二專(日間)",
            "前一學年度就學穩定率二專(進修)",
            "前一學年度就學穩定率五專(含7)",
            "前一學年度1年級學生人數學士班(日間)",
            "前一學年度1年級學生人數學士班(進修)",
            "前一學年度1年級學生人數二專(日間)",
            "前一學年度1年級學生人數二專(進修)",
            "前一學年度1年級學生人數五專(含7)",
            "當學年度2年級學生人數學士班(日間)",
            "當學年度2年級學生人數學士班(進修)",
            "當學年度2年級學生人數二專(日間)",
            "當學年度2年級學生人數二專(進修)",
            "當學年度2年級學生人數五專(含7)",
        ];
}
