using Infrastructure.Seed.DataPipeline;
using IPWeb.ReportImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Student;
using Microsoft.Extensions.DependencyInjection;

using SeedTrackedPipelineExecutor = Infrastructure.Seed.DataPipeline.TrackedPipelineExecutor;

namespace IPWeb.ReportImport.Cli.Student;

internal sealed class MoePartTimeStudentAssistantAvgSalarySeedPipeline(
    MoePartTimeStudentAssistantAvgSalaryWorksheetReader reader,
    IUniversityKeyResolver universityKeyResolver,
    IMoePartTimeStudentAssistantAvgSalaryPersistence persistence)
{
    private const string TableName = "MOE_PART_TIME_STUDENT_ASSISTANT_AVG_SALARY";

    private static readonly TrackedPipelineDefinition<MoePartTimeStudentAssistantAvgSalaryImportRequest, MoePartTimeStudentAssistantAvgSalaryImportOutcome> Definition =
        TrackedPipelineDefinition.Start<MoePartTimeStudentAssistantAvgSalaryImportRequest>("student.moe_part_time_student_assistant_avg_salary.import")
            .ReadSource<MoePartTimeStudentAssistantAvgSalaryReadSourceStage, MoePartTimeStudentAssistantAvgSalarySourceWorkbook>()
            .Validate<MoePartTimeStudentAssistantAvgSalaryValidateStage, MoePartTimeStudentAssistantAvgSalaryValidatedSourceWorkbook>()
            .ApplyBusinessRules<MoePartTimeStudentAssistantAvgSalaryApplyBusinessRulesStage, MoePartTimeStudentAssistantAvgSalaryBusinessRulesResult>()
            .ShapeTarget<MoePartTimeStudentAssistantAvgSalaryShapeTargetStage, MoePartTimeStudentAssistantAvgSalaryBatch>()
            .PrepareWrite<MoePartTimeStudentAssistantAvgSalaryPrepareWriteStage, MoePartTimeStudentAssistantAvgSalaryWritePlan>()
            .Commit<MoePartTimeStudentAssistantAvgSalaryCommitStage, MoePartTimeStudentAssistantAvgSalaryCommitResult>()
            .ProjectResult<MoePartTimeStudentAssistantAvgSalaryProjectResultStage, MoePartTimeStudentAssistantAvgSalaryImportOutcome>();

    public MoePartTimeStudentAssistantAvgSalaryImportOutcome Import(MoePartTimeStudentAssistantAvgSalaryImportRequest request)
    {
        var context = new MoePartTimeStudentAssistantAvgSalarySeedPipelineContext(request);
        using var services = CreateServices(context).BuildServiceProvider();
        var execution = new SeedTrackedPipelineExecutor(services).Execute(Definition, request);

        if (execution.IsSuccess && execution.Response is not null)
        {
            return execution.Response with { Warnings = context.Warnings.ToArray() };
        }

        return new MoePartTimeStudentAssistantAvgSalaryImportOutcome(
            false,
            TableName,
            context.SourceRowCount,
            0,
            context.StageTraces,
            MoePartTimeStudentAssistantAvgSalarySeedErrorMapper.ToValidationIssues(execution.Errors),
            null) { Warnings = context.Warnings.ToArray() };
    }

    private ServiceCollection CreateServices(MoePartTimeStudentAssistantAvgSalarySeedPipelineContext context)
    {
        var services = new ServiceCollection();
        services.AddSingleton(context);
        services.AddSingleton(reader);
        services.AddSingleton(universityKeyResolver);
        services.AddSingleton(persistence);
        services.AddTransient<MoePartTimeStudentAssistantAvgSalaryReadSourceStage>();
        services.AddTransient<MoePartTimeStudentAssistantAvgSalaryValidateStage>();
        services.AddTransient<MoePartTimeStudentAssistantAvgSalaryApplyBusinessRulesStage>();
        services.AddTransient<MoePartTimeStudentAssistantAvgSalaryShapeTargetStage>();
        services.AddTransient<MoePartTimeStudentAssistantAvgSalaryPrepareWriteStage>();
        services.AddTransient<MoePartTimeStudentAssistantAvgSalaryCommitStage>();
        services.AddTransient<MoePartTimeStudentAssistantAvgSalaryProjectResultStage>();
        return services;
    }
}
