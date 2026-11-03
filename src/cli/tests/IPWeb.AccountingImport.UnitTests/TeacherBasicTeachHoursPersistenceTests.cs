using System.Data;
using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Cli.Teacher;
using NSubstitute;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class TeacherBasicTeachHoursPersistenceTests
{
    private const string Period = "00001F02B421";
    private const string Current = "CURRENT-KEY1";
    private const string Old = "OLD-KEY-0001";

    [Fact]
    public void New_group_inserts_four_active_n_rows_and_commits_once()
    {
        var (sut, context, table) = Setup([]);
        var result = sut.Commit(Rows(), new TeacherBasicTeachHoursContractBoundary());
        Assert.Equal(4, result.Written);
        Assert.All(result.Rows, x => Assert.Equal("written", x.Status));
        table.Received(1).Insert(context, Arg.Is<IReadOnlyList<TeacherBasicTeachHoursTargetRow>>(
            x => x.Count == 4 && x.All(row => row.Active == "N")), Arg.Any<string>());
        context.Received(1).Commit();
    }

    [Fact]
    public void Same_existing_group_keeps_rows_and_writes_nothing()
    {
        var (sut, context, table) = Setup(Existing());
        var result = sut.Commit(Rows(), new TeacherBasicTeachHoursContractBoundary());
        Assert.Equal(0, result.Written);
        Assert.All(result.Rows, x => Assert.Equal("ignored", x.Status));
        table.DidNotReceive().Insert(Arg.Any<IAccountingDbContext>(),
            Arg.Any<IReadOnlyList<TeacherBasicTeachHoursTargetRow>>(), Arg.Any<string>());
        context.Received(1).Commit();
    }

    [Theory]
    [InlineData("partial")]
    [InlineData("changed")]
    [InlineData("both_keys")]
    public void Existing_anomaly_rejects_whole_group_before_insert(string defect)
    {
        var existing = Existing().ToList();
        if (defect == "partial") existing.RemoveAt(3);
        if (defect == "changed") existing[3].Hours = 100m;
        if (defect == "both_keys") existing.AddRange(Existing(Old));
        var (sut, context, table) = Setup(existing);
        var ex = Assert.Throws<InvalidDataException>(() => sut.Commit(Rows(),
            new TeacherBasicTeachHoursContractBoundary()));
        var issues = TeacherBasicTeachHoursValidationError.Issues(ex)!;
        Assert.Equal(4, issues.Count);
        Assert.All(issues, x => Assert.Equal(8, x.OriginalCells.Count));
        table.DidNotReceive().Insert(Arg.Any<IAccountingDbContext>(),
            Arg.Any<IReadOnlyList<TeacherBasicTeachHoursTargetRow>>(), Arg.Any<string>());
        context.DidNotReceive().Commit();
    }

    [Fact]
    public void Complete_same_0007_old_key_is_preserved()
    {
        var (sut, context, table) = Setup(Existing(Old));
        var result = sut.Commit(Rows(), new TeacherBasicTeachHoursContractBoundary());
        Assert.Equal(0, result.Written);
        Assert.All(result.Rows, x => Assert.Equal("ignored_legacy_key", x.Status));
        table.DidNotReceive().Insert(Arg.Any<IAccountingDbContext>(),
            Arg.Any<IReadOnlyList<TeacherBasicTeachHoursTargetRow>>(), Arg.Any<string>());
        context.Received(1).Commit();
    }

    [Fact]
    public void Insert_failure_does_not_commit()
    {
        var (sut, context, table) = Setup([]);
        table.When(x => x.Insert(context, Arg.Any<IReadOnlyList<TeacherBasicTeachHoursTargetRow>>(),
            Arg.Any<string>())).Do(_ => throw new IOException("SQL failure"));
        Assert.Throws<IOException>(() => sut.Commit(Rows(), new TeacherBasicTeachHoursContractBoundary()));
        context.DidNotReceive().Commit();
        context.Received(1).Dispose();
    }

    [Fact]
    public void Changed_reference_inside_transaction_rejects_before_existing_read()
    {
        var (sut, context, table) = Setup([]);
        table.ValidateReferences(context, Arg.Any<IReadOnlyList<TeacherBasicTeachHoursProcessRow>>())
            .Returns([new TeacherBasicTeachHoursIssue(18, "MOE", "0007", "學校代碼", "0007",
                "交易內現行校參照已變更", "", "", Rows()[0].Original.OriginalCells)]);
        Assert.Throws<InvalidDataException>(() => sut.Commit(Rows(),
            new TeacherBasicTeachHoursContractBoundary()));
        table.DidNotReceive().ReadExisting(context,
            Arg.Any<IReadOnlyList<TeacherBasicTeachHoursTargetRow>>());
        context.DidNotReceive().Commit();
    }

    [Fact]
    public void Data_table_matches_formal_nonidentity_columns()
    {
        using var table = TeacherBasicTeachHoursTableGateway.CreateDataTable(
            Rows().Select(x => x.Target).ToArray(), "2026/10/13 10:00:00");
        Assert.Equal("dbo.sird_regular_teacher_teaching_hours", table.TableName);
        Assert.DoesNotContain(table.Columns.Cast<DataColumn>(), x => x.ColumnName == "rpt_seq");
        Assert.Equal(4, table.Rows.Count);
        Assert.All(table.Rows.Cast<DataRow>(), x => Assert.Equal("N", x["active"]));
    }

    private static (SqlTeacherBasicTeachHoursPersistence Sut, IAccountingDbContext Context,
        ITeacherBasicTeachHoursTableGateway Table) Setup(
            IReadOnlyList<TeacherBasicTeachHoursExistingProjection> existing)
    {
        var factory = Substitute.For<IAccountingDbContextFactory>();
        var context = Substitute.For<IAccountingDbContext>();
        var table = Substitute.For<ITeacherBasicTeachHoursTableGateway>();
        factory.Create().Returns(context);
        table.ValidateReferences(context, Arg.Any<IReadOnlyList<TeacherBasicTeachHoursProcessRow>>())
            .Returns([]);
        table.ReadExisting(context, Arg.Any<IReadOnlyList<TeacherBasicTeachHoursTargetRow>>()).Returns(existing);
        return (new(factory, table, () => new DateTime(2026, 10, 13, 10, 0, 0)), context, table);
    }

    private static TeacherBasicTeachHoursProcessRow[] Rows()
    {
        string[] cells = ["113", "2", "0007", "某校", "8", "9", "9", "10"];
        var original = new TeacherBasicTeachHoursSourceRow(18, cells, "MOE");
        decimal[] hours = [8m, 9m, 9m, 10m];
        return TeacherBasicTeachHoursContractBoundary.Classes.Select((rank, i) =>
            new TeacherBasicTeachHoursProcessRow(original,
                new(1, Period, "MOE", "0007", Current, rank, hours[i], "N"), "ready", "")).ToArray();
    }

    private static TeacherBasicTeachHoursExistingProjection[] Existing(string key = Current)
    {
        decimal[] hours = [8m, 9m, 9m, 10m];
        return TeacherBasicTeachHoursContractBoundary.Classes.Select((rank, i) =>
            new TeacherBasicTeachHoursExistingProjection { SerialNumber = 1, PeriodKey = Period,
                DataSource = "MOE", UniversityId = "0007", UniversityKey = key,
                Class = rank, Hours = hours[i], Active = "Y" }).ToArray();
    }
}
