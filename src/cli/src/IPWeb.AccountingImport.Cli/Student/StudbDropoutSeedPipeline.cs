using Infrastructure.Seed.DataPipeline;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Student;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Cli.Queries;
using Microsoft.Extensions.DependencyInjection;

using SeedTrackedPipelineExecutor = Infrastructure.Seed.DataPipeline.TrackedPipelineExecutor;

namespace IPWeb.AccountingImport.Cli.Student;

internal sealed class StudbDropoutSeedPipeline(
    OpenXmlWorksheetReader reader,
    IUniversityKeyResolver universityKeyResolver,
    IStudbSuspensionReferenceQueryService educationSystemResolver,
    IStudbDropoutPersistence persistence)
{
    private const string TableName = "STUDB_FOLLOW_UP_THE_STATUS_OF_CHINESE_DEGREE_DROP_UP_STUDENT";

    private static readonly TrackedPipelineDefinition<StudbDropoutImportRequest, StudbDropoutImportOutcome> Definition =
        TrackedPipelineDefinition.Start<StudbDropoutImportRequest>("student.studb_dropout_status.import")
            .ReadSource<StudbDropoutReadSourceStage, StudbDropoutSourceWorkbook>()
            .Validate<StudbDropoutValidateStage, StudbDropoutValidatedSource>()
            .ApplyBusinessRules<StudbDropoutApplyBusinessRulesStage, IReadOnlyList<StudbDropoutRuledRow>>()
            .ShapeTarget<StudbDropoutShapeTargetStage, IReadOnlyList<StudbDropoutRow>>()
            .PrepareWrite<StudbDropoutPrepareWriteStage, StudbDropoutWritePlan>()
            .Commit<StudbDropoutCommitStage, StudbDropoutCommitResult>()
            .ProjectResult<StudbDropoutProjectResultStage, StudbDropoutImportOutcome>();

    public StudbDropoutImportOutcome Import(StudbDropoutImportRequest request)
    {
        var context = new StudbDropoutSeedPipelineContext(request);
        using var services = CreateServices(context).BuildServiceProvider();
        var execution = new SeedTrackedPipelineExecutor(services).Execute(Definition, request);

        if (execution.IsSuccess && execution.Response is not null)
        {
            return execution.Response;
        }

        return new StudbDropoutImportOutcome(
            false,
            TableName,
            context.SourceRowCount,
            0,
            context.StageTraces,
            StudbDropoutSeedErrorMapper.ToValidationIssues(execution.Errors),
            null);
    }

    private ServiceCollection CreateServices(StudbDropoutSeedPipelineContext context)
    {
        var services = new ServiceCollection();
        services.AddSingleton(context);
        services.AddSingleton(reader);
        services.AddSingleton(universityKeyResolver);
        services.AddSingleton(educationSystemResolver);
        services.AddSingleton(persistence);
        services.AddTransient<StudbDropoutReadSourceStage>();
        services.AddTransient<StudbDropoutValidateStage>();
        services.AddTransient<StudbDropoutApplyBusinessRulesStage>();
        services.AddTransient<StudbDropoutShapeTargetStage>();
        services.AddTransient<StudbDropoutPrepareWriteStage>();
        services.AddTransient<StudbDropoutCommitStage>();
        services.AddTransient<StudbDropoutProjectResultStage>();
        return services;
    }
}
