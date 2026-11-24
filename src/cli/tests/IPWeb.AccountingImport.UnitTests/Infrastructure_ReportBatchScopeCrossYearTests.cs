using IPWeb.ReportImport.Cli.Accounting;
using IPWeb.ReportImport.Cli.Infrastructure.Batch;
using IPWeb.ReportImport.Cli.Infrastructure.Database;
using NSubstitute;
namespace IPWeb.AccountingImport.UnitTests;

/// <summary>D9：教職類「下上」工作表跨兩學年仍算一批；未開放的表維持 D8 拒絕。</summary>
public sealed class ReportBatchScopeCrossYearTests : IDisposable
{
    private readonly string _manifest = Path.Combine(Path.GetTempPath(), $"crossyear-{Guid.NewGuid():N}.manifest.json");
    private readonly IAccountingDbContext _context = Substitute.For<IAccountingDbContext>();
    private readonly IReportBatchService _batch = Substitute.For<IReportBatchService>();

    public ReportBatchScopeCrossYearTests()
    {
        File.WriteAllText(_manifest, """{"sourcePath":"/x/教職類2.xls","sourceSha256":"aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa"}""");
        _batch.HasBatchColumn(_context, "T").Returns(true);
    }
    public void Dispose() => File.Delete(_manifest);

    private static readonly (int, int?)[] DownUp = [(114, 2), (115, 1)];

    /// <summary>目標：開放時跨相鄰兩學年成為一批，年度記較晚學年、學期 NULL。</summary>
    [Fact]
    public void Allowed_cross_year_uses_later_year_and_null_semester()
    {
        var start = ReportBatchScope.Prepare(_batch, _context, "T", 2, DownUp, ["HEDB", "HEDB"], _manifest, allowCrossYear: true);
        Assert.NotNull(start);
        Assert.Equal(115, start!.Year); Assert.Null(start.Semester); Assert.Equal("HEDB", start.DataSource); Assert.Equal("教職類2.xls", start.SourceFileName);
    }

    /// <summary>目標：未開放時跨學年照 D8 拒絕。</summary>
    [Fact]
    public void Default_rejects_cross_year()
    {
        var ex = Assert.Throws<AccountingImportException>(() => ReportBatchScope.Prepare(_batch, _context, "T", 2, DownUp, ["HEDB"], _manifest));
        Assert.Contains(ex.Issues, i => i.Code == "BatchScopeMixed");
    }

    /// <summary>目標：開放時仍拒絕非相鄰學年與混雜來源。</summary>
    [Theory]
    [InlineData(113, "HEDB")]
    [InlineData(114, "TVEDB")]
    public void Allowed_cross_year_still_rejects_gap_or_mixed_source(int firstYear, string secondSource)
    {
        var ex = Assert.Throws<AccountingImportException>(() => ReportBatchScope.Prepare(_batch, _context, "T", 2,
            [(firstYear, 2), (115, 1)], ["HEDB", secondSource], _manifest, allowCrossYear: true));
        Assert.Contains(ex.Issues, i => i.Code == "BatchScopeMixed");
    }

    /// <summary>目標（審查 2026-11-24）：表上有 BATCH_ID 但未登記目錄時拒絕，不靜默照舊寫入；兩者都沒有才照舊。</summary>
    [Theory]
    [InlineData(true, "BatchCatalogMissing")]
    [InlineData(false, null)]
    public void Batch_column_without_catalog_entry_is_rejected(bool physicalColumn, string? code)
    {
        var context = Substitute.For<IAccountingDbContext>(); var batch = Substitute.For<IReportBatchService>();
        batch.HasBatchColumn(context, "U").Returns(false);
        batch.HasChildBatchColumn(context, "U").Returns(physicalColumn);
        if (code is null) { Assert.Null(ReportBatchScope.Prepare(batch, context, "U", 1, [(114, (int?)1)], ["HEDB"], _manifest)); return; }
        var ex = Assert.Throws<AccountingImportException>(() => ReportBatchScope.Prepare(batch, context, "U", 1, [(114, (int?)1)], ["HEDB"], _manifest));
        Assert.Contains(ex.Issues, i => i.Code == code);
    }
}
