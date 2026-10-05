using System.Data;
namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public static class SirdDirectorAndSupervisorListDataTable
{
    public const string TableName = "dbo.SIRD_DIRECTOR_AND_SUPERVISOR_LIST";
    public static DataTable Create(IEnumerable<SirdDirectorAndSupervisorListDataModel> rows)
    {
        var table = new DataTable(TableName);
        Add("RPT_SEQ", typeof(int), 4, false);
        Add("DIRECTOR_AND_SUPERVISOR_KEY", typeof(string), 12, false);
        Add("DIRECTOR_AND_SUPERVISOR_SERIAL_KEY", typeof(int), 4, false);
        Add("YEAR", typeof(string), 12, false);
        Add("DATA_SOURCE", typeof(string), 12, false);
        Add("UNIVERSITY_KEY", typeof(string), 12, false);
        Add("CORPORATE_NAME", typeof(string), 100, false);
        Add("STATUS", typeof(string), 30, false);
        Add("GENDER", typeof(string), 12, false);
        Add("NAME", typeof(string), 100, true);
        Add("PERIOD", typeof(string), 3, false);
        Add("BEGIN_DATE", typeof(string), 100, false);
        Add("END_DATE", typeof(string), 100, false);
        Add("HAVE_DATA", typeof(string), 1, false);
        Add("ACTIVE", typeof(string), 1, false);
        Add("TRX_DATE", typeof(string), 19, false);
        Add("TRX_USER_KEY", typeof(string), 12, false);
        Add("TRX_USER_SERIAL_KEY", typeof(int), 4, false);
        foreach (var r in rows) table.Rows.Add(r.RPT_SEQ, r.DIRECTOR_AND_SUPERVISOR_KEY, r.DIRECTOR_AND_SUPERVISOR_SERIAL_KEY, r.YEAR, r.DATA_SOURCE, r.UNIVERSITY_KEY, r.CORPORATE_NAME, r.STATUS, r.GENDER, (object?)r.NAME ?? DBNull.Value, r.PERIOD, r.BEGIN_DATE, r.END_DATE, r.HAVE_DATA, r.ACTIVE, r.TRX_DATE, r.TRX_USER_KEY, r.TRX_USER_SERIAL_KEY);
        return table;
        void Add(string name, Type type, int length, bool nullable) { var c = table.Columns.Add(name, type); c.AllowDBNull = nullable; if (type == typeof(string)) c.MaxLength = length; }
    }
}
