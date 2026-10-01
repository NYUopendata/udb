using System.Data;

namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public static class StatSystemRegistrationRateStatisticsDataTable
{
    public const string TableName = "dbo.STAT_SYSTEM_REGISTRATION_RATE_STATISTICS";

    public static DataTable Create(IEnumerable<StatSystemRegistrationRateStatisticsDataModel> rows)
    {
        var table = CreateSchema();
        foreach (var row in rows)
        {
            table.Rows.Add(
                row.RPT_SEQ,
                row.SYSTEM_REGISTRATION_KEY,
                row.SYSTEM_REGISTRATION_SERIAL_KEY,
                row.RPT_MST_KEY,
                row.DATA_SOURCE,
                row.UNIVERSITY_KEY,
                row.LEVEL,
                row.DNS,
                row.FEATURES,
                row.WEB_SITE,
                row.NEW_STUDENT_ALLOWED_COUNT,
                row.KEEP_QUALIFICATION_COUNT,
                row.REGISTER_COUNT,
                row.REGISTER_PERCENT,
                row.HAVE_DATA,
                row.ACTIVE,
                row.TRX_DATE,
                row.TRX_USER_KEY,
                row.TRX_USER_SERIAL_KEY,
                row.FOREIGN_REGISTER_COUNT.HasValue ? row.FOREIGN_REGISTER_COUNT.Value : DBNull.Value);
        }

        return table;
    }

    private static DataTable CreateSchema()
    {
        var table = new DataTable(TableName);
        AddRequiredColumn<int>(table, "RPT_SEQ");
        AddRequiredStringColumn(table, "SYSTEM_REGISTRATION_KEY", 12);
        AddRequiredColumn<int>(table, "SYSTEM_REGISTRATION_SERIAL_KEY");
        AddRequiredStringColumn(table, "RPT_MST_KEY", 12);
        AddRequiredStringColumn(table, "DATA_SOURCE", 12);
        AddRequiredStringColumn(table, "UNIVERSITY_KEY", 12);
        AddRequiredStringColumn(table, "LEVEL", 12);
        AddRequiredStringColumn(table, "DNS", 12);
        AddRequiredStringColumn(table, "FEATURES", 600);
        AddRequiredStringColumn(table, "WEB_SITE", 400);
        AddRequiredColumn<int>(table, "NEW_STUDENT_ALLOWED_COUNT");
        AddRequiredColumn<int>(table, "KEEP_QUALIFICATION_COUNT");
        AddRequiredColumn<int>(table, "REGISTER_COUNT");
        AddRequiredColumn<decimal>(table, "REGISTER_PERCENT");
        AddRequiredStringColumn(table, "HAVE_DATA", 1);
        AddRequiredStringColumn(table, "ACTIVE", 1);
        AddRequiredStringColumn(table, "TRX_DATE", 19);
        AddRequiredStringColumn(table, "TRX_USER_KEY", 12);
        AddRequiredColumn<int>(table, "TRX_USER_SERIAL_KEY");
        AddOptionalColumn<int>(table, "FOREIGN_REGISTER_COUNT");
        return table;
    }

    private static void AddRequiredColumn<T>(DataTable table, string name)
    {
        var column = table.Columns.Add(name, typeof(T));
        column.AllowDBNull = false;
    }

    private static void AddOptionalColumn<T>(DataTable table, string name)
    {
        var column = table.Columns.Add(name, typeof(T));
        column.AllowDBNull = true;
    }

    private static void AddRequiredStringColumn(DataTable table, string name, int maxLength)
    {
        var column = table.Columns.Add(name, typeof(string));
        column.AllowDBNull = false;
        column.MaxLength = maxLength;
    }

    private static void AddOptionalStringColumn(DataTable table, string name, int maxLength)
    {
        var column = table.Columns.Add(name, typeof(string));
        column.AllowDBNull = true;
        column.MaxLength = maxLength;
    }
}
