using IPWeb.ReportImport.Cli.Accounting;
using IPWeb.ReportImport.Cli.Infrastructure.Batch;
using IPWeb.ReportImport.Cli.Infrastructure.Database;
using NSubstitute;
namespace IPWeb.AccountingImport.UnitTests;

/// <summary>表冊批次服務：對照表守門與隨 CLI 發佈的核定對照內容（試做 2026-11-23）。</summary>
public sealed class ReportBatchServiceTests
{
    private static string ShippedCatalog() => Path.Combine(AppContext.BaseDirectory, ReportBatchCatalog.FileName);

    /// <summary>目標：發佈的對照表含校13，且表冊鍵與 A3 核定一致。</summary>
    [Fact]
    public void Shipped_catalog_maps_school13_to_approved_report_key()
    {
        var catalog = ReportBatchCatalog.Load(ShippedCatalog());
        var entry = catalog.Tables["SIRD_DIRECTOR_AND_SUPERVISOR_LIST"];
        var report = Assert.Single(entry.Reports);
        Assert.Equal(("SirdDirectorAndSupervisorList", "00001454F34F"), (report.ReportId, report.ReportDisplayKey));
        Assert.Equal(["HEIP_114_PRODUCTION.dbo.OPENDATA_U_SIRD_DIRECTOR_AND_SUPERVISOR_LIST_REPORT_VIEW"], entry.OutputReferences);
    }

    /// <summary>目標：原始表名比對不分大小寫（部分命令以全大寫表名呼叫）。</summary>
    [Fact]
    public void Catalog_lookup_is_case_insensitive()
    {
        var catalog = ReportBatchCatalog.Load(ShippedCatalog());
        Assert.True(catalog.Tables.ContainsKey("sird_director_and_supervisor_list"));
        Assert.True(catalog.Tables.ContainsKey("GRAUDATEDMASTERANDDOCTORATETHESISMASTER"));
    }

    /// <summary>目標：對照表 schema 不符時拒絕載入。</summary>
    [Fact]
    public void Catalog_with_wrong_schema_is_rejected()
    {
        var path = Path.Combine(Path.GetTempPath(), $"catalog-{Guid.NewGuid():N}.json");
        File.WriteAllText(path, """{"schema":"other","tables":{}}""");
        try { Assert.Throws<InvalidDataException>(() => ReportBatchCatalog.Load(path)); } finally { File.Delete(path); }
    }

    /// <summary>目標：不在對照表的原始表，在碰資料庫前就拒絕，不配號。</summary>
    [Theory]
    [InlineData("SIRD_TABLE_NOT_IN_CATALOG")]
    [InlineData("SIRD_DIRECTOR_AND_SUPERVISOR_LIST];DROP TABLE x;--")]
    public void Unlisted_or_unsafe_raw_table_fails_before_database(string raw)
    {
        var context = Substitute.For<IAccountingDbContext>();
        var service = new SqlReportBatchService(ReportBatchCatalog.Load(ShippedCatalog()), "test");
        var ex = Assert.Throws<AccountingImportException>(() => service.Begin(context, new(raw, 115, null, "HEDB", "a.xls", new string('a', 64))));
        Assert.Contains(ex.Issues, i => i.Code == "ReportResolutionFailed");
        _ = context.DidNotReceive().Connection;
    }

    /// <summary>目標：助學原始表依 MEASURES_KIND 分流；A 類→弱勢表冊 D421、其他→自籌表冊 D422；跨分流拒絕；無分流的表回傳 null。</summary>
    [Fact]
    public void Shipped_catalog_routes_assistances_by_measures_kind()
    {
        var service = new SqlReportBatchService(ReportBatchCatalog.Load(ShippedCatalog()), "test");
        var a = service.SelectScope("SIRD_ASSISTANCES_FOR_STUDENT", ["A", "A"]);
        Assert.Equal(["00001454D421"], a!.Reports);
        Assert.Equal(["HEIP_114_PRODUCTION.dbo.OPENDATA_U_SIRD_ASSISTANCES_FOR_STUDENT_REPORT_VIEW"], a.OutputReferences);
        var other = service.SelectScope("SIRD_ASSISTANCES_FOR_STUDENT", ["B", "C", "D", "E", "F"]);
        Assert.Equal(["00001454D422"], other!.Reports);
        var ex = Assert.Throws<AccountingImportException>(() => service.SelectScope("SIRD_ASSISTANCES_FOR_STUDENT", ["A", "B"]));
        Assert.Contains(ex.Issues, i => i.Code == "BatchScopeMixed");
        Assert.Null(service.SelectScope("SIRD_DIRECTOR_AND_SUPERVISOR_LIST", ["X"]));
    }

    /// <summary>目標：Prepare 把分流帶進批次範圍，Begin 才能只登記該分流的表冊。</summary>
    [Fact]
    public void Prepare_carries_selected_scope_into_batch_start()
    {
        var manifest = Path.Combine(Path.GetTempPath(), $"scope-{Guid.NewGuid():N}.manifest.json");
        File.WriteAllText(manifest, """{"sourcePath":"/x/校務類2.xls","sourceSha256":"dddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddd"}""");
        try
        {
            var context = Substitute.For<IAccountingDbContext>(); var batch = Substitute.For<IReportBatchService>();
            batch.HasBatchColumn(context, "T").Returns(true);
            var scope = new ReportBatchCatalogScope(["A"], ["K1"], ["V1"]);
            var start = ReportBatchScope.Prepare(batch, context, "T", 2, [(114, (int?)1)], ["HEDB"], manifest, scope: scope);
            Assert.Same(scope, start!.Scope);
        }
        finally { File.Delete(manifest); }
    }

    /// <summary>目標（審查 2026-11-24）：表冊顯示表資料庫名稱由設定提供；不合法名稱在碰資料庫前拒絕，不退回寫死值。</summary>
    [Theory]
    [InlineData("IP_114_PRODUCTION]; DROP TABLE x;--")]
    [InlineData("IP 114")]
    public void Invalid_report_display_database_rejects_before_database(string name)
    {
        var service = new SqlReportBatchService(ReportBatchCatalog.Load(ShippedCatalog()), "test", name);
        var context = Substitute.For<IAccountingDbContext>();
        var ex = Assert.Throws<AccountingImportException>(() => service.Begin(context, new("SIRD_DIRECTOR_AND_SUPERVISOR_LIST", 115, null, "HEDB", "a.xls", new string('a', 64))));
        Assert.Contains(ex.Issues, i => i.Code == "ReportDisplayDatabaseMissing");
        _ = context.DidNotReceive().Connection;
    }
}
