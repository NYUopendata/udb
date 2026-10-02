using Infrastructure.Seed.DataPipeline;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Student;
using Microsoft.Extensions.DependencyInjection;

using SeedTrackedPipelineExecutor = Infrastructure.Seed.DataPipeline.TrackedPipelineExecutor;

namespace IPWeb.AccountingImport.Cli.Student;

internal sealed class SirdContinuingEducationAndExchangeStudentsStatisticsSeedPipeline(
    SirdContinuingEducationAndExchangeStudentsStatisticsWorksheetReader reader,
    IUniversityKeyResolver universityKeyResolver,
    ISirdContinuingEducationAndExchangeStudentsStatisticsEduSystemResolver eduSystemResolver,
    ISirdContinuingEducationAndExchangeStudentsStatisticsRptMstKeyResolver rptMstKeyResolver,
    ISirdContinuingEducationAndExchangeStudentsStatisticsPersistence persistence)
{
    private const string TableName = "SIRD_CONTINUING_EDUCATION_AND_EXCHANGE_STUDENTS_STATISTICS";

    private static readonly TrackedPipelineDefinition<SirdContinuingEducationAndExchangeStudentsStatisticsImportRequest, SirdContinuingEducationAndExchangeStudentsStatisticsImportOutcome> Definition =
        TrackedPipelineDefinition.Start<SirdContinuingEducationAndExchangeStudentsStatisticsImportRequest>("student.sird_continuing_education_and_exchange_students_statistics.import")
            .ReadSource<SirdContinuingEducationAndExchangeStudentsStatisticsReadSourceStage, SirdContinuingEducationAndExchangeStudentsStatisticsSourceWorkbook>()
            .Validate<SirdContinuingEducationAndExchangeStudentsStatisticsValidateStage, SirdContinuingEducationAndExchangeStudentsStatisticsValidatedSourceWorkbook>()
            .ApplyBusinessRules<SirdContinuingEducationAndExchangeStudentsStatisticsApplyBusinessRulesStage, SirdContinuingEducationAndExchangeStudentsStatisticsBusinessRulesResult>()
            .ShapeTarget<SirdContinuingEducationAndExchangeStudentsStatisticsShapeTargetStage, SirdContinuingEducationAndExchangeStudentsStatisticsBatch>()
            .PrepareWrite<SirdContinuingEducationAndExchangeStudentsStatisticsPrepareWriteStage, SirdContinuingEducationAndExchangeStudentsStatisticsWritePlan>()
            .Commit<SirdContinuingEducationAndExchangeStudentsStatisticsCommitStage, SirdContinuingEducationAndExchangeStudentsStatisticsCommitResult>()
            .ProjectResult<SirdContinuingEducationAndExchangeStudentsStatisticsProjectResultStage, SirdContinuingEducationAndExchangeStudentsStatisticsImportOutcome>();

    public SirdContinuingEducationAndExchangeStudentsStatisticsImportOutcome Import(
        SirdContinuingEducationAndExchangeStudentsStatisticsImportRequest request)
    {
        var context = new SirdContinuingEducationAndExchangeStudentsStatisticsSeedPipelineContext(request);
        using var services = CreateServices(context).BuildServiceProvider();
        var execution = new SeedTrackedPipelineExecutor(services).Execute(Definition, request);

        if (execution.IsSuccess && execution.Response is not null)
        {
            return execution.Response;
        }

        return new SirdContinuingEducationAndExchangeStudentsStatisticsImportOutcome(
            false,
            TableName,
            context.SourceRowCount,
            0,
            context.StageTraces,
            SirdContinuingEducationAndExchangeStudentsStatisticsSeedErrorMapper.ToValidationIssues(execution.Errors),
            null);
    }

    private ServiceCollection CreateServices(SirdContinuingEducationAndExchangeStudentsStatisticsSeedPipelineContext context)
    {
        var services = new ServiceCollection();
        services.AddSingleton(context);
        services.AddSingleton(reader);
        services.AddSingleton(universityKeyResolver);
        services.AddSingleton(eduSystemResolver);
        services.AddSingleton(rptMstKeyResolver);
        services.AddSingleton(persistence);
        services.AddTransient<SirdContinuingEducationAndExchangeStudentsStatisticsReadSourceStage>();
        services.AddTransient<SirdContinuingEducationAndExchangeStudentsStatisticsValidateStage>();
        services.AddTransient<SirdContinuingEducationAndExchangeStudentsStatisticsApplyBusinessRulesStage>();
        services.AddTransient<SirdContinuingEducationAndExchangeStudentsStatisticsShapeTargetStage>();
        services.AddTransient<SirdContinuingEducationAndExchangeStudentsStatisticsPrepareWriteStage>();
        services.AddTransient<SirdContinuingEducationAndExchangeStudentsStatisticsCommitStage>();
        services.AddTransient<SirdContinuingEducationAndExchangeStudentsStatisticsProjectResultStage>();
        return services;
    }
}
