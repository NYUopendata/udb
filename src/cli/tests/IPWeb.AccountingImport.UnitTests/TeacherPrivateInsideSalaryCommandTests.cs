using IPWeb.AccountingImport.Cli.CommandLine;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class TeacherPrivateInsideSalaryCommandTests
{
    [Fact]
    public void T9_C01_help_describes_the_public_flat_import_interface()
    {
        using var output = new StringWriter();
        using var error = new StringWriter();
        var exit = TeacherPrivateInsideSalaryCommand.Run(
            ["teacher-private-inside-salary", "--help"], output, error);
        Assert.Equal(0, exit);
        Assert.Contains("teacher-private-inside-salary import", output.ToString());
        Assert.Contains("--file", output.ToString());
        Assert.Contains("--manifest", output.ToString());
        Assert.Contains("--target json|mssql", output.ToString());
    }

    [Fact]
    public void T9_C02_sql_output_file_is_rejected_before_database_access()
    {
        using var output = new StringWriter();
        using var error = new StringWriter();
        var exit = TeacherPrivateInsideSalaryCommand.Run([
            "teacher-private-inside-salary", "import", "--file", "missing.xlsx",
            "--manifest", "missing.json", "--config", "missing-config.json",
            "--target", "mssql", "--output", "should-not-exist.json"
        ], output, error);
        Assert.Equal(64, exit);
        Assert.Empty(output.ToString());
        Assert.Contains("stdout", error.ToString());
        Assert.False(File.Exists("should-not-exist.json"));
    }
}
