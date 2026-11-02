using System.Text.Json;
using IPWeb.AccountingImport.Cli.CommandLine;

namespace IPWeb.AccountingImport.FunctionalTests;

public sealed class TeacherTeachingRatioCommandTests
{
    [Fact]
    public void Invalid_university_lookup_mode_returns_structured_failure()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
            "校17.專兼任教師授課比率-以「校」統計.xlsx",
            "工作表1",
            [
                ["學年度", "學期", "學校代碼", "專任教師授課數必修", "專任教師授課數選修", "兼任教師授課數必修", "兼任教師授課數選修", "專任教師授課比率", "兼任教師授課比率"],
                ["113", "下", "1043", "481", "226", "60", "63", "0.8518072289156626", "0.14819277108433734"],
            ]);
        using var output = new StringWriter();
        using var error = new StringWriter();
        var artifactPath = Path.Combine(Path.GetTempPath(), $"teacher-teaching-ratio-{Guid.NewGuid():N}.json");

        var exitCode = TeacherTeachingRatioCommand.Run(
            ["teacher-teaching-ratio", "import", "--file", path, "--sheet", "工作表1", "--target", "json", "--output", artifactPath, "--university-lookup", "invalid"],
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

        var exitCode = TeacherTeachingRatioCommand.Run(
            ["teacher-teaching-ratio", "import", "--file", "not-read.xlsx", "--target", "mssql", "--dry-run"],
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
            "校17.專兼任教師授課比率-以「校」統計.xlsx",
            "工作表1",
            [
                ["學年度", "學期", "學校代碼", "專任教師授課數必修", "專任教師授課數選修", "兼任教師授課數必修", "兼任教師授課數選修", "專任教師授課比率", "兼任教師授課比率"],
                ["113", "下", "1043", "481", "226", "60", "63", "0.8518072289156626", "0.14819277108433734"],
            ]);
        using var output = new StringWriter();
        using var error = new StringWriter();

        var exitCode = TeacherTeachingRatioCommand.Run(
            ["teacher-teaching-ratio", "import", "--file", path, "--sheet", "工作表1", "--target", "json"],
            output,
            error);

        Assert.Equal(2, exitCode);
        Assert.Equal(string.Empty, error.ToString());

        using var document = JsonDocument.Parse(output.ToString());
        var root = document.RootElement;
        Assert.False(root.GetProperty("success").GetBoolean());
        Assert.Equal("SIRD_REGULAR_ADJUNCT_TEACHER_RATIO", root.GetProperty("tableName").GetString());
        Assert.Equal("MissingOutputPath", root.GetProperty("issues")[0].GetProperty("code").GetString());
    }
}
