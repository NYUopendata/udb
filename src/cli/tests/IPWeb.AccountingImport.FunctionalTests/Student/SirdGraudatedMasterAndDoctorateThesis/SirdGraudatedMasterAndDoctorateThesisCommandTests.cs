using System.Text.Json;
using IPWeb.AccountingImport.Cli.CommandLine;

namespace IPWeb.AccountingImport.FunctionalTests;

public sealed class SirdGraudatedMasterAndDoctorateThesisCommandTests
{
    /// <summary>
    /// 測試目標：invalid university lookup mode 會回傳結構化失敗結果。
    /// </summary>
    [Fact]
    public void Invalid_university_lookup_mode_returns_structured_failure()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
            "高教學2-4.xlsx",
            "工作表1",
            [
                ["學年度", "學校代碼", "學院名稱", "單位代碼", "單位名稱", "學制名稱", "學籍分組", "畢業總人數(A)", "課程必修或畢業條件(A1)", "自主修讀(A2)", "無修讀(A3)", "修習比率(%)(B)", "公開件數(C1)", "延後公開件數(C2)", "不公開件數(C3)", "延後及不公開比率(%)(D)", "符合各學位考試委員職級之教師或院士(E)", "有博士學位且學術有成就(F)", "屬稀少或特殊性考試委員(G)", "遴聘稀少或特殊條件之考試委員人次比率(%)(H)"],
                ["113", "0001", "文學院", "02322008", "中國文學系", "博士班", "", "9", "6", "0", "3", "66.67%", "9", "0", "0", "0%", "45", "0", "0", "0%"],
            ]);
        using var output = new StringWriter();
        using var error = new StringWriter();
        var artifactPath = Path.Combine(Path.GetTempPath(), $"student-sird-thesis-{Guid.NewGuid():N}.json");

        var exitCode = SirdGraudatedMasterAndDoctorateThesisCommand.Run(
            ["student-sird-graudated-master-and-doctorate-thesis", "import", "--file", path, "--sheet", "工作表1", "--target", "json", "--output", artifactPath, "--university-lookup", "invalid"],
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

        var exitCode = SirdGraudatedMasterAndDoctorateThesisCommand.Run(
            ["student-sird-graudated-master-and-doctorate-thesis", "import", "--file", "not-read.xlsx", "--target", "mssql", "--dry-run"],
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
            "高教學2-4.xlsx",
            "工作表1",
            [
                ["學年度", "學校代碼", "學院名稱", "單位代碼", "單位名稱", "學制名稱", "學籍分組", "畢業總人數(A)", "課程必修或畢業條件(A1)", "自主修讀(A2)", "無修讀(A3)", "修習比率(%)(B)", "公開件數(C1)", "延後公開件數(C2)", "不公開件數(C3)", "延後及不公開比率(%)(D)", "符合各學位考試委員職級之教師或院士(E)", "有博士學位且學術有成就(F)", "屬稀少或特殊性考試委員(G)", "遴聘稀少或特殊條件之考試委員人次比率(%)(H)"],
                ["113", "0001", "文學院", "02322008", "中國文學系", "博士班", "", "9", "6", "0", "3", "66.67%", "9", "0", "0", "0%", "45", "0", "0", "0%"],
            ]);
        using var output = new StringWriter();
        using var error = new StringWriter();

        var exitCode = SirdGraudatedMasterAndDoctorateThesisCommand.Run(
            ["student-sird-graudated-master-and-doctorate-thesis", "import", "--file", path, "--sheet", "工作表1", "--target", "json"],
            output,
            error);

        Assert.Equal(2, exitCode);
        Assert.Equal(string.Empty, error.ToString());

        using var document = JsonDocument.Parse(output.ToString());
        var root = document.RootElement;
        Assert.False(root.GetProperty("success").GetBoolean());
        Assert.Equal("GRAUDATEDMASTERANDDOCTORATETHESISMASTER", root.GetProperty("tableName").GetString());
        Assert.Equal("MissingOutputPath", root.GetProperty("issues")[0].GetProperty("code").GetString());
    }
}
