using System.Data;
using System.Reflection;
using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Cli.School;
using IPWeb.AccountingImport.Contracts.Governance;
using IPWeb.AccountingImport.Contracts.School;

namespace IPWeb.AccountingImport.ArchitectureTests;

public sealed class TeacherTeachingRatioGuardArchitectureTests
{
    [Fact] public void Reference_lookup_stage_is_Effect() => Assert.Equal(StageBoundary.Effect, typeof(TeacherTeachingRatioApplyBusinessRulesStage).GetCustomAttribute<StageAttribute>()!.Boundary);
}
