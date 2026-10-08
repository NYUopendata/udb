using IPWeb.AccountingImport.Cli.CommandLine;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class TeacherEmploymentCounselorCommandTests
{
    [Fact]
    public void Sql_output_file_option_is_rejected_before_any_import_or_database_access()
    {
        using var output = new StringWriter();
        using var error = new StringWriter();
        var exit = TeacherEmploymentCounselorCommand.Run([
            "teacher-employment-counselor", "import",
            "--tech-file", "does-not-exist-tech.xlsx",
            "--tech-manifest", "does-not-exist-tech.json",
            "--hedb-file", "does-not-exist-hedb.xlsx",
            "--hedb-manifest", "does-not-exist-hedb.json",
            "--config", "does-not-exist-config.json",
            "--target", "mssql", "--output", "does-not-exist-result.json"
        ], output, error);
        Assert.Equal(64, exit);
        Assert.Empty(output.ToString());
        Assert.Contains("stdout", error.ToString());
        Assert.False(File.Exists("does-not-exist-result.json"));
    }
}
