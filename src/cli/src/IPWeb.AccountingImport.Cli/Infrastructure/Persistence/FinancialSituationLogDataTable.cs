using System.Data;

namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public static class FinancialSituationLogDataTable
{
    public const string TableName = "dbo.ACCOUNTING_FINANCIAL_SITUATION_LOG";

    public static DataTable Create(IEnumerable<FinancialSituationLogDataModel> rows)
    {
        var table = CreateSchema();
        foreach (var row in rows)
        {
            table.Rows.Add(
                row.RPT_SEQ,
                row.FINANCIAL_SITUATION_KEY,
                row.FINANCIAL_SITUATION_SERIAL_KEY,
                row.YEAR,
                row.DATA_SOURCE,
                row.UNIVERSITY_KEY,
                row.AUDIT_RANGE ?? (object)DBNull.Value,
                row.SITUATION,
                row.FACTOR ?? (object)DBNull.Value,
                row.COUNT,
                row.RESULT ?? (object)DBNull.Value,
                row.COMMENT ?? (object)DBNull.Value,
                row.HAVE_DATA,
                row.ACTIVE,
                row.TRX_DATE,
                row.TRX_USER_KEY,
                row.TRX_USER_SERIAL_KEY,
                row.LOG_DATE);
        }

        return table;
    }

    private static DataTable CreateSchema()
    {
        var table = new DataTable(TableName);
        table.Columns.Add("RPT_SEQ", typeof(int));
        table.Columns.Add("FINANCIAL_SITUATION_KEY", typeof(string));
        table.Columns.Add("FINANCIAL_SITUATION_SERIAL_KEY", typeof(int));
        table.Columns.Add("YEAR", typeof(int));
        table.Columns.Add("DATA_SOURCE", typeof(string));
        table.Columns.Add("UNIVERSITY_KEY", typeof(string));
        table.Columns.Add("AUDIT_RANGE", typeof(string));
        table.Columns.Add("SITUATION", typeof(string));
        table.Columns.Add("FACTOR", typeof(string));
        table.Columns.Add("COUNT", typeof(int));
        table.Columns.Add("RESULT", typeof(string));
        table.Columns.Add("COMMENT", typeof(string));
        table.Columns.Add("HAVE_DATA", typeof(string));
        table.Columns.Add("ACTIVE", typeof(string));
        table.Columns.Add("TRX_DATE", typeof(string));
        table.Columns.Add("TRX_USER_KEY", typeof(string));
        table.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
        table.Columns.Add("LOG_DATE", typeof(string));
        foreach (DataColumn column in table.Columns)
            column.AllowDBNull = column.ColumnName is "FACTOR" or "RESULT" or "COMMENT";
        table.Columns["FINANCIAL_SITUATION_KEY"]!.MaxLength = 12;
        table.Columns["DATA_SOURCE"]!.MaxLength = 12;
        table.Columns["UNIVERSITY_KEY"]!.MaxLength = 12;
        table.Columns["AUDIT_RANGE"]!.MaxLength = 20;
        table.Columns["SITUATION"]!.MaxLength = 40;
        table.Columns["FACTOR"]!.MaxLength = 400;
        table.Columns["RESULT"]!.MaxLength = 400;
        table.Columns["COMMENT"]!.MaxLength = 400;
        table.Columns["HAVE_DATA"]!.MaxLength = 1;
        table.Columns["ACTIVE"]!.MaxLength = 1;
        table.Columns["TRX_DATE"]!.MaxLength = 19;
        table.Columns["TRX_USER_KEY"]!.MaxLength = 12;
        table.Columns["LOG_DATE"]!.MaxLength = 19;
        return table;
    }
}
