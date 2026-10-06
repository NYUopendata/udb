using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Data;
using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Cli.Student;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.ArchitectureTests;

public sealed class SirdParticipationStatisticsRoleArchitectureTests
{
    [Fact] public void Report_only_parser_has_no_extra_public_entry()=>Assert.Null(typeof(SirdParticipationStatisticsImporter).Assembly.GetType("IPWeb.AccountingImport.Cli.Student.SirdParticipationStatisticsValueParser"));
    [Theory] [InlineData("DapperSirdParticipationEduSystemResolver","ISirdParticipationReferenceQueryService")][InlineData("DapperSirdParticipationRptMstKeyResolver","ISirdParticipationReferenceQueryService")]
    public void Resolver_uses_readonly_query_port_instead_of_owning_SQL(string name,string port) {
        var t=typeof(SirdParticipationStatisticsImporter).Assembly.GetType("IPWeb.AccountingImport.Cli.Student."+name)!;
        Assert.Contains(t.GetConstructors().SelectMany(c=>c.GetParameters()),p=>p.ParameterType.Name==port);
    }
}
