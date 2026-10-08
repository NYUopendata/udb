using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Cli.Teacher;
using NSubstitute;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class TeacherClassHourTransactionTests
{
    [Fact]
    public void Duplicate_guard_matches_prior_report_master_period_even_if_its_key_is_inactive()
    {
        var sql = TeacherClassHourTableGateway.BatchExistsSql;
        Assert.Contains("JOIN dbo.SYS_RPT_MST", sql, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("[YEAR] = @Year", sql, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("SEMESTER = @Semester", sql, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("ACTIVE", sql, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("TABLOCKX, HOLDLOCK", sql, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Existing_year_semester_source_batch_is_rejected_before_sequence_or_insert()
    {
        var fixture = new Fixture();
        fixture.Table.BatchExists(fixture.Context, "114", "1", "TVEDB").Returns(true);
        Assert.Throws<InvalidDataException>(() => fixture.Writer.Commit(fixture.Plan));
        fixture.Sequence.DidNotReceiveWithAnyArgs().GetsysKey(default!, default!, default);
        fixture.Table.DidNotReceiveWithAnyArgs().Insert(default!, default!, default!, default!);
        fixture.Context.DidNotReceive().Commit();
        fixture.Context.Received(1).Dispose();
    }

    [Fact]
    public void Bulk_insert_failure_cannot_commit_transaction()
    {
        var fixture = new Fixture();
        fixture.Sequence.GetsysKey(fixture.Context, "SEQ_RPT", 1).Returns(["000000000001"]);
        fixture.Table.When(x => x.Insert(fixture.Context, Arg.Any<IReadOnlyList<TeacherClassHourTargetRow>>(), Arg.Any<string[]>(), Arg.Any<string>()))
            .Do(_ => throw new IOException("bulk failed"));
        Assert.Throws<IOException>(() => fixture.Writer.Commit(fixture.Plan));
        fixture.Context.DidNotReceive().Commit();
        fixture.Context.Received(1).Dispose();
    }

    [Fact]
    public void Successful_batch_locks_checks_allocates_inserts_and_commits_once()
    {
        var fixture = new Fixture();
        fixture.Sequence.GetsysKey(fixture.Context, "SEQ_RPT", 1).Returns(["000000000001"]);
        Assert.Equal(1, fixture.Writer.Commit(fixture.Plan));
        Received.InOrder(() =>
        {
            fixture.Table.BatchExists(fixture.Context, "114", "1", "TVEDB");
            fixture.Sequence.GetsysKey(fixture.Context, "SEQ_RPT", 1);
            fixture.Table.Insert(fixture.Context, Arg.Any<IReadOnlyList<TeacherClassHourTargetRow>>(), Arg.Any<string[]>(), Arg.Any<string>());
            fixture.Context.Commit();
        });
    }

    private sealed class Fixture
    {
        public IAccountingDbContext Context { get; } = Substitute.For<IAccountingDbContext>();
        public IAccountingDbContextFactory Factory { get; } = Substitute.For<IAccountingDbContextFactory>();
        public ISysSequenceService Sequence { get; } = Substitute.For<ISysSequenceService>();
        public ITeacherClassHourTableGateway Table { get; } = Substitute.For<ITeacherClassHourTableGateway>();
        public TeacherClassHourWritePlan Plan { get; } = new("SIRD_TEACHER_STATISTICS", "114", "1", "TVEDB", new string('a', 64),
            [new TeacherClassHourTargetRow(2, "114", "1", "TVEDB", "0001", "某師", 0m, "T-1", "-", "N", "UNI-1", "RPT-114-1",
                Columns: Enumerable.Range(1, 45).ToDictionary(i => $"C{i}", i => (object?)null))]);
        public SqlTeacherClassHourPersistence Writer { get; }
        public Fixture()
        {
            Factory.Create().Returns(Context);
            Writer = new SqlTeacherClassHourPersistence(Factory, Sequence, Table, () => new DateTime(2026, 10, 8, 0, 0, 0));
        }
    }
}
