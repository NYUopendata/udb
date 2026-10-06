using System.Data;
using Dapper;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.Student;
using NSubstitute;

namespace IPWeb.AccountingImport.UnitTests;
public sealed class StatAccommodationStatusSchemaGuardTests
{
    internal static StatAccommodationStatusWritePlan Plan(int count = 1) => new("STAT_ACCOMMODATION_STATUS", false, Enumerable.Range(0, count).Select(i => new StatAccommodationStatusWriteRow(i, "AC0000000001", 1, "MASTER", "STAT", "UNI", "C", "N", 1, 2, 3, 4, 5, 6, 7, 8m, "Y", "N", "Robot", 1)).ToArray());
    [Theory]
    [InlineData("columns")]
    [InlineData("type")]
    [InlineData("length")]
    [InlineData("nullable")]
    [InlineData("precision")]
    [InlineData("scale")]
    [InlineData("PK")]
    [InlineData("identity")]
    public void Schema_mismatch_rejects_before_allocation(string mismatch)
    {
        var f = new Fixture(mismatch);
        var e = Assert.Throws<AccountingImportException>(() => f.Commit());
        Assert.Contains(e.Issues, x => x.Code == "TargetSchemaMismatch");
        Assert.Empty(f.Sequence.ReceivedCalls());
        f.Context.DidNotReceive().BulkInsert(Arg.Any<DataTable>());
        f.Context.DidNotReceive().Commit();
    }

    [Theory]
    [InlineData(null, -1, "SequenceMissing")]
    [InlineData(-2147483648L, -1, "SequenceExhausted")]
    [InlineData(-1L, -1, "SequenceExhausted")]
    [InlineData(2147483648L, -1, "SequenceExhausted")]
    [InlineData(10L, 10, "SequenceNotReady")]
    [InlineData(9L, 10, "SequenceNotReady")]
    public void Sequence_state_rejects_before_allocation(long? now, int max, string code)
    {
        var f = new Fixture(now: now, max: max);
        var e = Assert.Throws<AccountingImportException>(() => f.Commit());
        Assert.Contains(e.Issues, x => x.Code == code);
        Assert.Empty(f.Sequence.ReceivedCalls());
        f.Context.DidNotReceive().BulkInsert(Arg.Any<DataTable>());
        f.Context.DidNotReceive().Commit();
    }

    [Fact]
    public void Beyond_terminal_capacity_rejects_without_overflow()
    {
        var f = new Fixture(now: 2147483647);
        var e = Assert.Throws<AccountingImportException>(() => f.Commit(2));
        Assert.Contains(e.Issues, x => x.Code == "SequenceExhausted");
        Assert.Empty(f.Sequence.ReceivedCalls());
        f.Context.DidNotReceive().BulkInsert(Arg.Any<DataTable>());
        f.Context.DidNotReceive().Commit();
    }

    [Theory]
    [InlineData(2147483646L, 2147483646)]
    [InlineData(2147483647L, 2147483647)]
    public void Readiness_allows_last_two_legal_keys(long now, int rpt)
    {
        var f = new Fixture(now: now);
        f.Commit();
        Assert.Contains(f.Commands, c => c.Contains("MAX(RPT_SEQ)", StringComparison.Ordinal));
        Assert.Contains(f.Commands, c => c.Contains("UPDLOCK", StringComparison.Ordinal));
        Assert.Equal(rpt, Assert.Single(f.Tables).Rows[0]["RPT_SEQ"]);
        f.Context.Received(1).Commit();
    }

    [Fact]
    public void Returned_key_count_guard_precedes_bulk()
    {
        var f = new Fixture();
        f.Sequence.GetsysKey(f.Context, "SEQ_RPT", 1).Returns([]);
        var e = Assert.Throws<AccountingImportException>(() => f.Commit());
        Assert.Contains(e.Issues, x => x.Code == "SequenceAllocationMismatch");
        f.Context.DidNotReceive().BulkInsert(Arg.Any<DataTable>());
        f.Context.DidNotReceive().Commit();
    }

