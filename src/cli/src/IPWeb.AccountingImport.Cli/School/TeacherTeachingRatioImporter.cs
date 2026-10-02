using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.School;

namespace IPWeb.AccountingImport.Cli.School;

public sealed class TeacherTeachingRatioImporter
{
    private readonly TeacherTeachingRatioSeedPipeline _pipeline;

    public TeacherTeachingRatioImporter(
        TeacherTeachingRatioWorksheetReader reader,
        IUniversityKeyResolver universityKeyResolver,
        IPeriodKeyResolver periodKeyResolver,
        ITeacherTeachingRatioPersistence persistence)
        => _pipeline = new TeacherTeachingRatioSeedPipeline(
            reader,
            universityKeyResolver,
            periodKeyResolver,
            persistence);

    public static TeacherTeachingRatioImporter CreateDefault(
        ITeacherTeachingRatioPersistence persistence,
        IUniversityKeyResolver universityKeyResolver,
        IPeriodKeyResolver periodKeyResolver)
        => new(
            new TeacherTeachingRatioWorksheetReader(),
            universityKeyResolver,
            periodKeyResolver,
            persistence);

    public TeacherTeachingRatioImportOutcome Import(TeacherTeachingRatioImportRequest request)
        => _pipeline.Import(request);
}
