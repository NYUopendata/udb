using System.Data;

namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public static class StatStudentStatisticsDataTable
{
    public const string TableName = "dbo.STAT_STUDENT_STATISTICS";

    public static DataTable Create(IEnumerable<StatStudentStatisticsDataModel> rows)
    {
        var table = CreateSchema();
        foreach (var row in rows)
        {
            table.Rows.Add(
                row.RPT_SEQ,
                row.STAT_STUDENT_KEY,
                row.STAT_STUDENT_SERIAL_KEY,
                row.RPT_MST_KEY,
                row.DATA_SOURCE,
                row.UNIVERSITY_KEY,
                row.DEPARTMENT_ID,
                row.DEPARTMENT_NAME,
                row.LEVEL,
                row.DNS,
                row.STATUS,
                row.GRADE,
                row.GENDER,
                row.COUNTY_ID,
                row.COUNT,
                row.HAVE_DATA,
                row.ACTIVE,
                row.TRX_DATE,
                row.TRX_USER_KEY,
                row.TRX_USER_SERIAL_KEY,
                string.IsNullOrWhiteSpace(row.CLASS) ? DBNull.Value : row.CLASS);
        }

        return table;
    }

    private static DataTable CreateSchema()
    {
        var table = new DataTable(TableName);
        AddRequiredColumn<int>(table, "RPT_SEQ");
        AddRequiredStringColumn(table, "STAT_STUDENT_KEY", 12);
        AddRequiredColumn<int>(table, "STAT_STUDENT_SERIAL_KEY");
        AddRequiredStringColumn(table, "RPT_MST_KEY", 12);
        AddRequiredStringColumn(table, "DATA_SOURCE", 12);
        AddRequiredStringColumn(table, "UNIVERSITY_KEY", 12);
        AddRequiredStringColumn(table, "DEPARTMENT_ID", 12);
        AddRequiredStringColumn(table, "DEPARTMENT_NAME", 100);
        AddRequiredStringColumn(table, "LEVEL", 12);
        AddRequiredStringColumn(table, "DNS", 12);
        AddOptionalStringColumn(table, "STATUS", 35);
        AddRequiredColumn<int>(table, "GRADE");
        AddRequiredStringColumn(table, "GENDER", 40);
        AddRequiredStringColumn(table, "COUNTY_ID", 12);
        AddOptionalColumn<int>(table, "COUNT");
        AddRequiredStringColumn(table, "HAVE_DATA", 1);
        AddRequiredStringColumn(table, "ACTIVE", 1);
        AddRequiredStringColumn(table, "TRX_DATE", 19);
        AddRequiredStringColumn(table, "TRX_USER_KEY", 12);
        AddRequiredColumn<int>(table, "TRX_USER_SERIAL_KEY");
        AddOptionalStringColumn(table, "CLASS", 150);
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
