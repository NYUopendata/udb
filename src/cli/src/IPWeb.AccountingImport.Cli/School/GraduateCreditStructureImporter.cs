using System.Collections.Immutable;
using Infrastructure.Seed.DataPipeline;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.School;
using Microsoft.Extensions.DependencyInjection;

namespace IPWeb.AccountingImport.Cli.School;
public sealed class GraduateCreditStructureImporter(IUniversityQueryService universities, ISchoolFeesSystemQueryService systems, IGraduateCreditStructurePersistence persistence, Func<DateTime>? clock = null)
{
    private static readonly TrackedPipelineDefinition<ImportRequest, GraduateCreditStructureOutcome> Definition = TrackedPipelineDefinition.Start<ImportRequest>("school.graduate_credit_structure.import")
            .ReadSource<GraduateCreditStructureReadSourceStage, GraduateCreditStructureSource>()
            .Validate<GraduateCreditStructureValidateStage, GraduateCreditStructureValidated>()
            .ApplyBusinessRules<GraduateCreditStructureApplyBusinessRulesStage, GraduateCreditStructureRuled>()
            .ShapeTarget<GraduateCreditStructureShapeTargetStage, GraduateCreditStructureShaped>()
            .PrepareWrite<GraduateCreditStructurePrepareWriteStage, GraduateCreditStructureWritePlan>()
            .Commit<GraduateCreditStructureCommitStage, GraduateCreditStructureCommitResult>()
            .ProjectResult<GraduateCreditStructureProjectResultStage, GraduateCreditStructureOutcome>();
    public GraduateCreditStructureOutcome Import(ImportRequest request)
    {
        var context = new AccountingSeedPipelineContext(request);
        using var services = new ServiceCollection()
            .AddSingleton(context)
            .AddSingleton(universities)
            .AddSingleton(systems)
            .AddSingleton(persistence)
            .AddSingleton(clock ?? (() => DateTime.Now))
            .AddTransient<GraduateCreditStructureReadSourceStage>()
            .AddTransient<GraduateCreditStructureValidateStage>()
            .AddTransient<GraduateCreditStructureApplyBusinessRulesStage>()
            .AddTransient<GraduateCreditStructureShapeTargetStage>()
            .AddTransient<GraduateCreditStructurePrepareWriteStage>()
            .AddTransient<GraduateCreditStructureCommitStage>()
            .AddTransient<GraduateCreditStructureProjectResultStage>()
            .BuildServiceProvider();
        var result = new TrackedPipelineExecutor(services).Execute(Definition, request);
        return result.IsSuccess && result.Response is not null ? result.Response : new(false, context.SourceRowCount, 0, AccountingSeedErrorMapper.ToValidationIssues(result.Errors), context.SnapshotStageTraces(), null);
    }
}
