using System.Collections.Immutable;
using Infrastructure.Seed.DataPipeline;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.School;
using Microsoft.Extensions.DependencyInjection;

namespace IPWeb.AccountingImport.Cli.School;
public sealed class StatUniversityLibearyAvgFeeImporter(IStatUniversityLibearyQueryService universities, IStatUniversityLibearyAvgFeePersistence persistence, Func<DateTime>? clock = null)
{
    private static readonly TrackedPipelineDefinition<ImportRequest, StatUniversityLibearyAvgFeeOutcome> Definition = TrackedPipelineDefinition.Start<ImportRequest>("school.stat_university_libeary_avg_fee.import")
            .ReadSource<StatUniversityLibearyAvgFeeReadSourceStage, StatUniversityLibearyAvgFeeSource>()
            .Validate<StatUniversityLibearyAvgFeeValidateStage, StatUniversityLibearyAvgFeeValidated>()
            .ApplyBusinessRules<StatUniversityLibearyAvgFeeApplyBusinessRulesStage, StatUniversityLibearyAvgFeeRuled>()
            .ShapeTarget<StatUniversityLibearyAvgFeeShapeTargetStage, StatUniversityLibearyAvgFeeShaped>()
            .PrepareWrite<StatUniversityLibearyAvgFeePrepareWriteStage, StatUniversityLibearyAvgFeeWritePlan>()
            .Commit<StatUniversityLibearyAvgFeeCommitStage, StatUniversityLibearyAvgFeeCommitResult>()
            .ProjectResult<StatUniversityLibearyAvgFeeProjectResultStage, StatUniversityLibearyAvgFeeOutcome>();
    public StatUniversityLibearyAvgFeeOutcome Import(ImportRequest request)
    {
        var context = new AccountingSeedPipelineContext(request);
        using var services = new ServiceCollection().AddSingleton(context).AddSingleton(universities).AddSingleton(persistence).AddSingleton(clock ?? (() => DateTime.Now)).AddTransient<StatUniversityLibearyAvgFeeReadSourceStage>().AddTransient<StatUniversityLibearyAvgFeeValidateStage>().AddTransient<StatUniversityLibearyAvgFeeApplyBusinessRulesStage>().AddTransient<StatUniversityLibearyAvgFeeShapeTargetStage>().AddTransient<StatUniversityLibearyAvgFeePrepareWriteStage>().AddTransient<StatUniversityLibearyAvgFeeCommitStage>().AddTransient<StatUniversityLibearyAvgFeeProjectResultStage>().BuildServiceProvider();
        var result = new TrackedPipelineExecutor(services).Execute(Definition, request);
        return result.IsSuccess && result.Response is not null ? result.Response : new(false, context.SourceRowCount, 0, AccountingSeedErrorMapper.ToValidationIssues(result.Errors), context.SnapshotStageTraces(), null);
    }
}
