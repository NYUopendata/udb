using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public sealed class StatSuspendStudentStatisticsImporter
{
    private readonly StatSuspendStudentStatisticsSeedPipeline _pipeline;

    public StatSuspendStudentStatisticsImporter(
        StatSuspendStudentStatisticsWorksheetReader reader,
        IUniversityKeyResolver universityKeyResolver,
        IStatSuspendStudentStatisticsPeriodKeyResolver periodKeyResolver,
        IStatSuspendStudentStatisticsPersistence persistence)
        => _pipeline = new StatSuspendStudentStatisticsSeedPipeline(
            reader,
            universityKeyResolver,
            periodKeyResolver,
            persistence);

    public static StatSuspendStudentStatisticsImporter CreateDefault(
        IStatSuspendStudentStatisticsPersistence persistence,
        IUniversityKeyResolver universityKeyResolver,
        IStatSuspendStudentStatisticsPeriodKeyResolver periodKeyResolver)
        => new(
            new StatSuspendStudentStatisticsWorksheetReader(),
            universityKeyResolver,
            periodKeyResolver,
            persistence);

    public StatSuspendStudentStatisticsImportOutcome Import(StatSuspendStudentStatisticsImportRequest request)
        => _pipeline.Import(request);
}
