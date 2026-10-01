namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public sealed record StatStudentStatisticsDataModel(
    int RPT_SEQ,
    string STAT_STUDENT_KEY,
    int STAT_STUDENT_SERIAL_KEY,
    string RPT_MST_KEY,
    string DATA_SOURCE,
    string UNIVERSITY_KEY,
    string DEPARTMENT_ID,
    string DEPARTMENT_NAME,
    string LEVEL,
    string DNS,
    string? STATUS,
    int GRADE,
    string GENDER,
    string COUNTY_ID,
    int? COUNT,
    string HAVE_DATA,
    string ACTIVE,
    string TRX_DATE,
    string TRX_USER_KEY,
    int TRX_USER_SERIAL_KEY,
    string? CLASS);
