using System.Data;

namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public static class MoeTuitionAndMiscellaneousFeesExemptionDataTable
{
    public const string TableName = "dbo.MOE_TUITION_AND_MISCELLANEOUS_FEES_EXEMPTION";
    public static DataTable Create(IEnumerable<MoeTuitionAndMiscellaneousFeesExemptionDataModel> rows)
    {
        var table = new DataTable(TableName);
        Add("RPT_SEQ", typeof(int), 4, false);
        Add("FEES_EXEMPTION_KEY", typeof(string), 12, false);
        Add("FEES_EXEMPTION_SERIAL_KEY", typeof(int), 4, false);
        Add("RPT_MST_KEY", typeof(string), 12, false);
        Add("DATA_SOURCE", typeof(string), 12, false);
        Add("UNIVERSITY_KEY", typeof(string), 12, false);
        Add("KIND", typeof(string), 50, false);
        Add("COUNT", typeof(int), 4, true);
        Add("HAVE_DATA", typeof(string), 1, false);
        Add("ACTIVE", typeof(string), 1, false);
        Add("TRX_DATE", typeof(string), 19, false);
        Add("TRX_USER_KEY", typeof(string), 12, false);
        Add("TRX_USER_SERIAL_KEY", typeof(int), 4, false);
        foreach (var r in rows)
            table.Rows.Add(r.RPT_SEQ, r.FEES_EXEMPTION_KEY, r.FEES_EXEMPTION_SERIAL_KEY, r.RPT_MST_KEY, r.DATA_SOURCE, r.UNIVERSITY_KEY, r.KIND, (object?)r.COUNT ?? DBNull.Value, r.HAVE_DATA, r.ACTIVE, r.TRX_DATE, r.TRX_USER_KEY, r.TRX_USER_SERIAL_KEY);
        return table;
        void Add(string name, Type type, int length, bool nullable)
        {
            var c = table.Columns.Add(name, type);
            c.AllowDBNull = nullable;
            if (type == typeof(string))
                c.MaxLength = length;
        }
    }
}
