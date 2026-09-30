using Infrastructure.Seed.DataPipeline;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Student;
using Microsoft.Extensions.DependencyInjection;

using SeedTrackedPipelineExecutor = Infrastructure.Seed.DataPipeline.TrackedPipelineExecutor;

namespace IPWeb.AccountingImport.Cli.Student;

internal sealed class StatDepartmentRegistrationRateStatisticsSeedPipeline(
    StatDepartmentRegistrationRateStatisticsWorksheetReader reader,
    IUniversityKeyResolver universityKeyResolver,
    IStatDepartmentRegistrationRateStatisticsPeriodKeyResolver periodKeyResolver,
    IStatDepartmentRegistrationRateStatisticsPersistence persistence)
{
    private const string TableName = "STAT_DEPARTMENT_REGISTRATION_RATE_STATISTICS";

    private static readonly TrackedPipelineDefinition<StatDepartmentRegistrationRateStatisticsImportRequest, StatDepartmentRegistrationRateStatisticsImportOutcome> Definition =
        TrackedPipelineDefinition.Start<StatDepartmentRegistrationRateStatisticsImportRequest>("student.stat_department_registration_rate_statistics.import")
            .ReadSource<StatDepartmentRegistrationRateStatisticsReadSourceStage, StatDepartmentRegistrationRateStatisticsSourceWorkbook>()
            .Validate<StatDepartmentRegistrationRateStatisticsValidateStage, StatDepartmentRegistrationRateStatisticsValidatedSourceWorkbook>()
            .ApplyBusinessRules<StatDepartmentRegistrationRateStatisticsApplyBusinessRulesStage, StatDepartmentRegistrationRateStatisticsBusinessRulesResult>()
            .ShapeTarget<StatDepartmentRegistrationRateStatisticsShapeTargetStage, StatDepartmentRegistrationRateStatisticsBatch>()
            .PrepareWrite<StatDepartmentRegistrationRateStatisticsPrepareWriteStage, StatDepartmentRegistrationRateStatisticsWritePlan>()
            .Commit<StatDepartmentRegistrationRateStatisticsCommitStage, StatDepartmentRegistrationRateStatisticsCommitResult>()
            .ProjectResult<StatDepartmentRegistrationRateStatisticsProjectResultStage, StatDepartmentRegistrationRateStatisticsImportOutcome>();

    public StatDepartmentRegistrationRateStatisticsImportOutcome Import(StatDepartmentRegistrationRateStatisticsImportRequest request)
    {
        var context = new StatDepartmentRegistrationRateStatisticsSeedPipelineContext(request);
        using var services = CreateServices(context).BuildServiceProvider();
        var execution = new SeedTrackedPipelineExecutor(services).Execute(Definition, request);

        if (execution.IsSuccess && execution.Response is not null)
        {
            return execution.Response;
        }

        return new StatDepartmentRegistrationRateStatisticsImportOutcome(
            false,
            TableName,
            context.SourceRowCount,
            0,
            context.StageTraces,
            StatDepartmentRegistrationRateStatisticsSeedErrorMapper.ToValidationIssues(execution.Errors),
            null);
    }

    private ServiceCollection CreateServices(StatDepartmentRegistrationRateStatisticsSeedPipelineContext context)
    {
        var services = new ServiceCollection();
        services.AddSingleton(context);
        services.AddSingleton(reader);
        services.AddSingleton(universityKeyResolver);
        services.AddSingleton(periodKeyResolver);
        services.AddSingleton(persistence);
        services.AddTransient<StatDepartmentRegistrationRateStatisticsReadSourceStage>();
        services.AddTransient<StatDepartmentRegistrationRateStatisticsValidateStage>();
        services.AddTransient<StatDepartmentRegistrationRateStatisticsApplyBusinessRulesStage>();
        services.AddTransient<StatDepartmentRegistrationRateStatisticsShapeTargetStage>();
        services.AddTransient<StatDepartmentRegistrationRateStatisticsPrepareWriteStage>();
        services.AddTransient<StatDepartmentRegistrationRateStatisticsCommitStage>();
        services.AddTransient<StatDepartmentRegistrationRateStatisticsProjectResultStage>();
        return services;
    }
}
