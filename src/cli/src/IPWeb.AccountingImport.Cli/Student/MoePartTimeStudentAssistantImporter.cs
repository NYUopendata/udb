using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public sealed class MoePartTimeStudentAssistantImporter
{
    private readonly MoePartTimeStudentAssistantSeedPipeline _pipeline;

    public MoePartTimeStudentAssistantImporter(
        MoePartTimeStudentAssistantWorksheetReader reader,
        IUniversityKeyResolver universityKeyResolver,
        IMoePartTimeStudentAssistantPersistence persistence)
        => _pipeline = new MoePartTimeStudentAssistantSeedPipeline(
            reader,
            universityKeyResolver,
            persistence);

    public static MoePartTimeStudentAssistantImporter CreateDefault(
        IMoePartTimeStudentAssistantPersistence persistence,
        IUniversityKeyResolver universityKeyResolver)
        => new(
            new MoePartTimeStudentAssistantWorksheetReader(),
            universityKeyResolver,
            persistence);

    public MoePartTimeStudentAssistantImportOutcome Import(MoePartTimeStudentAssistantImportRequest request)
        => _pipeline.Import(request);
}
