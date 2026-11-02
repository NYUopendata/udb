using System.Data;
namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public static class SirdAssistancesForStudentDataTable
{
    public const string TableName = "dbo.SIRD_ASSISTANCES_FOR_STUDENT";
    public static DataTable Create(IEnumerable<SirdAssistancesForStudentDataModel> rows)
    {
        var table = CreateSchema();
        foreach (var row in rows) table.Rows.Add(
                row.RPT_SEQ,
                row.ASSISTANCES_KEY,
                row.ASSISTANCES_SERIAL_KEY,
                row.DATA_SOURCE,
                row.RPT_MST_KEY,
                row.UNIVERSITY_KEY,
                (object?)row.MEASURES_KIND ?? DBNull.Value,
                (object?)row.GENDER ?? DBNull.Value,
                (object?)row.COUNT ?? DBNull.Value,
                (object?)row.MOE_DOLLAR ?? DBNull.Value,
                (object?)row.SCHOOL_DOLLAR ?? DBNull.Value,
                row.HAVE_DATA,
                row.ACTIVE,
                row.TRX_DATE,
                row.TRX_USER_KEY,
                row.TRX_USER_SERIAL_KEY);
        return table;
    }
    private static DataTable CreateSchema()
    {
        var table = new DataTable(TableName);
        var rpt_seq = table.Columns.Add("RPT_SEQ", typeof(int));
        rpt_seq.AllowDBNull = false;
        var assistances_key = table.Columns.Add("ASSISTANCES_KEY", typeof(string));
        assistances_key.AllowDBNull = false;
        assistances_key.MaxLength = 12;
        var assistances_serial_key = table.Columns.Add("ASSISTANCES_SERIAL_KEY", typeof(int));
        assistances_serial_key.AllowDBNull = false;
        var data_source = table.Columns.Add("DATA_SOURCE", typeof(string));
        data_source.AllowDBNull = false;
        data_source.MaxLength = 12;
        var rpt_mst_key = table.Columns.Add("RPT_MST_KEY", typeof(string));
        rpt_mst_key.AllowDBNull = false;
        rpt_mst_key.MaxLength = 12;
        var university_key = table.Columns.Add("UNIVERSITY_KEY", typeof(string));
        university_key.AllowDBNull = false;
        university_key.MaxLength = 12;
        var measures_kind = table.Columns.Add("MEASURES_KIND", typeof(string));
        measures_kind.AllowDBNull = true;
        measures_kind.MaxLength = 100;
        var gender = table.Columns.Add("GENDER", typeof(string));
        gender.AllowDBNull = true;
        gender.MaxLength = 40;
        var count = table.Columns.Add("COUNT", typeof(int));
        count.AllowDBNull = true;
        var moe_dollar = table.Columns.Add("MOE_DOLLAR", typeof(decimal));
        moe_dollar.AllowDBNull = true;
        var school_dollar = table.Columns.Add("SCHOOL_DOLLAR", typeof(decimal));
        school_dollar.AllowDBNull = true;
        var have_data = table.Columns.Add("HAVE_DATA", typeof(string));
        have_data.AllowDBNull = false;
        have_data.MaxLength = 1;
        var active = table.Columns.Add("ACTIVE", typeof(string));
        active.AllowDBNull = false;
        active.MaxLength = 1;
        var trx_date = table.Columns.Add("TRX_DATE", typeof(string));
        trx_date.AllowDBNull = false;
        trx_date.MaxLength = 19;
        var trx_user_key = table.Columns.Add("TRX_USER_KEY", typeof(string));
        trx_user_key.AllowDBNull = false;
        trx_user_key.MaxLength = 12;
        var trx_user_serial_key = table.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
        trx_user_serial_key.AllowDBNull = false;
        return table;
    }
}
