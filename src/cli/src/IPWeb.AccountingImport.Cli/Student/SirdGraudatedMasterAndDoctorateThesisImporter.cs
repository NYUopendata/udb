using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public sealed class SirdGraudatedMasterAndDoctorateThesisImporter
{
    private readonly SirdGraudatedMasterAndDoctorateThesisSeedPipeline _pipeline;

    public SirdGraudatedMasterAndDoctorateThesisImporter(
        SirdGraudatedMasterAndDoctorateThesisWorksheetReader reader,
        IUniversityKeyResolver universityKeyResolver,
        ISirdGraudatedMasterAndDoctorateThesisEduSystemResolver eduSystemResolver,
        ISirdGraudatedMasterAndDoctorateThesisPersistence persistence)
        => _pipeline = new SirdGraudatedMasterAndDoctorateThesisSeedPipeline(
            reader,
            universityKeyResolver,
            eduSystemResolver,
            persistence);

    public static SirdGraudatedMasterAndDoctorateThesisImporter CreateDefault(
        ISirdGraudatedMasterAndDoctorateThesisPersistence persistence,
        IUniversityKeyResolver universityKeyResolver,
        ISirdGraudatedMasterAndDoctorateThesisEduSystemResolver eduSystemResolver)
        => new(
            new SirdGraudatedMasterAndDoctorateThesisWorksheetReader(),
            universityKeyResolver,
            eduSystemResolver,
            persistence);

    public SirdGraudatedMasterAndDoctorateThesisImportOutcome Import(
        SirdGraudatedMasterAndDoctorateThesisImportRequest request)
        => _pipeline.Import(request);
}
