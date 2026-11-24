using System.Data;
using System.Text.Json;
using IPWeb.ReportImport.Cli.Accounting;
using IPWeb.ReportImport.Cli.Infrastructure.Database;
using IPWeb.ReportImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.School;
using NSubstitute;
namespace IPWeb.AccountingImport.UnitTests;

public sealed class MoeTuitionAndMiscellaneousFeesExemptionPersistenceTests
{
    internal static MoeTuitionAndMiscellaneousFeesExemptionWritePlan Plan(int count = 1) => new(false, "original.xlsx", Enumerable.Range(0, count).Select(i => new MoeTuitionAndMiscellaneousFeesExemptionPlanRow(i, "", 1, "M" + (i % 2 + 1), "HEDB", "U", "Native", -3, "Y", "N", "Robot", 1)).ToArray());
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
    [InlineData("pk3")]
    [InlineData("pkorder")]
    [InlineData("codepage")]
    public void Exact_schema_and_composite_PK_reject_before_allocation(string mismatch)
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
    public void Readiness_compares_business_key_value_not_batch_RPT_SEQ()
    { var f = new Fixture(now: 4, keys: ["000000000005"]); var ex = Assert.Throws<AccountingImportException>(() => f.Commit()); Assert.Contains(ex.Issues, i => i.Code == "SequenceNotReady"); Assert.Empty(f.Sequence.ReceivedCalls()); Assert.DoesNotContain(f.Commands, c => c.Contains("MAX(RPT_SEQ)", StringComparison.OrdinalIgnoreCase)); }
    [Fact]
    public void High_persisted_RPT_SEQ_cannot_block_new_batch_zero_index()
    { var f = new Fixture(now: 100, keys: ["000000000064"]); f.Commit(2); var rows = Assert.Single(f.Tables).Rows; Assert.Equal([0, 1], rows.Cast<DataRow>().Select(r => (int)r["RPT_SEQ"])); Assert.Equal(["000000000065", "000000000066"], rows.Cast<DataRow>().Select(r => (string)r["FEES_EXEMPTION_KEY"])); Assert.Contains(f.Commands, c => c.Contains("FEES_EXEMPTION_KEY", StringComparison.Ordinal)); Assert.DoesNotContain(f.Commands, c => c.Contains("MAX(RPT_SEQ)", StringComparison.OrdinalIgnoreCase)); }
    [Theory]
    [InlineData(2147483646L, "00007FFFFFFF")]
    [InlineData(2147483647L, "000080000000")]
    public void Last_two_legal_allocator_values_are_allowed(long now, string key)
    { var f = new Fixture(now: now); f.Commit(); var row = Assert.Single(Assert.Single(f.Tables).Rows.Cast<DataRow>()); Assert.Equal(0, row["RPT_SEQ"]); Assert.Equal(key, row["FEES_EXEMPTION_KEY"]); Assert.Contains(f.Commands, c => c.Contains("UPDLOCK")); f.Context.Received(1).Commit(); }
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
    { var f = new Fixture(); var ex = Assert.Throws<AccountingImportException>(() => new SqlMoeTuitionAndMiscellaneousFeesExemptionPersistence(f.Factory, f.Sequence).Commit(Plan() with { DryRun = dry }, Request(target))); Assert.Contains(ex.Issues, i => i.Code == "PersistenceTargetMismatch"); f.Factory.DidNotReceive().Create(); }
    [Fact]
    public void Per_output_clock_and_nullable_schema_materialize_before_one_bulk()
    { var f = new Fixture(); var calls = 0; new SqlMoeTuitionAndMiscellaneousFeesExemptionPersistence(f.Factory, f.Sequence, () => new DateTime(2026, 10, 6, 0, 0, calls++)).Commit(Plan(2), Request()); var t = Assert.Single(f.Tables); Assert.Equal(2, calls); Assert.Equal(["2026/10/06 00:00:00", "2026/10/06 00:00:01"], t.Rows.Cast<DataRow>().Select(r => (string)r["TRX_DATE"])); Assert.All(t.Rows.Cast<DataRow>(), r => Assert.Equal(-3, r["COUNT"])); f.Context.Received(1).Commit(); }
    [Fact]
    public void Late_kind_length_error_materializes_before_first_bulk()
    { var f = new Fixture(); var p = Plan(2); p = p with { Rows = [p.Rows[0], p.Rows[1] with { Kind = new string('K', 51) }] }; Assert.Throws<ArgumentException>(() => new SqlMoeTuitionAndMiscellaneousFeesExemptionPersistence(f.Factory, f.Sequence).Commit(p, Request())); Assert.Empty(f.Tables); f.Context.DidNotReceive().Commit(); }
    /// <summary>目標（審查 2026-11-24）：計畫列帶學年學期時，批次期別用它們，不以期別鍵回查 HEIP（鍵可能來自 IP 庫）。</summary>
    [Fact]
    public void Batch_period_uses_plan_year_and_semester_without_heip_lookup()
    {
        var f = new Fixture(mismatch: "batch");
        var batch = Substitute.For<IPWeb.ReportImport.Cli.Infrastructure.Batch.IReportBatchService>();
        batch.HasBatchColumn(f.Context, "MOE_TUITION_AND_MISCELLANEOUS_FEES_EXEMPTION").Returns(true);
        batch.Begin(f.Context, Arg.Any<IPWeb.ReportImport.Cli.Infrastructure.Batch.ReportBatchStart>()).Returns(new IPWeb.ReportImport.Cli.Infrastructure.Batch.ReportBatchHandle(4002, "MOE_TUITION_AND_MISCELLANEOUS_FEES_EXEMPTION", ["00001454D424"]));
        var manifest = Path.Combine(Path.GetTempPath(), $"c12p-{Guid.NewGuid():N}.manifest.json");
        File.WriteAllText(manifest, """{"sourcePath":"/x/校務類2.xls","sourceSha256":"ffffffffffffffffffffffffffffffffffffffffffffffffffffffffffffffff"}""");
        try
        {
            var plan = Plan(2) with { ReportMasterPeriods = new Dictionary<string, MoeTuitionAndMiscellaneousFeesExemptionPeriod> { ["M1"] = new(114, 1), ["M2"] = new(114, 2) } };
            new SqlMoeTuitionAndMiscellaneousFeesExemptionPersistence(f.Factory, f.Sequence, null, batch).Commit(plan, Request() with { SourceManifestPath = manifest });
            batch.DidNotReceiveWithAnyArgs().ResolveReportPeriod(default!, default!);
            batch.Received(1).Begin(f.Context, Arg.Is<IPWeb.ReportImport.Cli.Infrastructure.Batch.ReportBatchStart>(s => s.Year == 114 && s.Semester == null));
        }
        finally { File.Delete(manifest); }
    }

