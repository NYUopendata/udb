using System.Data;

namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public sealed record SchoolFeesDataModel(int RPT_SEQ, string CHARGES_STANDARDS_KEY, int CHARGES_STANDARDS_SERIAL_KEY,
    string YEAR, string DATA_SOURCE, string UNIVERSITY_KEY, string ISCED_ID, string DEPARTMENT_NAME, string SYSTEM_ID,
    string SCHOOL_FEES, string MISCELLANEOUS_FEES, string? REMARK, string HAVE_DATA, string ACTIVE,
    string TRX_DATE, string TRX_USER_KEY, int TRX_USER_SERIAL_KEY);

public static class SchoolFeesDataTable
{
    public static DataTable Create(IEnumerable<SchoolFeesDataModel> rows)
    {
        var table = new DataTable("SIRD_SCHOOL_FEES_CHARGES_STANDARDS_STATISTICS");
        table.Columns.Add("RPT_SEQ", typeof(int)).AllowDBNull = false;
        Text("CHARGES_STANDARDS_KEY", 12);
        table.Columns.Add("CHARGES_STANDARDS_SERIAL_KEY", typeof(int)).AllowDBNull = false;
        Text("YEAR", 12); Text("DATA_SOURCE", 12); Text("UNIVERSITY_KEY", 12); Text("ISCED_ID", 12);
        Text("DEPARTMENT_NAME", 100); Text("SYSTEM_ID", 12); Text("SCHOOL_FEES", 100);
        Text("MISCELLANEOUS_FEES", 100); Text("REMARK", 450, true); Text("HAVE_DATA", 1); Text("ACTIVE", 1);
        Text("TRX_DATE", 19); Text("TRX_USER_KEY", 12);
        table.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int)).AllowDBNull = false;
        foreach (var r in rows) table.Rows.Add(r.RPT_SEQ, r.CHARGES_STANDARDS_KEY, r.CHARGES_STANDARDS_SERIAL_KEY,
            r.YEAR, r.DATA_SOURCE, r.UNIVERSITY_KEY, r.ISCED_ID, r.DEPARTMENT_NAME, r.SYSTEM_ID,
            r.SCHOOL_FEES, r.MISCELLANEOUS_FEES, (object?)r.REMARK ?? DBNull.Value, r.HAVE_DATA, r.ACTIVE,
            r.TRX_DATE, r.TRX_USER_KEY, r.TRX_USER_SERIAL_KEY);
        return table;

        void Text(string name, int max, bool nullable = false)
        {
            var column = table.Columns.Add(name, typeof(string)); column.MaxLength = max; column.AllowDBNull = nullable;
        }
    }
}
