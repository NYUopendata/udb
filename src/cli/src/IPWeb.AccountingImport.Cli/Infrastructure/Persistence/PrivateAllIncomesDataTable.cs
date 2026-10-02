using System.Data;

namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public static class PrivateAllIncomesDataTable
{
    public const string TableName = "dbo.ACCOUNTING_PRIVATE_ALL_INCOMES";

    public static DataTable Create(IEnumerable<PrivateAllIncomesDataModel> rows)
    {
        var table = CreateSchema();
        foreach (var row in rows)
        {
            table.Rows.Add(
                row.RPT_SEQ,
                row.PRIVATE_ALL_INCOMES_KEY,
                row.PRIVATE_ALL_INCOMES_SERIAL_KEY,
                row.YEAR,
                row.YEAR_TYPE,
                row.DATA_SOURCE,
                row.UNIVERSITY_KEY,
                row.INCOMES_TYPE,
                row.NT,
                row.INCOMES_PERCENT,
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
        table.Columns.Add("PRIVATE_ALL_INCOMES_KEY", typeof(string));
        table.Columns.Add("PRIVATE_ALL_INCOMES_SERIAL_KEY", typeof(int));
        table.Columns.Add("YEAR", typeof(int));
        table.Columns.Add("YEAR_TYPE", typeof(string));
        table.Columns.Add("DATA_SOURCE", typeof(string));
        table.Columns.Add("UNIVERSITY_KEY", typeof(string));
        table.Columns.Add("INCOMES_TYPE", typeof(string));
        table.Columns.Add("NT", typeof(decimal));
        table.Columns.Add("INCOMES_PERCENT", typeof(decimal));
        table.Columns.Add("HAVE_DATA", typeof(string));
        table.Columns.Add("ACTIVE", typeof(string));
        table.Columns.Add("TRX_DATE", typeof(string));
        table.Columns.Add("TRX_USER_KEY", typeof(string));
        table.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
        foreach (DataColumn column in table.Columns)
            column.AllowDBNull = false;
        table.Columns["PRIVATE_ALL_INCOMES_KEY"]!.MaxLength = 12;
        table.Columns["YEAR_TYPE"]!.MaxLength = 12;
        table.Columns["DATA_SOURCE"]!.MaxLength = 12;
        table.Columns["UNIVERSITY_KEY"]!.MaxLength = 12;
        table.Columns["INCOMES_TYPE"]!.MaxLength = 12;
        table.Columns["HAVE_DATA"]!.MaxLength = 1;
        table.Columns["ACTIVE"]!.MaxLength = 1;
        table.Columns["TRX_DATE"]!.MaxLength = 19;
        table.Columns["TRX_USER_KEY"]!.MaxLength = 12;
        return table;
    }
}
