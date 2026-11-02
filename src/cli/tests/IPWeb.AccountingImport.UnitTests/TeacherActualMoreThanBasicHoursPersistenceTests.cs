using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Cli.Teacher;
using NSubstitute;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class TeacherActualMoreThanBasicHoursPersistenceTests
{
    [Theory]
    [InlineData("113", "2", "00001F02B421")]
    [InlineData("114", "1", "00002090C5F2")]
    public void Source_period_resolves_to_the_approved_exact_period_key(
        string year, string semester, string key)
        => Assert.Equal(key, new TeacherActualMoreThanBasicHoursContractBoundary()
            .VerifyPeriodReference(year, semester, key));

    [Fact]
    public void Source_114_upper_cannot_use_the_113_lower_period_key()
        => Assert.Throws<InvalidDataException>(() =>
            new TeacherActualMoreThanBasicHoursContractBoundary().VerifyPeriodReference(
                "114", "1", "00001F02B421"));

    [Fact]
    public void Old_0007_key_is_preserved_only_when_is_old_y_and_four_reasons_match()
    {
        var (sut, context, table) = Setup(Existing("Y"));
        var run = sut.Commit([Group()], new TeacherActualMoreThanBasicHoursContractBoundary());
        Assert.Equal("committed", run.TransactionStatus);
        Assert.Equal("ignored_legacy_key", Assert.Single(run.Groups).Status);
        Assert.Equal(0, run.Written);
        table.DidNotReceive().Insert(context,
            Arg.Any<IReadOnlyList<TeacherActualMoreThanBasicHoursTargetRow>>(), Arg.Any<string>());
        context.Received(1).Commit();
    }

    [Fact]
    public void A_different_key_without_is_old_y_rejects_the_whole_group_before_write()
    {
        var (sut, context, table) = Setup(Existing("N"));
        Assert.Throws<InvalidDataException>(() => sut.Commit([Group()],
            new TeacherActualMoreThanBasicHoursContractBoundary()));
        table.DidNotReceive().Insert(context,
            Arg.Any<IReadOnlyList<TeacherActualMoreThanBasicHoursTargetRow>>(), Arg.Any<string>());
        context.DidNotReceive().Commit();
    }

    [Fact]
    public void Changed_period_reference_rejects_before_existing_read_and_write()
    {
        var (sut, context, table) = Setup([]);
        table.ValidateReferences(context,
            Arg.Any<IReadOnlyList<TeacherActualMoreThanBasicHoursProcessGroup>>())
            .Returns([new TeacherActualMoreThanBasicHoursIssue(2, "MOE", "學年度", "113/2",
                "交易內期間參照已變更或不唯一", Group().Originals[0].OriginalCells)]);
        Assert.Throws<InvalidDataException>(() => sut.Commit([Group()],
            new TeacherActualMoreThanBasicHoursContractBoundary()));
        table.DidNotReceive().ReadExisting(context,
            Arg.Any<IReadOnlyList<TeacherActualMoreThanBasicHoursTargetRow>>());
        context.DidNotReceive().Commit();
    }

    [Fact]
    public void Insert_failure_does_not_commit_the_transaction()
    {
        var (sut, context, table) = Setup([]);
        table.When(x => x.Insert(context,
            Arg.Any<IReadOnlyList<TeacherActualMoreThanBasicHoursTargetRow>>(), Arg.Any<string>()))
            .Do(_ => throw new IOException("isolated insert failure"));
        Assert.Throws<IOException>(() => sut.Commit([Group()],
            new TeacherActualMoreThanBasicHoursContractBoundary()));
        context.DidNotReceive().Commit();
    }

    [Fact]
    public void Partial_reason_group_rejects_all_insertions()
    {
        var (sut, context, table) = Setup(Existing("Y").Take(3).ToArray());
        Assert.Throws<InvalidDataException>(() => sut.Commit([Group()],
            new TeacherActualMoreThanBasicHoursContractBoundary()));
        table.DidNotReceive().Insert(context,
            Arg.Any<IReadOnlyList<TeacherActualMoreThanBasicHoursTargetRow>>(), Arg.Any<string>());
        context.DidNotReceive().Commit();
    }

    [Fact]
    public void Bulk_row_shape_uses_formal_count_int_and_four_reason_strings()
    {
        using var table = TeacherActualMoreThanBasicHoursTableGateway.CreateDataTable(
            Group().Targets, "2026/10/13 12:00:00");
        Assert.Equal("dbo.sird_regular_teacher_teaching_hours_greater_then_rules", table.TableName);
        Assert.Equal(typeof(int), table.Columns["count"]!.DataType);
        Assert.Equal(["1", "2", "3", "4"], table.Rows.Cast<System.Data.DataRow>()
            .Select(x => (string)x["reasons"]).ToArray());
        Assert.All(table.Rows.Cast<System.Data.DataRow>(), x =>
            Assert.Equal(("N", "Robot", 1), ((string)x["active"],
                (string)x["trx_user"], (int)x["trx_user_serial_key"])));
    }

    private static (SqlTeacherActualMoreThanBasicHoursPersistence Sut,
        IAccountingDbContext Context, ITeacherActualMoreThanBasicHoursTableGateway Table) Setup(
        IReadOnlyList<TeacherActualMoreThanBasicHoursExistingProjection> existing)
    {
        var factory = Substitute.For<IAccountingDbContextFactory>();
        var context = Substitute.For<IAccountingDbContext>();
        var table = Substitute.For<ITeacherActualMoreThanBasicHoursTableGateway>();
        factory.Create().Returns(context);
        table.ReadDepartmentStorage(context).Returns(new TeacherActualMoreThanBasicHoursDepartmentStorage(
            "nvarchar", 300, "Chinese_Taiwan_Stroke_CI_AS"));
        table.ValidateReferences(context,
            Arg.Any<IReadOnlyList<TeacherActualMoreThanBasicHoursProcessGroup>>())
            .Returns([]);
        table.ReadExisting(context,
            Arg.Any<IReadOnlyList<TeacherActualMoreThanBasicHoursTargetRow>>())
            .Returns(existing);
        return (new(factory, table, () => new DateTime(2026, 10, 13, 12, 0, 0)), context, table);
    }

    private static TeacherActualMoreThanBasicHoursProcessGroup Group()
    {
        var cells = new[] { "113", "2", "0007", "來源校", "D1", "來源系", "講師",
            "是", "是", "是", "是" };
        var original = new TeacherActualMoreThanBasicHoursSourceRow(2, cells, "MOE");
        var targets = Enumerable.Range(1, 4).Select(reason =>
            new TeacherActualMoreThanBasicHoursTargetRow(1, "00001F02B421", "MOE", "0007",
                "CURRENT00001", "D1", "來源系", "Lecturer", reason, reason, "N")).ToArray();
        return new([original], targets, "ready", "");
    }

    private static TeacherActualMoreThanBasicHoursExistingProjection[] Existing(string isOld)
        => Enumerable.Range(1, 4).Select(reason =>
            new TeacherActualMoreThanBasicHoursExistingProjection
            {
                SerialNumber = 1, PeriodKey = "00001F02B421", DataSource = "MOE",
                UniversityId = "0007", UniversityKey = "OLDKEY000001", IsOld = isOld,
                IscedId = "D1", DepartmentName = "來源系", Class = "Lecturer",
                Reasons = reason.ToString(), Count = reason, Active = "Y"
            }).ToArray();
}
