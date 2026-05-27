using System.Data;

namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public static class MoePartTimeStudentAssistantAvgSalaryDataTable
{
    public const string TableName = "dbo.MOE_PART_TIME_STUDENT_ASSISTANT_AVG_SALARY";

    public static DataTable Create(IEnumerable<MoePartTimeStudentAssistantAvgSalaryDataModel> rows)
    {
        var table = CreateSchema();
        foreach (var row in rows)
        {
            table.Rows.Add(
                row.RPT_SEQ,
                row.ASSISTANT_IMPLEMENTATION_KEY,
                row.ASSISTANT_IMPLEMENTATION_SERIAL_KEY,
                row.YEAR,
                row.DATA_SOURCE,
                row.UNIVERSITY_KEY,
                row.WORKING_MONTH,
                row.ASSISTANT_TYPE,
                row.SALARY_TYPE,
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
        AddRequiredStringColumn(table, "ASSISTANT_IMPLEMENTATION_KEY", 12);
        AddRequiredColumn<int>(table, "ASSISTANT_IMPLEMENTATION_SERIAL_KEY");
        AddRequiredColumn<int>(table, "YEAR");
        AddRequiredStringColumn(table, "DATA_SOURCE", 12);
        AddRequiredStringColumn(table, "UNIVERSITY_KEY", 12);
        AddRequiredStringColumn(table, "WORKING_MONTH", 20);
        AddRequiredStringColumn(table, "ASSISTANT_TYPE", 20);
        AddRequiredStringColumn(table, "SALARY_TYPE", 20);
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
}
