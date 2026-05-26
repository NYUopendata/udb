using System.Data;

namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public static class StudentInternshipInstitutionDataTables
{
    public const string InstitutionTableName = "dbo.SIRD_STUDENT_INTERNSHIP_INSTITUTION";
    public const string EquityTableName = "dbo.SIRD_STUDENT_INTERNSHIP_EQUITY";

    public static DataTable CreateInstitution(IEnumerable<StudentInternshipInstitutionDataModel> rows)
    {
        var table = CreateInstitutionSchema();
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
                row.industry,
                row.count,
                row.active,
                row.trx_date,
                row.trx_user,
                row.trx_user_serial_key);
        }

        return table;
    }

    public static DataTable CreateEquity(IEnumerable<StudentInternshipInstitutionEquityDataModel> rows)
    {
        var table = CreateEquitySchema();
        foreach (var row in rows)
        {
            table.Rows.Add(
                row.rpt_seq,
                row.serial_number,
                row.internship_id,
                row.equity,
                row.item,
                row.count,
                row.active,
                row.trx_date,
                row.trx_user,
                row.trx_user_serial_key);
        }

        return table;
    }

    private static DataTable CreateInstitutionSchema()
    {
        var table = new DataTable(InstitutionTableName);
        AddRequiredColumn<int>(table, "rpt_seq");
        AddRequiredColumn<int>(table, "serial_number");
        AddRequiredStringColumn(table, "id", 70);
        AddRequiredColumn<int>(table, "year");
        AddRequiredStringColumn(table, "data_source", 12);
        AddRequiredStringColumn(table, "university_key", 12);
        AddRequiredStringColumn(table, "isced_id", 12);
        AddRequiredStringColumn(table, "department_name", 100);
        AddRequiredStringColumn(table, "school_system_id", 12);
        AddRequiredStringColumn(table, "industry", 100);
        AddRequiredColumn<int>(table, "count");
        AddRequiredStringColumn(table, "active", 1);
        AddRequiredStringColumn(table, "trx_date", 19);
        AddRequiredStringColumn(table, "trx_user", 12);
        AddRequiredColumn<int>(table, "trx_user_serial_key");
        return table;
    }

    private static DataTable CreateEquitySchema()
    {
        var table = new DataTable(EquityTableName);
        AddRequiredColumn<int>(table, "rpt_seq");
        AddRequiredColumn<int>(table, "serial_number");
        AddRequiredStringColumn(table, "internship_id", 70);
        AddRequiredStringColumn(table, "equity", 15);
        AddRequiredStringColumn(table, "item", 15);
        AddRequiredColumn<int>(table, "count");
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
