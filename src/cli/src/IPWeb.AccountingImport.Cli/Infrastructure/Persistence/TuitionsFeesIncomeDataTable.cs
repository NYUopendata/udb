using System.Data;

namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public static class TuitionsFeesIncomeDataTable
{
    public const string TableName = "dbo.ACCOUNTING_TUITIONS_FEES_INCOME";

    public static DataTable Create(IEnumerable<TuitionsFeesIncomeDataModel> rows)
    {
        var table = CreateSchema();
        foreach (var row in rows)
        {
            table.Rows.Add(
                row.RPT_SEQ,
                row.INCOME_KEY,
                row.INCOME_SERIAL_KEY,
                row.YEAR,
                row.YEAR_TYPE,
                row.DATA_SOURCE,
                row.UNIVERSITY_KEY,
                row.TUITION_INCOME,
                row.TOTAL_INCOME,
                row.INCOME_PERCENT,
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
        table.Columns.Add("INCOME_KEY", typeof(string));
        table.Columns.Add("INCOME_SERIAL_KEY", typeof(int));
        table.Columns.Add("YEAR", typeof(int));
        table.Columns.Add("YEAR_TYPE", typeof(string));
        table.Columns.Add("DATA_SOURCE", typeof(string));
        table.Columns.Add("UNIVERSITY_KEY", typeof(string));
        table.Columns.Add("TUITION_INCOME", typeof(decimal));
        table.Columns.Add("TOTAL_INCOME", typeof(decimal));
        table.Columns.Add("INCOME_PERCENT", typeof(decimal));
        table.Columns.Add("HAVE_DATA", typeof(string));
        table.Columns.Add("ACTIVE", typeof(string));
        table.Columns.Add("TRX_DATE", typeof(string));
        table.Columns.Add("TRX_USER_KEY", typeof(string));
        table.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
        return table;
    }
}
