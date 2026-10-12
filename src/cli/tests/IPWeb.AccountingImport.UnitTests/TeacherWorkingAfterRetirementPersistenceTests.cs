using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Cli.Teacher;
using NSubstitute;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class TeacherWorkingAfterRetirementPersistenceTests
{
    [Fact]
    public void Insert_table_uses_formal_audit_column_and_omits_identity()
    {
        using var data = TeacherWorkingAfterRetirementTableGateway.CreateDataTable(
            [Target("regular", 3)], "2026/10/12 11:00:00");
        Assert.Equal("dbo.SIRD_WORKING_AFTER_RETIREMENT", data.TableName);
        Assert.Equal(["serial_number", "year", "data_source", "university_key", "position",
                "count", "active", "trx_date", "trx_user", "trx_user_serial_key"],
            data.Columns.Cast<System.Data.DataColumn>().Select(column => column.ColumnName));
        Assert.False(data.Columns.Contains("rpt_seq"));
        Assert.False(data.Columns.Contains("TRX_USER_KEY"));
        Assert.Equal("Robot", data.Rows[0]["trx_user"]);
        Assert.Equal("N", data.Rows[0]["active"]);
    }

    [Fact]
    public void Existing_same_count_ignores_without_insert_or_active_update()
    {
        var fixture = new Fixture();
        fixture.Table.ReadExisting(fixture.Context,
            Arg.Any<IReadOnlyList<TeacherWorkingAfterRetirementTargetRow>>())
            .Returns([fixture.Existing("regular", 3)]);
        var result = fixture.Writer.Commit([Process("regular", 3)],
            new TeacherWorkingAfterRetirementContractBoundary());
        Assert.Equal(0, result.ExitCode);
        Assert.Equal("ignored", Assert.Single(result.Rows).Status);
        Assert.Equal(0, result.Written);
        fixture.Table.DidNotReceiveWithAnyArgs().Insert(default!, default!, default!);
        fixture.Context.Received(1).Commit();
    }

    [Fact]
    public void Existing_different_count_rejects_whole_batch()
    {
        var fixture = new Fixture();
        fixture.Table.ReadExisting(fixture.Context,
            Arg.Any<IReadOnlyList<TeacherWorkingAfterRetirementTargetRow>>())
            .Returns([fixture.Existing("regular", 4)]);
        var result = fixture.Writer.Commit([Process("regular", 3), Process("vocational", 2)],
            new TeacherWorkingAfterRetirementContractBoundary());
        Assert.Equal(2, result.ExitCode);
        Assert.Equal("rejected", result.TransactionStatus);
        Assert.All(result.Rows, row => Assert.Equal("rejected", row.Status));
        fixture.Table.DidNotReceiveWithAnyArgs().Insert(default!, default!, default!);
        fixture.Context.DidNotReceive().Commit();
        fixture.Context.Received(1).Dispose();
    }

    [Fact]
    public void Partial_existing_inserts_only_missing_position()
    {
        var fixture = new Fixture();
        fixture.Table.ReadExisting(fixture.Context,
            Arg.Any<IReadOnlyList<TeacherWorkingAfterRetirementTargetRow>>())
            .Returns([fixture.Existing("regular", 3)]);
        var result = fixture.Writer.Commit([Process("regular", 3), Process("vocational", 2)],
            new TeacherWorkingAfterRetirementContractBoundary());
        Assert.Equal(0, result.ExitCode);
        Assert.Equal(1, result.Written);
        Assert.Equal(["ignored", "written"], result.Rows.Select(row => row.Status));
        fixture.Table.Received(1).Insert(fixture.Context,
            Arg.Is<IReadOnlyList<TeacherWorkingAfterRetirementTargetRow>>(
                rows => rows.Count == 1 && rows[0].Position == "vocational"
                    && rows[0].Active == "N"), "2026/10/12 11:00:00");
        fixture.Context.Received(1).Commit();
    }

    [Fact]
    public void Insert_failure_returns_rolled_back_and_leaves_transaction_uncommitted()
    {
        var fixture = new Fixture();
        fixture.Table.When(table => table.Insert(fixture.Context,
                Arg.Any<IReadOnlyList<TeacherWorkingAfterRetirementTargetRow>>(),
                Arg.Any<string>()))
            .Do(_ => throw new InvalidOperationException("injected SQL fault"));
        var result = fixture.Writer.Commit([Process("regular", 3)],
            new TeacherWorkingAfterRetirementContractBoundary());
        Assert.Equal(2, result.ExitCode);
        Assert.Equal("rolled_back", result.TransactionStatus);
        Assert.Equal("rolled_back", Assert.Single(result.Rows).Status);
        fixture.Context.DidNotReceive().Commit();
        fixture.Context.Received(1).Dispose();
    }

    private static TeacherWorkingAfterRetirementTargetRow Target(string position, int count)
        => new(1, 114, "MOE", "1001", "0000000AD147", position, count, "N");

    private static TeacherWorkingAfterRetirementProcessRow Process(string position, int count)
        => new(new TeacherWorkingAfterRetirementSourceRow(19,
                ["114", "私立", "一般大學", "1001", "東海大學", "5", "3", "2", "0"]),
            Target(position, count), "ready", "");

    private sealed class Fixture
    {
        public IAccountingDbContext Context { get; } = Substitute.For<IAccountingDbContext>();
        public IAccountingDbContextFactory Factory { get; } = Substitute.For<IAccountingDbContextFactory>();
        public ITeacherWorkingAfterRetirementTableGateway Table { get; }
            = Substitute.For<ITeacherWorkingAfterRetirementTableGateway>();
        public SqlTeacherWorkingAfterRetirementPersistence Writer { get; }

        public Fixture()
        {
            Factory.Create().Returns(Context);
            Table.ReadExisting(Context,
                Arg.Any<IReadOnlyList<TeacherWorkingAfterRetirementTargetRow>>())
                .Returns([]);
            Writer = new(Factory, Table, () => new DateTime(2026, 10, 12, 11, 0, 0));
        }

        public TeacherWorkingAfterRetirementExistingProjection Existing(string position, int count)
            => new()
            {
                SerialNumber = 1, Year = 114, DataSource = "MOE",
                UniversityKey = "0000000AD147", Position = position, Count = count, Active = "Y"
            };
    }
}
