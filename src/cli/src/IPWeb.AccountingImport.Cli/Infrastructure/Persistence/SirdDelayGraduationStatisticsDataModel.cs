namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public sealed record SirdDelayGraduationStatisticsDataModel(
    int RPT_SEQ,
    string DELAY_GRADUATION_KEY,
    int DELAY_GRADUATION_SERIAL_KEY,
    string RPT_MST_KEY,
    string DATA_SOURCE,
    string UNIVERSITY_KEY,
    string COLLEGE_NAME,
    string ISCED_ID,
    string DEPARTMENT_ID,
    string DEPARTMENT_NAME,
    string SYSTEM_ID,
    string GENDER,
    string STATUS,
    int DELAY_TIME,
    string FACTOR,
    int COUNT,
    string HAVE_DATA,
    string ACTIVE,
    string TRX_DATE,
    string TRX_USER_KEY,
    int TRX_USER_SERIAL_KEY);
