namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public sealed record SirdCollegeGrandPeopleStatisticsAndDegreeInfoDataModel(
    int RPT_SEQ,
    int ACADEMIC_YEAR,
    string UNIVERSITY_KEY,
    string COLLEGE_NAME,
    string ISCED_ID,
    string DEPARTMENT_NAME,
    string EDU_SYSTEM_ID,
    string DEPARTMENT_GROUP,
    string? DEGREE_CHINESE_NAME,
    string? DEGREE_ENGLISH_NAME,
    string DEGREE_ENGLISH_SHORT_NAME,
    int GRADUATION_MALE_COUNT,
    int GRADUATION_FEMALE_COUNT,
    string HAVE_DATA,
    string ACTIVE,
    string TRX_DATE,
    string TRX_USER_KEY,
    int TRX_USER_SERIAL_KEY,
    string DATA_SOURCE);
