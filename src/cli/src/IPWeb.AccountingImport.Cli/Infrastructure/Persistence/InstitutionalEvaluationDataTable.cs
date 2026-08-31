using System.Data;

namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public static class InstitutionalEvaluationDataTable
{
    public const string TableName = "dbo.sird_institutional_evaluation";

    public static DataTable Create(IEnumerable<InstitutionalEvaluationDataModel> rows)
    {
        var table = new DataTable(TableName);
        // Production uses a case-sensitive collation; SqlBulkCopy mappings must match its physical names.
        table.Columns.Add("rpt_seq", typeof(int));
        table.Columns.Add("institutional_evaluation_key", typeof(string));
        table.Columns.Add("version", typeof(int));
        table.Columns.Add("cycle_start", typeof(int));
        table.Columns.Add("cycle_end", typeof(int));
        table.Columns.Add("cycle_seq", typeof(int));
        table.Columns.Add("data_source", typeof(string));
        table.Columns.Add("university_key", typeof(string));
        table.Columns.Add("category", typeof(string));
        table.Columns.Add("value", typeof(string));
        table.Columns.Add("have_data", typeof(string));
        table.Columns.Add("active", typeof(string));
        table.Columns.Add("trx_date", typeof(string));
        table.Columns.Add("trx_user_key", typeof(string));
        table.Columns.Add("trx_user_serial_key", typeof(int));
        table.Columns.Add("name", typeof(string));
        foreach (var row in rows)
        {
            table.Rows.Add(row.RPT_SEQ, row.INSTITUTIONAL_EVALUATION_KEY, row.VERSION, row.CYCLE_START,
                row.CYCLE_END, row.CYCLE_SEQ, row.DATA_SOURCE, row.UNIVERSITY_KEY, row.CATEGORY, row.VALUE,
                row.HAVE_DATA, row.ACTIVE, row.TRX_DATE, row.TRX_USER_KEY, row.TRX_USER_SERIAL_KEY, row.NAME);
        }
        return table;
    }
}
