using System.Data;
namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public static class GraduateCreditStructureDataTable
{
    public const string TableName = "dbo.SIRD_GRADUATE_CREDIT_STRUCTURE";
    public static DataTable Create(IEnumerable<GraduateCreditStructureDataModel> rows)
    {
        var table = new DataTable(TableName);
        Add("RPT_SEQ", typeof(int));
        Add("CREDIT_STRUCTURE_KEY", typeof(string), 12, false);
        Add("CREDIT_STRUCTURE_SERIAL_KEY", typeof(int));
        Add("RPT_MST_KEY", typeof(string), 12, false);
        Add("DATA_SOURCE", typeof(string), 12, false);
        Add("UNIVERSITY_KEY", typeof(string), 12, false);
        Add("COLLAGE_NAME", typeof(string), 50, true);
        Add("ISCED_ID", typeof(string), 12, true);
        Add("DEPARTMENT_ID", typeof(string), 12, false);
        Add("DEPARTMENT_NAME", typeof(string), 100, false);
        Add("SYSTEM_ID", typeof(string), 12, false);
        Add("CLASS", typeof(string), 20, false);
        Add("SUBJECT_TYPE", typeof(string), 20, false);
        Add("CREDITS", typeof(decimal));
        Add("HAVE_DATA", typeof(string), 1, false);
        Add("ACTIVE", typeof(string), 1, false);
        Add("TRX_DATE", typeof(string), 19, false);
        Add("TRX_USER_KEY", typeof(string), 12, false);
        Add("TRX_USER_SERIAL_KEY", typeof(int));
        Add("AREA_ID", typeof(string), 12, false);
        foreach (var r in rows) table.Rows.Add(r.RPT_SEQ, r.CREDIT_STRUCTURE_KEY, r.CREDIT_STRUCTURE_SERIAL_KEY, (object?)r.YEAR ?? DBNull.Value, r.DATA_SOURCE, r.UNIVERSITY_KEY, (object?)r.COLLAGE_NAME ?? DBNull.Value, (object?)r.ISCED_ID ?? DBNull.Value, r.DEPARTMENT_ID, r.DEPARTMENT_NAME, (object?)r.SYSTEM_ID ?? DBNull.Value, r.CLASS, r.SUBJECT_TYPE, r.CREDITS, r.HAVE_DATA, r.ACTIVE, r.TRX_DATE, r.TRX_USER_KEY, r.TRX_USER_SERIAL_KEY, r.AREA_ID);
        return table;
        void Add(string name, Type type, int length = -1, bool nullable = false) { var c = table.Columns.Add(name, type); c.AllowDBNull = nullable; if (type == typeof(string)) c.MaxLength = length; }
    }
}
