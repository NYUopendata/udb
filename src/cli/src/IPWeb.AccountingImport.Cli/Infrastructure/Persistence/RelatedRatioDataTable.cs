using System.Data;

namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public static class RelatedRatioDataTable
{
    public const string TableName = "dbo.ACCOUNTING_RELATED_RATIO";

    public static DataTable Create(IEnumerable<RelatedRatioDataModel> rows)
    {
        var table = CreateSchema();
        foreach (var row in rows)
        {
            table.Rows.Add(
                row.RPT_SEQ,
                row.RELATED_RATIO_KEY,
                row.RELATED_RATIO_SERIAL_KEY,
                row.YEAR,
                row.DATA_SOURCE,
                row.UNIVERSITY_KEY,
                row.RATIO_TYPE,
                row.ACCOUNTING_PERCENT,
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
        table.Columns.Add("RELATED_RATIO_KEY", typeof(string));
        table.Columns.Add("RELATED_RATIO_SERIAL_KEY", typeof(int));
        table.Columns.Add("YEAR", typeof(int));
        table.Columns.Add("DATA_SOURCE", typeof(string));
        table.Columns.Add("UNIVERSITY_KEY", typeof(string));
        table.Columns.Add("RATIO_TYPE", typeof(string));
        table.Columns.Add("ACCOUNTING_PERCENT", typeof(decimal));
        table.Columns.Add("HAVE_DATA", typeof(string));
        table.Columns.Add("ACTIVE", typeof(string));
        table.Columns.Add("TRX_DATE", typeof(DateTime));
        table.Columns.Add("TRX_USER_KEY", typeof(string));
        table.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
        return table;
    }
}
