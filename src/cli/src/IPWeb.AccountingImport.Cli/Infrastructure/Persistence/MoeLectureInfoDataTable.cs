using System.Data;

namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
public static class MoeLectureInfoDataTable
{
    public const string TableName = "dbo.MOE_LECTURE_INFO";
    public static DataTable Create(IEnumerable<MoeLectureInfoDataModel> rows)
    {
        var table = new DataTable(TableName);
        Add("RPT_SEQ", typeof(int), 4);
        Add("LECTURE_INFO_KEY", typeof(string), 12);
        Add("LECTURE_INFO_SERIAL_KEY", typeof(int), 4);
        Add("RPT_MST_KEY", typeof(string), 12);
        Add("DATA_SOURCE", typeof(string), 12);
        Add("UNIVERSITY_KEY", typeof(string), 12);
        Add("SYSTEM_ID", typeof(string), 12);
        Add("SUBJECT_TYPE", typeof(string), 50);
        Add("COURSE_TYPE", typeof(string), 12);
        Add("EACH_SEMESTER_COUNT", typeof(int), 4);
        Add("BETWEEN_100_AND_199_COUNT", typeof(int), 4);
        Add("OVER_200_COUNT", typeof(int), 4);
        Add("HAVE_DATA", typeof(string), 1);
        Add("ACTIVE", typeof(string), 1);
        Add("TRX_DATE", typeof(string), 19);
        Add("TRX_USER_KEY", typeof(string), 12);
        Add("TRX_USER_SERIAL_KEY", typeof(int), 4);
        foreach (var r in rows)
            table.Rows.Add(r.RPT_SEQ, r.LECTURE_INFO_KEY, r.LECTURE_INFO_SERIAL_KEY, r.RPT_MST_KEY, r.DATA_SOURCE, r.UNIVERSITY_KEY, r.SYSTEM_ID, r.SUBJECT_TYPE, r.COURSE_TYPE, r.EACH_SEMESTER_COUNT, r.BETWEEN_100_AND_199_COUNT, r.OVER_200_COUNT, r.HAVE_DATA, r.ACTIVE, r.TRX_DATE, r.TRX_USER_KEY, r.TRX_USER_SERIAL_KEY);
        return table;
        void Add(string name, Type type, int length)
        {
            var c = table.Columns.Add(name, type);
            c.AllowDBNull = false;
            if (type == typeof(string))
                c.MaxLength = length;
        }
    }
}
