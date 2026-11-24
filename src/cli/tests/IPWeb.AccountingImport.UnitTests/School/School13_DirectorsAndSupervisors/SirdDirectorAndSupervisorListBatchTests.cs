using System.Data;
using IPWeb.ReportImport.Cli.Accounting;
using IPWeb.ReportImport.Cli.Infrastructure.Batch;
using IPWeb.ReportImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.School;
using NSubstitute;
namespace IPWeb.AccountingImport.UnitTests;

/// <summary>校13 表冊批次寫入：BATCH_ID 欄存在時，由獨立批次服務配號並蓋到每一列（試做 2026-11-23）。</summary>
public sealed class SirdDirectorAndSupervisorListBatchTests : IDisposable
{
    private readonly string _manifest = Path.Combine(Path.GetTempPath(), $"school13-batch-{Guid.NewGuid():N}.manifest.json");
    public SirdDirectorAndSupervisorListBatchTests() => File.WriteAllText(_manifest, """{"sourcePath":"/x/115【校庫】校務類(已剔30+)2.xls","sourceSha256":"985a1611b91a07f7e7216421de1b6c0b98be96ef7b6f9d8e947b98ace1271f49"}""");
    public void Dispose() => File.Delete(_manifest);
    private ImportRequest Request() => new("normalized.xlsx", null, false, "json", _manifest, ReportPersistenceTarget.Mssql, "output.json");
    private static SirdDirectorAndSupervisorListWritePlan Plan(int count = 2) => SirdDirectorAndSupervisorListPersistenceTests.Plan(count);
    private static IReportBatchService Service(long batchId = 1001)
    {
        var batch = Substitute.For<IReportBatchService>();
        batch.Begin(Arg.Any<IAccountingDbContext>(), Arg.Any<ReportBatchStart>()).Returns(c => new ReportBatchHandle(batchId, c.Arg<ReportBatchStart>().RawTable, ["00001454F34F"]));
        return batch;
    }

    /// <summary>目標：有 BATCH_ID 欄時，每列都蓋上同一個批號，且順序為 Begin → 寫入 → Complete → Commit。</summary>
    [Fact]
    public void Batch_column_stamps_every_row_with_one_batch_id_in_transaction_order()
    {
        var f = new SirdDirectorAndSupervisorListPersistenceTests.Fixture(batchColumn: "ok") { Batch = Service(1001) };
        f.Commit(Plan(2), Request());
        var table = Assert.Single(f.Tables);
        Assert.All(table.Rows.Cast<DataRow>(), r => Assert.Equal(1001L, r["BATCH_ID"]));
        Received.InOrder(() =>
        {
            f.Batch!.Begin(f.Context, Arg.Any<ReportBatchStart>());
            f.Context.BulkInsert(Arg.Any<DataTable>());
            f.Batch!.Complete(f.Context, Arg.Is<ReportBatchHandle>(h => h.BatchId == 1001), 2);
            f.Context.Commit();
        });
    }

    /// <summary>目標：批次範圍取自計畫的年度與來源，來源檔名與雜湊取自 manifest。</summary>
    [Fact]
    public void Batch_start_uses_plan_year_source_and_manifest_source_file()
    {
        var f = new SirdDirectorAndSupervisorListPersistenceTests.Fixture(batchColumn: "ok") { Batch = Service() };
        f.Commit(Plan(1), Request());
        f.Batch!.Received(1).Begin(f.Context, Arg.Is<ReportBatchStart>(s => s.RawTable == "SIRD_DIRECTOR_AND_SUPERVISOR_LIST" && s.Year == 114 && s.Semester == null && s.DataSource == "HEDB"
            && s.SourceFileName == "115【校庫】校務類(已剔30+)2.xls" && s.SourceFileSha256 == "985a1611b91a07f7e7216421de1b6c0b98be96ef7b6f9d8e947b98ace1271f49"));
    }

