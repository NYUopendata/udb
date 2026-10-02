using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public sealed class MoePartTimeStudentAssistantAvgSalaryImporter
{
    private readonly MoePartTimeStudentAssistantAvgSalarySeedPipeline _pipeline;

    public MoePartTimeStudentAssistantAvgSalaryImporter(
        MoePartTimeStudentAssistantAvgSalaryWorksheetReader reader,
        IUniversityKeyResolver universityKeyResolver,
        IMoePartTimeStudentAssistantAvgSalaryPersistence persistence)
        => _pipeline = new MoePartTimeStudentAssistantAvgSalarySeedPipeline(
            reader,
            universityKeyResolver,
            persistence);

    public static MoePartTimeStudentAssistantAvgSalaryImporter CreateDefault(
        IMoePartTimeStudentAssistantAvgSalaryPersistence persistence,
        IUniversityKeyResolver universityKeyResolver)
        => new(
            new MoePartTimeStudentAssistantAvgSalaryWorksheetReader(),
            universityKeyResolver,
            persistence);

    public MoePartTimeStudentAssistantAvgSalaryImportOutcome Import(MoePartTimeStudentAssistantAvgSalaryImportRequest request)
        => _pipeline.Import(request);
}
