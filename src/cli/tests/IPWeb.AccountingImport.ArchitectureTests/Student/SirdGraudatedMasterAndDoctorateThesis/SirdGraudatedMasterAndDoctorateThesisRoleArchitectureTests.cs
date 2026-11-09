using System.Collections;
using System.Data;
using System.Reflection;
using IPWeb.ReportImport.Cli.Accounting;
using IPWeb.ReportImport.Cli.Student;
using IPWeb.ReportImport.Cli.Infrastructure.Database;
using IPWeb.ReportImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Contracts.Student;
using F = IPWeb.AccountingImport.Contracts.Student.SirdGraudatedMasterAndDoctorateThesisField;

namespace IPWeb.AccountingImport.ArchitectureTests;

public sealed class SirdGraudatedMasterAndDoctorateThesisRoleArchitectureTests
{
    [Fact] public void Report_conversion_has_no_public_alternate_parser_entry()
        => Assert.Null(typeof(SirdGraudatedMasterAndDoctorateThesisApplyBusinessRulesStage).Assembly.GetType("IPWeb.ReportImport.Cli.Student.SirdGraudatedMasterAndDoctorateThesisValueParser"));
    [Fact] public void Reference_adapter_is_owned_by_Queries_and_returns_readonly_DTO()
    {
        var ctor=Assert.Single(typeof(DapperSirdGraudatedMasterAndDoctorateThesisEduSystemResolver).GetConstructors(),c=>c.GetParameters()[0].ParameterType.Name=="ISirdGraudatedMasterAndDoctorateThesisReferenceQueryService");
        var port=ctor.GetParameters()[0].ParameterType;Assert.True(port.IsInterface);Assert.Equal("IPWeb.ReportImport.Cli.Queries",port.Namespace);
        var dto=port.GetMethod("GetEducationSystem")!.ReturnType;Assert.Equal(port.Namespace,dto.Namespace);Assert.True(dto.IsSealed);
        Assert.All(dto.GetProperties(),property=>Assert.Contains(typeof(System.Runtime.CompilerServices.IsExternalInit),property.SetMethod!.ReturnParameter.GetRequiredCustomModifiers()));
    }
}
