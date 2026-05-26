using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public sealed class StudentInternshipSituationImporter
{
    private readonly StudentInternshipSituationSeedPipeline _pipeline;

    public StudentInternshipSituationImporter(
        StudentInternshipSituationWorksheetReader reader,
        IUniversityKeyResolver universityKeyResolver,
        IEduSystemResolver eduSystemResolver,
        IStudentInternshipSituationPersistence persistence)
        => _pipeline = new StudentInternshipSituationSeedPipeline(
            reader,
            universityKeyResolver,
            eduSystemResolver,
            persistence);

    public static StudentInternshipSituationImporter CreateDefault(
        IStudentInternshipSituationPersistence persistence,
        IUniversityKeyResolver universityKeyResolver,
        IEduSystemResolver eduSystemResolver)
        => new(
            new StudentInternshipSituationWorksheetReader(),
            universityKeyResolver,
            eduSystemResolver,
            persistence);

    public StudentInternshipSituationImportOutcome Import(StudentInternshipSituationImportRequest request)
        => _pipeline.Import(request);
}

