using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public sealed class StatDropOutStudentStatisticsImporter
{
    private readonly StatDropOutStudentStatisticsSeedPipeline _pipeline;

    public StatDropOutStudentStatisticsImporter(
        StatDropOutStudentStatisticsWorksheetReader reader,
        IUniversityKeyResolver universityKeyResolver,
        IStatDropOutStudentStatisticsPeriodKeyResolver periodKeyResolver,
        IStatDropOutStudentStatisticsPersistence persistence)
        => _pipeline = new StatDropOutStudentStatisticsSeedPipeline(
            reader,
            universityKeyResolver,
            periodKeyResolver,
            persistence);

    public static StatDropOutStudentStatisticsImporter CreateDefault(
        IStatDropOutStudentStatisticsPersistence persistence,
        IUniversityKeyResolver universityKeyResolver,
        IStatDropOutStudentStatisticsPeriodKeyResolver periodKeyResolver)
        => new(
            new StatDropOutStudentStatisticsWorksheetReader(),
            universityKeyResolver,
            periodKeyResolver,
            persistence);

    public StatDropOutStudentStatisticsImportOutcome Import(StatDropOutStudentStatisticsImportRequest request)
        => _pipeline.Import(request);
}
