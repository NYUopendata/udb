using IPWeb.AccountingImport.Cli.CommandLine;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class StatTeacherIntegrationCommandTests
{
    [Fact]
    public void Duplicate_dry_run_is_a_usage_error_without_configuration_or_io()
    {
        using var output = new StringWriter();
        using var error = new StringWriter();
        var result = StatTeacherIntegrationCommand.Run(["teacher-stat-teacher-integration", "import", "--dry-run", "--dry-run"], output, error);
        Assert.Equal(64, result);
        Assert.Contains("duplicate", error.ToString());
        Assert.Equal("", output.ToString());
    }
}
