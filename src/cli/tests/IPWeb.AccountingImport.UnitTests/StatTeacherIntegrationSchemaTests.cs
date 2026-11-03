using System.Data;
using System.Text.Json;
using IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Contracts.Teacher;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class StatTeacherIntegrationSchemaTests
{
    private static readonly string[] Columns = ["RPT_SEQ", "STAT_TEACHER_KEY", "STAT_TEACHER_SERIAL_KEY", "RPT_MST_KEY", "DATA_SOURCE", "UNIVERSITY_KEY", "DEPARTMENT_ID", "DEPARTMENT_NAME", "NATION_ID", "OFFICIAL_POST", "AGE", "REGULAR", "EDUCATION", "TEACHER_KIND", "CONTRACT_RANK", "GENDER", "COUNT", "HAVE_DATA", "ACTIVE", "TRX_DATE", "TRX_USER_KEY", "TRX_USER_SERIAL_KEY"];
    private static StatTeacherIntegrationDataModel Row() => new(0, "000000000001", 1, "P11400000001", "STAT", "UT-0001", "N/A", "系所", "TW", "In", 2530, "Full", "D", "Normal", "AP", "Male", -1, "Y", "N", "2026/10/03 12:34:56", "Robot", 1);

    [Fact]
    public void DataTable_has_exact_22_column_order_types_and_not_null_constraints()
    {
        using var table = StatTeacherIntegrationDataTable.Create([Row()]);
        Assert.Equal("dbo.STAT_TEACHER_INTEGATION_STATISTICS", table.TableName);
        Assert.Equal(Columns, table.Columns.Cast<DataColumn>().Select(c => c.ColumnName));
        int[] numeric = [0, 2, 10, 16, 21];
        int[] lengths = [-1, 12, -1, 12, 12, 12, 12, 150, 5, 5, -1, 12, 5, 30, 30, 10, -1, 1, 1, 19, 12, -1];
        for (var i = 0; i < Columns.Length; i++)
        {
            Assert.False(table.Columns[i].AllowDBNull);
            Assert.Equal(numeric.Contains(i) ? typeof(int) : typeof(string), table.Columns[i].DataType);
            Assert.Equal(lengths[i], table.Columns[i].MaxLength);
        }
        Assert.Equal(-1, table.Rows[0]["COUNT"]);
        Assert.Equal(0, table.Rows[0]["RPT_SEQ"]); // Placeholder, never SYS_SEQ-derived database identity.
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Missing_reference_key_is_not_silently_materialized_as_empty(bool school)
    {
        var row = school ? Row() with { UNIVERSITY_KEY = null } : Row() with { RPT_MST_KEY = null };
        Assert.Throws<NoNullAllowedException>(() => StatTeacherIntegrationDataTable.Create([row]));
    }

    [Fact]
    public void DataTable_rejects_character_overflow_but_SQL_byte_capacity_requires_real_database_test()
    {
        Assert.Throws<ArgumentException>(() => StatTeacherIntegrationDataTable.Create([Row() with { DEPARTMENT_NAME = new string('X', 151) }]));
        using var table = StatTeacherIntegrationDataTable.Create([Row() with { DEPARTMENT_NAME = new string('中', 100) }]);
        Assert.Equal(100, ((string)table.Rows[0]["DEPARTMENT_NAME"]).Length);
    }

    [Fact]
    public void Json_emits_all_22_SQL_fields_including_null_reference_and_plan_owned_defaults()
    {
        var dir = Directory.CreateTempSubdirectory("teacher-json-projection-").FullName;
        try
        {
            var output = Path.Combine(dir, "new.json");
            var row = new StatTeacherIntegrationTargetRow(null, "STAT", null, "N/A", "系所", "TW", "In", 2530, "Full", "D", "Normal", "AP", "Male", -1);
            var plan = new StatTeacherIntegrationWritePlan("STAT_TEACHER_INTEGATION_STATISTICS", true, [new(0, "000000000001", 7, row, "Y", "N", "Fixture", 9)]);
            var result = new JsonStatTeacherIntegrationPersistence(() => new DateTime(2026, 10, 3, 12, 34, 56)).Commit(plan, new("input.xlsx", null, true, "json", "manifest.json", OutputPath: output));
            Assert.False(result.HasDatabaseSideEffects);
            using var json = JsonDocument.Parse(File.ReadAllText(output));
            var actual = json.RootElement.GetProperty("writePlan").GetProperty("rows")[0];
            Assert.Equal(Columns, actual.EnumerateObject().Select(p => p.Name));
            Assert.Equal(JsonValueKind.Null, actual.GetProperty("RPT_MST_KEY").ValueKind);
            Assert.Equal(JsonValueKind.Null, actual.GetProperty("UNIVERSITY_KEY").ValueKind);
            Assert.Equal(7, actual.GetProperty("STAT_TEACHER_SERIAL_KEY").GetInt32());
            Assert.Equal(9, actual.GetProperty("TRX_USER_SERIAL_KEY").GetInt32());
            Assert.Equal("Fixture", actual.GetProperty("TRX_USER_KEY").GetString());
        }
        finally { Directory.Delete(dir, true); }
    }
}
