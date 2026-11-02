using System.Collections.Immutable;
using Infrastructure.Seed.DataPipeline;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.School;
using Microsoft.Extensions.DependencyInjection;

namespace IPWeb.AccountingImport.Cli.School;
public sealed class StatUniversityAreaOfLandImporter(IStatUniversityLibearyQueryService universities, IStatAccommodationStatusReferenceQueryService counties, IStatUniversityAreaOfLandPersistence persistence, Func<DateTime>? clock = null)
{
    private static readonly TrackedPipelineDefinition<ImportRequest, StatUniversityAreaOfLandOutcome> Definition = TrackedPipelineDefinition.Start<ImportRequest>("school.stat_university_area_of_land.import")
            .ReadSource<StatUniversityAreaOfLandReadSourceStage, StatUniversityAreaOfLandSource>()
            .Validate<StatUniversityAreaOfLandValidateStage, StatUniversityAreaOfLandValidated>()
            .ApplyBusinessRules<StatUniversityAreaOfLandApplyBusinessRulesStage, StatUniversityAreaOfLandRuled>()
            .ShapeTarget<StatUniversityAreaOfLandShapeTargetStage, StatUniversityAreaOfLandShaped>()
            .PrepareWrite<StatUniversityAreaOfLandPrepareWriteStage, StatUniversityAreaOfLandWritePlan>()
            .Commit<StatUniversityAreaOfLandCommitStage, StatUniversityAreaOfLandCommitResult>()
            .ProjectResult<StatUniversityAreaOfLandProjectResultStage, StatUniversityAreaOfLandOutcome>();
    public StatUniversityAreaOfLandOutcome Import(ImportRequest request)
    {
        var context = new AccountingSeedPipelineContext(request);
        using var services = new ServiceCollection().AddSingleton(context).AddSingleton(universities).AddSingleton(counties).AddSingleton(persistence).AddSingleton(clock ?? (() => DateTime.Now)).AddTransient<StatUniversityAreaOfLandReadSourceStage>().AddTransient<StatUniversityAreaOfLandValidateStage>().AddTransient<StatUniversityAreaOfLandApplyBusinessRulesStage>().AddTransient<StatUniversityAreaOfLandShapeTargetStage>().AddTransient<StatUniversityAreaOfLandPrepareWriteStage>().AddTransient<StatUniversityAreaOfLandCommitStage>().AddTransient<StatUniversityAreaOfLandProjectResultStage>().BuildServiceProvider();
        var result = new TrackedPipelineExecutor(services).Execute(Definition, request);
        return result.IsSuccess && result.Response is not null ? result.Response : new(false, context.SourceRowCount, 0, AccountingSeedErrorMapper.ToValidationIssues(result.Errors), context.SnapshotStageTraces(), null);
    }
}
