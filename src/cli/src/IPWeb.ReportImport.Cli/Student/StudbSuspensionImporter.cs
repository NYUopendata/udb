using IPWeb.ReportImport.Cli.Accounting;
using IPWeb.ReportImport.Cli.Queries;
using IPWeb.AccountingImport.Contracts.Student;
namespace IPWeb.ReportImport.Cli.Student;
public sealed class StudbSuspensionImporter
{
    private readonly StudbSuspensionSeedPipeline _pipeline;
    public StudbSuspensionImporter(OpenXmlWorksheetReader reader, IUniversityKeyResolver university,
        IStudbSuspensionReferenceQueryService references, IStudbSuspensionPersistence persistence)
        => _pipeline = new(reader, university, references, persistence);
    public StudbSuspensionImportOutcome Import(StudbSuspensionImportRequest request) => _pipeline.Import(request);
}
