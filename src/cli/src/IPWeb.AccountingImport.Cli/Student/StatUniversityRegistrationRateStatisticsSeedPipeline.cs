using Infrastructure.Seed.DataPipeline;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Student;
using Microsoft.Extensions.DependencyInjection;

using SeedTrackedPipelineExecutor = Infrastructure.Seed.DataPipeline.TrackedPipelineExecutor;

namespace IPWeb.AccountingImport.Cli.Student;

internal sealed class StatUniversityRegistrationRateStatisticsSeedPipeline(
    StatUniversityRegistrationRateStatisticsWorksheetReader reader,
    IUniversityKeyResolver universityKeyResolver,
    IStatUniversityRegistrationRateStatisticsPeriodKeyResolver periodKeyResolver,
    IStatUniversityRegistrationRateStatisticsPersistence persistence)
{
    private const string TableName = "STAT_UNIVERSITY_REGISTRATION_RATE_STATISTICS";

    private static readonly TrackedPipelineDefinition<StatUniversityRegistrationRateStatisticsImportRequest, StatUniversityRegistrationRateStatisticsImportOutcome> Definition =
        TrackedPipelineDefinition.Start<StatUniversityRegistrationRateStatisticsImportRequest>("student.stat_university_registration_rate_statistics.import")
            .ReadSource<StatUniversityRegistrationRateStatisticsReadSourceStage, StatUniversityRegistrationRateStatisticsSourceWorkbook>()
            .Validate<StatUniversityRegistrationRateStatisticsValidateStage, StatUniversityRegistrationRateStatisticsValidatedSourceWorkbook>()
            .ApplyBusinessRules<StatUniversityRegistrationRateStatisticsApplyBusinessRulesStage, StatUniversityRegistrationRateStatisticsBusinessRulesResult>()
            .ShapeTarget<StatUniversityRegistrationRateStatisticsShapeTargetStage, StatUniversityRegistrationRateStatisticsBatch>()
            .PrepareWrite<StatUniversityRegistrationRateStatisticsPrepareWriteStage, StatUniversityRegistrationRateStatisticsWritePlan>()
            .Commit<StatUniversityRegistrationRateStatisticsCommitStage, StatUniversityRegistrationRateStatisticsCommitResult>()
            .ProjectResult<StatUniversityRegistrationRateStatisticsProjectResultStage, StatUniversityRegistrationRateStatisticsImportOutcome>();

    public StatUniversityRegistrationRateStatisticsImportOutcome Import(StatUniversityRegistrationRateStatisticsImportRequest request)
    {
        var context = new StatUniversityRegistrationRateStatisticsSeedPipelineContext(request);
        using var services = CreateServices(context).BuildServiceProvider();
        var execution = new SeedTrackedPipelineExecutor(services).Execute(Definition, request);

        if (execution.IsSuccess && execution.Response is not null)
        {
            return execution.Response;
        }

        return new StatUniversityRegistrationRateStatisticsImportOutcome(
            false,
            TableName,
            context.SourceRowCount,
            0,
            context.StageTraces,
            StatUniversityRegistrationRateStatisticsSeedErrorMapper.ToValidationIssues(execution.Errors),
            null);
    }

    private ServiceCollection CreateServices(StatUniversityRegistrationRateStatisticsSeedPipelineContext context)
    {
        var services = new ServiceCollection();
        services.AddSingleton(context);
        services.AddSingleton(reader);
        services.AddSingleton(universityKeyResolver);
        services.AddSingleton(periodKeyResolver);
        services.AddSingleton(persistence);
        services.AddTransient<StatUniversityRegistrationRateStatisticsReadSourceStage>();
        services.AddTransient<StatUniversityRegistrationRateStatisticsValidateStage>();
        services.AddTransient<StatUniversityRegistrationRateStatisticsApplyBusinessRulesStage>();
        services.AddTransient<StatUniversityRegistrationRateStatisticsShapeTargetStage>();
        services.AddTransient<StatUniversityRegistrationRateStatisticsPrepareWriteStage>();
        services.AddTransient<StatUniversityRegistrationRateStatisticsCommitStage>();
        services.AddTransient<StatUniversityRegistrationRateStatisticsProjectResultStage>();
        return services;
    }
}
