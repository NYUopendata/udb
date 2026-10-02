using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public sealed class SirdStudySituationStatisticsImporter
{
    private readonly SirdStudySituationStatisticsSeedPipeline _pipeline;

    public SirdStudySituationStatisticsImporter(
        SirdStudySituationStatisticsWorksheetReader reader,
        IUniversityKeyResolver universityKeyResolver,
        ISirdStudySituationStatisticsEduSystemResolver eduSystemResolver,
        ISirdStudySituationStatisticsRptMstKeyResolver rptMstKeyResolver,
        ISirdStudySituationStatisticsPersistence persistence)
        => _pipeline = new SirdStudySituationStatisticsSeedPipeline(
            reader,
            universityKeyResolver,
            eduSystemResolver,
            rptMstKeyResolver,
            persistence);

    public static SirdStudySituationStatisticsImporter CreateDefault(
        ISirdStudySituationStatisticsPersistence persistence,
        IUniversityKeyResolver universityKeyResolver,
        ISirdStudySituationStatisticsEduSystemResolver eduSystemResolver,
        ISirdStudySituationStatisticsRptMstKeyResolver rptMstKeyResolver)
        => new(
            new SirdStudySituationStatisticsWorksheetReader(),
            universityKeyResolver,
            eduSystemResolver,
            rptMstKeyResolver,
            persistence);

    public SirdStudySituationStatisticsImportOutcome Import(
        SirdStudySituationStatisticsImportRequest request)
        => _pipeline.Import(request);
}
