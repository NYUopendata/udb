using Infrastructure.Seed.DataPipeline;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Student;
using Microsoft.Extensions.DependencyInjection;

using SeedTrackedPipelineExecutor = Infrastructure.Seed.DataPipeline.TrackedPipelineExecutor;

namespace IPWeb.AccountingImport.Cli.Student;

internal sealed class SirdParticipationStatisticsSeedPipeline(
    SirdParticipationStatisticsWorksheetReader reader,
    IUniversityKeyResolver universityKeyResolver,
    ISirdParticipationEduSystemResolver eduSystemResolver,
    ISirdParticipationRptMstKeyResolver rptMstKeyResolver,
    ISirdParticipationStatisticsPersistence persistence)
{
    private const string TableName = "SIRD_PARTICIPATION_STATISTICS";

    private static readonly TrackedPipelineDefinition<SirdParticipationStatisticsImportRequest, SirdParticipationStatisticsImportOutcome> Definition =
        TrackedPipelineDefinition.Start<SirdParticipationStatisticsImportRequest>("student.sird_participation_statistics.import")
            .ReadSource<SirdParticipationStatisticsReadSourceStage, SirdParticipationStatisticsSourceWorkbook>()
            .Validate<SirdParticipationStatisticsValidateStage, SirdParticipationStatisticsValidatedSourceWorkbook>()
            .ApplyBusinessRules<SirdParticipationStatisticsApplyBusinessRulesStage, SirdParticipationStatisticsBusinessRulesResult>()
            .ShapeTarget<SirdParticipationStatisticsShapeTargetStage, SirdParticipationStatisticsBatch>()
            .PrepareWrite<SirdParticipationStatisticsPrepareWriteStage, SirdParticipationStatisticsWritePlan>()
            .Commit<SirdParticipationStatisticsCommitStage, SirdParticipationStatisticsCommitResult>()
            .ProjectResult<SirdParticipationStatisticsProjectResultStage, SirdParticipationStatisticsImportOutcome>();

    public SirdParticipationStatisticsImportOutcome Import(SirdParticipationStatisticsImportRequest request)
    {
        var context = new SirdParticipationStatisticsSeedPipelineContext(request);
        using var services = CreateServices(context).BuildServiceProvider();
        var execution = new SeedTrackedPipelineExecutor(services).Execute(Definition, request);

        if (execution.IsSuccess && execution.Response is not null)
        {
            return execution.Response;
        }

        return new SirdParticipationStatisticsImportOutcome(
            false,
            TableName,
            context.SourceRowCount,
            0,
            context.StageTraces,
            SirdParticipationStatisticsSeedErrorMapper.ToValidationIssues(execution.Errors),
            null);
    }

    private ServiceCollection CreateServices(SirdParticipationStatisticsSeedPipelineContext context)
    {
        var services = new ServiceCollection();
        services.AddSingleton(context);
        services.AddSingleton(reader);
        services.AddSingleton(universityKeyResolver);
        services.AddSingleton(eduSystemResolver);
        services.AddSingleton(rptMstKeyResolver);
        services.AddSingleton(persistence);
        services.AddTransient<SirdParticipationStatisticsReadSourceStage>();
        services.AddTransient<SirdParticipationStatisticsValidateStage>();
        services.AddTransient<SirdParticipationStatisticsApplyBusinessRulesStage>();
        services.AddTransient<SirdParticipationStatisticsShapeTargetStage>();
        services.AddTransient<SirdParticipationStatisticsPrepareWriteStage>();
        services.AddTransient<SirdParticipationStatisticsCommitStage>();
        services.AddTransient<SirdParticipationStatisticsProjectResultStage>();
        return services;
    }
}
