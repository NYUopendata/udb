using IPWeb.ReportImport.Cli.Teacher;
namespace IPWeb.AccountingImport.UnitTests;

public sealed class CurrentTeacherPeriodTests
{
    [Theory]
    [InlineData("115", "1", true)]
    [InlineData("114", "下", true)]
    [InlineData("0", "1", false)]
    [InlineData("115", "0", false)]
    [InlineData("NULL", "1", false)]
    public void Current_period_requires_positive_year_and_valid_semester(string year, string semester, bool valid)
        => Assert.Equal(valid, CurrentTeacherPeriod.IsValid(year, semester));

    [Fact]
    public void Counselor_current_year_keeps_original_counts_and_old_profile_rejects_new_year()
    {
        var source = new TeacherEmploymentCounselorSourceRow(2, "HEDB", "115", "1", "0001", "學校", "Full", "Y", "8", "3");
        var boundary = new TeacherEmploymentCounselorContractBoundary();
        Assert.Throws<InvalidDataException>(() => boundary.ProcessRows([source]));
        var row = Assert.Single(boundary.ProcessRows([source], currentSource: true));
        Assert.Equal(8, row.Target!.Counselor);
        Assert.Equal(3, row.Target.EmploymentCounselor);
        Assert.Equal("HEDB", row.Target.DataSource);
        var defaulted = Assert.Single(boundary.ProcessRows([source with { Counselor = "NULL" }], true));
        Assert.Equal("ready", defaulted.Status);
        Assert.Equal(0, defaulted.Target!.Counselor);
        Assert.Contains("NULL", defaulted.錯誤原因);
    }

    [Fact]
    public void Basic_hours_current_hedb_keeps_decimals_and_rejects_missing_values()
    {
        string[] cells = ["115", "1", "0001", "學校", "8", "9.5", "10", "12"];
        var source = new TeacherBasicTeachHoursSourceRow(2, cells, "HEDB");
        var boundary = new TeacherBasicTeachHoursContractBoundary();
        Assert.Throws<InvalidDataException>(() => boundary.Shape(source, "000000000001", "000000000002"));
        var rows = boundary.Shape(source, "000000000001", "000000000002", true);
        Assert.Equal(9.5m, rows[1].Hours);
        using var table = TeacherBasicTeachHoursTableGateway.CreateDataTable(rows, "2026/11/03 12:00:00");
        Assert.Equal("HEDB", table.Rows[0]["data_source"]);
        cells[4] = "NULL";
        Assert.Throws<InvalidDataException>(() => boundary.Shape(source, "000000000001", "000000000002", true));
    }

    [Fact]
    public void Individual_hedb_excess_hours_aggregate_yes_flags_and_preserve_source()
    {
        string[] cells = ["115", "1", "0001", "學校", "1234567", "系名", "教授", "是", "", "是", ""];
        var boundary = new TeacherActualMoreThanBasicHoursContractBoundary();
        var rows = boundary.ShapeGroup([new(2, cells, "HEDB"), new(3, cells, "HEDB")], "000000000001", "000000000002", true);
        Assert.Equal(new[] { 2, 0, 2, 0 }, rows.Select(x => x.Count));
        using var table = TeacherActualMoreThanBasicHoursTableGateway.CreateDataTable(rows, "2026/11/03 12:00:00");
        Assert.Equal("HEDB", table.Rows[0]["data_source"]);
        cells[7] = "2";
        Assert.Throws<InvalidDataException>(() => boundary.ShapeGroup([new(2, cells, "HEDB")], "000000000001", "000000000002", true));
    }

    [Fact]
    public void Reducing_hours_current_hedb_retains_all_eight_reasons_and_precision_checks()
    {
        string[] cells = ["115", "1", "0001", "學校", "1234567", "系名", "教授", "1.5", "0", "0", "0", "2", "0", "0", "0"];
        var boundary = new TeacherReducingTeachingHoursContractBoundary();
        var source = new TeacherReducingTeachingHoursSourceRow(2, "HEDB", cells);
        var rows = boundary.Shape(source, "000000000001", "000000000002", true);
        Assert.Equal(8, rows.Count);
        Assert.Equal(3.5m, rows.Sum(x => x.Hours));
        using var table = TeacherReducingTeachingHoursTableGateway.CreateDataTable(rows, "2026/11/03 12:00:00");
        Assert.Equal("HEDB", table.Rows[0]["data_source"]);
        cells[7] = "1.001";
        Assert.Throws<InvalidDataException>(() => boundary.Shape(source, "000000000001", "000000000002", true));
    }
}
