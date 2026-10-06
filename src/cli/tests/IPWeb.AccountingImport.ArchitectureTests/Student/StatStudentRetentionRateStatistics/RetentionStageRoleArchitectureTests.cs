using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Student;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.ArchitectureTests;

public sealed class RetentionStageRoleArchitectureTests
{
    /// <summary>技術guard：report-only numeric entry不能另公開繞過stage。</summary>
    [Fact]
    public void Report_only_parser_has_no_public_entry()
        => Assert.Null(typeof(StatStudentRetentionRateStatisticsImporter).Assembly.GetType(
            "IPWeb.AccountingImport.Cli.Student.StatStudentRetentionRateStatisticsValueParser"));

    /// <summary>技術guard：resolver只依materialized DTO QueryService。</summary>
    [Fact]
    public void Period_resolver_depends_on_query_service()
    {
        var dependency = Assert.Single(Assert.Single(typeof(DapperStatStudentRetentionRateStatisticsPeriodKeyResolver)
            .GetConstructors()).GetParameters()).ParameterType;
        Assert.True(dependency.IsInterface && dependency.Name.EndsWith("QueryService", StringComparison.Ordinal));
    }
}
