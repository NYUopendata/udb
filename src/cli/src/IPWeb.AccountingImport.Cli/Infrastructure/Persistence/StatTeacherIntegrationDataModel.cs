namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public sealed record StatTeacherIntegrationDataModel(int RPT_SEQ, string STAT_TEACHER_KEY, int STAT_TEACHER_SERIAL_KEY, string? RPT_MST_KEY, string DATA_SOURCE, string? UNIVERSITY_KEY, string DEPARTMENT_ID, string DEPARTMENT_NAME, string NATION_ID, string OFFICIAL_POST, int AGE, string REGULAR, string EDUCATION, string TEACHER_KIND, string CONTRACT_RANK, string GENDER, int COUNT, string HAVE_DATA, string ACTIVE, string TRX_DATE, string TRX_USER_KEY, int TRX_USER_SERIAL_KEY);
