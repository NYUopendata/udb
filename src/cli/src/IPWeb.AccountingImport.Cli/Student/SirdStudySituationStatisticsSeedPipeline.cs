using Infrastructure.Seed.DataPipeline;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Student;
using Microsoft.Extensions.DependencyInjection;

using SeedTrackedPipelineExecutor = Infrastructure.Seed.DataPipeline.TrackedPipelineExecutor;

namespace IPWeb.AccountingImport.Cli.Student;

internal sealed class SirdStudySituationStatisticsSeedPipeline(
    SirdStudySituationStatisticsWorksheetReader reader,
    IUniversityKeyResolver universityKeyResolver,
    ISirdStudySituationStatisticsEduSystemResolver eduSystemResolver,
    ISirdStudySituationStatisticsRptMstKeyResolver rptMstKeyResolver,
    ISirdStudySituationStatisticsPersistence persistence)
{
    private const string TableName = "SIRD_STUDY_SITUATION_STATISTICS";

    private static readonly TrackedPipelineDefinition<SirdStudySituationStatisticsImportRequest, SirdStudySituationStatisticsImportOutcome> Definition =
        TrackedPipelineDefinition.Start<SirdStudySituationStatisticsImportRequest>("student.sird_study_situation_statistics.import")
            .ReadSource<SirdStudySituationStatisticsReadSourceStage, SirdStudySituationStatisticsSourceWorkbook>()
            .Validate<SirdStudySituationStatisticsValidateStage, SirdStudySituationStatisticsValidatedSourceWorkbook>()
            .ApplyBusinessRules<SirdStudySituationStatisticsApplyBusinessRulesStage, SirdStudySituationStatisticsBusinessRulesResult>()
            .ShapeTarget<SirdStudySituationStatisticsShapeTargetStage, SirdStudySituationStatisticsBatch>()
            .PrepareWrite<SirdStudySituationStatisticsPrepareWriteStage, SirdStudySituationStatisticsWritePlan>()
            .Commit<SirdStudySituationStatisticsCommitStage, SirdStudySituationStatisticsCommitResult>()
            .ProjectResult<SirdStudySituationStatisticsProjectResultStage, SirdStudySituationStatisticsImportOutcome>();

    public SirdStudySituationStatisticsImportOutcome Import(
        SirdStudySituationStatisticsImportRequest request)
    {
        var context = new SirdStudySituationStatisticsSeedPipelineContext(request);
        using var services = CreateServices(context).BuildServiceProvider();
        var execution = new SeedTrackedPipelineExecutor(services).Execute(Definition, request);

        if (execution.IsSuccess && execution.Response is not null)
        {
            return execution.Response;
        }

        return new SirdStudySituationStatisticsImportOutcome(
            false,
            TableName,
            context.SourceRowCount,
            0,
            context.StageTraces,
            SirdStudySituationStatisticsSeedErrorMapper.ToValidationIssues(execution.Errors),
            null);
    }

    private ServiceCollection CreateServices(SirdStudySituationStatisticsSeedPipelineContext context)
    {
        var services = new ServiceCollection();
        services.AddSingleton(context);
        services.AddSingleton(reader);
        services.AddSingleton(universityKeyResolver);
        services.AddSingleton(eduSystemResolver);
        services.AddSingleton(rptMstKeyResolver);
        services.AddSingleton(persistence);
        services.AddTransient<SirdStudySituationStatisticsReadSourceStage>();
        services.AddTransient<SirdStudySituationStatisticsValidateStage>();
        services.AddTransient<SirdStudySituationStatisticsApplyBusinessRulesStage>();
        services.AddTransient<SirdStudySituationStatisticsShapeTargetStage>();
        services.AddTransient<SirdStudySituationStatisticsPrepareWriteStage>();
        services.AddTransient<SirdStudySituationStatisticsCommitStage>();
        services.AddTransient<SirdStudySituationStatisticsProjectResultStage>();
        return services;
    }
}
