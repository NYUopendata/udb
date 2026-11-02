namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public sealed record ForeignLanguageTeacherAndStudentDataModel(int RPT_SEQ, string DATA_SOURCE, string RPT_MST_KEY, string UNIVERSITY_KEY, string TEACHING_UNIT_CHINESE_NAME, string ISCED_ID, string EDU_SYSTEM_ID, string TEACHING_LANGUAGE, int DOMESTIC_STUDENT_MALE_COUNT, int DOMESTIC_STUDENT_FEMALE_COUNT, int FOREIGN_STUDENT_MALE_COUNT, int FOREIGN_STUDENT_FEMALE_COUNT, int FULL_TIME_TEACHER, int PART_TIME_TEACHER, string HAVE_DATA, string ACTIVE, DateTime TRX_DATE, string TRX_USER_KEY, int TRX_USER_SERIAL_KEY);
