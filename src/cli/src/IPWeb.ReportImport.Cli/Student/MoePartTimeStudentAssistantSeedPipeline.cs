using Infrastructure.Seed.DataPipeline;
using IPWeb.ReportImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Student;
using Microsoft.Extensions.DependencyInjection;

using SeedTrackedPipelineExecutor = Infrastructure.Seed.DataPipeline.TrackedPipelineExecutor;

namespace IPWeb.ReportImport.Cli.Student;

internal sealed class MoePartTimeStudentAssistantSeedPipeline(
    MoePartTimeStudentAssistantWorksheetReader reader,
    IUniversityKeyResolver universityKeyResolver,
    IMoePartTimeStudentAssistantPersistence persistence)
{
    private const string TableName = "MOE_PART_TIME_STUDENT_ASSISTANT";

    private static readonly TrackedPipelineDefinition<MoePartTimeStudentAssistantImportRequest, MoePartTimeStudentAssistantImportOutcome> Definition =
        TrackedPipelineDefinition.Start<MoePartTimeStudentAssistantImportRequest>("student.moe_part_time_student_assistant.import")
            .ReadSource<MoePartTimeStudentAssistantReadSourceStage, MoePartTimeStudentAssistantSourceWorkbook>()
            .Validate<MoePartTimeStudentAssistantValidateStage, MoePartTimeStudentAssistantValidatedSourceWorkbook>()
            .ApplyBusinessRules<MoePartTimeStudentAssistantApplyBusinessRulesStage, MoePartTimeStudentAssistantBusinessRulesResult>()
            .ShapeTarget<MoePartTimeStudentAssistantShapeTargetStage, MoePartTimeStudentAssistantBatch>()
            .PrepareWrite<MoePartTimeStudentAssistantPrepareWriteStage, MoePartTimeStudentAssistantWritePlan>()
            .Commit<MoePartTimeStudentAssistantCommitStage, MoePartTimeStudentAssistantCommitResult>()
            .ProjectResult<MoePartTimeStudentAssistantProjectResultStage, MoePartTimeStudentAssistantImportOutcome>();

    public MoePartTimeStudentAssistantImportOutcome Import(MoePartTimeStudentAssistantImportRequest request)
    {
        var context = new MoePartTimeStudentAssistantSeedPipelineContext(request);
        using var services = CreateServices(context).BuildServiceProvider();
        var execution = new SeedTrackedPipelineExecutor(services).Execute(Definition, request);

        if (execution.IsSuccess && execution.Response is not null)
        {
            return MoePartTimeStudentAssistantComponents.ExportDiagnostics(
                execution.Response with { Warnings = context.Warnings.ToArray() }, context);
        }

        return MoePartTimeStudentAssistantComponents.ExportDiagnostics(new MoePartTimeStudentAssistantImportOutcome(
            false,
            TableName,
            context.SourceRowCount,
            0,
            context.StageTraces,
            MoePartTimeStudentAssistantSeedErrorMapper.ToValidationIssues(execution.Errors),
            null) { Warnings = context.Warnings.ToArray() }, context);
    }

    private ServiceCollection CreateServices(MoePartTimeStudentAssistantSeedPipelineContext context)
    {
        var services = new ServiceCollection();
        services.AddSingleton(context);
        services.AddSingleton(reader);
        services.AddSingleton(universityKeyResolver);
        services.AddSingleton(persistence);
        services.AddTransient<MoePartTimeStudentAssistantReadSourceStage>();
        services.AddTransient<MoePartTimeStudentAssistantValidateStage>();
        services.AddTransient<MoePartTimeStudentAssistantApplyBusinessRulesStage>();
        services.AddTransient<MoePartTimeStudentAssistantShapeTargetStage>();
        services.AddTransient<MoePartTimeStudentAssistantPrepareWriteStage>();
        services.AddTransient<MoePartTimeStudentAssistantCommitStage>();
        services.AddTransient<MoePartTimeStudentAssistantProjectResultStage>();
        return services;
    }
}
