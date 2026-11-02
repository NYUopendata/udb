using System.Text.Json;
using IPWeb.AccountingImport.Cli.CommandLine;

namespace IPWeb.AccountingImport.FunctionalTests;

public sealed class StudentInternshipSituationCommandTests
{
    [Fact]
    public void Invalid_university_lookup_mode_returns_structured_failure()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
            "高教學20.xlsx",
            "工作表1",
            [
                ["學年度", "學校代碼", "學系代碼", "學系名稱", "學制名稱", "寒假實習人次男", "寒假實習人次女", "寒假實習總時數", "暑假實習人次男", "暑假實習人次女", "暑假實習總時數", "全學期/單一學期實習人次男", "全學期/單一學期實習人次女", "全學期/單一學期實習總時數", "學期期間實習人次男", "學期期間實習人次女", "學期期間實習總時數", "全學年實習人次男", "全學年實習人次女", "全學年實習總時數"],
                ["113", "0001", "02222031", "民族學系", "學士班", "0", "0", "0", "3", "2", "1600", "0", "1", "720", "0", "2", "800", "1", "12", "1660"],
            ]);
        using var output = new StringWriter();
        using var error = new StringWriter();
        var artifactPath = Path.Combine(Path.GetTempPath(), $"student-internship-situation-{Guid.NewGuid():N}.json");

        var exitCode = StudentInternshipSituationCommand.Run(
            ["student-internship-situation", "import", "--file", path, "--sheet", "工作表1", "--target", "json", "--output", artifactPath, "--university-lookup", "invalid"],
            output,
            error);

        Assert.Equal(2, exitCode);
        Assert.Equal(string.Empty, error.ToString());

        using var document = JsonDocument.Parse(output.ToString());
        var root = document.RootElement;
        Assert.False(root.GetProperty("success").GetBoolean());
        Assert.Equal("InvalidUniversityLookupMode", root.GetProperty("issues")[0].GetProperty("code").GetString());
    }

    [Fact]
    public void Dry_run_rejects_mssql_target_to_prevent_database_side_effects()
    {
        using var output = new StringWriter();
        using var error = new StringWriter();

        var exitCode = StudentInternshipSituationCommand.Run(
            ["student-internship-situation", "import", "--file", "not-read.xlsx", "--target", "mssql", "--dry-run"],
            output,
            error);

        Assert.Equal(2, exitCode);
        Assert.Equal(string.Empty, error.ToString());

        using var document = JsonDocument.Parse(output.ToString());
        var root = document.RootElement;
        Assert.False(root.GetProperty("success").GetBoolean());
        Assert.Equal("DryRunTargetConflict", root.GetProperty("issues")[0].GetProperty("code").GetString());
    }

    [Fact]
    public void Json_target_without_output_returns_structured_failure()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
            "高教學20.xlsx",
            "工作表1",
            [
                ["學年度", "學校代碼", "學系代碼", "學系名稱", "學制名稱", "寒假實習人次男", "寒假實習人次女", "寒假實習總時數", "暑假實習人次男", "暑假實習人次女", "暑假實習總時數", "全學期/單一學期實習人次男", "全學期/單一學期實習人次女", "全學期/單一學期實習總時數", "學期期間實習人次男", "學期期間實習人次女", "學期期間實習總時數", "全學年實習人次男", "全學年實習人次女", "全學年實習總時數"],
                ["113", "0001", "02222031", "民族學系", "學士班", "0", "0", "0", "3", "2", "1600", "0", "1", "720", "0", "2", "800", "1", "12", "1660"],
            ]);
        using var output = new StringWriter();
        using var error = new StringWriter();

        var exitCode = StudentInternshipSituationCommand.Run(
            ["student-internship-situation", "import", "--file", path, "--sheet", "工作表1", "--target", "json"],
            output,
            error);

        Assert.Equal(2, exitCode);
        Assert.Equal(string.Empty, error.ToString());

        using var document = JsonDocument.Parse(output.ToString());
        var root = document.RootElement;
        Assert.False(root.GetProperty("success").GetBoolean());
        Assert.Equal("SIRD_STUDENT_INTERNSHIP_SITUATION", root.GetProperty("tableName").GetString());
        Assert.Equal("MissingOutputPath", root.GetProperty("issues")[0].GetProperty("code").GetString());
    }
}

