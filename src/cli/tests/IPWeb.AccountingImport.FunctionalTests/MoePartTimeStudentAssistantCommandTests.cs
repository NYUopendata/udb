using System.Text.Json;
using IPWeb.AccountingImport.Cli.CommandLine;

namespace IPWeb.AccountingImport.FunctionalTests;

public sealed class MoePartTimeStudentAssistantCommandTests
{
    [Fact]
    public void Invalid_university_lookup_mode_returns_structured_failure()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
            "高教學17.xlsx",
            "工作表1",
            [
                ["學年度", "學校代碼", "獎助生人數", "勞僱型學生兼任助理人數"],
                ["113", "0001", "15", "27"],
            ]);
        using var output = new StringWriter();
        using var error = new StringWriter();
        var artifactPath = Path.Combine(Path.GetTempPath(), $"student-moe-part-time-student-assistant-{Guid.NewGuid():N}.json");

        var exitCode = MoePartTimeStudentAssistantCommand.Run(
            ["student-moe-part-time-student-assistant", "import", "--file", path, "--sheet", "工作表1", "--target", "json", "--output", artifactPath, "--university-lookup", "invalid"],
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

        var exitCode = MoePartTimeStudentAssistantCommand.Run(
            ["student-moe-part-time-student-assistant", "import", "--file", "not-read.xlsx", "--target", "mssql", "--dry-run"],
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
            "高教學17.xlsx",
            "工作表1",
            [
                ["學年度", "學校代碼", "獎助生人數", "勞僱型學生兼任助理人數"],
                ["113", "0001", "15", "27"],
            ]);
        using var output = new StringWriter();
        using var error = new StringWriter();

        var exitCode = MoePartTimeStudentAssistantCommand.Run(
            ["student-moe-part-time-student-assistant", "import", "--file", path, "--sheet", "工作表1", "--target", "json"],
            output,
            error);

        Assert.Equal(2, exitCode);
        Assert.Equal(string.Empty, error.ToString());

        using var document = JsonDocument.Parse(output.ToString());
        var root = document.RootElement;
        Assert.False(root.GetProperty("success").GetBoolean());
        Assert.Equal("MOE_PART_TIME_STUDENT_ASSISTANT", root.GetProperty("tableName").GetString());
        Assert.Equal("MissingOutputPath", root.GetProperty("issues")[0].GetProperty("code").GetString());
    }
}
