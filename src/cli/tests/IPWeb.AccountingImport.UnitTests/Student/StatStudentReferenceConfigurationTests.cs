using IPWeb.ReportImport.Cli.Student;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class StatStudentReferenceConfigurationTests
{
    [Fact]
    public void Ulist_is_optional_because_periods_come_from_opendata_SYS_RPT_MST()
    {
        Assert.True(StatStudentReferenceConfigurationFactory.TryCreate(
            " opendata ", null, out var configuration, out _));

        Assert.Equal("opendata", configuration.OpendataConnectionString);
        Assert.Equal(string.Empty, configuration.UlistConnectionString);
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
