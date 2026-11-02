using System.Text.Json;
using IPWeb.AccountingImport.Cli.CommandLine;

namespace IPWeb.AccountingImport.FunctionalTests;

public sealed class SirdCollegeGrandPeopleStatisticsAndDegreeInfoCommandTests
{
    /// <summary>
    /// 測試目標：invalid university lookup mode 會回傳結構化失敗結果。
    /// </summary>
    [Fact]
    public void Invalid_university_lookup_mode_returns_structured_failure()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
            "高教學2-3.xlsx",
            "工作表1",
            [
                ["學年度", "學校代碼", "學校名稱", "學院", "單位代碼", "單位名稱", "學制名稱", "學籍分組", "畢業授予學位中文名稱", "畢業授予學位英文名稱全稱", "畢業授予學位英文名稱簡稱", "畢業總人數男", "畢業總人數女"],
                ["113", "0001", "國立政治大學", "文學院", "02322008", "中國文學系", "學士班", "", "文學學士", "Bachelor of Arts", "B.A.", "20", "48"],
            ]);
        using var output = new StringWriter();
        using var error = new StringWriter();
        var artifactPath = Path.Combine(Path.GetTempPath(), $"student-sird-college-grand-{Guid.NewGuid():N}.json");

        var exitCode = SirdCollegeGrandPeopleStatisticsAndDegreeInfoCommand.Run(
            ["student-sird-college-grand-people-statistics-and-degree-info", "import", "--file", path, "--sheet", "工作表1", "--target", "json", "--output", artifactPath, "--university-lookup", "invalid"],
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

        var exitCode = SirdCollegeGrandPeopleStatisticsAndDegreeInfoCommand.Run(
            ["student-sird-college-grand-people-statistics-and-degree-info", "import", "--file", "not-read.xlsx", "--target", "mssql", "--dry-run"],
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
            "高教學2-3.xlsx",
            "工作表1",
            [
                ["學年度", "學校代碼", "學校名稱", "學院", "單位代碼", "單位名稱", "學制名稱", "學籍分組", "畢業授予學位中文名稱", "畢業授予學位英文名稱全稱", "畢業授予學位英文名稱簡稱", "畢業總人數男", "畢業總人數女"],
                ["113", "0001", "國立政治大學", "文學院", "02322008", "中國文學系", "學士班", "", "文學學士", "Bachelor of Arts", "B.A.", "20", "48"],
            ]);
        using var output = new StringWriter();
        using var error = new StringWriter();

        var exitCode = SirdCollegeGrandPeopleStatisticsAndDegreeInfoCommand.Run(
            ["student-sird-college-grand-people-statistics-and-degree-info", "import", "--file", path, "--sheet", "工作表1", "--target", "json"],
            output,
            error);

        Assert.Equal(2, exitCode);
        Assert.Equal(string.Empty, error.ToString());

        using var document = JsonDocument.Parse(output.ToString());
        var root = document.RootElement;
        Assert.False(root.GetProperty("success").GetBoolean());
        Assert.Equal("SIRD_COLLEGE_GRAND_PEOPLE_STATISTICS_AND_DEGREE_INFO", root.GetProperty("tableName").GetString());
        Assert.Equal("MissingOutputPath", root.GetProperty("issues")[0].GetProperty("code").GetString());
    }
}
