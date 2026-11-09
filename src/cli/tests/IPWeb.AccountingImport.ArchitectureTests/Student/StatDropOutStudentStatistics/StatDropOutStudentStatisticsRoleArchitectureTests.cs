using System.Reflection;
using IPWeb.ReportImport.Cli.Queries;
using IPWeb.ReportImport.Cli.Accounting;
using IPWeb.ReportImport.Cli.Infrastructure.Persistence;
using IPWeb.ReportImport.Cli.Student;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.ArchitectureTests;

public sealed class StatDropOutStudentStatisticsRoleArchitectureTests
{

    [Fact]
    public void Shape_batch_owns_derived_university_target_collection()
        => Assert.NotNull(typeof(StatDropOutStudentStatisticsBatch).GetProperty("UniversityRows"));

    [Fact]
    public void Report_only_parser_has_no_extra_public_entry()
        => Assert.Null(typeof(StatDropOutStudentStatisticsImporter).Assembly.GetType("IPWeb.ReportImport.Cli.Student.StatDropOutStudentStatisticsValueParser"));

    [Fact]
    public void Period_resolver_depends_only_on_query_service()
    {
        var dependency = Assert.Single(Assert.Single(typeof(DapperStatDropOutStudentStatisticsPeriodKeyResolver).GetConstructors()).GetParameters()).ParameterType;
        Assert.True(dependency.IsInterface && dependency.Name.EndsWith("QueryService", StringComparison.Ordinal));
    }
}
