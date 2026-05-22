using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public sealed class StatStudentStatisticsImporter
{
    private readonly StatStudentStatisticsSeedPipeline _pipeline;

    public StatStudentStatisticsImporter(
        StatStudentStatisticsWorksheetReader reader,
        IUniversityKeyResolver universityKeyResolver,
        IStatStudentStatisticsPeriodKeyResolver periodKeyResolver,
        IStatStudentStatisticsPersistence persistence)
        => _pipeline = new StatStudentStatisticsSeedPipeline(
            reader,
            universityKeyResolver,
            periodKeyResolver,
            persistence);

    public static StatStudentStatisticsImporter CreateDefault(
        IStatStudentStatisticsPersistence persistence,
        IUniversityKeyResolver universityKeyResolver,
        IStatStudentStatisticsPeriodKeyResolver periodKeyResolver)
        => new(
            new StatStudentStatisticsWorksheetReader(),
            universityKeyResolver,
            periodKeyResolver,
            persistence);

    public StatStudentStatisticsImportOutcome Import(StatStudentStatisticsImportRequest request)
        => _pipeline.Import(request);
}
