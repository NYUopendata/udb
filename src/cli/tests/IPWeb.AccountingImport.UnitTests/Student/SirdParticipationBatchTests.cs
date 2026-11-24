using System.Data;
using IPWeb.ReportImport.Cli.Accounting;
using IPWeb.ReportImport.Cli.Infrastructure.Batch;
using IPWeb.ReportImport.Cli.Infrastructure.Database;
using IPWeb.ReportImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Contracts.Student;
using NSubstitute;
namespace IPWeb.AccountingImport.UnitTests;

/// <summary>學19／技專學15 表冊批次寫入：期別由 RPT_MST_KEY 解析（2026-11-23 第三張）。</summary>
public sealed class SirdParticipationBatchTests : IDisposable
{
    private const string Table = "SIRD_PARTICIPATION_STATISTICS";
    private readonly string _manifest = Path.Combine(Path.GetTempPath(), $"participation-{Guid.NewGuid():N}.manifest.json");
    private readonly IAccountingDbContext _context = Substitute.For<IAccountingDbContext>();
    private readonly IAccountingDbContextFactory _factory = Substitute.For<IAccountingDbContextFactory>();
    private readonly ISysSequenceService _sequence = Substitute.For<ISysSequenceService>();
    private readonly IReportBatchService _batch = Substitute.For<IReportBatchService>();
    private readonly List<DataTable> _tables = [];

    public SirdParticipationBatchTests()
    {
        File.WriteAllText(_manifest, """{"sourcePath":"/x/學生類2.xlsx","sourceSha256":"7aa9f9dc2683aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa"}""");
        var connection = Substitute.For<IDbConnection>();
        connection.CreateCommand().Returns(_ => { var c = Substitute.For<IDbCommand>(); c.ExecuteScalar().Returns(0); return c; });
        _context.Connection.Returns(connection);
        _factory.Create().Returns(_context);
        _context.When(c => c.BulkInsert(Arg.Any<DataTable>())).Do(c => _tables.Add(c.Arg<DataTable>().Copy()));
        _sequence.GetsysKey(_context, "SEQ_RPT", Arg.Any<int>()).Returns(c => Enumerable.Range(1, c.ArgAt<int>(2)).Select(i => i.ToString("X12")).ToArray());
        _batch.ResolveReportPeriod(_context, "PERIOD-114-2").Returns((114, (int?)2));
        _batch.Begin(Arg.Any<IAccountingDbContext>(), Arg.Any<ReportBatchStart>()).Returns(c => new ReportBatchHandle(1009, c.Arg<ReportBatchStart>().RawTable, ["KEY"]));
    }
    public void Dispose() => File.Delete(_manifest);

    private static SirdParticipationStatisticsWritePlanRow Row(int seq, string source = "TVEDB", string period = "PERIOD-114-2") =>
        new(seq, "", 1, period, source, "U", "ISCED", "系所", "S", "Y", "I", "A", "R", 3, "Y", "N", "Robot", 1);
    private static SirdParticipationStatisticsWritePlan Plan(params SirdParticipationStatisticsWritePlanRow[] rows) => new(Table, false, "dapper", "dapper", "dapper", rows);
    private SirdParticipationStatisticsImportRequest Request(string? manifest = "") =>
        new("in.xlsx", null, false, "json", SirdParticipationStatisticsPersistenceTarget.Mssql, null, manifest == "" ? _manifest : manifest);
    private void Commit(SirdParticipationStatisticsWritePlan plan, SirdParticipationStatisticsImportRequest? request = null) =>
        new SqlSirdParticipationStatisticsPersistence(_factory, _sequence, null, _batch).Commit(plan, request ?? Request());

    /// <summary>目標：已遷移的表每列蓋同一批號，順序為 Begin → 寫入 → Complete → Commit；期別取自 RPT_MST_KEY。</summary>
    [Fact]
    public void Migrated_table_stamps_rows_with_period_from_report_master()
    {
        _batch.HasBatchColumn(_context, Table).Returns(true);
        Commit(Plan(Row(0), Row(1)));
        Assert.All(Assert.Single(_tables).Rows.Cast<DataRow>(), r => Assert.Equal(1009L, r["BATCH_ID"]));
        _batch.Received(1).Begin(_context, Arg.Is<ReportBatchStart>(s => s.RawTable == Table && s.Year == 114 && s.Semester == 2 && s.DataSource == "TVEDB" && s.SourceFileName == "學生類2.xlsx"));
        Received.InOrder(() => { _batch.Begin(_context, Arg.Any<ReportBatchStart>()); _context.BulkInsert(Arg.Any<DataTable>()); _batch.Complete(_context, Arg.Any<ReportBatchHandle>(), 2); _context.Commit(); });
    }

    /// <summary>目標：未遷移照舊寫入。</summary>
    [Fact]
    public void Unmigrated_table_keeps_legacy_write()
    {
        Commit(Plan(Row(0)));
        Assert.False(Assert.Single(_tables).Columns.Contains("BATCH_ID"));
        _batch.DidNotReceiveWithAnyArgs().Begin(default!, default!);
    }

    /// <summary>目標：期別或來源混雜時，配號與寫入前停止。</summary>
    [Theory]
    [InlineData("period")]
    [InlineData("source")]
    public void Mixed_scope_fails_before_allocation(string mix)
    {
        _batch.HasBatchColumn(_context, Table).Returns(true);
        _batch.ResolveReportPeriod(_context, "PERIOD-113-2").Returns((113, (int?)2));
        var ex = Assert.Throws<AccountingImportException>(() => Commit(Plan(Row(0), mix == "period" ? Row(1, period: "PERIOD-113-2") : Row(1, "HEDB"))));
        Assert.Contains(ex.Issues, i => i.Code == "BatchScopeMixed");
        Assert.Empty(_sequence.ReceivedCalls()); Assert.Empty(_tables);
    }

    /// <summary>目標（D8）：同一學年上下學期合併匯入時為一個年度批次，學期記 NULL。</summary>
    [Fact]
    public void Same_year_two_semesters_is_one_year_batch()
    {
        _batch.HasBatchColumn(_context, Table).Returns(true);
        _batch.ResolveReportPeriod(_context, "PERIOD-114-1").Returns((114, (int?)1));
        Commit(Plan(Row(0), Row(1, period: "PERIOD-114-1")));
        _batch.Received(1).Begin(_context, Arg.Is<ReportBatchStart>(s => s.Year == 114 && s.Semester == null));
    }

    /// <summary>目標：已遷移卻缺 manifest 時停止。</summary>
    [Fact]
    public void Missing_manifest_fails_before_allocation()
    {
        _batch.HasBatchColumn(_context, Table).Returns(true);
        var ex = Assert.Throws<AccountingImportException>(() => Commit(Plan(Row(0)), Request(null)));
        Assert.Contains(ex.Issues, i => i.Code == "BatchSourceManifestInvalid");
        Assert.Empty(_sequence.ReceivedCalls()); Assert.Empty(_tables);
    }
}
