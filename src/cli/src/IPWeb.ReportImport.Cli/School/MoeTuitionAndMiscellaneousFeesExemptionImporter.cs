using System.Collections.Immutable;
using Infrastructure.Seed.DataPipeline;
using IPWeb.ReportImport.Cli.Accounting;
using IPWeb.ReportImport.Cli.Queries;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.School;
using Microsoft.Extensions.DependencyInjection;

namespace IPWeb.ReportImport.Cli.School;

public sealed class MoeTuitionAndMiscellaneousFeesExemptionImporter(IMoeTuitionAndMiscellaneousFeesExemptionQueryService universities, IMoeTuitionAndMiscellaneousFeesExemptionPersistence persistence, string sourceProfile)
{
    private static readonly TrackedPipelineDefinition<ImportRequest, MoeTuitionAndMiscellaneousFeesExemptionOutcome> Definition = TrackedPipelineDefinition.Start<ImportRequest>("school.tuition_and_miscellaneous_fees_exemption.import")
            .ReadSource<MoeTuitionAndMiscellaneousFeesExemptionReadSourceStage, MoeTuitionAndMiscellaneousFeesExemptionSource>()
            .Validate<MoeTuitionAndMiscellaneousFeesExemptionValidateStage, MoeTuitionAndMiscellaneousFeesExemptionValidated>()
            .ApplyBusinessRules<MoeTuitionAndMiscellaneousFeesExemptionApplyBusinessRulesStage, MoeTuitionAndMiscellaneousFeesExemptionRuled>()
            .ShapeTarget<MoeTuitionAndMiscellaneousFeesExemptionShapeTargetStage, MoeTuitionAndMiscellaneousFeesExemptionShaped>()
            .PrepareWrite<MoeTuitionAndMiscellaneousFeesExemptionPrepareWriteStage, MoeTuitionAndMiscellaneousFeesExemptionWritePlan>()
            .Commit<MoeTuitionAndMiscellaneousFeesExemptionCommitStage, MoeTuitionAndMiscellaneousFeesExemptionCommitResult>()
            .ProjectResult<MoeTuitionAndMiscellaneousFeesExemptionProjectResultStage, MoeTuitionAndMiscellaneousFeesExemptionOutcome>();
    public MoeTuitionAndMiscellaneousFeesExemptionOutcome Import(ImportRequest request)
    {
        var context = new AccountingSeedPipelineContext(request);
        using var services = new ServiceCollection().AddSingleton(context).AddSingleton(new MoeTuitionAndMiscellaneousFeesExemptionSourceProfile(sourceProfile)).AddSingleton(universities).AddSingleton(persistence).AddTransient<MoeTuitionAndMiscellaneousFeesExemptionReadSourceStage>().AddTransient<MoeTuitionAndMiscellaneousFeesExemptionValidateStage>().AddTransient<MoeTuitionAndMiscellaneousFeesExemptionApplyBusinessRulesStage>().AddTransient<MoeTuitionAndMiscellaneousFeesExemptionShapeTargetStage>().AddTransient<MoeTuitionAndMiscellaneousFeesExemptionPrepareWriteStage>().AddTransient<MoeTuitionAndMiscellaneousFeesExemptionCommitStage>().AddTransient<MoeTuitionAndMiscellaneousFeesExemptionProjectResultStage>().BuildServiceProvider();
        var result = new TrackedPipelineExecutor(services).Execute(Definition, request);
        return result.IsSuccess && result.Response is not null ? result.Response : new(false, context.SourceRowCount, 0, AccountingSeedErrorMapper.ToValidationIssues(result.Errors), context.SnapshotStageTraces(), null);
    }
}
