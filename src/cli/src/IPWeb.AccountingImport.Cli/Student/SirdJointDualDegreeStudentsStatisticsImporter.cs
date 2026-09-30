using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public sealed class SirdJointDualDegreeStudentsStatisticsImporter
{
    private readonly SirdJointDualDegreeStudentsStatisticsSeedPipeline _pipeline;

    public SirdJointDualDegreeStudentsStatisticsImporter(
        SirdJointDualDegreeStudentsStatisticsWorksheetReader reader,
        IUniversityKeyResolver universityKeyResolver,
        ISirdJointDualDegreeStudentsStatisticsEduSystemResolver eduSystemResolver,
        ISirdJointDualDegreeStudentsStatisticsRptMstKeyResolver rptMstKeyResolver,
        ISirdJointDualDegreeStudentsStatisticsPersistence persistence)
        => _pipeline = new SirdJointDualDegreeStudentsStatisticsSeedPipeline(
            reader,
            universityKeyResolver,
            eduSystemResolver,
            rptMstKeyResolver,
            persistence);

    public static SirdJointDualDegreeStudentsStatisticsImporter CreateDefault(
        ISirdJointDualDegreeStudentsStatisticsPersistence persistence,
        IUniversityKeyResolver universityKeyResolver,
        ISirdJointDualDegreeStudentsStatisticsEduSystemResolver eduSystemResolver,
        ISirdJointDualDegreeStudentsStatisticsRptMstKeyResolver rptMstKeyResolver)
        => new(
            new SirdJointDualDegreeStudentsStatisticsWorksheetReader(),
            universityKeyResolver,
            eduSystemResolver,
            rptMstKeyResolver,
            persistence);

    public SirdJointDualDegreeStudentsStatisticsImportOutcome Import(
        SirdJointDualDegreeStudentsStatisticsImportRequest request)
        => _pipeline.Import(request);
}
