using System.Data;

namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public static class MoePartTimeStudentAssistantDataTable
{
    public const string TableName = "dbo.MOE_PART_TIME_STUDENT_ASSISTANT";

    public static DataTable Create(IEnumerable<MoePartTimeStudentAssistantDataModel> rows)
    {
        var table = CreateSchema();
        foreach (var row in rows)
        {
            table.Rows.Add(
                row.RPT_SEQ,
                row.STUDENT_ASSISTANT_KEY,
                row.STUDENT_ASSISTANT_SERIAL_KEY,
                row.YEAR,
                row.DATA_SOURCE,
                row.UNIVERSITY_KEY,
                row.ASSISTANT_TYPE,
                row.COUNT is null ? DBNull.Value : row.COUNT.Value,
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
        AddRequiredStringColumn(table, "STUDENT_ASSISTANT_KEY", 12);
        AddRequiredColumn<int>(table, "STUDENT_ASSISTANT_SERIAL_KEY");
        AddRequiredColumn<int>(table, "YEAR");
        AddRequiredStringColumn(table, "DATA_SOURCE", 12);
        AddRequiredStringColumn(table, "UNIVERSITY_KEY", 12);
        AddRequiredStringColumn(table, "ASSISTANT_TYPE", 20);
        AddOptionalColumn<int>(table, "COUNT");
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
}
