using IPWeb.ReportImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.ReportImport.Cli.Student;

public sealed class StatDropOutStudentStatisticsImporter
{
    private readonly StatDropOutStudentStatisticsSeedPipeline _pipeline;

    public StatDropOutStudentStatisticsImporter(
        StatDropOutStudentStatisticsWorksheetReader reader,
        IUniversityKeyResolver universityKeyResolver,
        IStatDropOutStudentStatisticsPeriodKeyResolver periodKeyResolver,
        IStatDropOutStudentStatisticsPersistence persistence,
        IStatStudentEducationSystemResolver? educationSystemResolver = null)
        => _pipeline = new StatDropOutStudentStatisticsSeedPipeline(
            reader,
            universityKeyResolver,
            periodKeyResolver,
            persistence,
            educationSystemResolver);

    public static StatDropOutStudentStatisticsImporter CreateDefault(
        IStatDropOutStudentStatisticsPersistence persistence,
        IUniversityKeyResolver universityKeyResolver,
        IStatDropOutStudentStatisticsPeriodKeyResolver periodKeyResolver,
        IStatStudentEducationSystemResolver? educationSystemResolver = null)
        => new(
            new StatDropOutStudentStatisticsWorksheetReader(),
            universityKeyResolver,
            periodKeyResolver,
            persistence,
            educationSystemResolver);

    public StatDropOutStudentStatisticsImportOutcome Import(StatDropOutStudentStatisticsImportRequest request)
        => _pipeline.Import(request);
}
