using System.Data;
namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public static class SirdOpenDataWebsiteListDataTable
{
    public const string TableName = "dbo.SIRD_OPENDATA_WEBSITE_LIST";
    public static DataTable Create(IEnumerable<SirdOpenDataWebsiteListDataModel> rows)
    {
        var table = new DataTable(TableName);
        Add("RPT_SEQ", typeof(int), 4, false);
        Add("OPENDATA_WEBSITE_KEY", typeof(string), 12, false);
        Add("OPENDATA_WEBSITE_SERIAL_KEY", typeof(int), 4, false);
        Add("YEAR", typeof(int), 4, false);
        Add("DATA_SOURCE", typeof(string), 12, false);
        Add("UNIVERSITY_KEY", typeof(string), 12, false);
        Add("CATEGORY", typeof(string), 25, false);
        Add("WEB_ADDRESS", typeof(string), 250, false);
        Add("HAVE_DATA", typeof(string), 1, false);
        Add("ACTIVE", typeof(string), 1, false);
        Add("TRX_DATE", typeof(string), 19, false);
        Add("TRX_USER_KEY", typeof(string), 12, false);
        Add("TRX_USER_SERIAL_KEY", typeof(int), 4, false);
        foreach (var r in rows) table.Rows.Add(r.RPT_SEQ, r.OPENDATA_WEBSITE_KEY, r.OPENDATA_WEBSITE_SERIAL_KEY, r.YEAR, r.DATA_SOURCE, r.UNIVERSITY_KEY, r.CATEGORY, r.WEB_ADDRESS, r.HAVE_DATA, r.ACTIVE, r.TRX_DATE, r.TRX_USER_KEY, r.TRX_USER_SERIAL_KEY);
        return table;
        void Add(string name, Type type, int length, bool nullable) { var c = table.Columns.Add(name, type); c.AllowDBNull = nullable; if (type == typeof(string)) c.MaxLength = length; }
    }
}
