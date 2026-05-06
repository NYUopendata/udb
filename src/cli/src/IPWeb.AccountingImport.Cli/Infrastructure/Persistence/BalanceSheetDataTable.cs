using System.Data;

namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public static class BalanceSheetDataTable
{
    public const string TableName = "dbo.ACCOUNTING_BALANCE_SHEET";

    public static DataTable Create(IEnumerable<BalanceSheetDataModel> rows)
    {
        var table = CreateSchema();
        foreach (var row in rows)
        {
            table.Rows.Add(
                row.RPT_SEQ,
                row.BALANCE_SHEET_KEY,
                row.BALANCE_SHEET_SERIAL_KEY,
                row.YEAR,
                row.YEAR_TYPE,
                row.DATA_SOURCE,
                row.UNIVERSITY_KEY,
                row.LIABILITIES,
                row.ASSETS,
                row.BALANCE_PERCENT,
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
        table.Columns.Add("BALANCE_SHEET_KEY", typeof(string));
        table.Columns.Add("BALANCE_SHEET_SERIAL_KEY", typeof(int));
        table.Columns.Add("YEAR", typeof(int));
        table.Columns.Add("YEAR_TYPE", typeof(string));
        table.Columns.Add("DATA_SOURCE", typeof(string));
        table.Columns.Add("UNIVERSITY_KEY", typeof(string));
        table.Columns.Add("LIABILITIES", typeof(decimal));
        table.Columns.Add("ASSETS", typeof(decimal));
        table.Columns.Add("BALANCE_PERCENT", typeof(decimal));
        table.Columns.Add("HAVE_DATA", typeof(string));
        table.Columns.Add("ACTIVE", typeof(string));
        table.Columns.Add("TRX_DATE", typeof(string));
        table.Columns.Add("TRX_USER_KEY", typeof(string));
        table.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
        return table;
    }
}
