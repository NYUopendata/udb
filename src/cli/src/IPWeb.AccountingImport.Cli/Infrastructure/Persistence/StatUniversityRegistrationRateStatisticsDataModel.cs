namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public sealed record StatUniversityRegistrationRateStatisticsDataModel(
    int RPT_SEQ,
    string UNIVERSITY_REGISTRATION_KEY,
    int UNIVERSITY_REGISTRATION_SERIAL_KEY,
    string RPT_MST_KEY,
    string DATA_SOURCE,
    string UNIVERSITY_KEY,
    string? FEATURES,
    int NEW_STUDENT_ALLOWED_COUNT,
    int KEEP_QUALIFICATION_COUNT,
    int REGISTER_COUNT,
    decimal REGISTER_PERCENT,
    string HAVE_DATA,
    string ACTIVE,
    string TRX_DATE,
    string TRX_USER_KEY,
    int TRX_USER_SERIAL_KEY,
    int? FOREIGN_REGISTER_COUNT);
