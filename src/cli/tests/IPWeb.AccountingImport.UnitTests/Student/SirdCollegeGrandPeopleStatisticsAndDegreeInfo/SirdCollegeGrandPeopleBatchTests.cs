using System.Data;
using IPWeb.ReportImport.Cli.Accounting;
using IPWeb.ReportImport.Cli.Infrastructure.Batch;
using IPWeb.ReportImport.Cli.Infrastructure.Database;
using IPWeb.ReportImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Contracts.Student;
using NSubstitute;
namespace IPWeb.AccountingImport.UnitTests;

/// <summary>學20-2／學2-3 表冊批次寫入：已遷移的表由批次服務配號並蓋到每一列（2026-11-23 第二張）。</summary>
public sealed class SirdCollegeGrandPeopleBatchTests : IDisposable
{
    private const string Table = "SIRD_COLLEGE_GRAND_PEOPLE_STATISTICS_AND_DEGREE_INFO";
    private readonly string _manifest = Path.Combine(Path.GetTempPath(), $"grand-people-{Guid.NewGuid():N}.manifest.json");
    private readonly IAccountingDbContext _context = Substitute.For<IAccountingDbContext>();
    private readonly IAccountingDbContextFactory _factory = Substitute.For<IAccountingDbContextFactory>();
    private readonly IReportBatchService _batch = Substitute.For<IReportBatchService>();
    private readonly List<DataTable> _tables = [];

    public SirdCollegeGrandPeopleBatchTests()
    {
        File.WriteAllText(_manifest, """{"sourcePath":"/x/115【校庫】學生類2.xlsx","sourceSha256":"a4cb37ccea355427cc96d320651c710377c9aa23dd961ba88da1e41c3531392f"}""");
        var connection = Substitute.For<IDbConnection>();
        connection.CreateCommand().Returns(_ => { var c = Substitute.For<IDbCommand>(); c.ExecuteScalar().Returns(0); return c; });
        _context.Connection.Returns(connection);
        _factory.Create().Returns(_context);
        _context.When(c => c.BulkInsert(Arg.Any<DataTable>())).Do(c => _tables.Add(c.Arg<DataTable>().Copy()));
        _batch.Begin(Arg.Any<IAccountingDbContext>(), Arg.Any<ReportBatchStart>()).Returns(c => new ReportBatchHandle(1003, c.Arg<ReportBatchStart>().RawTable, ["000015908324"]));
    }
    public void Dispose() => File.Delete(_manifest);

    private static SirdCollegeGrandPeopleStatisticsAndDegreeInfoWritePlanRow Row(int seq, string source = "HEDB", int year = 114) =>
        new(seq, year, source, "U", "學院", "ISCED", "系所", "S", "-", "學位", "degree", "B.S.", 1, 2, "Y", "N", "Robot", 1);
    private static SirdCollegeGrandPeopleStatisticsAndDegreeInfoWritePlan Plan(params SirdCollegeGrandPeopleStatisticsAndDegreeInfoWritePlanRow[] rows) =>
        new(Table, false, "dapper", "dapper", rows);
    private SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportRequest Request(string? manifest = "") =>
        new("in.xlsx", null, false, "json", SirdCollegeGrandPeopleStatisticsAndDegreeInfoPersistenceTarget.Mssql, null, manifest == "" ? _manifest : manifest);
    private SirdCollegeGrandPeopleStatisticsAndDegreeInfoPersistenceResult Commit(SirdCollegeGrandPeopleStatisticsAndDegreeInfoWritePlan plan, SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportRequest? request = null) =>
        new SqlSirdCollegeGrandPeopleStatisticsAndDegreeInfoPersistence(_factory, null, _batch).Commit(plan, request ?? Request());

    /// <summary>目標：已遷移的表，每列都蓋同一個批號，順序為 Begin → 寫入 → Complete → Commit。</summary>
    [Fact]
    public void Migrated_table_stamps_every_row_in_transaction_order()
    {
        _batch.HasBatchColumn(_context, Table).Returns(true);
        Commit(Plan(Row(0), Row(1)));
        Assert.All(Assert.Single(_tables).Rows.Cast<DataRow>(), r => Assert.Equal(1003L, r["BATCH_ID"]));
        Received.InOrder(() =>
        {
            _batch.Begin(_context, Arg.Any<ReportBatchStart>());
            _context.BulkInsert(Arg.Any<DataTable>());
            _batch.Complete(_context, Arg.Is<ReportBatchHandle>(h => h.BatchId == 1003), 2);
            _context.Commit();
        });
    }

    /// <summary>目標：批次範圍取自計畫的學年度與來源，來源檔取自 manifest。</summary>
    [Fact]
    public void Batch_start_uses_year_source_and_manifest()
    {
        _batch.HasBatchColumn(_context, Table).Returns(true);
        Commit(Plan(Row(0, "TVEDB")));
        _batch.Received(1).Begin(_context, Arg.Is<ReportBatchStart>(s => s.RawTable == Table && s.Year == 114 && s.Semester == null && s.DataSource == "TVEDB"
            && s.SourceFileName == "115【校庫】學生類2.xlsx" && s.SourceFileSha256 == "a4cb37ccea355427cc96d320651c710377c9aa23dd961ba88da1e41c3531392f"));
    }

    /// <summary>目標：尚未遷移的表照舊寫入，不配批號、不加欄。</summary>
    [Fact]
    public void Unmigrated_table_keeps_legacy_write()
    {
        _batch.HasBatchColumn(_context, Table).Returns(false);
        Commit(Plan(Row(0)));
        Assert.False(Assert.Single(_tables).Columns.Contains("BATCH_ID"));
        _batch.DidNotReceiveWithAnyArgs().Begin(default!, default!); _context.Received(1).Commit();
    }

    /// <summary>目標：一批只能單一學年度、單一來源，混雜時寫入前停止。</summary>
    [Theory]
    [InlineData("year")]
    [InlineData("source")]
    public void Mixed_scope_fails_before_write(string mix)
    {
        _batch.HasBatchColumn(_context, Table).Returns(true);
        var ex = Assert.Throws<AccountingImportException>(() => Commit(Plan(Row(0), mix == "year" ? Row(1, year: 113) : Row(1, "TVEDB"))));
        Assert.Contains(ex.Issues, i => i.Code == "BatchScopeMixed");
        _batch.DidNotReceiveWithAnyArgs().Begin(default!, default!); Assert.Empty(_tables); _context.DidNotReceive().Commit();
    }

    /// <summary>目標：已遷移卻沒有 manifest 時，寫入前停止。</summary>
    [Fact]
    public void Missing_manifest_fails_before_write()
    {
        _batch.HasBatchColumn(_context, Table).Returns(true);
        var ex = Assert.Throws<AccountingImportException>(() => Commit(Plan(Row(0)), Request(null)));
        Assert.Contains(ex.Issues, i => i.Code == "BatchSourceManifestInvalid");
        _batch.DidNotReceiveWithAnyArgs().Begin(default!, default!); Assert.Empty(_tables);
    }

    /// <summary>目標：空計畫不建立批次。</summary>
    [Fact]
    public void Empty_plan_creates_no_batch()
    {
        _batch.HasBatchColumn(_context, Table).Returns(true);
        Commit(Plan());
        _batch.DidNotReceiveWithAnyArgs().Begin(default!, default!);
    }
}
