using System.Data;

namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public static class StatDropOutStudentStatisticsDataTables
{
    public const string DetailTableName = "dbo.STAT_DROP_OUT_STUDENT_STATISTICS";
    public const string UniversityTableName = "dbo.STAT_UNIVERSITY_DROP_OUT_STUDENT_STATISTICS";

    public static DataTable CreateDetail(IEnumerable<StatDropOutStudentStatisticsDataModel> rows)
    {
        var table = CreateDetailSchema();
        foreach (var row in rows)
        {
            table.Rows.Add(
                row.RPT_SEQ,
                row.DROP_OUT_KEY,
                row.DROP_OUT_SERIAL_KEY,
                row.RPT_MST_KEY,
                row.DATA_SOURCE,
                row.UNIVERSITY_KEY,
                string.IsNullOrWhiteSpace(row.DEPARTMENT_ID) ? DBNull.Value : row.DEPARTMENT_ID,
                row.DEPARTMENT_NAME,
                row.LEVEL,
                row.DNS,
                row.FACTOR,
                row.GENDER,
                row.COUNT is null ? DBNull.Value : row.COUNT.Value,
                row.HAVE_DATA,
                row.ACTIVE,
                row.TRX_DATE,
                row.TRX_USER_KEY,
                row.TRX_USER_SERIAL_KEY,
                row.CLASS is null ? DBNull.Value : row.CLASS,
                row.IDENTITY_STATUS is null ? DBNull.Value : row.IDENTITY_STATUS,
                row.DROPOUT_STATUS);
        }

        return table;
    }

    public static DataTable CreateUniversity(IEnumerable<StatUniversityDropOutStudentStatisticsDataModel> rows)
    {
        var table = CreateUniversitySchema();
        foreach (var row in rows)
        {
            table.Rows.Add(
                row.RPT_SEQ,
                row.DROP_OUT_KEY,
                row.DROP_OUT_SERIAL_KEY,
                row.RPT_MST_KEY,
                row.DATA_SOURCE,
                row.UNIVERSITY_KEY,
                row.LEVEL,
                row.DNS,
                row.FACTOR,
                row.IDENTITY_STATUS,
                row.GENDER,
                row.COUNT is null ? DBNull.Value : row.COUNT.Value,
                row.HAVE_DATA,
                row.ACTIVE,
                row.TRX_DATE,
                row.TRX_USER_KEY,
                row.TRX_USER_SERIAL_KEY,
                row.DROPOUT_STATUS);
        }

        return table;
    }

    private static DataTable CreateDetailSchema()
    {
        var table = new DataTable(DetailTableName);
        AddRequiredColumn<int>(table, "RPT_SEQ");
        AddRequiredStringColumn(table, "DROP_OUT_KEY", 12);
        AddRequiredColumn<int>(table, "DROP_OUT_SERIAL_KEY");
        AddRequiredStringColumn(table, "RPT_MST_KEY", 12);
        AddRequiredStringColumn(table, "DATA_SOURCE", 12);
        AddRequiredStringColumn(table, "UNIVERSITY_KEY", 12);
        AddOptionalStringColumn(table, "DEPARTMENT_ID", 12);
        AddRequiredStringColumn(table, "DEPARTMENT_NAME", 100);
        AddRequiredStringColumn(table, "LEVEL", 12);
        AddRequiredStringColumn(table, "DNS", 12);
        AddRequiredStringColumn(table, "FACTOR", 12);
        AddRequiredStringColumn(table, "GENDER", 40);
        table.Columns.Add("COUNT", typeof(int)).AllowDBNull = true;
        AddRequiredStringColumn(table, "HAVE_DATA", 1);
        AddRequiredStringColumn(table, "ACTIVE", 1);
        AddRequiredStringColumn(table, "TRX_DATE", 19);
        AddRequiredStringColumn(table, "TRX_USER_KEY", 12);
        AddRequiredColumn<int>(table, "TRX_USER_SERIAL_KEY");
        AddOptionalStringColumn(table, "CLASS", 200);
        AddOptionalStringColumn(table, "IDENTITY_STATUS", 12);
        AddRequiredStringColumn(table, "DROPOUT_STATUS", 35);
        return table;
    }

    private static DataTable CreateUniversitySchema()
    {
        var table = new DataTable(UniversityTableName);
        AddRequiredColumn<int>(table, "RPT_SEQ");
        AddRequiredStringColumn(table, "DROP_OUT_KEY", 12);
        AddRequiredColumn<int>(table, "DROP_OUT_SERIAL_KEY");
        AddRequiredStringColumn(table, "RPT_MST_KEY", 12);
        AddRequiredStringColumn(table, "DATA_SOURCE", 12);
        AddRequiredStringColumn(table, "UNIVERSITY_KEY", 12);
        AddRequiredStringColumn(table, "LEVEL", 12);
        AddRequiredStringColumn(table, "DNS", 12);
        AddRequiredStringColumn(table, "FACTOR", 12);
        AddRequiredStringColumn(table, "IDENTITY_STATUS", 12);
        AddRequiredStringColumn(table, "GENDER", 40);
        table.Columns.Add("COUNT", typeof(int)).AllowDBNull = true;
        AddRequiredStringColumn(table, "HAVE_DATA", 1);
        AddRequiredStringColumn(table, "ACTIVE", 1);
        AddRequiredStringColumn(table, "TRX_DATE", 19);
        AddRequiredStringColumn(table, "TRX_USER_KEY", 12);
        AddRequiredColumn<int>(table, "TRX_USER_SERIAL_KEY");
        AddRequiredStringColumn(table, "DROPOUT_STATUS", 35);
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

    private static void AddOptionalStringColumn(DataTable table, string name, int maxLength)
    {
        var column = table.Columns.Add(name, typeof(string));
        column.AllowDBNull = true;
        column.MaxLength = maxLength;
    }
}
