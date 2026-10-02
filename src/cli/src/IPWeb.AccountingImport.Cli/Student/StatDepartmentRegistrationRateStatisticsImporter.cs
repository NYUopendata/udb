using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public sealed class StatDepartmentRegistrationRateStatisticsImporter
{
    private readonly StatDepartmentRegistrationRateStatisticsSeedPipeline _pipeline;

    public StatDepartmentRegistrationRateStatisticsImporter(
        StatDepartmentRegistrationRateStatisticsWorksheetReader reader,
        IUniversityKeyResolver universityKeyResolver,
        IStatDepartmentRegistrationRateStatisticsPeriodKeyResolver periodKeyResolver,
        IStatDepartmentRegistrationRateStatisticsPersistence persistence)
        => _pipeline = new StatDepartmentRegistrationRateStatisticsSeedPipeline(
            reader,
            universityKeyResolver,
            periodKeyResolver,
            persistence);

    public static StatDepartmentRegistrationRateStatisticsImporter CreateDefault(
        IStatDepartmentRegistrationRateStatisticsPersistence persistence,
        IUniversityKeyResolver universityKeyResolver,
        IStatDepartmentRegistrationRateStatisticsPeriodKeyResolver periodKeyResolver)
        => new(
            new StatDepartmentRegistrationRateStatisticsWorksheetReader(),
            universityKeyResolver,
            periodKeyResolver,
            persistence);

    public StatDepartmentRegistrationRateStatisticsImportOutcome Import(StatDepartmentRegistrationRateStatisticsImportRequest request)
        => _pipeline.Import(request);
}
