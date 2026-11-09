using System.Data;
using System.Reflection;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Nodes;
using IPWeb.ReportImport.Cli.Accounting;
using IPWeb.ReportImport.Cli.Infrastructure.Database;
using IPWeb.ReportImport.Cli.Infrastructure.Persistence;
using IPWeb.ReportImport.Cli.Student;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.ArchitectureTests;

public sealed class SirdJointDualDegreeStudentsStatisticsRoleArchitectureTests
{
 [Fact] public void No_extra_public_parser()=>Assert.Null(typeof(SirdJointDualDegreeStudentsStatisticsImporter).Assembly.GetType("IPWeb.ReportImport.Cli.Student.SirdJointDualDegreeStudentsStatisticsValueParser"));
 [Theory] [InlineData("EduSystem")] [InlineData("RptMstKey")]
 public void Resolver_uses_report_owned_readonly_port(string role) {
  var a=typeof(SirdJointDualDegreeStudentsStatisticsImporter).Assembly;var t=a.GetType("IPWeb.ReportImport.Cli.Student.DapperSirdJointDualDegreeStudentsStatistics"+role+"Resolver")!;
  var p=a.GetType("IPWeb.ReportImport.Cli.Queries.ISirdJointDualDegreeStudentsStatisticsReferenceQueryService");Assert.NotNull(p);
  Assert.Contains(t.GetConstructors().SelectMany(c=>c.GetParameters()),v=>v.ParameterType==p);
  foreach(var method in p.GetMethods()) {var dto=method.ReturnType;Assert.Equal(p.Namespace,dto.Namespace);Assert.All(dto.GetProperties(),v=>Assert.True(v.SetMethod is null||v.SetMethod.ReturnParameter.GetRequiredCustomModifiers().Contains(typeof(System.Runtime.CompilerServices.IsExternalInit))));}
 }
}
