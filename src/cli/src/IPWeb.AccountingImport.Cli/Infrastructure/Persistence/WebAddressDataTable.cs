using System.Data;

namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public static class WebAddressDataTable
{
    public const string TableName = "dbo.ACCOUNTING_WEB_ADDRESS";

    public static DataTable Create(IEnumerable<WebAddressDataModel> rows)
    {
        var table = CreateSchema();
        foreach (var row in rows)
        {
            table.Rows.Add(
                row.RPT_SEQ,
                row.WEB_ADDRESS_KEY,
                row.WEB_ADDRESS_SERIAL_KEY,
                row.YEAR.HasValue ? row.YEAR.Value : DBNull.Value,
                row.DATA_SOURCE,
                row.UNIVERSITY_KEY,
                row.WEB_ADDRESS,
                row.HAVE_DATA,
                row.ACTIVE,
                row.TRX_DATE,
                row.TRX_USER_KEY,
                row.TRX_USER_SERIAL_KEY);
        }

        return table;
    }

    private static DataTable CreateSchema()
    {
        var table = new DataTable(TableName);
        table.Columns.Add("RPT_SEQ", typeof(int));
        table.Columns.Add("WEB_ADDRESS_KEY", typeof(string));
        table.Columns.Add("WEB_ADDRESS_SERIAL_KEY", typeof(int));
        table.Columns.Add("YEAR", typeof(int));
        table.Columns.Add("DATA_SOURCE", typeof(string));
        table.Columns.Add("UNIVERSITY_KEY", typeof(string));
        table.Columns.Add("WEB_ADDRESS", typeof(string));
        table.Columns.Add("HAVE_DATA", typeof(string));
        table.Columns.Add("ACTIVE", typeof(string));
        table.Columns.Add("TRX_DATE", typeof(DateTime));
        table.Columns.Add("TRX_USER_KEY", typeof(string));
        table.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
        return table;
    }
}
