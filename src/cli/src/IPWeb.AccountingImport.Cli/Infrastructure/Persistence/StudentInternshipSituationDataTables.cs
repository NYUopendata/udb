using System.Data;

namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public static class StudentInternshipSituationDataTables
{
    public const string SituationTableName = "dbo.SIRD_STUDENT_INTERNSHIP_SITUATION";
    public const string StatsTableName = "dbo.SIRD_STUDENT_INTERNSHIP_PERIOD_STATS";
    public const string HoursTableName = "dbo.SIRD_STUDENT_INTERNSHIP_PERIOD_HOURS";

    public static DataTable CreateSituation(IEnumerable<StudentInternshipSituationDataModel> rows)
    {
        var table = CreateSituationSchema();
        foreach (var row in rows)
        {
            table.Rows.Add(
                row.rpt_seq,
                row.serial_number,
                row.id,
                row.year,
                row.data_source,
                row.university_key,
                row.isced_id,
                row.department_name,
                row.school_system_id,
                row.active,
                row.trx_date,
                row.trx_user,
                row.trx_user_serial_key);
        }

        return table;
    }

    public static DataTable CreateStats(IEnumerable<StudentInternshipSituationStatDataModel> rows)
    {
        var table = CreateStatsSchema();
        foreach (var row in rows)
        {
            table.Rows.Add(
                row.rpt_seq,
                row.serial_number,
                row.situation_id,
                row.internship,
                row.gender,
                row.count,
                row.active,
                row.trx_date,
                row.trx_user,
                row.trx_user_serial_key);
        }

        return table;
    }

    public static DataTable CreateHours(IEnumerable<StudentInternshipSituationHourDataModel> rows)
    {
        var table = CreateHoursSchema();
        foreach (var row in rows)
        {
            table.Rows.Add(
                row.rpt_seq,
                row.serial_number,
                row.situation_id,
                row.internship,
                row.total_hour,
                row.active,
                row.trx_date,
                row.trx_user,
                row.trx_user_serial_key);
        }

        return table;
    }

    private static DataTable CreateSituationSchema()
    {
        var table = new DataTable(SituationTableName);
        AddRequiredColumn<int>(table, "rpt_seq");
        AddRequiredColumn<int>(table, "serial_number");
        AddRequiredStringColumn(table, "id", 50);
        AddRequiredColumn<int>(table, "year");
        AddRequiredStringColumn(table, "data_source", 12);
        AddRequiredStringColumn(table, "university_key", 12);
        AddRequiredStringColumn(table, "isced_id", 12);
        AddRequiredStringColumn(table, "department_name", 150);
        AddRequiredStringColumn(table, "school_system_id", 12);
        AddRequiredStringColumn(table, "active", 1);
        AddRequiredStringColumn(table, "trx_date", 19);
        AddRequiredStringColumn(table, "trx_user", 12);
        AddRequiredColumn<int>(table, "trx_user_serial_key");
        return table;
    }

    private static DataTable CreateStatsSchema()
    {
        var table = new DataTable(StatsTableName);
        AddRequiredColumn<int>(table, "rpt_seq");
        AddRequiredColumn<int>(table, "serial_number");
        AddRequiredStringColumn(table, "situation_id", 50);
        AddRequiredStringColumn(table, "internship", 20);
        AddRequiredStringColumn(table, "gender", 15);
        AddRequiredColumn<int>(table, "count");
        AddRequiredStringColumn(table, "active", 1);
        AddRequiredStringColumn(table, "trx_date", 19);
        AddRequiredStringColumn(table, "trx_user", 12);
        AddRequiredColumn<int>(table, "trx_user_serial_key");
        return table;
    }

    private static DataTable CreateHoursSchema()
    {
        var table = new DataTable(HoursTableName);
        AddRequiredColumn<int>(table, "rpt_seq");
        AddRequiredColumn<int>(table, "serial_number");
        AddRequiredStringColumn(table, "situation_id", 50);
        AddRequiredStringColumn(table, "internship", 15);
        AddRequiredColumn<decimal>(table, "total_hour");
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

