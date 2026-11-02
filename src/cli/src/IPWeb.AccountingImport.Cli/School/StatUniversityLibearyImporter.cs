using System.Collections.Immutable;
using Infrastructure.Seed.DataPipeline;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.School;
using Microsoft.Extensions.DependencyInjection;

namespace IPWeb.AccountingImport.Cli.School;
public sealed class StatUniversityLibearyImporter(IStatUniversityLibearyQueryService universities, IStatUniversityLibearyPersistence persistence, Func<DateTime>? clock = null)
{
    private static readonly TrackedPipelineDefinition<ImportRequest, StatUniversityLibearyOutcome> Definition = TrackedPipelineDefinition.Start<ImportRequest>("school.stat_university_libeary.import")
            .ReadSource<StatUniversityLibearyReadSourceStage, StatUniversityLibearySource>()
            .Validate<StatUniversityLibearyValidateStage, StatUniversityLibearyValidated>()
            .ApplyBusinessRules<StatUniversityLibearyApplyBusinessRulesStage, StatUniversityLibearyRuled>()
            .ShapeTarget<StatUniversityLibearyShapeTargetStage, StatUniversityLibearyShaped>()
            .PrepareWrite<StatUniversityLibearyPrepareWriteStage, StatUniversityLibearyWritePlan>()
            .Commit<StatUniversityLibearyCommitStage, StatUniversityLibearyCommitResult>()
            .ProjectResult<StatUniversityLibearyProjectResultStage, StatUniversityLibearyOutcome>();
    public StatUniversityLibearyOutcome Import(ImportRequest request)
    {
        var context = new AccountingSeedPipelineContext(request);
        using var services = new ServiceCollection().AddSingleton(context).AddSingleton(universities).AddSingleton(persistence).AddSingleton(clock ?? (() => DateTime.Now)).AddTransient<StatUniversityLibearyReadSourceStage>().AddTransient<StatUniversityLibearyValidateStage>().AddTransient<StatUniversityLibearyApplyBusinessRulesStage>().AddTransient<StatUniversityLibearyShapeTargetStage>().AddTransient<StatUniversityLibearyPrepareWriteStage>().AddTransient<StatUniversityLibearyCommitStage>().AddTransient<StatUniversityLibearyProjectResultStage>().BuildServiceProvider();
        var result = new TrackedPipelineExecutor(services).Execute(Definition, request);
        return result.IsSuccess && result.Response is not null ? result.Response : new(false, context.SourceRowCount, 0, AccountingSeedErrorMapper.ToValidationIssues(result.Errors), context.SnapshotStageTraces(), null);
    }
}
