using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public sealed class StatForeignStudentStatisticsImporter
{
    private readonly StatForeignStudentStatisticsSeedPipeline _pipeline;

    public StatForeignStudentStatisticsImporter(
        StatForeignStudentStatisticsWorksheetReader reader,
        IUniversityKeyResolver universityKeyResolver,
        IStatForeignStudentStatisticsRptMstKeyResolver reportMasterKeyResolver,
        IStatForeignStudentStatisticsPersistence persistence)
        => _pipeline = new StatForeignStudentStatisticsSeedPipeline(
            reader,
            universityKeyResolver,
            reportMasterKeyResolver,
            persistence);

    public static StatForeignStudentStatisticsImporter CreateDefault(
        IStatForeignStudentStatisticsPersistence persistence,
        IUniversityKeyResolver universityKeyResolver,
        IStatForeignStudentStatisticsRptMstKeyResolver reportMasterKeyResolver)
        => new(
            new StatForeignStudentStatisticsWorksheetReader(),
            universityKeyResolver,
            reportMasterKeyResolver,
            persistence);

    public StatForeignStudentStatisticsImportOutcome Import(StatForeignStudentStatisticsImportRequest request)
        => _pipeline.Import(request);
}
