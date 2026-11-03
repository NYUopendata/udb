using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Cli.Teacher;
using NSubstitute;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class TeacherActualMoreThanBasicHoursUnicodeTests
{
    private const string Collation = "Chinese_Taiwan_Stroke_CI_AS";

    [Theory]
    [InlineData("nvarchar", 300, Collation, true)]
    [InlineData("varchar", 150, Collation, false)]
    [InlineData("nvarchar", 200, Collation, false)]
    [InlineData("nvarchar", 302, Collation, false)]
    [InlineData("nvarchar", 300, "Latin1_General_100_BIN2", false)]
    [InlineData(null, 0, null, false)]
    public void T20_UNICODE_01_02_storage_contract_requires_exact_unicode_capacity_and_collation(
        string? type, int length, string? collation, bool expected)
        => Assert.Equal(expected, TeacherActualMoreThanBasicHoursTableGateway
            .SupportsUnicodeDepartmentStorage(Storage(type, length, collation)));

    [Theory]
    [InlineData("varchar", 150, Collation, false)]
    [InlineData("nvarchar", 200, Collation, false)]
    [InlineData("nvarchar", 300, "Latin1_General_100_BIN2", false)]
    [InlineData(null, 0, null, false)]
    [InlineData("varchar", 150, Collation, true)]
    [InlineData("nvarchar", 200, Collation, true)]
    [InlineData("nvarchar", 300, "Latin1_General_100_BIN2", true)]
    [InlineData(null, 0, null, true)]
    public void T20_UNICODE_03_04_commit_rejects_incompatible_storage_even_when_all_rows_exist(
        string? type, int length, string? collation, bool alreadyExists)
    {
        var group = Group("資料系");
        var (sut, context, table) = Setup(Storage(type, length, collation),
            alreadyExists ? Existing(group) : []);
        Assert.Throws<InvalidDataException>(() => sut.Commit([group], new()));
        table.Received(1).ReadDepartmentStorage(context);
        table.DidNotReceive().ValidateReferences(context,
            Arg.Any<IReadOnlyList<TeacherActualMoreThanBasicHoursProcessGroup>>());
        table.DidNotReceive().ReadExisting(context,
            Arg.Any<IReadOnlyList<TeacherActualMoreThanBasicHoursTargetRow>>());
        table.DidNotReceive().Insert(context,
            Arg.Any<IReadOnlyList<TeacherActualMoreThanBasicHoursTargetRow>>(), Arg.Any<string>());
        context.DidNotReceive().Commit();
        context.Received(1).Dispose();
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void T20_UNICODE_01_commit_checks_storage_before_references_including_zero_insert(bool alreadyExists)
    {
        var group = Group("資料系");
        var (sut, context, table) = Setup(Storage("nvarchar", 300, Collation),
            alreadyExists ? Existing(group) : []);
        var run = sut.Commit([group], new());
        Received.InOrder(() =>
        {
            table.ReadDepartmentStorage(context);
            table.ValidateReferences(context,
                Arg.Any<IReadOnlyList<TeacherActualMoreThanBasicHoursProcessGroup>>());
            table.ReadExisting(context,
                Arg.Any<IReadOnlyList<TeacherActualMoreThanBasicHoursTargetRow>>());
        });
        Assert.Equal(alreadyExists ? 0 : 4, run.Written);
        context.Received(1).Commit();
    }

    [Theory]
    [InlineData("資料系", 0)]
    [InlineData("資料系", 4)]
    public void T20_UNICODE_05_strict_glyph_group_keeps_existing_and_never_folds_source(
        string existingName, int expectedWritten)
    {
        var source = new TeacherActualMoreThanBasicHoursSourceRow(8,
            ["113", "下", "私立", "技專", "1148", "來源校", "D1", " 資料系 ",
                "講師", "1", "2", "3", "4"], "TVEDB");
        var targets = new TeacherActualMoreThanBasicHoursContractBoundary()
            .ShapeGroup([source], "00001F02B421", "CURRENT00001");
        Assert.All(targets, x => Assert.Equal("資料系", x.DepartmentName));
        var group = new TeacherActualMoreThanBasicHoursProcessGroup([source], targets, "ready", "");
        var before = Existing(group with { Targets = targets.Select(x => x with { DepartmentName = existingName }).ToArray() });
        var (sut, context, table) = Setup(Storage("nvarchar", 300, Collation), before);
        var run = sut.Commit([group], new());
        Assert.Equal(expectedWritten, run.Written);
        Assert.All(before, x => Assert.Equal(existingName, x.DepartmentName));
        using var data = TeacherActualMoreThanBasicHoursTableGateway.CreateDataTable(targets, "2026/11/02 12:00:00");
        Assert.All(data.Rows.Cast<System.Data.DataRow>(), x => Assert.Equal("資料系", x["department_name"]));
    }

    [Theory]
    [InlineData(150, true)]
    [InlineData(151, false)]
    public void T20_UNICODE_06_department_capacity_uses_utf16_units_without_glyph_replacement(
        int units, bool accepted)
    {
        var name = new string('料', units);
        if (!accepted)
        {
            Assert.Throws<InvalidDataException>(() => TeacherActualMoreThanBasicHoursTableGateway
                .CreateDataTable(Group(name).Targets, "2026/11/02 12:00:00"));
            return;
        }
        using var data = TeacherActualMoreThanBasicHoursTableGateway.CreateDataTable(
            Group(name).Targets, "2026/11/02 12:00:00");
        Assert.All(data.Rows.Cast<System.Data.DataRow>(), x => Assert.Equal(name, x["department_name"]));
    }

    private static TeacherActualMoreThanBasicHoursDepartmentStorage? Storage(
        string? type, int length, string? collation)
        => type is null ? null : new(type, length, collation ?? "");

    private static (SqlTeacherActualMoreThanBasicHoursPersistence Sut,
        IAccountingDbContext Context, ITeacherActualMoreThanBasicHoursTableGateway Table) Setup(
        TeacherActualMoreThanBasicHoursDepartmentStorage? storage,
        IReadOnlyList<TeacherActualMoreThanBasicHoursExistingProjection> existing)
    {
        var factory = Substitute.For<IAccountingDbContextFactory>();
        var context = Substitute.For<IAccountingDbContext>();
        var table = Substitute.For<ITeacherActualMoreThanBasicHoursTableGateway>();
        factory.Create().Returns(context);
        table.ReadDepartmentStorage(context).Returns(storage);
        table.ValidateReferences(context,
            Arg.Any<IReadOnlyList<TeacherActualMoreThanBasicHoursProcessGroup>>()).Returns([]);
        table.ReadExisting(context,
            Arg.Any<IReadOnlyList<TeacherActualMoreThanBasicHoursTargetRow>>()).Returns(existing);
        return (new(factory, table, () => new DateTime(2026, 11, 2, 12, 0, 0)), context, table);
    }

    private static TeacherActualMoreThanBasicHoursProcessGroup Group(string name)
    {
        var source = new TeacherActualMoreThanBasicHoursSourceRow(8,
            ["113", "下", "私立", "技專", "1148", "來源校", "D1", name, "講師", "1", "2", "3", "4"], "TVEDB");
        var targets = Enumerable.Range(1, 4).Select(reason =>
            new TeacherActualMoreThanBasicHoursTargetRow(1, "00001F02B421", "TVEDB", "1148",
                "CURRENT00001", "D1", name, "Lecturer", reason, reason, "N")).ToArray();
        return new([source], targets, "ready", "");
    }

    private static TeacherActualMoreThanBasicHoursExistingProjection[] Existing(
        TeacherActualMoreThanBasicHoursProcessGroup group)
        => group.Targets.Select(x => new TeacherActualMoreThanBasicHoursExistingProjection
        {
            SerialNumber = x.SerialNumber, PeriodKey = x.PeriodKey, DataSource = x.DataSource,
            UniversityId = x.UniversityId, UniversityKey = x.UniversityKey, IsOld = "N",
            IscedId = x.IscedId, DepartmentName = x.DepartmentName, Class = x.Class,
            Reasons = x.Reason.ToString(), Count = x.Count, Active = "Y"
        }).ToArray();
}
