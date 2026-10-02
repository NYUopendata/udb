using System.Data;

namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public static class SirdParticipationStatisticsDataTable
{
    public const string TableName = "dbo.SIRD_PARTICIPATION_STATISTICS";

    public static DataTable Create(IEnumerable<SirdParticipationStatisticsDataModel> rows)
    {
        var table = CreateSchema();
        foreach (var row in rows)
        {
            table.Rows.Add(
                row.RPT_SEQ,
                row.STUDENT_PARTICIPATE_KEY,
                row.STUDENT_PARTICIPATE_SERIAL_KEY,
                row.RPT_MST_KEY,
                row.DATA_SOURCE,
                row.UNIVERSITY_KEY,
                row.ISCED_ID,
                row.DEPARTMENT_NAME,
                row.SYSTEM_ID,
                row.IN_SCHOOL,
                row.ITEM,
                row.AREA,
                row.ARTICLES,
                row.COUNT,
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
        AddRequiredStringColumn(table, "STUDENT_PARTICIPATE_KEY", 12);
        AddRequiredColumn<int>(table, "STUDENT_PARTICIPATE_SERIAL_KEY");
        AddRequiredStringColumn(table, "RPT_MST_KEY", 12);
        AddRequiredStringColumn(table, "DATA_SOURCE", 12);
        AddRequiredStringColumn(table, "UNIVERSITY_KEY", 12);
        AddOptionalStringColumn(table, "ISCED_ID", 12);
        AddRequiredStringColumn(table, "DEPARTMENT_NAME", 100);
        AddRequiredStringColumn(table, "SYSTEM_ID", 12);
        AddRequiredStringColumn(table, "IN_SCHOOL", 12);
        AddRequiredStringColumn(table, "ITEM", 30);
        AddRequiredStringColumn(table, "AREA", 12);
        AddRequiredStringColumn(table, "ARTICLES", 20);
        AddRequiredColumn<int>(table, "COUNT");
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

    private static void AddOptionalStringColumn(DataTable table, string name, int maxLength)
    {
        var column = table.Columns.Add(name, typeof(string));
        column.AllowDBNull = true;
        column.MaxLength = maxLength;
    }
}