    /// <summary>目標（2026-11-24 使用者決定）：正式庫 RPT_SEQ 為 IDENTITY，只允許此欄為自動編號，可正常寫入。</summary>
    [Fact]
    public void Identity_rpt_seq_is_allowed()
    {
        var f = new Fixture(mismatch: "rptseq-identity");
        Assert.Equal(1, f.Commit().CommittedRowCount);
        Assert.Single(f.Tables);
    }

    /// <summary>目標（2026-11-24）：表尾多一欄 BATCH_ID 時走批次，每列帶同一批號；未提供批次服務則拒絕。</summary>
    [Fact]
    public void Trailing_batch_column_stamps_rows_with_batch_id()
    {
        var f = new Fixture(mismatch: "batch");
        var batch = Substitute.For<IPWeb.ReportImport.Cli.Infrastructure.Batch.IReportBatchService>();
        batch.HasBatchColumn(f.Context, "MOE_TUITION_AND_MISCELLANEOUS_FEES_EXEMPTION").Returns(true);
        batch.ResolveReportPeriod(f.Context, Arg.Any<string>()).Returns((114, (int?)1));
        batch.Begin(f.Context, Arg.Any<IPWeb.ReportImport.Cli.Infrastructure.Batch.ReportBatchStart>()).Returns(new IPWeb.ReportImport.Cli.Infrastructure.Batch.ReportBatchHandle(4001, "MOE_TUITION_AND_MISCELLANEOUS_FEES_EXEMPTION", ["00001454D424"]));
        var manifest = Path.Combine(Path.GetTempPath(), $"c12-{Guid.NewGuid():N}.manifest.json");
        File.WriteAllText(manifest, """{"sourcePath":"/x/115【校庫】校務類2.xls","sourceSha256":"eeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeee"}""");
        try
        {
            new SqlMoeTuitionAndMiscellaneousFeesExemptionPersistence(f.Factory, f.Sequence, null, batch).Commit(Plan(2), Request() with { SourceManifestPath = manifest });
            Assert.All(Assert.Single(f.Tables).Rows.Cast<DataRow>(), r => Assert.Equal(4001L, r["BATCH_ID"]));
            batch.Received(1).Complete(f.Context, Arg.Any<IPWeb.ReportImport.Cli.Infrastructure.Batch.ReportBatchHandle>(), 2);
            var ex = Assert.Throws<AccountingImportException>(() => new SqlMoeTuitionAndMiscellaneousFeesExemptionPersistence(new Fixture(mismatch: "batch").Factory, f.Sequence).Commit(Plan(1), Request()));
            Assert.Contains(ex.Issues, i => i.Code == "BatchServiceRequired");
        }
        finally { File.Delete(manifest); }
    }
    internal sealed class Fixture
    {
        public IAccountingDbContextFactory Factory { get; } = Substitute.For<IAccountingDbContextFactory>(); public IAccountingDbContext Context { get; } = Substitute.For<IAccountingDbContext>(); public ISysSequenceService Sequence { get; } = Substitute.For<ISysSequenceService>(); public List<string> Commands { get; } = []; public List<DataTable> Tables { get; } = [];
        public Fixture(string mismatch = "", long? now = 1, string[]? keys = null)
        {
            var metadata = new DataTable(); foreach (var p in new[] { ("Name", typeof(string)), ("Type", typeof(string)), ("Length", typeof(short)), ("Precision", typeof(byte)), ("Scale", typeof(byte)), ("Nullable", typeof(bool)), ("Identity", typeof(bool)), ("CodePage", typeof(int)), ("PrimaryKeyOrdinal", typeof(int)) }) metadata.Columns.Add(p.Item1, p.Item2);
            string[] names = ["RPT_SEQ", "FEES_EXEMPTION_KEY", "FEES_EXEMPTION_SERIAL_KEY", "RPT_MST_KEY", "DATA_SOURCE", "UNIVERSITY_KEY", "KIND", "COUNT", "HAVE_DATA", "ACTIVE", "TRX_DATE", "TRX_USER_KEY", "TRX_USER_SERIAL_KEY"]; int[] lengths = [4, 12, 4, 12, 12, 12, 50, 4, 1, 1, 19, 12, 4];
            for (var i = 0; i < names.Length; i++) { var integer = i is 0 or 2 or 7 or 12; metadata.Rows.Add(names[i], integer ? "int" : "varchar", (short)lengths[i], (byte)(integer ? 10 : 0), (byte)0, i == 7, false, integer ? 0 : 950, i < 3 ? i + 1 : 0); }
            if (mismatch == "columns") metadata.Rows.RemoveAt(12); if (mismatch == "name") metadata.Rows[6]["Name"] = "WRONG"; if (mismatch == "type") metadata.Rows[6]["Type"] = "nvarchar"; if (mismatch == "length") metadata.Rows[6]["Length"] = (short)100; if (mismatch == "nullable") metadata.Rows[7]["Nullable"] = false; if (mismatch == "precision") metadata.Rows[7]["Precision"] = (byte)18; if (mismatch == "scale") metadata.Rows[7]["Scale"] = (byte)2; if (mismatch == "identity") metadata.Rows[1]["Identity"] = true; if (mismatch == "rptseq-identity") metadata.Rows[0]["Identity"] = true; if (mismatch == "pk2") metadata.Rows[1]["PrimaryKeyOrdinal"] = 0; if (mismatch == "pk3") metadata.Rows[2]["PrimaryKeyOrdinal"] = 0; if (mismatch == "pkorder") { metadata.Rows[1]["PrimaryKeyOrdinal"] = 3; metadata.Rows[2]["PrimaryKeyOrdinal"] = 2; }
            if (mismatch == "codepage") metadata.Rows[6]["CodePage"] = 1252;
            if (mismatch == "batch") metadata.Rows.Add("BATCH_ID", "bigint", (short)8, (byte)19, (byte)0, true, false, 0, 0);
            var persisted = new DataTable(); persisted.Columns.Add("FEES_EXEMPTION_KEY", typeof(string)); foreach (var key in keys ?? ["000000000001"]) persisted.Rows.Add(key);
            var connection = Substitute.For<IDbConnection>(); connection.State.Returns(ConnectionState.Open); Context.Connection.Returns(connection); Factory.Create().Returns(Context);
            connection.CreateCommand().Returns(_ => { var cmd = Substitute.For<IDbCommand>(); cmd.CreateParameter().Returns(_ => new Microsoft.Data.SqlClient.SqlParameter()); cmd.Parameters.Returns(Substitute.For<IDataParameterCollection>()); cmd.ExecuteReader(Arg.Any<CommandBehavior>()).Returns(_ => { Commands.Add(cmd.CommandText); return (cmd.CommandText.Contains("sys.columns") ? metadata : persisted).CreateDataReader(); }); cmd.ExecuteScalar().Returns(_ => { Commands.Add(cmd.CommandText); return now is null ? null : now.Value; }); return cmd; });
            Sequence.GetsysKey(Context, "SEQ_RPT", Arg.Any<int>()).Returns(c => Enumerable.Range(1, c.ArgAt<int>(2)).Select(i => ((now ?? 0) + i).ToString("X12")).ToArray()); Context.When(c => c.BulkInsert(Arg.Any<DataTable>())).Do(c => Tables.Add(c.Arg<DataTable>().Copy()));
        }
        public MoeTuitionAndMiscellaneousFeesExemptionPersistenceResult Commit(int count = 1) => new SqlMoeTuitionAndMiscellaneousFeesExemptionPersistence(Factory, Sequence).Commit(Plan(count), Request());
    }
}
