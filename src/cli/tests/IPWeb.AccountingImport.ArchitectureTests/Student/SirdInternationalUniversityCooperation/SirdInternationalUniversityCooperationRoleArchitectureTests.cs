using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Data;
using IPWeb.ReportImport.Cli.Infrastructure.Database;
using IPWeb.ReportImport.Cli.Accounting;
using IPWeb.ReportImport.Cli.Infrastructure.Persistence;
using IPWeb.ReportImport.Cli.Student;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.ArchitectureTests;

public sealed class SirdInternationalUniversityCooperationRoleArchitectureTests
{
    [Fact] public void Report_only_parser_has_no_extra_public_entry()=>Assert.Null(typeof(SirdInternationalUniversityCooperationImporter).Assembly.GetType("IPWeb.ReportImport.Cli.Student.SirdInternationalUniversityCooperationValueParser"));
}
