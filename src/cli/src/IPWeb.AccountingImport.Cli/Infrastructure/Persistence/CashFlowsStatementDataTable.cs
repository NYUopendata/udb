using System.Data;

namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public static class CashFlowsStatementDataTable
{
    public const string TableName = "dbo.ACCOUNTING_CASH_FLOWS_STATEMENT";

    public static DataTable Create(IEnumerable<CashFlowsStatementDataModel> rows)
    {
        var table = CreateSchema();
        foreach (var row in rows)
        {
            table.Rows.Add(
                row.RPT_SEQ,
                row.CASH_FLOWS_KEY,
                row.CASH_FLOWS_SERIAL_KEY,
                row.YEAR,
                row.YEAR_TYPE,
                row.DATA_SOURCE,
                row.UNIVERSITY_KEY,
                row.AVAILABLE_FUNDS,
                row.BUSINESS,
                row.INVESTMENT,
                row.FINANCING,
                row.REMITTANCE_SPREAD,
                row.TOTAL,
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
        table.Columns.Add("CASH_FLOWS_KEY", typeof(string));
        table.Columns.Add("CASH_FLOWS_SERIAL_KEY", typeof(int));
        table.Columns.Add("YEAR", typeof(int));
        table.Columns.Add("YEAR_TYPE", typeof(string));
        table.Columns.Add("DATA_SOURCE", typeof(string));
        table.Columns.Add("UNIVERSITY_KEY", typeof(string));
        table.Columns.Add("AVAILABLE_FUNDS", typeof(decimal));
        table.Columns.Add("BUSINESS", typeof(decimal));
        table.Columns.Add("INVESTMENT", typeof(decimal));
        table.Columns.Add("FINANCING", typeof(decimal));
        table.Columns.Add("REMITTANCE_SPREAD", typeof(decimal));
        table.Columns.Add("TOTAL", typeof(decimal));
        table.Columns.Add("HAVE_DATA", typeof(string));
        table.Columns.Add("ACTIVE", typeof(string));
        table.Columns.Add("TRX_DATE", typeof(string));
        table.Columns.Add("TRX_USER_KEY", typeof(string));
        table.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
        return table;
    }
}
