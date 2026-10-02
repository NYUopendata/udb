using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public sealed class SirdParticipationStatisticsImporter
{
    private readonly SirdParticipationStatisticsSeedPipeline _pipeline;

    public SirdParticipationStatisticsImporter(
        SirdParticipationStatisticsWorksheetReader reader,
        IUniversityKeyResolver universityKeyResolver,
        ISirdParticipationEduSystemResolver eduSystemResolver,
        ISirdParticipationRptMstKeyResolver rptMstKeyResolver,
        ISirdParticipationStatisticsPersistence persistence)
        => _pipeline = new SirdParticipationStatisticsSeedPipeline(
            reader,
            universityKeyResolver,
            eduSystemResolver,
            rptMstKeyResolver,
            persistence);

    public static SirdParticipationStatisticsImporter CreateDefault(
        ISirdParticipationStatisticsPersistence persistence,
        IUniversityKeyResolver universityKeyResolver,
        ISirdParticipationEduSystemResolver eduSystemResolver,
        ISirdParticipationRptMstKeyResolver rptMstKeyResolver)
        => new(
            new SirdParticipationStatisticsWorksheetReader(),
            universityKeyResolver,
            eduSystemResolver,
            rptMstKeyResolver,
            persistence);

    public SirdParticipationStatisticsImportOutcome Import(SirdParticipationStatisticsImportRequest request)
        => _pipeline.Import(request);
}