    /// <summary>目標：表已有 BATCH_ID 卻沒有批次服務時，配號前就停止，不寫入任何資料。</summary>
    [Fact]
    public void Batch_column_without_service_fails_before_allocation()
    {
        var f = new SirdDirectorAndSupervisorListPersistenceTests.Fixture(batchColumn: "ok");
        var ex = Assert.Throws<AccountingImportException>(() => f.Commit(Plan(), Request()));
        Assert.Contains(ex.Issues, i => i.Code == "BatchServiceRequired");
        Assert.Empty(f.Sequence.ReceivedCalls()); Assert.Empty(f.Tables); f.Context.DidNotReceive().Commit();
    }

    /// <summary>目標：多出的第 19 欄必須正好是 BATCH_ID bigint NULL，其他形狀一律拒絕。</summary>
    [Theory]
    [InlineData("type")]
    [InlineData("notnull")]
    [InlineData("name")]
    [InlineData("identity")]
    [InlineData("pk")]
    public void Batch_column_shape_must_be_exact(string shape)
    {
        var f = new SirdDirectorAndSupervisorListPersistenceTests.Fixture(batchColumn: shape) { Batch = Service() };
        var ex = Assert.Throws<AccountingImportException>(() => f.Commit(Plan(), Request()));
        Assert.Contains(ex.Issues, i => i.Code == "TargetSchemaMismatch");
        f.Batch!.DidNotReceiveWithAnyArgs().Begin(default!, default!); Assert.Empty(f.Tables);
    }

    /// <summary>目標：一批只能有單一年度與單一來源，混雜時配號前停止。</summary>
    [Theory]
    [InlineData("year")]
    [InlineData("source")]
    public void Mixed_year_or_source_fails_before_allocation(string mix)
    {
        var f = new SirdDirectorAndSupervisorListPersistenceTests.Fixture(batchColumn: "ok") { Batch = Service() };
        var p = Plan(2);
        p = p with { Rows = [p.Rows[0], mix == "year" ? p.Rows[1] with { Year = "115" } : p.Rows[1] with { DataSource = "TVEDB" }] };
        var ex = Assert.Throws<AccountingImportException>(() => f.Commit(p, Request()));
        Assert.Contains(ex.Issues, i => i.Code == "BatchScopeMixed");
        f.Batch!.DidNotReceiveWithAnyArgs().Begin(default!, default!); Assert.Empty(f.Sequence.ReceivedCalls()); Assert.Empty(f.Tables);
    }

    /// <summary>目標：尚未遷移的 18 欄表照舊寫入，即使提供批次服務也不配批號、不加欄。</summary>
    [Fact]
    public void Legacy_18_column_target_ignores_batch_service()
    {
        var f = new SirdDirectorAndSupervisorListPersistenceTests.Fixture() { Batch = Service() };
        f.Commit(Plan(1), Request());
        Assert.False(Assert.Single(f.Tables).Columns.Contains("BATCH_ID"));
        f.Batch!.DidNotReceiveWithAnyArgs().Begin(default!, default!); f.Context.Received(1).Commit();
    }

    /// <summary>目標：空計畫不建立批次，避免產生沒有資料的假批次。</summary>
    [Fact]
    public void Empty_plan_creates_no_batch()
    {
        var f = new SirdDirectorAndSupervisorListPersistenceTests.Fixture(batchColumn: "ok") { Batch = Service() };
        f.Commit(Plan(0), Request());
        f.Batch!.DidNotReceiveWithAnyArgs().Begin(default!, default!);
    }

    /// <summary>目標：manifest 讀不到來源檔資訊時，配號前停止。</summary>
    [Fact]
    public void Missing_manifest_source_fails_before_allocation()
    {
        File.WriteAllText(_manifest, "{}");
        var f = new SirdDirectorAndSupervisorListPersistenceTests.Fixture(batchColumn: "ok") { Batch = Service() };
        var ex = Assert.Throws<AccountingImportException>(() => f.Commit(Plan(), Request()));
        Assert.Contains(ex.Issues, i => i.Code == "BatchSourceManifestInvalid");
        Assert.Empty(f.Sequence.ReceivedCalls()); Assert.Empty(f.Tables);
    }
}
