using System.Data;
using System.Reflection;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Cli.Student;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.ArchitectureTests;

public sealed class StatUniversityRegistrationRateStatisticsRoleArchitectureTests
{
    [Fact]
    public void Report_parser_is_private_to_Rules()
        => Assert.Null(typeof(StatUniversityRegistrationRateStatisticsImporter).Assembly.GetType("IPWeb.AccountingImport.Cli.Student.StatUniversityRegistrationRateStatisticsValueParser"));

    [Fact]
    public void Resolver_accepts_readonly_period_query_port()
    {
        var assembly = typeof(StatUniversityRegistrationRateStatisticsImporter).Assembly;
        var port = assembly.GetType("IPWeb.AccountingImport.Cli.Queries.IStatUniversityRegistrationRateStatisticsPeriodQueryService");
        Assert.NotNull(port);
        Assert.Contains(typeof(DapperStatUniversityRegistrationRateStatisticsPeriodKeyResolver).GetConstructors().SelectMany(c => c.GetParameters()), p => p.ParameterType == port);
        foreach (var method in port.GetMethods())
        {
            Assert.Equal(port.Namespace, method.ReturnType.Namespace);
            Assert.All(method.ReturnType.GetProperties(), p => Assert.True(p.SetMethod is null || p.SetMethod.ReturnParameter.GetRequiredCustomModifiers().Contains(typeof(System.Runtime.CompilerServices.IsExternalInit))));
        }
    }
}
