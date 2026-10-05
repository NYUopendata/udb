using System.Collections.Immutable;
using Infrastructure.Seed.DataPipeline;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.School;
using Microsoft.Extensions.DependencyInjection;

namespace IPWeb.AccountingImport.Cli.School;
public sealed class CompulsoryCourseCreditsImporter(IUniversityQueryService universities, ISchoolFeesSystemQueryService systems, ISirdAssistancesForStudentReportMasterQueryService masters, ICompulsoryCourseCreditsPersistence persistence, Func<DateTime>? clock = null)
{
    private static readonly TrackedPipelineDefinition<ImportRequest, CompulsoryCourseCreditsOutcome> Definition = TrackedPipelineDefinition.Start<ImportRequest>("school.compulsory_course_credits.import")
            .ReadSource<CompulsoryCourseCreditsReadSourceStage, CompulsoryCourseCreditsSource>()
            .Validate<CompulsoryCourseCreditsValidateStage, CompulsoryCourseCreditsValidated>()
            .ApplyBusinessRules<CompulsoryCourseCreditsApplyBusinessRulesStage, CompulsoryCourseCreditsRuled>()
            .ShapeTarget<CompulsoryCourseCreditsShapeTargetStage, CompulsoryCourseCreditsShaped>()
            .PrepareWrite<CompulsoryCourseCreditsPrepareWriteStage, CompulsoryCourseCreditsWritePlan>()
            .Commit<CompulsoryCourseCreditsCommitStage, CompulsoryCourseCreditsCommitResult>()
            .ProjectResult<CompulsoryCourseCreditsProjectResultStage, CompulsoryCourseCreditsOutcome>();
    public CompulsoryCourseCreditsOutcome Import(ImportRequest request)
    {
        var context = new AccountingSeedPipelineContext(request);
        using var services = new ServiceCollection()
            .AddSingleton(context)
            .AddSingleton(universities)
            .AddSingleton(systems)
            .AddSingleton(masters)
            .AddSingleton(persistence)
            .AddSingleton(clock ?? (() => DateTime.Now))
            .AddTransient<CompulsoryCourseCreditsReadSourceStage>()
            .AddTransient<CompulsoryCourseCreditsValidateStage>()
            .AddTransient<CompulsoryCourseCreditsApplyBusinessRulesStage>()
            .AddTransient<CompulsoryCourseCreditsShapeTargetStage>()
            .AddTransient<CompulsoryCourseCreditsPrepareWriteStage>()
            .AddTransient<CompulsoryCourseCreditsCommitStage>()
            .AddTransient<CompulsoryCourseCreditsProjectResultStage>()
            .BuildServiceProvider();
        var result = new TrackedPipelineExecutor(services).Execute(Definition, request);
        return result.IsSuccess && result.Response is not null ? result.Response : new(false, context.SourceRowCount, 0, AccountingSeedErrorMapper.ToValidationIssues(result.Errors), context.SnapshotStageTraces(), null);
    }
}
