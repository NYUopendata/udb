using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public sealed class SirdInternationalUniversityCooperationImporter
{
    private readonly SirdInternationalUniversityCooperationSeedPipeline _pipeline;

    public SirdInternationalUniversityCooperationImporter(
        SirdInternationalUniversityCooperationWorksheetReader reader,
        IUniversityKeyResolver universityKeyResolver,
        ISirdInternationalUniversityCooperationPersistence persistence)
        => _pipeline = new SirdInternationalUniversityCooperationSeedPipeline(
            reader,
            universityKeyResolver,
            persistence);

    public static SirdInternationalUniversityCooperationImporter CreateDefault(
        ISirdInternationalUniversityCooperationPersistence persistence,
        IUniversityKeyResolver universityKeyResolver)
        => new(
            new SirdInternationalUniversityCooperationWorksheetReader(),
            universityKeyResolver,
            persistence);

    public SirdInternationalUniversityCooperationImportOutcome Import(
        SirdInternationalUniversityCooperationImportRequest request)
        => _pipeline.Import(request);
}
