namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public sealed record StatSystemRegistrationRateStatisticsDataModel(
    int RPT_SEQ,
    string SYSTEM_REGISTRATION_KEY,
    int SYSTEM_REGISTRATION_SERIAL_KEY,
    string RPT_MST_KEY,
    string DATA_SOURCE,
    string UNIVERSITY_KEY,
    string LEVEL,
    string DNS,
    string FEATURES,
    string WEB_SITE,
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
