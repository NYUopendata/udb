using Infrastructure.Seed.DataPipeline;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Student;
using Microsoft.Extensions.DependencyInjection;

using SeedTrackedPipelineExecutor = Infrastructure.Seed.DataPipeline.TrackedPipelineExecutor;

namespace IPWeb.AccountingImport.Cli.Student;

internal sealed class MoePartTimeStudentAssistantImplementationSeedPipeline(
    MoePartTimeStudentAssistantImplementationWorksheetReader reader,
    IUniversityKeyResolver universityKeyResolver,
    IMoePartTimeStudentAssistantImplementationPersistence persistence)
{
    private const string TableName = "MOE_PART_TIME_STUDENT_ASSISTANT_IMPLEMENTATION";

    private static readonly TrackedPipelineDefinition<MoePartTimeStudentAssistantImplementationImportRequest, MoePartTimeStudentAssistantImplementationImportOutcome> Definition =
        TrackedPipelineDefinition.Start<MoePartTimeStudentAssistantImplementationImportRequest>("student.moe_part_time_student_assistant_implementation.import")
            .ReadSource<MoePartTimeStudentAssistantImplementationReadSourceStage, MoePartTimeStudentAssistantImplementationSourceWorkbook>()
            .Validate<MoePartTimeStudentAssistantImplementationValidateStage, MoePartTimeStudentAssistantImplementationValidatedSourceWorkbook>()
            .ApplyBusinessRules<MoePartTimeStudentAssistantImplementationApplyBusinessRulesStage, MoePartTimeStudentAssistantImplementationBusinessRulesResult>()
            .ShapeTarget<MoePartTimeStudentAssistantImplementationShapeTargetStage, MoePartTimeStudentAssistantImplementationBatch>()
            .PrepareWrite<MoePartTimeStudentAssistantImplementationPrepareWriteStage, MoePartTimeStudentAssistantImplementationWritePlan>()
            .Commit<MoePartTimeStudentAssistantImplementationCommitStage, MoePartTimeStudentAssistantImplementationCommitResult>()
            .ProjectResult<MoePartTimeStudentAssistantImplementationProjectResultStage, MoePartTimeStudentAssistantImplementationImportOutcome>();

    public MoePartTimeStudentAssistantImplementationImportOutcome Import(MoePartTimeStudentAssistantImplementationImportRequest request)
    {
        var context = new MoePartTimeStudentAssistantImplementationSeedPipelineContext(request);
        using var services = CreateServices(context).BuildServiceProvider();
        var execution = new SeedTrackedPipelineExecutor(services).Execute(Definition, request);

        if (execution.IsSuccess && execution.Response is not null)
        {
            return execution.Response;
        }

        return new MoePartTimeStudentAssistantImplementationImportOutcome(
            false,
            TableName,
            context.SourceRowCount,
            0,
            context.StageTraces,
            MoePartTimeStudentAssistantImplementationSeedErrorMapper.ToValidationIssues(execution.Errors),
            null);
    }

    private ServiceCollection CreateServices(MoePartTimeStudentAssistantImplementationSeedPipelineContext context)
    {
        var services = new ServiceCollection();
        services.AddSingleton(context);
        services.AddSingleton(reader);
        services.AddSingleton(universityKeyResolver);
        services.AddSingleton(persistence);
        services.AddTransient<MoePartTimeStudentAssistantImplementationReadSourceStage>();
        services.AddTransient<MoePartTimeStudentAssistantImplementationValidateStage>();
        services.AddTransient<MoePartTimeStudentAssistantImplementationApplyBusinessRulesStage>();
        services.AddTransient<MoePartTimeStudentAssistantImplementationShapeTargetStage>();
        services.AddTransient<MoePartTimeStudentAssistantImplementationPrepareWriteStage>();
        services.AddTransient<MoePartTimeStudentAssistantImplementationCommitStage>();
        services.AddTransient<MoePartTimeStudentAssistantImplementationProjectResultStage>();
        return services;
    }
}
