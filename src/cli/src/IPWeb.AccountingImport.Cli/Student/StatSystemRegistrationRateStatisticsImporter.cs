using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public sealed class StatSystemRegistrationRateStatisticsImporter
{
    private readonly StatSystemRegistrationRateStatisticsSeedPipeline _pipeline;

    public StatSystemRegistrationRateStatisticsImporter(
        StatSystemRegistrationRateStatisticsWorksheetReader reader,
        IUniversityKeyResolver universityKeyResolver,
        IStatSystemRegistrationRateStatisticsPeriodKeyResolver periodKeyResolver,
        IStatSystemRegistrationRateStatisticsPersistence persistence)
        => _pipeline = new StatSystemRegistrationRateStatisticsSeedPipeline(
            reader,
            universityKeyResolver,
            periodKeyResolver,
            persistence);

    public static StatSystemRegistrationRateStatisticsImporter CreateDefault(
        IStatSystemRegistrationRateStatisticsPersistence persistence,
        IUniversityKeyResolver universityKeyResolver,
        IStatSystemRegistrationRateStatisticsPeriodKeyResolver periodKeyResolver)
        => new(
            new StatSystemRegistrationRateStatisticsWorksheetReader(),
            universityKeyResolver,
            periodKeyResolver,
            persistence);

    public StatSystemRegistrationRateStatisticsImportOutcome Import(StatSystemRegistrationRateStatisticsImportRequest request)
        => _pipeline.Import(request);
}
