using IPWeb.AccountingImport.Cli.Teacher;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class TeacherNonRegularSalaryWriteStageTests
{
    [Fact]
    public void T10_W01_approved_target_values_shape_formal_raw_columns()
    {
        var row = new TeacherNonRegularSalaryTargetRow(7, "0007", "00001820B2E6",
            "HEDB", "Project", "PROF", "無", "無");
        using var table = TeacherNonRegularSalaryTableGateway.CreateDataTable(
            [row], ["000000012345"], "2026/10/08 12:34:56");
        Assert.Equal("dbo.MOE_TEACHER_AVG_SALARY", table.TableName);
        Assert.Equal(15, table.Columns.Count);
        var stored = Assert.Single(table.Rows.Cast<System.Data.DataRow>());
        Assert.Equal("000000012345", stored["NON_REGULAR_AVG_SALARY_KEY"]);
        Assert.Equal(1, stored["NON_REGULAR_AVG_SALARY_SERIAL_KEY"]);
        Assert.Equal(114, stored["YEAR"]);
        Assert.Equal("HEDB", stored["DATA_SOURCE"]);
        Assert.Equal("00001820B2E6", stored["UNIVERSITY_KEY"]);
        Assert.Equal("Out", stored["OFFICIAL_POST"]);
        Assert.Equal("Project", stored["TEACHER_KIND"]);
        Assert.Equal("PROF", stored["CONTRACT_RANK"]);
        Assert.Equal("無", stored["AVG_SALARY"]);
        Assert.Equal("無", stored["AVG_RATIO"]);
        Assert.Equal("Y", stored["HAVE_DATA"]);
        Assert.Equal("N", stored["ACTIVE"]);
        Assert.Equal("Robot", stored["TRX_USER_KEY"]);
        Assert.Equal(1, stored["TRX_USER_SERIAL_KEY"]);
    }

    [Fact]
    public void T10_W02_outbound_natural_key_uses_current_university_key()
    {
        var source = new TeacherNonRegularSalarySourceRow(7,
            TeacherNonRegularSalaryContractBoundary.HedbSourceSha256,
            "★教10-給校庫 (修正)", Array.Empty<string>(), Array.Empty<string>());
        var target = new TeacherNonRegularSalaryTargetRow(7, "0007", "00001820B2E6",
            "HEDB", "Project", "PROF", "無", "無");
        var oldKey = target with { UniversityKey = "0000000A4983" };
        var row = new TeacherNonRegularSalaryProcessRow(source, "ready", "", [target], []);
        new TeacherNonRegularSalaryContractBoundary().ValidatePreparedNaturalKeys([row]);
        var plan = new TeacherNonRegularSalaryContractBoundary().PlanAgainstExisting([row], [oldKey]);
        Assert.Equal(1, plan.Written);
    }
}
