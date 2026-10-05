using System.Collections.Immutable;
using Infrastructure.Seed.DataPipeline;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.School;
using Microsoft.Extensions.DependencyInjection;

namespace IPWeb.AccountingImport.Cli.School;
public sealed class MoeLectureInfoImporter(IUniversityQueryService universities, IMoeLectureInfoCurrentSchoolQueryService schools, ISirdAssistancesForStudentReportMasterQueryService periods, IMoeLectureInfoPersistence persistence, Func<DateTime>? clock = null)
{
    private static readonly TrackedPipelineDefinition<ImportRequest, MoeLectureInfoOutcome> Definition = TrackedPipelineDefinition.Start<ImportRequest>("school.moe_lecture_info.import")
            .ReadSource<MoeLectureInfoReadSourceStage, MoeLectureInfoSource>()
            .Validate<MoeLectureInfoValidateStage, MoeLectureInfoValidated>()
            .ApplyBusinessRules<MoeLectureInfoApplyBusinessRulesStage, MoeLectureInfoRuled>()
            .ShapeTarget<MoeLectureInfoShapeTargetStage, MoeLectureInfoShaped>()
            .PrepareWrite<MoeLectureInfoPrepareWriteStage, MoeLectureInfoWritePlan>()
            .Commit<MoeLectureInfoCommitStage, MoeLectureInfoCommitResult>()
            .ProjectResult<MoeLectureInfoProjectResultStage, MoeLectureInfoOutcome>();
    public MoeLectureInfoOutcome Import(ImportRequest request)
    {
        var context = new AccountingSeedPipelineContext(request);
        using var services = new ServiceCollection().AddSingleton(context).AddSingleton(universities).AddSingleton(schools).AddSingleton(periods).AddSingleton(persistence).AddSingleton(clock ?? (() => DateTime.Now)).AddTransient<MoeLectureInfoReadSourceStage>().AddTransient<MoeLectureInfoValidateStage>().AddTransient<MoeLectureInfoApplyBusinessRulesStage>().AddTransient<MoeLectureInfoShapeTargetStage>().AddTransient<MoeLectureInfoPrepareWriteStage>().AddTransient<MoeLectureInfoCommitStage>().AddTransient<MoeLectureInfoProjectResultStage>().BuildServiceProvider();
        var result = new TrackedPipelineExecutor(services).Execute(Definition, request);
        return result.IsSuccess && result.Response is not null ? result.Response : new(false, context.SourceRowCount, 0, AccountingSeedErrorMapper.ToValidationIssues(result.Errors), context.SnapshotStageTraces(), null);
    }
}
