using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public sealed class StatUniversityRegistrationRateStatisticsImporter
{
    private readonly StatUniversityRegistrationRateStatisticsSeedPipeline _pipeline;

    public StatUniversityRegistrationRateStatisticsImporter(
        StatUniversityRegistrationRateStatisticsWorksheetReader reader,
        IUniversityKeyResolver universityKeyResolver,
        IStatUniversityRegistrationRateStatisticsPeriodKeyResolver periodKeyResolver,
        IStatUniversityRegistrationRateStatisticsPersistence persistence)
        => _pipeline = new StatUniversityRegistrationRateStatisticsSeedPipeline(
            reader,
            universityKeyResolver,
            periodKeyResolver,
            persistence);

    public static StatUniversityRegistrationRateStatisticsImporter CreateDefault(
        IStatUniversityRegistrationRateStatisticsPersistence persistence,
        IUniversityKeyResolver universityKeyResolver,
        IStatUniversityRegistrationRateStatisticsPeriodKeyResolver periodKeyResolver)
        => new(
            new StatUniversityRegistrationRateStatisticsWorksheetReader(),
            universityKeyResolver,
            periodKeyResolver,
            persistence);

    public StatUniversityRegistrationRateStatisticsImportOutcome Import(StatUniversityRegistrationRateStatisticsImportRequest request)
        => _pipeline.Import(request);
}
