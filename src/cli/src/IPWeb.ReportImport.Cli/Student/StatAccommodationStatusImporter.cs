using IPWeb.ReportImport.Cli.Accounting;
using IPWeb.ReportImport.Cli.Queries;
using IPWeb.AccountingImport.Contracts.Student;
namespace IPWeb.ReportImport.Cli.Student;
public sealed class StatAccommodationStatusImporter
{
    private readonly StatAccommodationStatusSeedPipeline _pipeline;
    public StatAccommodationStatusImporter(OpenXmlWorksheetReader reader, IUniversityKeyResolver university,
        IStatAccommodationStatusReferenceQueryService report, IStatAccommodationStatusPersistence persistence)
        => _pipeline = new(reader, university, report, persistence);
    public StatAccommodationStatusImportOutcome Import(StatAccommodationStatusImportRequest request) => _pipeline.Import(request);
}
