using System.Text.Json;
using IPWeb.AccountingImport.Cli.CommandLine;

namespace IPWeb.AccountingImport.FunctionalTests;

public sealed class SirdDelayGraduationStatisticsCommandTests
{
    /// <summary>
    /// 測試目標：invalid university lookup mode 會回傳結構化失敗結果。
    /// </summary>
    [Fact]
    public void Invalid_university_lookup_mode_returns_structured_failure()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
            "技專學4.xlsx",
            "學4",
            [
                [
                    "學年度", "學期", "學校統計處代碼", "學校名稱", "學院",
                    "單位代碼(統計處代碼)", "單位名稱", "學制班別", "性別", "身份類別",
                    "延長修業學期數", "小計",
                    "因畢業學分未修滿因素", "因未通過畢業門檻(修件)因素", "因修讀雙主修因素",
                    "因修讀輔系因素", "因修讀跨校學位因素", "因出國學習因素",
                    "因修讀教育學程(學分學程)因素", "因病因素", "因個人因素", "其他因素",
                ],
                [
                    "114", "上", "0022", "國立臺灣科技大學", "人文社會學院",
                    string.Empty, "應用外語系", "二技(日)", "女", "非原住民族學生",
                    "1", "1", "1", "0", "0", "0", "0", "1", "0", "0", "0", "0",
                ],
            ]);
        using var output = new StringWriter();
        using var error = new StringWriter();
        var artifactPath = Path.Combine(Path.GetDirectoryName(path)!, $"delay-graduation-test-{Guid.NewGuid():N}.json");

        var exitCode = SirdDelayGraduationStatisticsCommand.Run(
            ["student-sird-delay-graduation-statistics", "import", "--file", path, "--sheet", "學4", "--target", "json", "--output", artifactPath, "--university-lookup", "invalid"],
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

        var exitCode = SirdDelayGraduationStatisticsCommand.Run(
            ["student-sird-delay-graduation-statistics", "import", "--file", "not-read.xlsx", "--target", "mssql", "--dry-run"],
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
            "技專學4b.xlsx",
            "學4",
            [
                [
                    "學年度", "學期", "學校統計處代碼", "學校名稱", "學院",
                    "單位代碼(統計處代碼)", "單位名稱", "學制班別", "性別", "身份類別",
                    "延長修業學期數", "小計",
                    "因畢業學分未修滿因素", "因未通過畢業門檻(修件)因素", "因修讀雙主修因素",
                    "因修讀輔系因素", "因修讀跨校學位因素", "因出國學習因素",
                    "因修讀教育學程(學分學程)因素", "因病因素", "因個人因素", "其他因素",
                ],
                [
                    "114", "上", "0022", "國立臺灣科技大學", "人文社會學院",
                    string.Empty, "應用外語系", "二技(日)", "女", "非原住民族學生",
                    "1", "1", "1", "0", "0", "0", "0", "1", "0", "0", "0", "0",
                ],
            ]);
        using var output = new StringWriter();
        using var error = new StringWriter();

        var exitCode = SirdDelayGraduationStatisticsCommand.Run(
            ["student-sird-delay-graduation-statistics", "import", "--file", path, "--sheet", "學4", "--target", "json"],
            output,
            error);

        Assert.Equal(2, exitCode);
        Assert.Equal(string.Empty, error.ToString());

        using var document = JsonDocument.Parse(output.ToString());
        var root = document.RootElement;
        Assert.False(root.GetProperty("success").GetBoolean());
        Assert.Equal("MissingOutputPath", root.GetProperty("issues")[0].GetProperty("code").GetString());
    }
}
