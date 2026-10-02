using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Contracts.Student;
namespace IPWeb.AccountingImport.Cli.Student;
public sealed class StudbDropoutImporter
{
    private readonly StudbDropoutSeedPipeline _pipeline;
    public StudbDropoutImporter(OpenXmlWorksheetReader reader, IUniversityKeyResolver university,
        IStudbSuspensionReferenceQueryService references, IStudbDropoutPersistence persistence)
        => _pipeline = new(reader, university, references, persistence);
    public StudbDropoutImportOutcome Import(StudbDropoutImportRequest request) => _pipeline.Import(request);
}
