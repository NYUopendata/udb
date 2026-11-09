using IPWeb.ReportImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.ReportImport.Cli.Student;

public sealed class StatStudentStatisticsImporter
{
    private readonly StatStudentStatisticsSeedPipeline _pipeline;

    public StatStudentStatisticsImporter(
        StatStudentStatisticsWorksheetReader reader,
        IUniversityKeyResolver universityKeyResolver,
        IStatStudentStatisticsPeriodKeyResolver periodKeyResolver,
        IStatStudentStatisticsPersistence persistence,
        IStatStudentEducationSystemResolver? educationSystemResolver = null)
        => _pipeline = new StatStudentStatisticsSeedPipeline(
            reader,
            universityKeyResolver,
            periodKeyResolver,
            persistence,
            educationSystemResolver);

    public static StatStudentStatisticsImporter CreateDefault(
        IStatStudentStatisticsPersistence persistence,
        IUniversityKeyResolver universityKeyResolver,
        IStatStudentStatisticsPeriodKeyResolver periodKeyResolver,
        IStatStudentEducationSystemResolver? educationSystemResolver = null)
        => new(
            new StatStudentStatisticsWorksheetReader(),
            universityKeyResolver,
            periodKeyResolver,
            persistence,
            educationSystemResolver);

    public StatStudentStatisticsImportOutcome Import(StatStudentStatisticsImportRequest request)
        => _pipeline.Import(request);
}
