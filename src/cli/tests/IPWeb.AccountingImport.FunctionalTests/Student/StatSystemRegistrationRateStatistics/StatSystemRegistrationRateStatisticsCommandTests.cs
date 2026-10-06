using System.Text.Json;
using IPWeb.AccountingImport.Cli.CommandLine;

namespace IPWeb.AccountingImport.FunctionalTests;

public sealed class StatSystemRegistrationRateStatisticsCommandTests
{
    /// <summary>
    /// 測試目標：invalid university lookup mode 會回傳結構化失敗結果。
    /// </summary>
    [Fact]
    public void Invalid_university_lookup_mode_returns_structured_failure()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
            "統計處學生類學12-2.normalized.xlsx",
            "學12-2",
        [
            [
                "學年度", "設立別", "學校類別", "學校名稱", "日夜別", "等級別",
                "新生註冊率(含境外生)", "各學制招生特色說明", "學校代碼",
                "核定總量招生名額", "新生保留入學資格人數", "實際註冊人數", "境外新生實際註冊人數",
            ],
            ["114", "公立", "一般大學", "國立政治大學", "D", "B", "83.333333333333", "特色", "0001", "24", "0", "20", "1"],
        ]);
        using var output = new StringWriter();
        using var error = new StringWriter();
        var artifactPath = Path.Combine(Path.GetTempPath(), $"stat-system-registration-rate-{Guid.NewGuid():N}.json");

        var exitCode = StatSystemRegistrationRateStatisticsCommand.Run(
            ["student-stat-system-registration-rate-statistics", "import", "--file", path, "--sheet", "學12-2", "--target", "json", "--output", artifactPath, "--university-lookup", "invalid"],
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

        var exitCode = StatSystemRegistrationRateStatisticsCommand.Run(
            ["student-stat-system-registration-rate-statistics", "import", "--file", "not-read.xlsx", "--target", "mssql", "--dry-run"],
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
            "統計處學生類學12-2.normalized.xlsx",
            "學12-2",
        [
            [
                "學年度", "設立別", "學校類別", "學校名稱", "日夜別", "等級別",
                "新生註冊率(含境外生)", "各學制招生特色說明", "學校代碼",
                "核定總量招生名額", "新生保留入學資格人數", "實際註冊人數", "境外新生實際註冊人數",
            ],
            ["114", "公立", "一般大學", "國立政治大學", "D", "B", "83.333333333333", "特色", "0001", "24", "0", "20", "1"],
        ]);
        using var output = new StringWriter();
        using var error = new StringWriter();

        var exitCode = StatSystemRegistrationRateStatisticsCommand.Run(
            ["student-stat-system-registration-rate-statistics", "import", "--file", path, "--sheet", "學12-2", "--target", "json"],
            output,
            error);

        Assert.Equal(2, exitCode);
        Assert.Equal(string.Empty, error.ToString());

        using var document = JsonDocument.Parse(output.ToString());
        var root = document.RootElement;
        Assert.False(root.GetProperty("success").GetBoolean());
        Assert.Equal("STAT_SYSTEM_REGISTRATION_RATE_STATISTICS", root.GetProperty("tableName").GetString());
        Assert.Equal("MissingOutputPath", root.GetProperty("issues")[0].GetProperty("code").GetString());
    }
}
