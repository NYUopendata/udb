using System.Collections;
using System.Data;
using System.Reflection;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Student;
using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Contracts.Student;
using F = IPWeb.AccountingImport.Contracts.Student.StudentInternshipSituationField;

namespace IPWeb.AccountingImport.ArchitectureTests;

public sealed class StudentInternshipSituationRoleArchitectureTests
{
    [Fact] public void Conversion_does_not_offer_a_public_alternate_parser() => Assert.Null(typeof(StudentInternshipSituationApplyBusinessRulesStage).Assembly.GetType("IPWeb.AccountingImport.Cli.Student.StudentInternshipSituationValueParser"));
}
