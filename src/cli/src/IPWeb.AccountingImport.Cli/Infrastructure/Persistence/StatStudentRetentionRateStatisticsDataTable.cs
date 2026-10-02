using System.Data;

namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public static class StatStudentRetentionRateStatisticsDataTable
{
    public const string TableName = "dbo.STAT_STUDENT_RETENTION_RATE_STATISTICS";

    public static DataTable Create(IEnumerable<StatStudentRetentionRateStatisticsDataModel> rows)
    {
        var table = CreateSchema();
        foreach (var row in rows)
        {
            table.Rows.Add(
                row.RPT_SEQ,
                row.STUDENT_RETENTION_RATE_KEY,
                row.STUDENT_RETENTION_RATE_SERIAL_KEY,
                row.RPT_MST_KEY,
                row.DATA_SOURCE,
                row.UNIVERSITY_KEY,
                row.DNS,
                row.LEVEL,
                row.SYSTEM_ID,
                row.EX_FRESHMAN,
                row.CURRENT_SOPHOMORE,
                row.EX_RETENTION_RATE,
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
        AddRequiredColumn<int>(table, "RPT_SEQ");
        AddRequiredStringColumn(table, "STUDENT_RETENTION_RATE_KEY", 12);
        AddRequiredColumn<int>(table, "STUDENT_RETENTION_RATE_SERIAL_KEY");
        AddRequiredStringColumn(table, "RPT_MST_KEY", 12);
        AddRequiredStringColumn(table, "DATA_SOURCE", 12);
        AddRequiredStringColumn(table, "UNIVERSITY_KEY", 12);
        AddRequiredStringColumn(table, "DNS", 12);
        AddRequiredStringColumn(table, "LEVEL", 12);
        AddRequiredStringColumn(table, "SYSTEM_ID", 12);
        AddRequiredColumn<int>(table, "EX_FRESHMAN");
        AddRequiredColumn<int>(table, "CURRENT_SOPHOMORE");
        AddRequiredColumn<decimal>(table, "EX_RETENTION_RATE");
        AddRequiredStringColumn(table, "HAVE_DATA", 1);
        AddRequiredStringColumn(table, "ACTIVE", 1);
        AddRequiredStringColumn(table, "TRX_DATE", 19);
        AddRequiredStringColumn(table, "TRX_USER_KEY", 12);
        AddRequiredColumn<int>(table, "TRX_USER_SERIAL_KEY");
        return table;
    }

    private static void AddRequiredColumn<T>(DataTable table, string name)
    {
        var column = table.Columns.Add(name, typeof(T));
        column.AllowDBNull = false;
    }

    private static void AddRequiredStringColumn(DataTable table, string name, int maxLength)
    {
        var column = table.Columns.Add(name, typeof(string));
        column.AllowDBNull = false;
        column.MaxLength = maxLength;
    }
}
