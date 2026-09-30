namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public sealed record StatStudentRetentionRateStatisticsDataModel(
    int RPT_SEQ,
    string STUDENT_RETENTION_RATE_KEY,
    int STUDENT_RETENTION_RATE_SERIAL_KEY,
    string RPT_MST_KEY,
    string DATA_SOURCE,
    string UNIVERSITY_KEY,
    string DNS,
    string LEVEL,
    string SYSTEM_ID,
    int EX_FRESHMAN,
    int CURRENT_SOPHOMORE,
    decimal EX_RETENTION_RATE,
    string HAVE_DATA,
    string ACTIVE,
    string TRX_DATE,
    string TRX_USER_KEY,
    int TRX_USER_SERIAL_KEY);
