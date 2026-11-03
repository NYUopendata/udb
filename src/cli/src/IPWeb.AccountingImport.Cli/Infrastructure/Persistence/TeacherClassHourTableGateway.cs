using System.Data;
using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Cli.Teacher;
using Dapper;

namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public sealed class TeacherClassHourTableGateway : ITeacherClassHourTableGateway
{
    public const string BatchExistsSql = """
        SELECT TOP (1) 1
        FROM dbo.SIRD_TEACHER_STATISTICS AS detail WITH (TABLOCKX, HOLDLOCK)
        JOIN dbo.SYS_RPT_MST AS master ON master.RPT_MST_KEY = detail.RPT_MST_KEY
        WHERE master.[YEAR] = @Year AND master.SEMESTER = @Semester AND detail.DATA_SOURCE = @DataSource
        """;

    private static readonly string[] ColumnNames = [
        "RPT_SEQ", "TEACHER_KEY", "TEACHER_SERIAL_KEY", "RPT_MST_KEY", "DATA_SOURCE", "UNIVERSITY_KEY",
        "EXTERNAL_TEACHER_ID", "NAME", "GENDER", "BIRTH_DATE", "NATION", "POSITION", "ISCED_ID",
        "EXTERNAL_DEPARTMENT_ID", "HOST_HIRES_ID", "HOST_HIRES", "GATHERS_HIRES_ID", "GATHERS_HIRES",
        "TEACHER_KIND", "SUBJECT_CLASSIFICATION", "CONTRACT_RANK", "CONTRACT_ID", "EDU_RANK", "IN_OUT",
        "TEMPORARILY", "HIGHEST_BACKGROUND", "HIGHEST_DEPARTMENT", "HIGHEST_DEGREE", "CLASS_HOUR",
        "ELASTICITY_PAY", "STATUS", "ADJUNT_TEACHER_APPOINTMENT_STATUS", "LANGUAGE_OF_TEACHING", "QUALIFY",
        "IS_BOOK", "IS_MANAGER", "ONLY_TEACHING_DCE", "FIRST_FULL_A", "HAVE_PERMANENT_JOB", "IS_NATIVE",
        "HAVE_DATA", "ACTIVE", "TRX_DATE", "TRX_USER_KEY", "TRX_USER_SERIAL_KEY"];
    private static readonly HashSet<string> NullableColumns = ["HOST_HIRES_ID", "HOST_HIRES", "GATHERS_HIRES_ID", "GATHERS_HIRES", "HIGHEST_BACKGROUND", "HIGHEST_DEPARTMENT"];

    public bool BatchExists(IAccountingDbContext context, string year, string semester, string dataSource)
        => context.Connection.ExecuteScalar<int?>(BatchExistsSql, new { Year = year, Semester = semester, DataSource = dataSource }, context.Transaction) is not null;

    public void Insert(IAccountingDbContext context, IReadOnlyList<TeacherClassHourTargetRow> rows, string[] keys, string trxDate)
    {
        using var table = CreateDataTable(rows, keys, trxDate);
        context.BulkInsert(table);
    }

    public static DataTable CreateDataTable(IReadOnlyList<TeacherClassHourTargetRow> rows, string[] keys, string trxDate)
    {
        if (rows.Count != keys.Length)
            throw new InvalidDataException("Class hour row and key counts differ.");
        var table = new DataTable("dbo.SIRD_TEACHER_STATISTICS");
        foreach (var name in ColumnNames.Where(name => name != "RPT_SEQ"))
        {
            var type = name is "TEACHER_SERIAL_KEY" or "TRX_USER_SERIAL_KEY" ? typeof(int)
                : name == "CLASS_HOUR" ? typeof(decimal) : typeof(string);
            var column = table.Columns.Add(name, type);
            column.AllowDBNull = NullableColumns.Contains(name);
        }
        for (var i = 0; i < rows.Count; i++)
        {
            var source = rows[i].Columns ?? throw new InvalidDataException("Class hour target row has no 45-column projection.");
            if (source.Count != ColumnNames.Length || ColumnNames.Any(name => !source.ContainsKey(name)))
                throw new InvalidDataException("Class hour target projection does not match the 45-column schema.");
            if (string.IsNullOrWhiteSpace(keys[i]) || keys[i].Length > 12)
                throw new InvalidDataException("Invalid allocated teacher key.");
            var values = new object[ColumnNames.Length - 1];
            for (var j = 1; j < ColumnNames.Length; j++)
            {
                var name = ColumnNames[j];
                object? value = name switch
                {
                    "TEACHER_KEY" => keys[i], "TRX_DATE" => trxDate,
                    _ => source[name]
                };
                if (value is null && !NullableColumns.Contains(name))
                    throw new InvalidDataException($"Class hour target column {name} is required.");
                values[j - 1] = value ?? DBNull.Value;
            }
            table.Rows.Add(values);
        }
        return table;
    }
}
