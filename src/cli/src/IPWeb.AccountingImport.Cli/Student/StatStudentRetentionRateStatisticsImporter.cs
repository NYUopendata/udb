using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public sealed class StatStudentRetentionRateStatisticsImporter
{
    private readonly StatStudentRetentionRateStatisticsSeedPipeline _pipeline;

    public StatStudentRetentionRateStatisticsImporter(
        StatStudentRetentionRateStatisticsWorksheetReader reader,
        IUniversityKeyResolver universityKeyResolver,
        IStatStudentRetentionRateStatisticsPeriodKeyResolver periodKeyResolver,
        IStatStudentRetentionRateStatisticsPersistence persistence)
        => _pipeline = new StatStudentRetentionRateStatisticsSeedPipeline(
            reader,
            universityKeyResolver,
            periodKeyResolver,
            persistence);

    public static StatStudentRetentionRateStatisticsImporter CreateDefault(
        IStatStudentRetentionRateStatisticsPersistence persistence,
        IUniversityKeyResolver universityKeyResolver,
        IStatStudentRetentionRateStatisticsPeriodKeyResolver periodKeyResolver)
        => new(
            new StatStudentRetentionRateStatisticsWorksheetReader(),
            universityKeyResolver,
            periodKeyResolver,
            persistence);

    public StatStudentRetentionRateStatisticsImportOutcome Import(StatStudentRetentionRateStatisticsImportRequest request)
        => _pipeline.Import(request);
}
