using System.Collections.Immutable;
using Infrastructure.Seed.DataPipeline;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.School;
using Microsoft.Extensions.DependencyInjection;

namespace IPWeb.AccountingImport.Cli.School;
public sealed class MoeTuitionFeeStandardImporter(IUniversityQueryService universities, IMoeTuitionFeeStandardPersistence persistence, Func<DateTime>? clock = null)
{
    private static readonly TrackedPipelineDefinition<ImportRequest, MoeTuitionFeeStandardOutcome> Definition = TrackedPipelineDefinition.Start<ImportRequest>("school.moe_tuition_fee_standard.import")
            .ReadSource<MoeTuitionFeeStandardReadSourceStage, MoeTuitionFeeStandardSource>()
            .Validate<MoeTuitionFeeStandardValidateStage, MoeTuitionFeeStandardValidated>()
            .ApplyBusinessRules<MoeTuitionFeeStandardApplyBusinessRulesStage, MoeTuitionFeeStandardRuled>()
            .ShapeTarget<MoeTuitionFeeStandardShapeTargetStage, MoeTuitionFeeStandardShaped>()
            .PrepareWrite<MoeTuitionFeeStandardPrepareWriteStage, MoeTuitionFeeStandardWritePlan>()
            .Commit<MoeTuitionFeeStandardCommitStage, MoeTuitionFeeStandardCommitResult>()
            .ProjectResult<MoeTuitionFeeStandardProjectResultStage, MoeTuitionFeeStandardOutcome>();
    public MoeTuitionFeeStandardOutcome Import(ImportRequest request)
    {
        var context = new AccountingSeedPipelineContext(request);
        using var services = new ServiceCollection()
            .AddSingleton(context)
            .AddSingleton(universities)
            .AddSingleton(persistence)
            .AddSingleton(clock ?? (() => DateTime.Now))
            .AddTransient<MoeTuitionFeeStandardReadSourceStage>()
            .AddTransient<MoeTuitionFeeStandardValidateStage>()
            .AddTransient<MoeTuitionFeeStandardApplyBusinessRulesStage>()
            .AddTransient<MoeTuitionFeeStandardShapeTargetStage>()
            .AddTransient<MoeTuitionFeeStandardPrepareWriteStage>()
            .AddTransient<MoeTuitionFeeStandardCommitStage>()
            .AddTransient<MoeTuitionFeeStandardProjectResultStage>()
            .BuildServiceProvider();
        var result = new TrackedPipelineExecutor(services).Execute(Definition, request);
        return result.IsSuccess && result.Response is not null ? result.Response : new(false, context.SourceRowCount, 0, AccountingSeedErrorMapper.ToValidationIssues(result.Errors), context.SnapshotStageTraces(), null);
    }
}
