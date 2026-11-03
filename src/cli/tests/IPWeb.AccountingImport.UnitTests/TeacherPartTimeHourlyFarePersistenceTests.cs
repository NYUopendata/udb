using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Cli.Teacher;
using NSubstitute;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class TeacherPartTimeHourlyFarePersistenceTests
{
    [Fact]
    public void Duplicate_existing_natural_key_rejects_with_source_row_before_sequence_or_commit()
    {
        var fixture = new Fixture();
        var old = fixture.Existing();
        fixture.Table.ReadExisting(fixture.Context, Arg.Any<IReadOnlyList<TeacherPartTimeHourlyFareTargetRow>>())
            .Returns([old, fixture.Existing()]);

        var result = fixture.Writer.Commit([fixture.Row], new TeacherPartTimeHourlyFareContractBoundary());

        Assert.Equal(2, result.ExitCode);
        Assert.Equal("rejected", result.TransactionStatus);
        Assert.Equal("rejected", Assert.Single(result.Rows).Status);
        Assert.Contains("tvedb:19", result.Rows[0].Reason);
        fixture.Sequence.DidNotReceiveWithAnyArgs().GetsysKey(default!, default!, default);
        fixture.Table.DidNotReceiveWithAnyArgs().Insert(default!, default!, default!, default!);
        fixture.Context.DidNotReceive().Commit();
        fixture.Context.Received(1).Dispose();
    }

    [Fact]
    public void Matching_existing_value_ignores_without_touching_active_or_sequence()
    {
        var fixture = new Fixture();
        fixture.Table.ReadExisting(fixture.Context, Arg.Any<IReadOnlyList<TeacherPartTimeHourlyFareTargetRow>>())
            .Returns([fixture.Existing()]);

        var result = fixture.Writer.Commit([fixture.Row], new TeacherPartTimeHourlyFareContractBoundary());

        Assert.Equal(0, result.ExitCode);
        Assert.Equal("ignored", Assert.Single(result.Rows).Status);
        Assert.Equal(0, result.Written);
        fixture.Sequence.DidNotReceiveWithAnyArgs().GetsysKey(default!, default!, default);
        fixture.Table.DidNotReceiveWithAnyArgs().Insert(default!, default!, default!, default!);
        fixture.Context.Received(1).Commit();
    }

    private sealed class Fixture
    {
        public IAccountingDbContext Context { get; } = Substitute.For<IAccountingDbContext>();
        public IAccountingDbContextFactory Factory { get; } = Substitute.For<IAccountingDbContextFactory>();
        public ISysSequenceService Sequence { get; } = Substitute.For<ISysSequenceService>();
        public ITeacherPartTimeHourlyFareTableGateway Table { get; } = Substitute.For<ITeacherPartTimeHourlyFareTableGateway>();
        public TeacherPartTimeHourlyFareProcessRow Row { get; } = new(
            new TeacherPartTimeHourlyFareSourceRow("tvedb", 19,
                ["114", "上", "1018", "來源校名", "日間", "-", "2025-02-01", "1070", "920", "855", "780"]),
            new TeacherPartTimeHourlyFareTargetRow("00002090C5F2", "TVEDB", "1018", "000000001018",
                "Day", "-", "114/02/01", "Prof.", 1070, "Y", "N", 1), "ready", "");
        public SqlTeacherPartTimeHourlyFarePersistence Writer { get; }

        public Fixture()
        {
            Factory.Create().Returns(Context);
            Writer = new(Factory, Sequence, Table);
        }

        public TeacherPartTimeHourlyFareExistingProjection Existing() => new()
        {
            PeriodKey = Row.Target.PeriodKey, DataSource = Row.Target.DataSource,
            UniversityKey = Row.Target.UniversityKey, Timings = Row.Target.Timings,
            SameAsPublicUniversity = Row.Target.SameAsPublicUniversity,
            Date = Row.Target.Date, Rank = Row.Target.Rank, Salary = Row.Target.Salary, Active = "Y"
        };
    }
}
