using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public sealed class SirdDelayGraduationStatisticsImporter
{
    private readonly SirdDelayGraduationStatisticsSeedPipeline _pipeline;

    public SirdDelayGraduationStatisticsImporter(
        SirdDelayGraduationStatisticsWorksheetReader reader,
        IUniversityKeyResolver universityKeyResolver,
        ISirdDelayGraduationStatisticsEduSystemResolver eduSystemResolver,
        ISirdDelayGraduationStatisticsRptMstKeyResolver rptMstKeyResolver,
        ISirdDelayGraduationStatisticsPersistence persistence)
        => _pipeline = new SirdDelayGraduationStatisticsSeedPipeline(
            reader,
            universityKeyResolver,
            eduSystemResolver,
            rptMstKeyResolver,
            persistence);

    public static SirdDelayGraduationStatisticsImporter CreateDefault(
        ISirdDelayGraduationStatisticsPersistence persistence,
        IUniversityKeyResolver universityKeyResolver,
        ISirdDelayGraduationStatisticsEduSystemResolver eduSystemResolver,
        ISirdDelayGraduationStatisticsRptMstKeyResolver rptMstKeyResolver)
        => new(
            new SirdDelayGraduationStatisticsWorksheetReader(),
            universityKeyResolver,
            eduSystemResolver,
            rptMstKeyResolver,
            persistence);

    public SirdDelayGraduationStatisticsImportOutcome Import(
        SirdDelayGraduationStatisticsImportRequest request)
        => _pipeline.Import(request);
}
