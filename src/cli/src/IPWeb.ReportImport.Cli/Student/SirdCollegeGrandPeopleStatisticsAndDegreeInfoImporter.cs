using IPWeb.ReportImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.ReportImport.Cli.Student;

public sealed class SirdCollegeGrandPeopleStatisticsAndDegreeInfoImporter
{
    private readonly SirdCollegeGrandPeopleStatisticsAndDegreeInfoSeedPipeline _pipeline;

    public SirdCollegeGrandPeopleStatisticsAndDegreeInfoImporter(
        SirdCollegeGrandPeopleStatisticsAndDegreeInfoWorksheetReader reader,
        IUniversityKeyResolver universityKeyResolver,
        ISirdCollegeGrandPeopleStatisticsAndDegreeInfoEduSystemResolver eduSystemResolver,
        ISirdCollegeGrandPeopleStatisticsAndDegreeInfoPersistence persistence)
        => _pipeline = new SirdCollegeGrandPeopleStatisticsAndDegreeInfoSeedPipeline(
            reader,
            universityKeyResolver,
            eduSystemResolver,
            persistence);

    public static SirdCollegeGrandPeopleStatisticsAndDegreeInfoImporter CreateDefault(
        ISirdCollegeGrandPeopleStatisticsAndDegreeInfoPersistence persistence,
        IUniversityKeyResolver universityKeyResolver,
        ISirdCollegeGrandPeopleStatisticsAndDegreeInfoEduSystemResolver eduSystemResolver)
        => new(
            new SirdCollegeGrandPeopleStatisticsAndDegreeInfoWorksheetReader(),
            universityKeyResolver,
            eduSystemResolver,
            persistence);

    public SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportOutcome Import(
        SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportRequest request)
        => _pipeline.Import(request);
}
