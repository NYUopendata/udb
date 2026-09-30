using System.Text.Json;
using IPWeb.AccountingImport.Cli.CommandLine;

namespace IPWeb.AccountingImport.FunctionalTests;

public sealed class StatDepartmentRegistrationRateStatisticsCommandTests
{
    /// <summary>
    /// 測試目標：invalid university lookup mode 會回傳結構化失敗結果。
    /// </summary>
    [Fact]
    public void Invalid_university_lookup_mode_returns_structured_failure()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
            "統計處學生類學12-1.normalized.xlsx",
            "學12-1",
        [
            [
                "學年度", "學校代碼", "科系代碼", "科系名稱", "日夜別", "等級別", "新生註冊率(含境外生)",
                "系所招生特色說明", "招生特色說明資訊網", "核定總量招生名額", "新生保留入學資格人數",
                "實際註冊人數", "是否公布註冊率(1:公布 2:不公布)", "境外新生實際註冊人數",
            ],
            ["114", "0001", "01111001", "教育學系", "D", "B", "83.333333333333", "特色", "https://example.test/one", "24", "0", "20", "1", "1"],
        ]);
        using var output = new StringWriter();
        using var error = new StringWriter();
        var artifactPath = Path.Combine(Path.GetTempPath(), $"stat-department-registration-rate-{Guid.NewGuid():N}.json");

        var exitCode = StatDepartmentRegistrationRateStatisticsCommand.Run(
            ["student-stat-department-registration-rate-statistics", "import", "--file", path, "--sheet", "學12-1", "--target", "json", "--output", artifactPath, "--university-lookup", "invalid"],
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

        var exitCode = StatDepartmentRegistrationRateStatisticsCommand.Run(
            ["student-stat-department-registration-rate-statistics", "import", "--file", "not-read.xlsx", "--target", "mssql", "--dry-run"],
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
            "統計處學生類學12-1.normalized.xlsx",
            "學12-1",
        [
            [
                "學年度", "學校代碼", "科系代碼", "科系名稱", "日夜別", "等級別", "新生註冊率(含境外生)",
                "系所招生特色說明", "招生特色說明資訊網", "核定總量招生名額", "新生保留入學資格人數",
                "實際註冊人數", "是否公布註冊率(1:公布 2:不公布)", "境外新生實際註冊人數",
            ],
            ["114", "0001", "01111001", "教育學系", "D", "B", "83.333333333333", "特色", "https://example.test/one", "24", "0", "20", "1", "1"],
        ]);
        using var output = new StringWriter();
        using var error = new StringWriter();

        var exitCode = StatDepartmentRegistrationRateStatisticsCommand.Run(
            ["student-stat-department-registration-rate-statistics", "import", "--file", path, "--sheet", "學12-1", "--target", "json"],
            output,
            error);

        Assert.Equal(2, exitCode);
        Assert.Equal(string.Empty, error.ToString());

        using var document = JsonDocument.Parse(output.ToString());
        var root = document.RootElement;
        Assert.False(root.GetProperty("success").GetBoolean());
        Assert.Equal("STAT_DEPARTMENT_REGISTRATION_RATE_STATISTICS", root.GetProperty("tableName").GetString());
        Assert.Equal("MissingOutputPath", root.GetProperty("issues")[0].GetProperty("code").GetString());
    }
}
