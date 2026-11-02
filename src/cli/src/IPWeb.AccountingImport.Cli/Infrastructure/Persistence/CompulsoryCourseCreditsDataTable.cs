using System.Data;
namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public static class CompulsoryCourseCreditsDataTable
{
    public const string TableName = "dbo.SIRD_COMPULSORY_COURSE_CREDITS";
    public static DataTable Create(IEnumerable<CompulsoryCourseCreditsDataModel> rows)
    {
        var table = new DataTable(TableName);
        Add("RPT_SEQ", typeof(int));
        Add("COURSE_CREDITS_KEY", typeof(string), 12, false);
        Add("COURSE_CREDITS_SERIAL_KEY", typeof(int));
        Add("RPT_MST_KEY", typeof(string), 12, false);
        Add("DATA_SOURCE", typeof(string), 12, false);
        Add("UNIVERSITY_KEY", typeof(string), 12, false);
        Add("COLLAGE_NAME", typeof(string), 50, false);
        Add("ISCED_ID", typeof(string), 12, true);
        Add("DEPARTMENT_ID", typeof(string), 12, true);
        Add("DEPARTMENT_NAME", typeof(string), 100, false);
        Add("SYSTEM_ID", typeof(string), 12, false);
        Add("COMPULSORY_CREDITS", typeof(decimal));
        Add("ELECTIVE_CREDITS", typeof(decimal));
        Add("HAVE_DATA", typeof(string), 1, false);
        Add("ACTIVE", typeof(string), 1, false);
        Add("TRX_DATE", typeof(string), 19, false);
        Add("TRX_USER_KEY", typeof(string), 12, false);
        Add("TRX_USER_SERIAL_KEY", typeof(int));
        foreach (var r in rows)
            table.Rows.Add(r.RPT_SEQ, r.COURSE_CREDITS_KEY, r.COURSE_CREDITS_SERIAL_KEY, r.RPT_MST_KEY, r.DATA_SOURCE, r.UNIVERSITY_KEY, (object?)r.COLLAGE_NAME ?? DBNull.Value, (object?)r.ISCED_ID ?? DBNull.Value, (object?)r.DEPARTMENT_ID ?? DBNull.Value, r.DEPARTMENT_NAME, (object?)r.SYSTEM_ID ?? DBNull.Value, r.COMPULSORY_CREDITS, r.ELECTIVE_CREDITS, r.HAVE_DATA, r.ACTIVE, r.TRX_DATE, r.TRX_USER_KEY, r.TRX_USER_SERIAL_KEY);
        return table;
        void Add(string name, Type type, int length = -1, bool nullable = false)
        {
            var column = table.Columns.Add(name, type);
            column.AllowDBNull = nullable;
            if (type == typeof(string)) column.MaxLength = length;
        }
    }
}
