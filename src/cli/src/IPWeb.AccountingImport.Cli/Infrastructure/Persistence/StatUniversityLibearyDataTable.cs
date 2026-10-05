using System.Data;

namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
public static class StatUniversityLibearyDataTable
{
    public const string TableName = "dbo.STAT_UNIVERSITY_LIBEARY";
    public static DataTable Create(IEnumerable<StatUniversityLibearyDataModel> rows)
    {
        var table = new DataTable(TableName);
        Add("RPT_SEQ", typeof(int), 4, false);
        Add("UNIVERSITY_LIBEARY_KEY", typeof(string), 12, false);
        Add("UNIVERSITY_LIBEARY_SERIAL_KEY", typeof(int), 4, false);
        Add("YEAR", typeof(int), 4, false);
        Add("DATA_SOURCE", typeof(string), 12, false);
        Add("UNIVERSITY_KEY", typeof(string), 12, false);
        Add("MIDEA", typeof(string), 100, true);
        Add("COUNT", typeof(int), 4, true);
        Add("HAVE_DATA", typeof(string), 1, false);
        Add("ACTIVE", typeof(string), 1, false);
        Add("TRX_DATE", typeof(string), 19, false);
        Add("TRX_USER_KEY", typeof(string), 12, false);
        Add("TRX_USER_SERIAL_KEY", typeof(int), 4, false);
        foreach (var r in rows)
            table.Rows.Add(r.RPT_SEQ, r.UNIVERSITY_LIBEARY_KEY, r.UNIVERSITY_LIBEARY_SERIAL_KEY, r.YEAR, r.DATA_SOURCE, r.UNIVERSITY_KEY, r.MIDEA, r.COUNT, r.HAVE_DATA, r.ACTIVE, r.TRX_DATE, r.TRX_USER_KEY, r.TRX_USER_SERIAL_KEY);
        return table;
        void Add(string name, Type type, int length, bool nullable)
        {
            var c = table.Columns.Add(name, type);
            c.AllowDBNull = nullable;
            if (type == typeof(string))
                c.MaxLength = length;
        }
    }
}
