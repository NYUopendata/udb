using IPWeb.ReportImport.Cli.Student;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class StatStudentReferenceConfigurationTests
{
    [Fact]
    public void Requires_both_explicit_reference_connections()
    {
        Assert.False(StatStudentReferenceConfigurationFactory.TryCreate(
            "opendata", null, out _, out var issue));

        Assert.Equal(("ReferenceConnectionMissing", "Ulist"), (issue.Code, issue.Field));
        Assert.Contains("SYS_B_PERIOD", issue.Message);
    }

    [Fact]
    public void Reports_missing_opendata_reference_connection()
    {
        Assert.False(StatStudentReferenceConfigurationFactory.TryCreate(
            null, "ulist", out _, out var issue));

        Assert.Equal(("ReferenceConnectionMissing", "Opendata"), (issue.Code, issue.Field));
    }

    [Fact]
    public void Preserves_distinct_connection_roles()
    {
        Assert.True(StatStudentReferenceConfigurationFactory.TryCreate(
            " opendata ", " ulist ", out var configuration, out _));

        Assert.Equal("opendata", configuration.OpendataConnectionString);
        Assert.Equal("ulist", configuration.UlistConnectionString);
    }
}
