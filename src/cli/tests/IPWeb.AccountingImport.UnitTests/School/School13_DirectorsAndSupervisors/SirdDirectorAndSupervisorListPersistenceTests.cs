using System.Data;
using System.Text.Json;
using IPWeb.ReportImport.Cli.Accounting;
using IPWeb.ReportImport.Cli.Infrastructure.Batch;
using IPWeb.ReportImport.Cli.Infrastructure.Database;
using IPWeb.ReportImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.School;
using NSubstitute;
namespace IPWeb.AccountingImport.UnitTests;

public sealed class SirdDirectorAndSupervisorListPersistenceTests
{
    internal static SirdDirectorAndSupervisorListWritePlan Plan(int count = 1) => new(false, "original.xlsx", Enumerable.Range(0, count).Select(i => new SirdDirectorAndSupervisorListPlanRow(i, "", 1, "114", "HEDB", "U", "法人", "Director", "Male", "姓名", "3", "2022/01/01", "2026/01/01", "Y", "N", "Robot", 1)).ToArray(), []);
    private static ImportRequest Request(ReportPersistenceTarget target = ReportPersistenceTarget.Mssql) => new("normalized.xlsx", null, target == ReportPersistenceTarget.Json, "json", "manifest.json", target, "output.json");
    [Theory]
    [InlineData("columns")]
    [InlineData("name")]
    [InlineData("type")]
    [InlineData("length")]
    [InlineData("nullable")]
    [InlineData("precision")]
    [InlineData("scale")]
    [InlineData("identity")]
    [InlineData("pk2")]
    [InlineData("pkfirst")]
    public void Exact_nvarchar_schema_and_single_PK_reject_before_allocation(string mismatch)
    { var f = new Fixture(mismatch: mismatch); var ex = Assert.Throws<AccountingImportException>(() => f.Commit()); Assert.Contains(ex.Issues, i => i.Code == "TargetSchemaMismatch"); Assert.Empty(f.Sequence.ReceivedCalls()); Assert.Empty(f.Tables); f.Context.DidNotReceive().Commit(); }
    [Theory]
    [InlineData(null, "SequenceMissing")]
    [InlineData(-1L, "SequenceExhausted")]
    [InlineData(-2147483648L, "SequenceExhausted")]
    [InlineData(2147483648L, "SequenceExhausted")]
    public void Current_allocator_domain_rejects_before_allocation(long? current, string code)
    { var f = new Fixture(now: current); var ex = Assert.Throws<AccountingImportException>(() => f.Commit()); Assert.Contains(ex.Issues, i => i.Code == code); Assert.Empty(f.Sequence.ReceivedCalls()); Assert.Empty(f.Tables); }
    [Fact]
    public void Batch_beyond_last_legal_key_fails_without_wraparound()
    { var f = new Fixture(now: int.MaxValue); var ex = Assert.Throws<AccountingImportException>(() => f.Commit(2)); Assert.Contains(ex.Issues, i => i.Code == "SequenceExhausted"); Assert.Empty(f.Sequence.ReceivedCalls()); Assert.Empty(f.Tables); }
    [Theory]
    [InlineData("bad")]
    [InlineData("000000000000")]
    [InlineData("000080000001")]
    [InlineData("1")]
    [InlineData("00000000000G")]
    public void Invalid_persisted_business_key_is_not_ignored(string key)
    { var f = new Fixture(keys: [key]); var ex = Assert.Throws<AccountingImportException>(() => f.Commit()); Assert.Contains(ex.Issues, i => i.Code == "ExistingBusinessKeyInvalid"); Assert.Empty(f.Sequence.ReceivedCalls()); Assert.Empty(f.Tables); }
    [Fact]
    public void Readiness_requires_global_key_not_a_reset_batch_sequence()
    { var f = new Fixture(now: 4, keys: ["000000000005"], rpt: 4); var ex = Assert.Throws<AccountingImportException>(() => f.Commit()); Assert.Contains(ex.Issues, i => i.Code == "SequenceNotReady"); Assert.Empty(f.Sequence.ReceivedCalls()); Assert.DoesNotContain(f.Commands, c => c.Contains("MAX(RPT_SEQ)", StringComparison.OrdinalIgnoreCase)); }
    [Fact]
    public void Global_RPT_SEQ_is_decoded_business_key_minus_one()
    { var f = new Fixture(now: 100, keys: ["000000000064"], rpt: 99); f.Commit(2); var rows = Assert.Single(f.Tables).Rows; Assert.Equal([100, 101], rows.Cast<DataRow>().Select(r => (int)r["RPT_SEQ"])); Assert.Equal(["000000000065", "000000000066"], rows.Cast<DataRow>().Select(r => (string)r["DIRECTOR_AND_SUPERVISOR_KEY"])); Assert.Contains(f.Commands, c => c.Contains("DIRECTOR_AND_SUPERVISOR_KEY", StringComparison.Ordinal)); Assert.DoesNotContain(f.Commands, c => c.Contains("MAX(RPT_SEQ)", StringComparison.OrdinalIgnoreCase)); }
    [Theory]
    [InlineData(2147483646L, "00007FFFFFFF")]
    [InlineData(2147483647L, "000080000000")]
    public void Last_two_legal_allocator_values_are_allowed(long now, string key)
    { var f = new Fixture(now: now); f.Commit(); var row = Assert.Single(Assert.Single(f.Tables).Rows.Cast<DataRow>()); Assert.Equal(checked((int)now), row["RPT_SEQ"]); Assert.Equal(key, row["DIRECTOR_AND_SUPERVISOR_KEY"]); Assert.Contains(f.Commands, c => c.Contains("UPDLOCK")); f.Context.Received(1).Commit(); }
    [Theory]
    [InlineData("bad")]
    [InlineData("000000000000")]
    [InlineData("000080000001")]
    [InlineData("2")]
    [InlineData("000000000003")]
    [InlineData("000000000001")]
    public void Malformed_out_of_range_or_noncontiguous_allocation_fails_before_bulk(string key)
    { var f = new Fixture(); f.Sequence.GetsysKey(f.Context, "SEQ_RPT", 1).Returns([key]); var ex = Assert.Throws<AccountingImportException>(() => f.Commit()); Assert.Contains(ex.Issues, i => i.Code == "SequenceAllocationMismatch"); Assert.Empty(f.Tables); f.Context.DidNotReceive().Commit(); }
    [Fact]
    public void Duplicate_allocated_keys_fail_before_bulk()
    { var f = new Fixture(); f.Sequence.GetsysKey(f.Context, "SEQ_RPT", 2).Returns(["000000000002", "000000000002"]); var ex = Assert.Throws<AccountingImportException>(() => f.Commit(2)); Assert.Contains(ex.Issues, i => i.Code == "SequenceAllocationMismatch"); Assert.Empty(f.Tables); }
    [Fact]
    public void Incorrect_allocation_count_fails_before_bulk()
    { var f = new Fixture(); f.Sequence.GetsysKey(f.Context, "SEQ_RPT", 1).Returns([]); var ex = Assert.Throws<AccountingImportException>(() => f.Commit()); Assert.Contains(ex.Issues, i => i.Code == "SequenceAllocationMismatch"); Assert.Empty(f.Tables); }
    [Theory]
    [InlineData(true, ReportPersistenceTarget.Mssql)]
    [InlineData(false, ReportPersistenceTarget.Json)]
    public void Preview_target_rejected_before_connection(bool dry, ReportPersistenceTarget target)
    { var f = new Fixture(); var ex = Assert.Throws<AccountingImportException>(() => new SqlSirdDirectorAndSupervisorListPersistence(f.Factory, f.Sequence).Commit(Plan() with { DryRun = dry }, Request(target))); Assert.Contains(ex.Issues, i => i.Code == "PersistenceTargetMismatch"); f.Factory.DidNotReceive().Create(); }
    [Fact]
    public void One_batch_clock_and_nullable_schema_materialize_before_one_bulk()
    { var f = new Fixture(); var calls = 0; new SqlSirdDirectorAndSupervisorListPersistence(f.Factory, f.Sequence, () => new DateTime(2026, 10, 6, 0, 0, calls++)).Commit(Plan(2), Request()); var t = Assert.Single(f.Tables); Assert.Equal(1, calls); Assert.Equal(["2026/10/06 00:00:00", "2026/10/06 00:00:00"], t.Rows.Cast<DataRow>().Select(r => (string)r["TRX_DATE"])); Assert.All(t.Rows.Cast<DataRow>(), r => Assert.Equal("114", r["YEAR"])); f.Context.Received(1).Commit(); }
    [Fact]
    public void Late_period_length_error_materializes_before_first_bulk()
    { var f = new Fixture(); var p = Plan(2); p = p with { Rows = [p.Rows[0], p.Rows[1] with { Period = "1234" }] }; Assert.Throws<ArgumentException>(() => new SqlSirdDirectorAndSupervisorListPersistence(f.Factory, f.Sequence).Commit(p, Request())); Assert.Empty(f.Tables); f.Context.DidNotReceive().Commit(); }
    [Fact] public void Persisted_RPT_SEQ_must_match_decoded_key_minus_one() { var f = new Fixture(rpt: 999); var ex = Assert.Throws<AccountingImportException>(() => f.Commit()); Assert.Contains(ex.Issues, i => i.Code == "ExistingReportSequenceMismatch"); Assert.Empty(f.Sequence.ReceivedCalls()); Assert.Empty(f.Tables); }
    [Fact] public void Empty_plan_allocates_zero_and_never_creates_fake_row() { var f = new Fixture(); var result = f.Commit(0); Assert.Equal("mssql", result.Provider); Assert.Equal(0, result.PreparedRowCount); Assert.Equal(0, result.CommittedRowCount); f.Sequence.Received(1).GetsysKey(f.Context, "SEQ_RPT", 0); Assert.Empty(Assert.Single(f.Tables).Rows); f.Context.Received(1).Commit(); }
    [Fact] public void Unicode_name_and_corporate_and_nullable_Name_survive_DataTable() { var f = new Fixture(); var plan = Plan(2); plan = plan with { Rows = [plan.Rows[0] with { Name = "𠀀董事", CorporateName = "學校法人" }, plan.Rows[1] with { Name = null }] }; new SqlSirdDirectorAndSupervisorListPersistence(f.Factory, f.Sequence).Commit(plan, Request()); var t = Assert.Single(f.Tables); Assert.Equal("𠀀董事", t.Rows[0]["NAME"]); Assert.Equal("學校法人", t.Rows[0]["CORPORATE_NAME"]); Assert.Equal(DBNull.Value, t.Rows[1]["NAME"]); }
    [Fact]
    public void Production_identity_is_not_written_or_compared_to_business_sequence()
    { var f = new Fixture(productionIdentity: true, rpt: 999); f.Commit(); Assert.False(Assert.Single(f.Tables).Columns.Contains("RPT_SEQ")); f.Context.Received(1).Commit(); }
    [Fact]
    public void Production_identity_still_rejects_sequence_behind_existing_business_key()
    { var f = new Fixture(productionIdentity: true, now: 4, keys: ["000000000005"], rpt: 999); var ex = Assert.Throws<AccountingImportException>(() => f.Commit()); Assert.Contains(ex.Issues, i => i.Code == "SequenceNotReady"); Assert.Empty(f.Sequence.ReceivedCalls()); }
    internal sealed class Fixture
    {
        public IAccountingDbContextFactory Factory { get; } = Substitute.For<IAccountingDbContextFactory>(); public IAccountingDbContext Context { get; } = Substitute.For<IAccountingDbContext>(); public ISysSequenceService Sequence { get; } = Substitute.For<ISysSequenceService>(); public List<string> Commands { get; } = []; public List<DataTable> Tables { get; } = [];
        public IReportBatchService? Batch { get; set; }
        public Fixture(string mismatch = "", long? now = 1, string[]? keys = null, int rpt = 0, bool productionIdentity = false, string? batchColumn = null)
        {
            var metadata = new DataTable(); foreach (var p in new[] { ("Name", typeof(string)), ("Type", typeof(string)), ("Length", typeof(short)), ("Precision", typeof(byte)), ("Scale", typeof(byte)), ("Nullable", typeof(bool)), ("Identity", typeof(bool)), ("PrimaryKeyOrdinal", typeof(int)) }) metadata.Columns.Add(p.Item1, p.Item2);
            string[] names = ["RPT_SEQ", "DIRECTOR_AND_SUPERVISOR_KEY", "DIRECTOR_AND_SUPERVISOR_SERIAL_KEY", "YEAR", "DATA_SOURCE", "UNIVERSITY_KEY", "CORPORATE_NAME", "STATUS", "GENDER", "NAME", "PERIOD", "BEGIN_DATE", "END_DATE", "HAVE_DATA", "ACTIVE", "TRX_DATE", "TRX_USER_KEY", "TRX_USER_SERIAL_KEY"]; int[] lengths = [4, 24, 4, 24, 24, 24, 200, 60, 24, 200, 6, 200, 200, 2, 2, 38, 24, 4];
            for (var i = 0; i < names.Length; i++) { var integer = i is 0 or 2 or 17; metadata.Rows.Add(names[i], integer ? "int" : "nvarchar", (short)lengths[i], (byte)(integer ? 10 : 0), (byte)0, i == 9, false, i == 0 ? 1 : 0); }
            if (mismatch == "columns") metadata.Rows.RemoveAt(17); if (mismatch == "name") metadata.Rows[7]["Name"] = "WRONG"; if (mismatch == "type") metadata.Rows[7]["Type"] = "varchar"; if (mismatch == "length") metadata.Rows[7]["Length"] = (short)30; if (mismatch == "nullable") metadata.Rows[9]["Nullable"] = false; if (mismatch == "precision") metadata.Rows[0]["Precision"] = (byte)18; if (mismatch == "scale") metadata.Rows[0]["Scale"] = (byte)2; if (mismatch == "identity") metadata.Rows[2]["Identity"] = true; if (mismatch == "pk2") metadata.Rows[1]["PrimaryKeyOrdinal"] = 2; if (mismatch == "pkfirst") metadata.Rows[0]["PrimaryKeyOrdinal"] = 0;
            if (productionIdentity) metadata.Rows[0]["Identity"] = true;
            if (batchColumn is not null) metadata.Rows.Add(batchColumn == "name" ? "BATCH_KEY" : "BATCH_ID", batchColumn == "type" ? "int" : "bigint", (short)(batchColumn == "type" ? 4 : 8), (byte)(batchColumn == "type" ? 10 : 19), (byte)0, batchColumn != "notnull", batchColumn == "identity", batchColumn == "pk" ? 2 : 0);
            var persisted = new DataTable(); persisted.Columns.Add("RPT_SEQ", typeof(int)); persisted.Columns.Add("DIRECTOR_AND_SUPERVISOR_KEY", typeof(string)); foreach (var key in keys ?? ["000000000001"]) persisted.Rows.Add(rpt, key);
            var connection = Substitute.For<IDbConnection>(); connection.State.Returns(ConnectionState.Open); Context.Connection.Returns(connection); Factory.Create().Returns(Context);
            connection.CreateCommand().Returns(_ => { var cmd = Substitute.For<IDbCommand>(); cmd.CreateParameter().Returns(_ => new Microsoft.Data.SqlClient.SqlParameter()); cmd.Parameters.Returns(Substitute.For<IDataParameterCollection>()); cmd.ExecuteReader(Arg.Any<CommandBehavior>()).Returns(_ => { Commands.Add(cmd.CommandText); return (cmd.CommandText.Contains("sys.columns") ? metadata : persisted).CreateDataReader(); }); cmd.ExecuteScalar().Returns(_ => { Commands.Add(cmd.CommandText); return now is null ? null : now.Value; }); return cmd; });
            Sequence.GetsysKey(Context, "SEQ_RPT", Arg.Any<int>()).Returns(c => Enumerable.Range(1, c.ArgAt<int>(2)).Select(i => ((now ?? 0) + i).ToString("X12")).ToArray()); Context.When(c => c.BulkInsert(Arg.Any<DataTable>())).Do(c => Tables.Add(c.Arg<DataTable>().Copy()));
        }
        public SirdDirectorAndSupervisorListPersistenceResult Commit(int count = 1) => new SqlSirdDirectorAndSupervisorListPersistence(Factory, Sequence, null, Batch).Commit(Plan(count), Request());
        public SirdDirectorAndSupervisorListPersistenceResult Commit(SirdDirectorAndSupervisorListWritePlan plan, ImportRequest request) => new SqlSirdDirectorAndSupervisorListPersistence(Factory, Sequence, null, Batch).Commit(plan, request);
    }
}
