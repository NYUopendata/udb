using System.Data;
using System.Reflection;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Nodes;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Cli.Student;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.ArchitectureTests;

public sealed class SirdContinuingEducationAndExchangeStudentsStatisticsRoleArchitectureTests
{
 [Fact] public void No_extra_public_parser()=>Assert.Null(typeof(SirdContinuingEducationAndExchangeStudentsStatisticsImporter).Assembly.GetType("IPWeb.AccountingImport.Cli.Student.SirdContinuingEducationAndExchangeStudentsStatisticsValueParser"));
 [Theory] [InlineData("EduSystem")] [InlineData("RptMstKey")]
 public void Resolver_uses_report_owned_readonly_port(string role) {
  var a=typeof(SirdContinuingEducationAndExchangeStudentsStatisticsImporter).Assembly;var t=a.GetType("IPWeb.AccountingImport.Cli.Student.DapperSirdContinuingEducationAndExchangeStudentsStatistics"+role+"Resolver")!;
  var p=a.GetType("IPWeb.AccountingImport.Cli.Queries.ISirdContinuingEducationAndExchangeStudentsStatisticsReferenceQueryService");Assert.NotNull(p);
  Assert.Contains(t.GetConstructors().SelectMany(c=>c.GetParameters()),v=>v.ParameterType==p);
  foreach(var method in p.GetMethods()) {var dto=method.ReturnType;Assert.Equal(p.Namespace,dto.Namespace);Assert.All(dto.GetProperties(),v=>Assert.True(v.SetMethod is null||v.SetMethod.ReturnParameter.GetRequiredCustomModifiers().Contains(typeof(System.Runtime.CompilerServices.IsExternalInit))));}
 }
}
