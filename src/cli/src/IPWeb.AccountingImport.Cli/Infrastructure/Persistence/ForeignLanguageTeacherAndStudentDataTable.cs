using System.Data;
namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public static class ForeignLanguageTeacherAndStudentDataTable
{
    public const string TableName = "dbo.SIRD_SCHOOL_ESTABLISH_FOREIGHN_LANGUAGE_ONLY_PROGRAM_TEACHING_STASTIC";
    public static DataTable Create(IEnumerable<ForeignLanguageTeacherAndStudentDataModel> rows)
    {
        var table = new DataTable(TableName);
        Add("RPT_SEQ", typeof(int), 4);
        Add("DATA_SOURCE", typeof(string), 12);
        Add("RPT_MST_KEY", typeof(string), 12);
        Add("UNIVERSITY_KEY", typeof(string), 12);
        Add("TEACHING_UNIT_CHINESE_NAME", typeof(string), 300);
        Add("ISCED_ID", typeof(string), 50);
        Add("EDU_SYSTEM_ID", typeof(string), 12);
        Add("TEACHING_LANGUAGE", typeof(string), 100);
        Add("DOMESTIC_STUDENT_MALE_COUNT", typeof(int), 4);
        Add("DOMESTIC_STUDENT_FEMALE_COUNT", typeof(int), 4);
        Add("FOREIGN_STUDENT_MALE_COUNT", typeof(int), 4);
        Add("FOREIGN_STUDENT_FEMALE_COUNT", typeof(int), 4);
        Add("FULL_TIME_TEACHER", typeof(int), 4);
        Add("PART_TIME_TEACHER", typeof(int), 4);
        Add("HAVE_DATA", typeof(string), 1);
        Add("ACTIVE", typeof(string), 1);
        Add("TRX_DATE", typeof(DateTime), 8);
        Add("TRX_USER_KEY", typeof(string), 12);
        Add("TRX_USER_SERIAL_KEY", typeof(int), 4);
        foreach (var r in rows) table.Rows.Add(r.RPT_SEQ, r.DATA_SOURCE, r.RPT_MST_KEY, r.UNIVERSITY_KEY, r.TEACHING_UNIT_CHINESE_NAME, r.ISCED_ID, r.EDU_SYSTEM_ID, r.TEACHING_LANGUAGE, r.DOMESTIC_STUDENT_MALE_COUNT, r.DOMESTIC_STUDENT_FEMALE_COUNT, r.FOREIGN_STUDENT_MALE_COUNT, r.FOREIGN_STUDENT_FEMALE_COUNT, r.FULL_TIME_TEACHER, r.PART_TIME_TEACHER, r.HAVE_DATA, r.ACTIVE, r.TRX_DATE, r.TRX_USER_KEY, r.TRX_USER_SERIAL_KEY);
        return table;
        void Add(string name, Type type, int length) { var col = table.Columns.Add(name, type); col.AllowDBNull = false; if (type == typeof(string)) col.MaxLength = length; }
    }
}
