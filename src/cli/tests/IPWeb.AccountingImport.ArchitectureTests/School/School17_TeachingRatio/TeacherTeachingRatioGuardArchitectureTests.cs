using System.Data;
using System.Reflection;
using IPWeb.ReportImport.Cli.Infrastructure.Database;
using IPWeb.ReportImport.Cli.Infrastructure.Persistence;
using IPWeb.ReportImport.Cli.School;
using IPWeb.AccountingImport.Contracts.Governance;
using IPWeb.AccountingImport.Contracts.School;

namespace IPWeb.AccountingImport.ArchitectureTests;

public sealed class TeacherTeachingRatioGuardArchitectureTests
{
    [Fact] public void Reference_lookup_stage_is_Effect() => Assert.Equal(StageBoundary.Effect, typeof(TeacherTeachingRatioApplyBusinessRulesStage).GetCustomAttribute<StageAttribute>()!.Boundary);
}
