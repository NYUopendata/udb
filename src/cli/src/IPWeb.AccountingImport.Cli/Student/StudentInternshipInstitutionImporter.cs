using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public sealed class StudentInternshipInstitutionImporter
{
    private readonly StudentInternshipInstitutionSeedPipeline _pipeline;

    public StudentInternshipInstitutionImporter(
        StudentInternshipInstitutionWorksheetReader reader,
        IUniversityKeyResolver universityKeyResolver,
        IEduSystemResolver eduSystemResolver,
        IStudentInternshipInstitutionPersistence persistence)
        => _pipeline = new StudentInternshipInstitutionSeedPipeline(
            reader,
            universityKeyResolver,
            eduSystemResolver,
            persistence);

    public static StudentInternshipInstitutionImporter CreateDefault(
        IStudentInternshipInstitutionPersistence persistence,
        IUniversityKeyResolver universityKeyResolver,
        IEduSystemResolver eduSystemResolver)
        => new(
            new StudentInternshipInstitutionWorksheetReader(),
            universityKeyResolver,
            eduSystemResolver,
            persistence);

    public StudentInternshipInstitutionImportOutcome Import(StudentInternshipInstitutionImportRequest request)
        => _pipeline.Import(request);
}
