using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Data;
using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Cli.Student;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.ArchitectureTests;

public sealed class SirdInternationalUniversityCooperationRoleArchitectureTests
{
    [Fact] public void Report_only_parser_has_no_extra_public_entry()=>Assert.Null(typeof(SirdInternationalUniversityCooperationImporter).Assembly.GetType("IPWeb.AccountingImport.Cli.Student.SirdInternationalUniversityCooperationValueParser"));
}
