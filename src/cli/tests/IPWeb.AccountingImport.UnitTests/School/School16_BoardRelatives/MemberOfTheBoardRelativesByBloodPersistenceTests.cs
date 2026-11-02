using System.Data;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.School;
using NSubstitute;
namespace IPWeb.AccountingImport.UnitTests;

public sealed class MemberOfTheBoardRelativesByBloodPersistenceTests
{
    internal static MemberOfTheBoardRelativesByBloodWritePlan Plan(int count = 1) => new(false, "original.xlsx", Enumerable.Range(0, count).Select(i => new MemberOfTheBoardRelativesByBloodPlanRow(i, 1, "MOE", 113, "U", i, "N", "Robot", 1)).ToArray(), []);
    internal static ImportRequest Request() => new("normalized.xlsx", null, false, "json", "manifest.json", ReportPersistenceTarget.Mssql, null);
    [Theory]
    [InlineData("columns")]
    [InlineData("name")]
    [InlineData("type")]
    [InlineData("length")]
    [InlineData("nullable")]
    [InlineData("precision")]
    [InlineData("scale")]
    [InlineData("nonidentity")]
    [InlineData("otheridentity")]
    [InlineData("pk2")]
    [InlineData("pkmissing")]
    [InlineData("codepage")]
    public void Exact_lowercase_schema_identity_and_single_PK_are_required(string mismatch) { var f = new Fixture(mismatch: mismatch); var e = Assert.Throws<AccountingImportException>(() => f.Commit()); Assert.Contains(e.Issues, x => x.Code == "TargetSchemaMismatch"); Assert.Empty(f.Tables); f.Context.DidNotReceive().Commit(); }
    [Theory]
    [InlineData(0L, 1L)]
    [InlineData(1L, 2L)]
    [InlineData(-1L, 1L)]
    public void Only_identity_seed_one_increment_one_is_supported(long seed, long increment) { var f = new Fixture(seed: seed, increment: increment); var e = Assert.Throws<AccountingImportException>(() => f.Commit()); Assert.Contains(e.Issues, x => x.Code == "IdentityConfigurationMismatch"); Assert.Empty(f.Tables); }
    [Theory]
    [InlineData(-1L)]
    [InlineData(0L)]
    [InlineData(2147483648L)]
    public void Invalid_identity_last_value_rejected(long last) { var f = new Fixture(last: last); var e = Assert.Throws<AccountingImportException>(() => f.Commit()); Assert.Contains(e.Issues, x => x.Code == "IdentityStateInvalid"); Assert.Empty(f.Tables); }
    [Theory]
    [InlineData(2147483647L, 1)]
    [InlineData(2147483646L, 2)]
    public void Identity_capacity_uses_long_and_stops_nonempty_overflow(long last, int count) { var f = new Fixture(last: last); var e = Assert.Throws<AccountingImportException>(() => f.Commit(count)); Assert.Contains(e.Issues, x => x.Code == "IdentityExhausted"); Assert.Empty(f.Tables); }
    [Fact] public void Last_legal_identity_available_without_consuming_SEQ_or_rewriting_local_zero() { var f = new Fixture(last: 2147483646); var result = f.Commit(); Assert.True(result.HasDatabaseSideEffects); var t = Assert.Single(f.Tables); Assert.Equal(0, t.Rows[0]["rpt_seq"]); AssertNoSequence(f.Commands); Assert.Contains(f.Commands, x => x.Contains("sys.identity_columns")); f.Context.Received(1).Commit(); }
    [Fact] public void Pristine_identity_null_last_uses_seed_and_bulk_keeps_local_sequence() { var f = new Fixture(last: null, rpt: null); f.Commit(2); var t = Assert.Single(f.Tables); Assert.Equal([0, 1], t.Rows.Cast<DataRow>().Select(x => (int)x["rpt_seq"])); AssertNoSequence(f.Commands); f.Context.Received(1).Commit(); }
    [Fact] public void Rollback_gap_metadata_not_max_RptSeq_defines_remaining_capacity() { var f = new Fixture(last: 2147483647, rpt: 1); var e = Assert.Throws<AccountingImportException>(() => f.Commit()); Assert.Contains(e.Issues, x => x.Code == "IdentityExhausted"); Assert.DoesNotContain(f.Commands, x => x.Contains("MAX(")); }
    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Existing_nonpositive_identity_rows_rejected(int rpt) { var f = new Fixture(rpt: rpt); var e = Assert.Throws<AccountingImportException>(() => f.Commit()); Assert.Contains(e.Issues, x => x.Code == "ExistingReportSequenceInvalid"); Assert.Empty(f.Tables); }
    [Fact] public void Terminal_identity_empty_plan_is_successful_no_bulk_or_identity_advance() { var f = new Fixture(last: int.MaxValue); var result = f.Commit(0); Assert.Equal("mssql", result.Provider); Assert.Equal(0, result.CommittedRowCount); Assert.Empty(f.Tables); AssertNoSequence(f.Commands); f.Context.Received(1).Commit(); }
    [Fact] public void One_clock_for_whole_batch_uses_legacy_slashes_and_whole_seconds() { var f = new Fixture(); var clocks = 0; new SqlMemberOfTheBoardRelativesByBloodPersistence(f.Factory, () => { clocks++; return new DateTime(2026, 10, 6, 12, 34, 56).AddMilliseconds(789); }).Commit(Plan(2), Request()); Assert.Equal(1, clocks); Assert.Equal(["2026/10/06 12:34:56", "2026/10/06 12:34:56"], Assert.Single(f.Tables).Rows.Cast<DataRow>().Select(x => (string)x["trx_date"])); }
    [Theory]
    [InlineData(true, ReportPersistenceTarget.Mssql)]
    [InlineData(false, ReportPersistenceTarget.Json)]
    public void Target_guard_precedes_connection(bool dry, ReportPersistenceTarget target) { var f = new Fixture(); var e = Assert.Throws<AccountingImportException>(() => new SqlMemberOfTheBoardRelativesByBloodPersistence(f.Factory).Commit(Plan() with { DryRun = dry }, Request() with { Target = target })); Assert.Contains(e.Issues, x => x.Code == "PersistenceTargetMismatch"); f.Factory.DidNotReceive().Create(); }
    [Theory]
    [InlineData("𠀀", "UnrepresentableVarchar")]
    [InlineData("理", "UnrepresentableVarchar")]
    [InlineData("學學學學學學學學學學學學學", "VarcharByteLengthExceeded")]
    public void Exact_CP950_roundtrip_and_actual_bytes_required(string key, string code) { var f = new Fixture(); var plan = Plan(); plan = plan with { Rows = [plan.Rows[0] with { UniversityKey = key }] }; var e = Assert.Throws<AccountingImportException>(() => new SqlMemberOfTheBoardRelativesByBloodPersistence(f.Factory).Commit(plan, Request())); Assert.Contains(e.Issues, x => x.Code == code); Assert.Empty(f.Tables); }
    [Fact] public void Bulk_failure_disposes_transaction_without_commit_or_sequence_repair() { var f = new Fixture(); f.Context.When(x => x.BulkInsert(Arg.Any<DataTable>())).Do(_ => throw new InvalidOperationException("CHECK")); Assert.Equal("CHECK", Assert.Throws<InvalidOperationException>(() => f.Commit()).Message); f.Context.DidNotReceive().Commit(); f.Context.Received(1).Dispose(); AssertNoSequence(f.Commands); }
    private static void AssertNoSequence(IEnumerable<string> commands) => Assert.DoesNotContain(commands, x => x.Contains("SEQ_RPT") || x.Contains("SYS_SEQUENCE") || x.Contains("RESEED"));
    internal sealed class Fixture
    {
        public IAccountingDbContextFactory Factory { get; } = Substitute.For<IAccountingDbContextFactory>(); public IAccountingDbContext Context { get; } = Substitute.For<IAccountingDbContext>(); public List<DataTable> Tables { get; } = []; public List<string> Commands { get; } = [];
        public Fixture(string mismatch = "", long? last = 1, long seed = 1, long increment = 1, int? rpt = 1)
        {
            var metadata = new DataTable(); foreach (var c in new[] { ("Name", typeof(string)), ("Type", typeof(string)), ("Length", typeof(short)), ("Precision", typeof(byte)), ("Scale", typeof(byte)), ("Nullable", typeof(bool)), ("Identity", typeof(bool)), ("CodePage", typeof(int)), ("PrimaryKeyOrdinal", typeof(int)) }) metadata.Columns.Add(c.Item1, c.Item2);
            string[] names = ["rpt_seq", "serial_number", "data_source", "year", "university_key", "count", "active", "trx_date", "trx_user", "trx_user_serial_key"]; int[] lengths = [4, 4, 25, 4, 25, 4, 1, 19, 12, 4];
            for (var i = 0; i < 10; i++) { bool integer = i is 0 or 1 or 3 or 5 or 9; metadata.Rows.Add(names[i], integer ? "int" : "varchar", (short)lengths[i], (byte)(integer ? 10 : 0), (byte)0, false, i == 0, integer ? 0 : 950, i == 0 ? 1 : 0); }
            if (mismatch == "columns") metadata.Rows.RemoveAt(9); if (mismatch == "name") metadata.Rows[8]["Name"] = "TRX_USER_KEY"; if (mismatch == "type") metadata.Rows[2]["Type"] = "nvarchar"; if (mismatch == "length") metadata.Rows[2]["Length"] = (short)12; if (mismatch == "nullable") metadata.Rows[5]["Nullable"] = true; if (mismatch == "precision") metadata.Rows[0]["Precision"] = (byte)18; if (mismatch == "scale") metadata.Rows[0]["Scale"] = (byte)1; if (mismatch == "nonidentity") metadata.Rows[0]["Identity"] = false; if (mismatch == "otheridentity") metadata.Rows[1]["Identity"] = true; if (mismatch == "pk2") metadata.Rows[1]["PrimaryKeyOrdinal"] = 2; if (mismatch == "pkmissing") metadata.Rows[0]["PrimaryKeyOrdinal"] = 0; if (mismatch == "codepage") metadata.Rows[4]["CodePage"] = 1252;
            var identity = new DataTable(); identity.Columns.Add("SeedValue", typeof(long)); identity.Columns.Add("IncrementValue", typeof(long)); identity.Columns.Add("LastValue", typeof(long)); identity.Rows.Add(seed, increment, (object?)last ?? DBNull.Value);
            var persisted = new DataTable(); persisted.Columns.Add("rpt_seq", typeof(int)); if (rpt is not null) persisted.Rows.Add(rpt);
            var connection = Substitute.For<IDbConnection>(); connection.State.Returns(ConnectionState.Open); Context.Connection.Returns(connection); Factory.Create().Returns(Context);
            connection.CreateCommand().Returns(_ => { var cmd = Substitute.For<IDbCommand>(); cmd.CreateParameter().Returns(_ => new Microsoft.Data.SqlClient.SqlParameter()); cmd.Parameters.Returns(Substitute.For<IDataParameterCollection>()); cmd.ExecuteReader(Arg.Any<CommandBehavior>()).Returns(_ => { Commands.Add(cmd.CommandText); return (cmd.CommandText.Contains("sys.identity_columns") ? identity : cmd.CommandText.Contains("sys.columns") ? metadata : persisted).CreateDataReader(); }); return cmd; }); Context.When(x => x.BulkInsert(Arg.Any<DataTable>())).Do(x => Tables.Add(x.Arg<DataTable>().Copy()));
        }
        public MemberOfTheBoardRelativesByBloodPersistenceResult Commit(int count = 1) => new SqlMemberOfTheBoardRelativesByBloodPersistence(Factory).Commit(Plan(count), Request());
    }
}
