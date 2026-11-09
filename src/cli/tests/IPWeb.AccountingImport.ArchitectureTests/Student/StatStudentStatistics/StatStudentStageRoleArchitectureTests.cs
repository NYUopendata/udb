using IPWeb.ReportImport.Cli.Queries;
using IPWeb.ReportImport.Cli.Accounting;
using IPWeb.ReportImport.Cli.Student;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.ArchitectureTests;

public sealed class StatStudentStageRoleArchitectureTests
{

    /// <summary>技術 guard：report-only parser不提供stage之外的public執行入口。</summary>
    [Fact]
    public void Report_only_value_parser_has_no_public_entry()
        => Assert.Null(typeof(StatStudentStatisticsImporter).Assembly.GetType(
            "IPWeb.ReportImport.Cli.Student.StatStudentStatisticsValueParser"));

    /// <summary>技術 guard：resolver只接收已materialize DTO的查詢介面。</summary>
    [Fact]
    public void Period_resolver_depends_on_query_service_interface()
    {
        var dependency = Assert.Single(Assert.Single(typeof(DapperStatStudentStatisticsPeriodKeyResolver)
            .GetConstructors()).GetParameters()).ParameterType;
        Assert.True(dependency.IsInterface && dependency.Name.EndsWith("QueryService", StringComparison.Ordinal));
    }
}
