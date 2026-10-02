namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public sealed record SirdParticipationStatisticsDataModel(
    int RPT_SEQ,
    string STUDENT_PARTICIPATE_KEY,
    int STUDENT_PARTICIPATE_SERIAL_KEY,
    string RPT_MST_KEY,
    string DATA_SOURCE,
    string UNIVERSITY_KEY,
    string? ISCED_ID,
    string DEPARTMENT_NAME,
    string SYSTEM_ID,
    string IN_SCHOOL,
    string ITEM,
    string AREA,
    string ARTICLES,
    int COUNT,
    string HAVE_DATA,
    string ACTIVE,
    string TRX_DATE,
    string TRX_USER_KEY,
    int TRX_USER_SERIAL_KEY);
