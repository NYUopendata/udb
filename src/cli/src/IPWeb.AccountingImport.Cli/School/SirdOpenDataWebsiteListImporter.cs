using System.Collections.Immutable;
using Infrastructure.Seed.DataPipeline;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.School;
using Microsoft.Extensions.DependencyInjection;

namespace IPWeb.AccountingImport.Cli.School;

public sealed class SirdOpenDataWebsiteListImporter(ISirdOpenDataWebsiteListQueryService universities, ISirdOpenDataWebsiteListPersistence persistence, ISirdOpenDataWebsiteListUrlChecker? checker = null, ISirdOpenDataWebsiteListReportExporter? exporter = null, SirdOpenDataWebsiteListReportOptions? options = null)
{
    private static readonly TrackedPipelineDefinition<ImportRequest, SirdOpenDataWebsiteListOutcome> Definition = TrackedPipelineDefinition.Start<ImportRequest>("school.sird_opendata_website_list.import")
            .ReadSource<SirdOpenDataWebsiteListReadSourceStage, SirdOpenDataWebsiteListSource>()
            .Validate<SirdOpenDataWebsiteListValidateStage, SirdOpenDataWebsiteListValidated>()
            .ApplyBusinessRules<SirdOpenDataWebsiteListApplyBusinessRulesStage, SirdOpenDataWebsiteListRuled>()
            .ShapeTarget<SirdOpenDataWebsiteListShapeTargetStage, SirdOpenDataWebsiteListShaped>()
            .PrepareWrite<SirdOpenDataWebsiteListPrepareWriteStage, SirdOpenDataWebsiteListWritePlan>()
            .Commit<SirdOpenDataWebsiteListCommitStage, SirdOpenDataWebsiteListCommitResult>()
            .ProjectResult<SirdOpenDataWebsiteListProjectResultStage, SirdOpenDataWebsiteListOutcome>();
    public SirdOpenDataWebsiteListOutcome Import(ImportRequest request)
    {
        var context = new AccountingSeedPipelineContext(request);
        using var services = new ServiceCollection().AddSingleton(context).AddSingleton(universities).AddSingleton(persistence).AddSingleton<ISirdOpenDataWebsiteListUrlChecker>(checker ?? new SirdOpenDataWebsiteListHttpUrlChecker()).AddSingleton<ISirdOpenDataWebsiteListReportExporter>(exporter ?? new SirdOpenDataWebsiteListExcelReportExporter()).AddSingleton(options ?? new SirdOpenDataWebsiteListReportOptions()).AddTransient<SirdOpenDataWebsiteListReadSourceStage>().AddTransient<SirdOpenDataWebsiteListValidateStage>().AddTransient<SirdOpenDataWebsiteListApplyBusinessRulesStage>().AddTransient<SirdOpenDataWebsiteListShapeTargetStage>().AddTransient<SirdOpenDataWebsiteListPrepareWriteStage>().AddTransient<SirdOpenDataWebsiteListCommitStage>().AddTransient<SirdOpenDataWebsiteListProjectResultStage>().BuildServiceProvider();
        var result = new TrackedPipelineExecutor(services).Execute(Definition, request);
        return result.IsSuccess && result.Response is not null ? result.Response : new(false, context.SourceRowCount, 0, AccountingSeedErrorMapper.ToValidationIssues(result.Errors), context.SnapshotStageTraces(), null, []);
    }
}
