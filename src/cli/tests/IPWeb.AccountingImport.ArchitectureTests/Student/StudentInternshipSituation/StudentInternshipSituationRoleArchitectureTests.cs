using System.Collections;
using System.Data;
using System.Reflection;
using IPWeb.ReportImport.Cli.Accounting;
using IPWeb.ReportImport.Cli.Student;
using IPWeb.ReportImport.Cli.Infrastructure.Database;
using IPWeb.ReportImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Contracts.Student;
using F = IPWeb.AccountingImport.Contracts.Student.StudentInternshipSituationField;

namespace IPWeb.AccountingImport.ArchitectureTests;

public sealed class StudentInternshipSituationRoleArchitectureTests
{
    [Fact] public void Conversion_does_not_offer_a_public_alternate_parser() => Assert.Null(typeof(StudentInternshipSituationApplyBusinessRulesStage).Assembly.GetType("IPWeb.ReportImport.Cli.Student.StudentInternshipSituationValueParser"));
}
