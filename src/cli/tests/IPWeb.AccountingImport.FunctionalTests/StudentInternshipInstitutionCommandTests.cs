using System.Text.Json;
using IPWeb.AccountingImport.Cli.CommandLine;

namespace IPWeb.AccountingImport.FunctionalTests;

public sealed class StudentInternshipInstitutionCommandTests
{
    [Fact]
    public void Invalid_university_lookup_mode_returns_structured_failure()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
            "高教學21.xlsx",
            "工作表1",
            [
                ["學年度", "學校代碼", "學系代碼", "學系名稱", "學制名稱", "實習機構行業別", "實習機構數", "投保勞保", "投保校外實習保險", "投保兩者皆有", "投保兩者皆無", "待遇工資", "待遇獎學金", "待遇津貼", "待遇無"],
                ["113", "0001", "02222031", "民族學系", "學士班", "教育業", "4", "0", "4", "0", "0", "0", "0", "0", "4"],
            ]);
        using var output = new StringWriter();
        using var error = new StringWriter();
        var artifactPath = Path.Combine(Path.GetTempPath(), $"student-internship-institution-{Guid.NewGuid():N}.json");

        var exitCode = StudentInternshipInstitutionCommand.Run(
            ["student-internship-institution", "import", "--file", path, "--sheet", "工作表1", "--target", "json", "--output", artifactPath, "--university-lookup", "invalid"],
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

        var exitCode = StudentInternshipInstitutionCommand.Run(
            ["student-internship-institution", "import", "--file", "not-read.xlsx", "--target", "mssql", "--dry-run"],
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
            "高教學21.xlsx",
            "工作表1",
            [
                ["學年度", "學校代碼", "學系代碼", "學系名稱", "學制名稱", "實習機構行業別", "實習機構數", "投保勞保", "投保校外實習保險", "投保兩者皆有", "投保兩者皆無", "待遇工資", "待遇獎學金", "待遇津貼", "待遇無"],
                ["113", "0001", "02222031", "民族學系", "學士班", "教育業", "4", "0", "4", "0", "0", "0", "0", "0", "4"],
            ]);
        using var output = new StringWriter();
        using var error = new StringWriter();

        var exitCode = StudentInternshipInstitutionCommand.Run(
            ["student-internship-institution", "import", "--file", path, "--sheet", "工作表1", "--target", "json"],
            output,
            error);

        Assert.Equal(2, exitCode);
        Assert.Equal(string.Empty, error.ToString());

        using var document = JsonDocument.Parse(output.ToString());
        var root = document.RootElement;
        Assert.False(root.GetProperty("success").GetBoolean());
        Assert.Equal("SIRD_STUDENT_INTERNSHIP_INSTITUTION", root.GetProperty("tableName").GetString());
        Assert.Equal("MissingOutputPath", root.GetProperty("issues")[0].GetProperty("code").GetString());
    }
}
