using Infrastructure.Seed.DataPipeline;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Student;
using Microsoft.Extensions.DependencyInjection;

using SeedTrackedPipelineExecutor = Infrastructure.Seed.DataPipeline.TrackedPipelineExecutor;

namespace IPWeb.AccountingImport.Cli.Student;

internal sealed class SirdDelayGraduationStatisticsSeedPipeline(
    SirdDelayGraduationStatisticsWorksheetReader reader,
    IUniversityKeyResolver universityKeyResolver,
    ISirdDelayGraduationStatisticsEduSystemResolver eduSystemResolver,
    ISirdDelayGraduationStatisticsRptMstKeyResolver rptMstKeyResolver,
    ISirdDelayGraduationStatisticsPersistence persistence)
{
    private const string TableName = "SIRD_DELAY_GRADUATION_STATISTICS";

    private static readonly TrackedPipelineDefinition<SirdDelayGraduationStatisticsImportRequest, SirdDelayGraduationStatisticsImportOutcome> Definition =
        TrackedPipelineDefinition.Start<SirdDelayGraduationStatisticsImportRequest>("student.sird_delay_graduation_statistics.import")
            .ReadSource<SirdDelayGraduationStatisticsReadSourceStage, SirdDelayGraduationStatisticsSourceWorkbook>()
            .Validate<SirdDelayGraduationStatisticsValidateStage, SirdDelayGraduationStatisticsValidatedSourceWorkbook>()
            .ApplyBusinessRules<SirdDelayGraduationStatisticsApplyBusinessRulesStage, SirdDelayGraduationStatisticsBusinessRulesResult>()
            .ShapeTarget<SirdDelayGraduationStatisticsShapeTargetStage, SirdDelayGraduationStatisticsBatch>()
            .PrepareWrite<SirdDelayGraduationStatisticsPrepareWriteStage, SirdDelayGraduationStatisticsWritePlan>()
            .Commit<SirdDelayGraduationStatisticsCommitStage, SirdDelayGraduationStatisticsCommitResult>()
            .ProjectResult<SirdDelayGraduationStatisticsProjectResultStage, SirdDelayGraduationStatisticsImportOutcome>();

    public SirdDelayGraduationStatisticsImportOutcome Import(
        SirdDelayGraduationStatisticsImportRequest request)
    {
        var context = new SirdDelayGraduationStatisticsSeedPipelineContext(request);
        using var services = CreateServices(context).BuildServiceProvider();
        var execution = new SeedTrackedPipelineExecutor(services).Execute(Definition, request);

        if (execution.IsSuccess && execution.Response is not null)
        {
            return execution.Response;
        }

        return new SirdDelayGraduationStatisticsImportOutcome(
            false,
            TableName,
            context.SourceRowCount,
            0,
            context.StageTraces,
            SirdDelayGraduationStatisticsSeedErrorMapper.ToValidationIssues(execution.Errors),
            null);
    }

    private ServiceCollection CreateServices(SirdDelayGraduationStatisticsSeedPipelineContext context)
    {
        var services = new ServiceCollection();
        services.AddSingleton(context);
        services.AddSingleton(reader);
        services.AddSingleton(universityKeyResolver);
        services.AddSingleton(eduSystemResolver);
        services.AddSingleton(rptMstKeyResolver);
        services.AddSingleton(persistence);
        services.AddTransient<SirdDelayGraduationStatisticsReadSourceStage>();
        services.AddTransient<SirdDelayGraduationStatisticsValidateStage>();
        services.AddTransient<SirdDelayGraduationStatisticsApplyBusinessRulesStage>();
        services.AddTransient<SirdDelayGraduationStatisticsShapeTargetStage>();
        services.AddTransient<SirdDelayGraduationStatisticsPrepareWriteStage>();
        services.AddTransient<SirdDelayGraduationStatisticsCommitStage>();
        services.AddTransient<SirdDelayGraduationStatisticsProjectResultStage>();
        return services;
    }
}
