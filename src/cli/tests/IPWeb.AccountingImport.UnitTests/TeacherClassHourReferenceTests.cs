using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Cli.Teacher;
using NSubstitute;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class TeacherClassHourReferenceTests
{
    [Fact]
    public void Prepare_write_uses_source_master_university_key_and_report_master_key()
    {
        var schools = Substitute.For<IUniversityQueryService>();
        var periods = Substitute.For<ITeacherClassHourReportMasterQuery>();
        schools.GetUniversityKey("0001").Returns(new UniversityKeyDto("UNI-KEY-1", "某大學"));
        periods.GetReportMasterKey("114", "1").Returns("RPT-114-1");
        var plan = new TeacherClassHourPrepareWriteStage(schools, periods).Execute([Row()], new string('a', 64));
        Assert.Equal(("114", "1", "TVEDB"), (plan.Year, plan.Semester, plan.DataSource));
        var row = Assert.Single(plan.Rows);
        Assert.Equal("UNI-KEY-1", row.UniversityKey);
        Assert.Equal("RPT-114-1", row.RptMstKey);
        schools.Received(1).GetUniversityKey("0001");
    }

    [Fact]
    public void Missing_source_master_university_rejects_entire_batch()
    {
        var schools = Substitute.For<IUniversityQueryService>();
        var periods = Substitute.For<ITeacherClassHourReportMasterQuery>();
        periods.GetReportMasterKey("114", "1").Returns("RPT-114-1");
        Assert.Throws<InvalidDataException>(() => new TeacherClassHourPrepareWriteStage(schools, periods).Execute([Row()], new string('a', 64)));
    }

    [Fact]
    public void Missing_report_master_rejects_entire_batch()
    {
        var schools = Substitute.For<IUniversityQueryService>();
        var periods = Substitute.For<ITeacherClassHourReportMasterQuery>();
        schools.GetUniversityKey("0001").Returns(new UniversityKeyDto("UNI-KEY-1", "某大學"));
        Assert.Throws<InvalidDataException>(() => new TeacherClassHourPrepareWriteStage(schools, periods).Execute([Row()], new string('a', 64)));
    }

    private static TeacherClassHourTargetRow Row() => new(2, "114", "1", "TVEDB", "0001", "某師", 0m, "T-1", "-", "N");
}
