using IPWeb.ReportImport.Cli.Accounting;
using IPWeb.ReportImport.Cli.Queries;
using IPWeb.AccountingImport.Contracts.Student;
namespace IPWeb.ReportImport.Cli.Student;

public sealed class SirdAssistancesForStudentImporter
{
    private readonly SirdAssistancesForStudentSeedPipeline _pipeline;
    public SirdAssistancesForStudentImporter(OpenXmlWorksheetReader reader, IUniversityKeyResolver university,
        ISirdAssistancesForStudentReportMasterQueryService report, ISirdAssistancesForStudentPersistence persistence)
        => _pipeline = new(reader, university, report, persistence);
    public SirdAssistancesForStudentImportOutcome Import(SirdAssistancesForStudentImportRequest request) => _pipeline.Import(request);
}
