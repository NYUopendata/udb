using Infrastructure.Seed.DataPipeline;
using IPWeb.ReportImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Student;
using Microsoft.Extensions.DependencyInjection;

using SeedTrackedPipelineExecutor = Infrastructure.Seed.DataPipeline.TrackedPipelineExecutor;

namespace IPWeb.ReportImport.Cli.Student;

internal sealed class StudentInternshipInstitutionSeedPipeline(
    StudentInternshipInstitutionWorksheetReader reader,
    IUniversityKeyResolver universityKeyResolver,
    IEduSystemResolver eduSystemResolver,
    IStudentInternshipInstitutionPersistence persistence)
{
    private const string TableName = "SIRD_STUDENT_INTERNSHIP_INSTITUTION";

    private static readonly TrackedPipelineDefinition<StudentInternshipInstitutionImportRequest, StudentInternshipInstitutionImportOutcome> Definition =
        TrackedPipelineDefinition.Start<StudentInternshipInstitutionImportRequest>("student.student_internship_institution.import")
            .ReadSource<StudentInternshipInstitutionReadSourceStage, StudentInternshipInstitutionSourceWorkbook>()
            .Validate<StudentInternshipInstitutionValidateStage, StudentInternshipInstitutionValidatedSourceWorkbook>()
            .ApplyBusinessRules<StudentInternshipInstitutionApplyBusinessRulesStage, StudentInternshipInstitutionBusinessRulesResult>()
            .ShapeTarget<StudentInternshipInstitutionShapeTargetStage, StudentInternshipInstitutionBatch>()
            .PrepareWrite<StudentInternshipInstitutionPrepareWriteStage, StudentInternshipInstitutionWritePlan>()
            .Commit<StudentInternshipInstitutionCommitStage, StudentInternshipInstitutionCommitResult>()
            .ProjectResult<StudentInternshipInstitutionProjectResultStage, StudentInternshipInstitutionImportOutcome>();

    public StudentInternshipInstitutionImportOutcome Import(StudentInternshipInstitutionImportRequest request)
    {
        var context = new StudentInternshipInstitutionSeedPipelineContext(request);
        using var services = CreateServices(context).BuildServiceProvider();
        var execution = new SeedTrackedPipelineExecutor(services).Execute(Definition, request);

        if (execution.IsSuccess && execution.Response is not null)
        {
            return StudentInternshipInstitutionDiagnostics.Complete(execution.Response, context);
        }

        return StudentInternshipInstitutionDiagnostics.Complete(new StudentInternshipInstitutionImportOutcome(
            false,
            TableName,
            context.SourceRowCount,
            0,
            context.StageTraces,
            StudentInternshipInstitutionSeedErrorMapper.ToValidationIssues(execution.Errors),
            null), context);
    }

    private ServiceCollection CreateServices(StudentInternshipInstitutionSeedPipelineContext context)
    {
        var services = new ServiceCollection();
        services.AddSingleton(context);
        services.AddSingleton(reader);
        services.AddSingleton(universityKeyResolver);
        services.AddSingleton(eduSystemResolver);
        services.AddSingleton(persistence);
        services.AddTransient<StudentInternshipInstitutionReadSourceStage>();
        services.AddTransient<StudentInternshipInstitutionValidateStage>();
        services.AddTransient<StudentInternshipInstitutionApplyBusinessRulesStage>();
        services.AddTransient<StudentInternshipInstitutionShapeTargetStage>();
        services.AddTransient<StudentInternshipInstitutionPrepareWriteStage>();
        services.AddTransient<StudentInternshipInstitutionCommitStage>();
        services.AddTransient<StudentInternshipInstitutionProjectResultStage>();
        return services;
    }
}
