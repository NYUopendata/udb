namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public sealed record SirdStudySituationStatisticsDataModel(
    int RPT_SEQ,
    string STUDY_SITUATION_KEY,
    int STUDY_SITUATION_SERIAL_KEY,
    string RPT_MST_KEY,
    string DATA_SOURCE,
    string UNIVERSITY_KEY,
    string ISCED_ID,
    string EXTERNAL_DEPARTMENT_ID,
    string DEPARTMENT_ID,
    string DEPARTMENT_NAME,
    string SYSTEM_ID,
    string STUDEY_KIND,
    string GENDER,
    int? COUNT,
    string HAVE_DATA,
    string ACTIVE,
    string TRX_DATE,
    string TRX_USER_KEY,
    int TRX_USER_SERIAL_KEY);
