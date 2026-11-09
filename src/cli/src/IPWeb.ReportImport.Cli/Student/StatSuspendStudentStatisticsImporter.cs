using IPWeb.ReportImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.ReportImport.Cli.Student;

public sealed class StatSuspendStudentStatisticsImporter
{
    private readonly StatSuspendStudentStatisticsSeedPipeline _pipeline;

    public StatSuspendStudentStatisticsImporter(
        StatSuspendStudentStatisticsWorksheetReader reader,
        IUniversityKeyResolver universityKeyResolver,
        IStatSuspendStudentStatisticsPeriodKeyResolver periodKeyResolver,
        IStatSuspendStudentStatisticsPersistence persistence,
        IStatStudentEducationSystemResolver? educationSystemResolver = null)
        => _pipeline = new StatSuspendStudentStatisticsSeedPipeline(
            reader,
            universityKeyResolver,
            periodKeyResolver,
            persistence,
            educationSystemResolver);

    public static StatSuspendStudentStatisticsImporter CreateDefault(
        IStatSuspendStudentStatisticsPersistence persistence,
        IUniversityKeyResolver universityKeyResolver,
        IStatSuspendStudentStatisticsPeriodKeyResolver periodKeyResolver,
        IStatStudentEducationSystemResolver? educationSystemResolver = null)
        => new(
            new StatSuspendStudentStatisticsWorksheetReader(),
            universityKeyResolver,
            periodKeyResolver,
            persistence,
            educationSystemResolver);

    public StatSuspendStudentStatisticsImportOutcome Import(StatSuspendStudentStatisticsImportRequest request)
        => _pipeline.Import(request);
}
