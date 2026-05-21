using System.Data;

namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public static class TeacherTeachingRatioDataTables
{
    public const string RatioTableName = "dbo.SIRD_REGULAR_ADJUNCT_TEACHER_RATIO";
    public const string AllocationTableName = "dbo.SIRD_REGULAR_COURSE_TEACHING_ALLOCATION";

    public static DataTable CreateRatio(IEnumerable<TeacherTeachingRatioDataModel> rows)
    {
        var table = CreateRatioSchema();
        foreach (var row in rows)
        {
            table.Rows.Add(
                row.rpt_seq,
                row.serial_number,
                row.id,
                row.data_source,
                row.period_key,
                row.university_key,
                row.full_time_teacher_teaching_ratio,
                row.part_time_teacher_teaching_ratio,
                row.active,
                row.trx_date,
                row.trx_user,
                row.trx_user_serial_key);
        }

        return table;
    }

    public static DataTable CreateAllocation(IEnumerable<CourseTeachingAllocationDataModel> rows)
    {
        var table = CreateAllocationSchema();
        foreach (var row in rows)
        {
            table.Rows.Add(
                row.rpt_seq,
                row.serial_number,
                row.teacher_course_id,
                row.teacher_type,
                row.course_type,
                row.allocation,
                row.active,
                row.trx_date,
                row.trx_user,
                row.trx_user_serial_key);
        }

        return table;
    }

    private static DataTable CreateRatioSchema()
    {
        var table = new DataTable(RatioTableName);
        AddRequiredColumn<int>(table, "rpt_seq");
        AddRequiredColumn<int>(table, "serial_number");
        AddRequiredStringColumn(table, "id", 50);
        AddRequiredStringColumn(table, "data_source", 25);
        AddRequiredStringColumn(table, "period_key", 12);
        AddRequiredStringColumn(table, "university_key", 25);
        AddRequiredColumn<decimal>(table, "full_time_teacher_teaching_ratio");
        AddRequiredColumn<decimal>(table, "part_time_teacher_teaching_ratio");
        AddRequiredStringColumn(table, "active", 1);
        AddRequiredStringColumn(table, "trx_date", 19);
        AddRequiredStringColumn(table, "trx_user", 12);
        AddRequiredColumn<int>(table, "trx_user_serial_key");
        return table;
    }

    private static DataTable CreateAllocationSchema()
    {
        var table = new DataTable(AllocationTableName);
        AddRequiredColumn<int>(table, "rpt_seq");
        AddRequiredColumn<int>(table, "serial_number");
        AddRequiredStringColumn(table, "teacher_course_id", 50);
        AddRequiredStringColumn(table, "teacher_type", 20);
        AddRequiredStringColumn(table, "course_type", 20);
        AddRequiredColumn<int>(table, "allocation");
        AddRequiredStringColumn(table, "active", 1);
        AddRequiredStringColumn(table, "trx_date", 19);
        AddRequiredStringColumn(table, "trx_user", 12);
        AddRequiredColumn<int>(table, "trx_user_serial_key");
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