    [Theory]
    [InlineData(true, ReportPersistenceTarget.Mssql)]
    [InlineData(false, ReportPersistenceTarget.Json)]
    public void Target_and_preview_reject_before_connection(bool dry, ReportPersistenceTarget target)
    {
        var f = new Fixture();
        var e = Assert.Throws<AccountingImportException>(() => new SqlStatAccommodationStatusPersistence(f.Factory, f.Sequence).Commit(Plan()with { DryRun = dry }, new([], target)));
        Assert.Contains(e.Issues, x => x.Code == "PersistenceTargetMismatch");
        f.Factory.DidNotReceive().Create();
    }

    internal sealed class Fixture
    {
        public IAccountingDbContextFactory Factory { get; } = Substitute.For<IAccountingDbContextFactory>();
        public IAccountingDbContext Context { get; } = Substitute.For<IAccountingDbContext>();
        public ISysSequenceService Sequence { get; } = Substitute.For<ISysSequenceService>();
        public List<string> Commands { get; } = [];
        public List<DataTable> Tables { get; } = [];

        public Fixture(string mismatch = "", long? now = 1, int max = 0)
        {
            var metadata = new DataTable();
            foreach (var c in new[]
            {
                ("Name", typeof(string)),
                ("Type", typeof(string)),
                ("Length", typeof(short)),
                ("Precision", typeof(byte)),
                ("Scale", typeof(byte)),
                ("Nullable", typeof(bool)),
                ("Identity", typeof(bool)),
                ("PrimaryKeyOrdinal", typeof(int))
            }

            )
                metadata.Columns.Add(c.Item1, c.Item2);
            using var schema = StatAccommodationStatusDataTable.Create([]);
            foreach (DataColumn c in schema.Columns)
            {
                var integer = c.DataType == typeof(int);
                var dec = c.DataType == typeof(decimal);
                metadata.Rows.Add(c.ColumnName, integer ? "int" : dec ? "decimal" : "varchar", (short)(integer ? 4 : dec ? 9 : c.MaxLength), (byte)(integer || dec ? 10 : 0), (byte)(dec ? 4 : 0), c.AllowDBNull, false, c.Ordinal == 0 ? 1 : 0);
            }

            if (mismatch == "columns")
                metadata.Rows.RemoveAt(20);
            if (mismatch == "type")
                metadata.Rows[6]["Type"] = "nvarchar";
            if (mismatch == "length")
                metadata.Rows[6]["Length"] = (short)24;
            if (mismatch == "nullable")
                metadata.Rows[6]["Nullable"] = false;
            if (mismatch == "precision")
                metadata.Rows[12]["Precision"] = (byte)18;
            if (mismatch == "scale")
                metadata.Rows[12]["Scale"] = (byte)2;
            if (mismatch == "identity")
                metadata.Rows[0]["Identity"] = true;
            if (mismatch == "PK")
                metadata.Rows[0]["PrimaryKeyOrdinal"] = 0;
            var conn = Substitute.For<IDbConnection>();
            conn.State.Returns(ConnectionState.Open);
            Context.Connection.Returns(conn);
            Factory.Create().Returns(Context);
            conn.CreateCommand().Returns(_ =>
            {
                var cmd = Substitute.For<IDbCommand>();
                cmd.CreateParameter().Returns(_ => new Microsoft.Data.SqlClient.SqlParameter());
                cmd.Parameters.Returns(Substitute.For<IDataParameterCollection>());
                cmd.ExecuteReader(Arg.Any<CommandBehavior>()).Returns(_ =>
                {
                    Commands.Add(cmd.CommandText);
                    return metadata.CreateDataReader();
                });
                cmd.ExecuteScalar().Returns(_ =>
                {
                    Commands.Add(cmd.CommandText);
                    return cmd.CommandText.Contains("MAX(RPT_SEQ)") ? (object)max : now is null ? null : now.Value;
                });
                return cmd;
            });
            Sequence.GetsysKey(Context, "SEQ_RPT", Arg.Any<int>()).Returns(c => Enumerable.Range(1, c.ArgAt<int>(2)).Select(i => ((now ?? 0) + i).ToString("X12")).ToArray());
            Context.When(c => c.BulkInsert(Arg.Any<DataTable>())).Do(c => Tables.Add(c.Arg<DataTable>().Copy()));
        }

        public StatAccommodationStatusPersistenceResult Commit(int count = 1) => new SqlStatAccommodationStatusPersistence(Factory, Sequence).Commit(Plan(count), new([], ReportPersistenceTarget.Mssql));
    }
}
