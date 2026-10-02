namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public sealed record SirdGraudatedMasterAndDoctorateThesisMasterDataModel(
    int RptSeq,
    string GraudatedThesisMasterKey,
    int GraudatedThesisMasterSerialKey,
    string Year,
    string DataSource,
    string UniversityKey,
    string CollegeName,
    string DepartmentId,
    string DepartmentName,
    string EduSystemId,
    string Grouping,
    string HAVE_DATA,
    string ACTIVE,
    string TRX_DATE,
    string TRX_USER_KEY,
    int TRX_USER_SERIAL_KEY);

public sealed record SirdGraudatedMasterAndDoctorateThesisDetailDataModel(
    int RptSeq,
    string GraudatedThesisDetailKey,
    int GraudatedThesisDetailSerialKey,
    string GraudatedThesisMasterKey,
    string DataType,
    string DataItem,
    decimal Value);
