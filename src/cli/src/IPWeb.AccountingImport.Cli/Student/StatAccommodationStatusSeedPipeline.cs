using Infrastructure.Seed.DataPipeline;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Student;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Cli.Queries;
using Microsoft.Extensions.DependencyInjection;

using SeedTrackedPipelineExecutor = Infrastructure.Seed.DataPipeline.TrackedPipelineExecutor;

namespace IPWeb.AccountingImport.Cli.Student;

internal sealed class StatAccommodationStatusSeedPipeline(
    OpenXmlWorksheetReader reader,
    IUniversityKeyResolver universityKeyResolver,
    IStatAccommodationStatusReferenceQueryService reportMasterKeyResolver,
    IStatAccommodationStatusPersistence persistence)
{
    private const string TableName = "STAT_ACCOMMODATION_STATUS";

    private static readonly TrackedPipelineDefinition<StatAccommodationStatusImportRequest, StatAccommodationStatusImportOutcome> Definition =
        TrackedPipelineDefinition.Start<StatAccommodationStatusImportRequest>("student.stat_accommodation_status.import")
            .ReadSource<StatAccommodationStatusReadSourceStage, IReadOnlyList<StatAccommodationStatusSourceWorkbook>>()
            .Validate<StatAccommodationStatusValidateStage, IReadOnlyList<StatAccommodationStatusValidatedSource>>()
            .ApplyBusinessRules<StatAccommodationStatusApplyBusinessRulesStage, IReadOnlyList<StatAccommodationStatusRuledRow>>()
            .ShapeTarget<StatAccommodationStatusShapeTargetStage, IReadOnlyList<StatAccommodationStatusRow>>()
            .PrepareWrite<StatAccommodationStatusPrepareWriteStage, StatAccommodationStatusWritePlan>()
            .Commit<StatAccommodationStatusCommitStage, StatAccommodationStatusCommitResult>()
            .ProjectResult<StatAccommodationStatusProjectResultStage, StatAccommodationStatusImportOutcome>();

    public StatAccommodationStatusImportOutcome Import(StatAccommodationStatusImportRequest request)
    {
        var context = new StatAccommodationStatusSeedPipelineContext(request);
        using var services = CreateServices(context).BuildServiceProvider();
        var execution = new SeedTrackedPipelineExecutor(services).Execute(Definition, request);

        if (execution.IsSuccess && execution.Response is not null)
        {
            return execution.Response;
        }

        return new StatAccommodationStatusImportOutcome(
            false,
            TableName,
            context.SourceRowCount,
            0,
            context.StageTraces,
            StatAccommodationStatusSeedErrorMapper.ToValidationIssues(execution.Errors),
            null);
    }

    private ServiceCollection CreateServices(StatAccommodationStatusSeedPipelineContext context)
    {
        var services = new ServiceCollection();
        services.AddSingleton(context);
        services.AddSingleton(reader);
        services.AddSingleton(universityKeyResolver);
        services.AddSingleton(reportMasterKeyResolver);
        services.AddSingleton(persistence);
        services.AddTransient<StatAccommodationStatusReadSourceStage>();
        services.AddTransient<StatAccommodationStatusValidateStage>();
        services.AddTransient<StatAccommodationStatusApplyBusinessRulesStage>();
        services.AddTransient<StatAccommodationStatusShapeTargetStage>();
        services.AddTransient<StatAccommodationStatusPrepareWriteStage>();
        services.AddTransient<StatAccommodationStatusCommitStage>();
        services.AddTransient<StatAccommodationStatusProjectResultStage>();
        return services;
    }
}
