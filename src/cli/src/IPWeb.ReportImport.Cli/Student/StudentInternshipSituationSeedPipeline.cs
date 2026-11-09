using Infrastructure.Seed.DataPipeline;
using IPWeb.ReportImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Student;
using Microsoft.Extensions.DependencyInjection;

using SeedTrackedPipelineExecutor = Infrastructure.Seed.DataPipeline.TrackedPipelineExecutor;

namespace IPWeb.ReportImport.Cli.Student;

internal sealed class StudentInternshipSituationSeedPipeline(
    StudentInternshipSituationWorksheetReader reader,
    IUniversityKeyResolver universityKeyResolver,
    IEduSystemResolver eduSystemResolver,
    IStudentInternshipSituationPersistence persistence)
{
    private const string TableName = "SIRD_STUDENT_INTERNSHIP_SITUATION";

    private static readonly TrackedPipelineDefinition<StudentInternshipSituationImportRequest, StudentInternshipSituationImportOutcome> Definition =
        TrackedPipelineDefinition.Start<StudentInternshipSituationImportRequest>("student.student_internship_situation.import")
            .ReadSource<StudentInternshipSituationReadSourceStage, StudentInternshipSituationSourceWorkbook>()
            .Validate<StudentInternshipSituationValidateStage, StudentInternshipSituationValidatedSourceWorkbook>()
            .ApplyBusinessRules<StudentInternshipSituationApplyBusinessRulesStage, StudentInternshipSituationBusinessRulesResult>()
            .ShapeTarget<StudentInternshipSituationShapeTargetStage, StudentInternshipSituationBatch>()
            .PrepareWrite<StudentInternshipSituationPrepareWriteStage, StudentInternshipSituationWritePlan>()
            .Commit<StudentInternshipSituationCommitStage, StudentInternshipSituationCommitResult>()
            .ProjectResult<StudentInternshipSituationProjectResultStage, StudentInternshipSituationImportOutcome>();

    public StudentInternshipSituationImportOutcome Import(StudentInternshipSituationImportRequest request)
    {
        var context = new StudentInternshipSituationSeedPipelineContext(request);
        using var services = CreateServices(context).BuildServiceProvider();
        var execution = new SeedTrackedPipelineExecutor(services).Execute(Definition, request);

        if (execution.IsSuccess && execution.Response is not null)
        {
            return StudentInternshipSituationDiagnostics.Complete(execution.Response, context);
        }

        return StudentInternshipSituationDiagnostics.Complete(new StudentInternshipSituationImportOutcome(
            false,
            TableName,
            context.SourceRowCount,
            0,
            context.StageTraces,
            StudentInternshipSituationSeedErrorMapper.ToValidationIssues(execution.Errors),
            null), context);
    }

    private ServiceCollection CreateServices(StudentInternshipSituationSeedPipelineContext context)
    {
        var services = new ServiceCollection();
        services.AddSingleton(context);
        services.AddSingleton(reader);
        services.AddSingleton(universityKeyResolver);
        services.AddSingleton(eduSystemResolver);
        services.AddSingleton(persistence);
        services.AddTransient<StudentInternshipSituationReadSourceStage>();
        services.AddTransient<StudentInternshipSituationValidateStage>();
        services.AddTransient<StudentInternshipSituationApplyBusinessRulesStage>();
        services.AddTransient<StudentInternshipSituationShapeTargetStage>();
        services.AddTransient<StudentInternshipSituationPrepareWriteStage>();
        services.AddTransient<StudentInternshipSituationCommitStage>();
        services.AddTransient<StudentInternshipSituationProjectResultStage>();
        return services;
    }
}

