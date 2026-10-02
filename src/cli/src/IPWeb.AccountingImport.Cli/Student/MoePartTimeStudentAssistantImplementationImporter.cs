using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public sealed class MoePartTimeStudentAssistantImplementationImporter
{
    private readonly MoePartTimeStudentAssistantImplementationSeedPipeline _pipeline;

    public MoePartTimeStudentAssistantImplementationImporter(
        MoePartTimeStudentAssistantImplementationWorksheetReader reader,
        IUniversityKeyResolver universityKeyResolver,
        IMoePartTimeStudentAssistantImplementationPersistence persistence)
        => _pipeline = new MoePartTimeStudentAssistantImplementationSeedPipeline(
            reader,
            universityKeyResolver,
            persistence);

    public static MoePartTimeStudentAssistantImplementationImporter CreateDefault(
        IMoePartTimeStudentAssistantImplementationPersistence persistence,
        IUniversityKeyResolver universityKeyResolver)
        => new(
            new MoePartTimeStudentAssistantImplementationWorksheetReader(),
            universityKeyResolver,
            persistence);

    public MoePartTimeStudentAssistantImplementationImportOutcome Import(MoePartTimeStudentAssistantImplementationImportRequest request)
        => _pipeline.Import(request);
}
