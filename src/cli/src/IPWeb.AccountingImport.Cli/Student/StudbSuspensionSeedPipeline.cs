using Infrastructure.Seed.DataPipeline;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Student;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Cli.Queries;
using Microsoft.Extensions.DependencyInjection;

using SeedTrackedPipelineExecutor = Infrastructure.Seed.DataPipeline.TrackedPipelineExecutor;

namespace IPWeb.AccountingImport.Cli.Student;

internal sealed class StudbSuspensionSeedPipeline(
    OpenXmlWorksheetReader reader,
    IUniversityKeyResolver universityKeyResolver,
    IStudbSuspensionReferenceQueryService educationSystemResolver,
    IStudbSuspensionPersistence persistence)
{
    private const string TableName = "STUDB_FOLLOW_UP_THE_STATUS_OF_CHINESE_DEGREE_SUSPENSION_STUDENT";

    private static readonly TrackedPipelineDefinition<StudbSuspensionImportRequest, StudbSuspensionImportOutcome> Definition =
        TrackedPipelineDefinition.Start<StudbSuspensionImportRequest>("student.studb_suspension_status.import")
            .ReadSource<StudbSuspensionReadSourceStage, StudbSuspensionSourceWorkbook>()
            .Validate<StudbSuspensionValidateStage, StudbSuspensionValidatedSource>()
            .ApplyBusinessRules<StudbSuspensionApplyBusinessRulesStage, IReadOnlyList<StudbSuspensionRuledRow>>()
            .ShapeTarget<StudbSuspensionShapeTargetStage, IReadOnlyList<StudbSuspensionRow>>()
            .PrepareWrite<StudbSuspensionPrepareWriteStage, StudbSuspensionWritePlan>()
            .Commit<StudbSuspensionCommitStage, StudbSuspensionCommitResult>()
            .ProjectResult<StudbSuspensionProjectResultStage, StudbSuspensionImportOutcome>();

    public StudbSuspensionImportOutcome Import(StudbSuspensionImportRequest request)
    {
        var context = new StudbSuspensionSeedPipelineContext(request);
        using var services = CreateServices(context).BuildServiceProvider();
        var execution = new SeedTrackedPipelineExecutor(services).Execute(Definition, request);

        if (execution.IsSuccess && execution.Response is not null)
        {
            return execution.Response;
        }

        return new StudbSuspensionImportOutcome(
            false,
            TableName,
            context.SourceRowCount,
            0,
            context.StageTraces,
            StudbSuspensionSeedErrorMapper.ToValidationIssues(execution.Errors),
            null);
    }

    private ServiceCollection CreateServices(StudbSuspensionSeedPipelineContext context)
    {
        var services = new ServiceCollection();
        services.AddSingleton(context);
        services.AddSingleton(reader);
        services.AddSingleton(universityKeyResolver);
        services.AddSingleton(educationSystemResolver);
        services.AddSingleton(persistence);
        services.AddTransient<StudbSuspensionReadSourceStage>();
        services.AddTransient<StudbSuspensionValidateStage>();
        services.AddTransient<StudbSuspensionApplyBusinessRulesStage>();
        services.AddTransient<StudbSuspensionShapeTargetStage>();
        services.AddTransient<StudbSuspensionPrepareWriteStage>();
        services.AddTransient<StudbSuspensionCommitStage>();
        services.AddTransient<StudbSuspensionProjectResultStage>();
        return services;
    }
}
