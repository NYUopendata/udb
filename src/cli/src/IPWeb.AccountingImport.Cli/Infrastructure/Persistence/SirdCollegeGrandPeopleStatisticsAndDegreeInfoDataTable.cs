using System.Data;

namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public static class SirdCollegeGrandPeopleStatisticsAndDegreeInfoDataTable
{
    public const string TableName = "dbo.SIRD_COLLEGE_GRAND_PEOPLE_STATISTICS_AND_DEGREE_INFO";

    public static DataTable Create(IEnumerable<SirdCollegeGrandPeopleStatisticsAndDegreeInfoDataModel> rows)
    {
        var table = CreateSchema();
        foreach (var row in rows)
        {
            table.Rows.Add(
                row.RPT_SEQ,
                row.ACADEMIC_YEAR,
                row.UNIVERSITY_KEY,
                row.COLLEGE_NAME,
                row.ISCED_ID,
                row.DEPARTMENT_NAME,
                row.EDU_SYSTEM_ID,
                row.DEPARTMENT_GROUP,
                row.DEGREE_CHINESE_NAME,
                row.DEGREE_ENGLISH_NAME,
                row.DEGREE_ENGLISH_SHORT_NAME,
                row.GRADUATION_MALE_COUNT,
                row.GRADUATION_FEMALE_COUNT,
                row.HAVE_DATA,
                row.ACTIVE,
                row.TRX_DATE,
                row.TRX_USER_KEY,
                row.TRX_USER_SERIAL_KEY,
                row.DATA_SOURCE);
        }

        return table;
    }

    private static DataTable CreateSchema()
    {
        var table = new DataTable(TableName);
        AddRequiredColumn<int>(table, "RPT_SEQ");
        AddRequiredColumn<int>(table, "ACADEMIC_YEAR");
        AddRequiredStringColumn(table, "UNIVERSITY_KEY", 12);
        AddRequiredStringColumn(table, "COLLEGE_NAME", 50);
        AddRequiredStringColumn(table, "ISCED_ID", 12);
        AddRequiredStringColumn(table, "DEPARTMENT_NAME", 150);
        AddRequiredStringColumn(table, "EDU_SYSTEM_ID", 12);
        AddRequiredStringColumn(table, "DEPARTMENT_GROUP", 75);
        AddOptionalStringColumn(table, "DEGREE_CHINESE_NAME", 50);
        AddOptionalStringColumn(table, "DEGREE_ENGLISH_NAME", 150);
        AddRequiredStringColumn(table, "DEGREE_ENGLISH_SHORT_NAME", 800);
        AddRequiredColumn<int>(table, "GRADUATION_MALE_COUNT");
        AddRequiredColumn<int>(table, "GRADUATION_FEMALE_COUNT");
        AddRequiredStringColumn(table, "HAVE_DATA", 1);
        AddRequiredStringColumn(table, "ACTIVE", 1);
        AddRequiredStringColumn(table, "TRX_DATE", 19);
        AddRequiredStringColumn(table, "TRX_USER_KEY", 12);
        AddRequiredColumn<int>(table, "TRX_USER_SERIAL_KEY");
        AddRequiredStringColumn(table, "DATA_SOURCE", 12);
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
