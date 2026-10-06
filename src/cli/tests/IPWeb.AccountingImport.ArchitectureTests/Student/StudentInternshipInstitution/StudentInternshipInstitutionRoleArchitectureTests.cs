using System.Collections;
using System.Data;
using System.Reflection;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Student;
using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Contracts.Student;
using F = IPWeb.AccountingImport.Contracts.Student.StudentInternshipInstitutionField;

namespace IPWeb.AccountingImport.ArchitectureTests;

public sealed class StudentInternshipInstitutionRoleArchitectureTests
{
    [Fact] public void Conversion_does_not_offer_a_public_alternate_parser() => Assert.Null(typeof(StudentInternshipInstitutionApplyBusinessRulesStage).Assembly.GetType("IPWeb.AccountingImport.Cli.Student.StudentInternshipInstitutionValueParser"));
    [Fact] public void Query_constructor_uses_readonly_family_owned_DTO_port() {
        var ctor=Assert.Single(typeof(DapperEduSystemResolver).GetConstructors(),c=>c.GetParameters()[0].ParameterType.Name=="IStudentInternshipReferenceQueryService");var port=ctor.GetParameters()[0].ParameterType;Assert.True(port.IsInterface);Assert.Equal("IPWeb.AccountingImport.Cli.Queries",port.Namespace);var dto=port.GetMethod("GetEducationSystem")!.ReturnType;Assert.Equal(port.Namespace,dto.Namespace);Assert.True(dto.IsSealed);Assert.All(dto.GetProperties(),p=>Assert.Contains(typeof(System.Runtime.CompilerServices.IsExternalInit),p.SetMethod!.ReturnParameter.GetRequiredCustomModifiers()));
    }
}
