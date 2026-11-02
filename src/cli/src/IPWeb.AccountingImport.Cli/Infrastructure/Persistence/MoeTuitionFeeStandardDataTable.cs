using System.Data;

namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
public static class MoeTuitionFeeStandardDataTable
{
    public const string TableName = "dbo.MOE_TUITION_FEE_STANDARD";
    public static DataTable Create(IEnumerable<MoeTuitionFeeStandardDataModel> rows)
    {
        var table = new DataTable(TableName);
        Add("RPT_SEQ", typeof(int));
        Add("TUITION_FEE_STANDARD_KEY", typeof(string), 12);
        Add("TUITION_FEE_STANDARD_SERIAL_KEY", typeof(int));
        Add("YEAR", typeof(int));
        Add("DATA_SOURCE", typeof(string), 12);
        Add("UNIVERSITY_KEY", typeof(string), 12);
        Add("CLASSIFICATION", typeof(string), 50);
        Add("FEE", typeof(string), 50, true);
        Add("HAVE_DATA", typeof(string), 1);
        Add("ACTIVE", typeof(string), 1);
        Add("TRX_DATE", typeof(string), 19);
        Add("TRX_USER_KEY", typeof(string), 12);
        Add("TRX_USER_SERIAL_KEY", typeof(int));
        foreach (var r in rows)
            table.Rows.Add(r.RPT_SEQ, r.TUITION_FEE_STANDARD_KEY, r.TUITION_FEE_STANDARD_SERIAL_KEY, r.YEAR, r.DATA_SOURCE, r.UNIVERSITY_KEY, r.CLASSIFICATION, (object? )r.FEE ?? DBNull.Value, r.HAVE_DATA, r.ACTIVE, r.TRX_DATE, r.TRX_USER_KEY, r.TRX_USER_SERIAL_KEY);
        return table;
        void Add(string name, Type type, int length = -1, bool nullable = false)
        {
            var column = table.Columns.Add(name, type);
            column.AllowDBNull = nullable;
            if (type == typeof(string))
                column.MaxLength = length;
        }
    }
}
