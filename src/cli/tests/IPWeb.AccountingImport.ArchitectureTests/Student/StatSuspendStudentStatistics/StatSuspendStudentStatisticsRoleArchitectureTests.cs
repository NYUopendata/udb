using System.Reflection;
using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Cli.Student;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.ArchitectureTests;

public sealed class StatSuspendStudentStatisticsRoleArchitectureTests
{

    [Fact]
    public void Shape_batch_owns_derived_university_target_collection()
        => Assert.NotNull(typeof(StatSuspendStudentStatisticsBatch).GetProperty("UniversityRows"));

    [Fact]
    public void Report_only_parser_has_no_extra_public_entry()
        => Assert.Null(typeof(StatSuspendStudentStatisticsImporter).Assembly.GetType("IPWeb.AccountingImport.Cli.Student.StatSuspendStudentStatisticsValueParser"));

    [Fact]
    public void Period_resolver_depends_only_on_query_service()
    {
        var dependency = Assert.Single(Assert.Single(typeof(DapperStatSuspendStudentStatisticsPeriodKeyResolver).GetConstructors()).GetParameters()).ParameterType;
        Assert.True(dependency.IsInterface && dependency.Name.EndsWith("QueryService", StringComparison.Ordinal));
    }
}
