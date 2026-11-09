using System.Reflection;
using IPWeb.ReportImport.Cli.Accounting;
using IPWeb.ReportImport.Cli.Infrastructure.Persistence;
using IPWeb.ReportImport.Cli.Student;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.ArchitectureTests;

public sealed class MoePartTimeStudentAssistantImplementationRoleArchitectureTests
{

    [Fact]
    public void Report_only_parser_has_no_extra_public_business_entry()
        => Assert.Null(typeof(MoePartTimeStudentAssistantImplementationImporter).Assembly.GetType("IPWeb.ReportImport.Cli.Student.MoePartTimeStudentAssistantImplementationValueParser"));
}
