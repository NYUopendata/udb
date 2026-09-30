using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public sealed class SirdContinuingEducationAndExchangeStudentsStatisticsImporter
{
    private readonly SirdContinuingEducationAndExchangeStudentsStatisticsSeedPipeline _pipeline;

    public SirdContinuingEducationAndExchangeStudentsStatisticsImporter(
        SirdContinuingEducationAndExchangeStudentsStatisticsWorksheetReader reader,
        IUniversityKeyResolver universityKeyResolver,
        ISirdContinuingEducationAndExchangeStudentsStatisticsEduSystemResolver eduSystemResolver,
        ISirdContinuingEducationAndExchangeStudentsStatisticsRptMstKeyResolver rptMstKeyResolver,
        ISirdContinuingEducationAndExchangeStudentsStatisticsPersistence persistence)
        => _pipeline = new SirdContinuingEducationAndExchangeStudentsStatisticsSeedPipeline(
            reader,
            universityKeyResolver,
            eduSystemResolver,
            rptMstKeyResolver,
            persistence);

    public static SirdContinuingEducationAndExchangeStudentsStatisticsImporter CreateDefault(
        ISirdContinuingEducationAndExchangeStudentsStatisticsPersistence persistence,
        IUniversityKeyResolver universityKeyResolver,
        ISirdContinuingEducationAndExchangeStudentsStatisticsEduSystemResolver eduSystemResolver,
        ISirdContinuingEducationAndExchangeStudentsStatisticsRptMstKeyResolver rptMstKeyResolver)
        => new(
            new SirdContinuingEducationAndExchangeStudentsStatisticsWorksheetReader(),
            universityKeyResolver,
            eduSystemResolver,
            rptMstKeyResolver,
            persistence);

    public SirdContinuingEducationAndExchangeStudentsStatisticsImportOutcome Import(
        SirdContinuingEducationAndExchangeStudentsStatisticsImportRequest request)
        => _pipeline.Import(request);
}
