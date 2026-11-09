using IPWeb.ReportImport.Cli.Accounting;
using IPWeb.ReportImport.Cli.Queries;
using IPWeb.AccountingImport.Contracts.Student;
namespace IPWeb.ReportImport.Cli.Student;
public sealed class StudbStudentStatisticsImporter
{
    private readonly StudbStudentStatisticsSeedPipeline _pipeline;
    public StudbStudentStatisticsImporter(OpenXmlWorksheetReader reader, IUniversityKeyResolver university,
        IStudbStudentStatisticsPersistence persistence)
        => _pipeline = new(reader, university, persistence);
    public StudbStudentStatisticsImportOutcome Import(StudbStudentStatisticsImportRequest request) => _pipeline.Import(request);
}
