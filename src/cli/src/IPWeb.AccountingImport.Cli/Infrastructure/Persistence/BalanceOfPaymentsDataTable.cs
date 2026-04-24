using System.Data;

namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public static class BalanceOfPaymentsDataTable
{
    public const string TableName = "dbo.ACCOUNTING_BALANCE_OF_PAYMENTS";

    public static DataTable Create(IEnumerable<BalanceOfPaymentsDataModel> rows)
    {
        var table = CreateSchema();
        foreach (var row in rows)
        {
            table.Rows.Add(
                row.RPT_SEQ,
                row.BALANCE_PAYMENTS_KEY,
                row.BALANCE_PAYMENTS_SERIAL_KEY,
                row.YEAR,
                row.DATA_SOURCE,
                row.UNIVERSITY_KEY,
                row.INCOME,
                row.EXPENDITURE,
                row.SURPLUS_OR_DEFICIT,
                row.HAVE_DATA,
                row.ACTIVE,
                row.TRX_DATE,
                row.TRX_USER_KEY,
                row.TRX_USER_SERIAL_KEY,
                row.ACCUMULATED_PROFIT_AND_LOSS);
        }

        return table;
    }

    private static DataTable CreateSchema()
    {
        var table = new DataTable(TableName);
        table.Columns.Add("RPT_SEQ", typeof(int));
        table.Columns.Add("BALANCE_PAYMENTS_KEY", typeof(string));
        table.Columns.Add("BALANCE_PAYMENTS_SERIAL_KEY", typeof(int));
        table.Columns.Add("YEAR", typeof(int));
        table.Columns.Add("DATA_SOURCE", typeof(string));
        table.Columns.Add("UNIVERSITY_KEY", typeof(string));
        table.Columns.Add("INCOME", typeof(decimal));
        table.Columns.Add("EXPENDITURE", typeof(decimal));
        table.Columns.Add("SURPLUS_OR_DEFICIT", typeof(decimal));
        table.Columns.Add("HAVE_DATA", typeof(string));
        table.Columns.Add("ACTIVE", typeof(string));
        table.Columns.Add("TRX_DATE", typeof(DateTime));
        table.Columns.Add("TRX_USER_KEY", typeof(string));
        table.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
        table.Columns.Add("ACCUMULATED_PROFIT_AND_LOSS", typeof(decimal));
        return table;
    }
}
