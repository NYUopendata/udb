using IPWeb.ReportImport.Cli.Accounting;
using IPWeb.ReportImport.Cli.Infrastructure.Normalization;

namespace IPWeb.AccountingImport.UnitTests;

/// <summary>契約 shared.data_source_resolution（2026-11-24）：manifest＞檔名標記＞各命令路徑判斷（空且含「校庫」→HEDB）；矛盾或無結果拒絕。</summary>
public sealed class DataSourceResolverTests : IDisposable
{
    private readonly string _dir = Directory.CreateTempSubdirectory("dsr-").FullName;
    public void Dispose() => Directory.Delete(_dir, true);

    private string Normalized(string name, string? manifestDataSource)
    {
        var path = Path.Combine(_dir, name + ".normalized.xlsx");
        File.WriteAllText(path, "");
        if (manifestDataSource is not null)
            File.WriteAllText(Path.Combine(_dir, name + ".manifest.json"), $$"""{"dataSource":"{{manifestDataSource}}"}""");
        return path;
    }

    [Fact]
    public void Manifest_data_source_wins_over_empty_path_rule()
        => Assert.Equal("HEDB", DataSourceResolver.Resolve(Normalized("校務類-校14", "HEDB"), "/x/1120校庫第二次/原始資料/a.xls", ""));

    [Fact]
    public void File_name_tag_decides_when_manifest_has_none()
        => Assert.Equal("TVEDB", DataSourceResolver.Resolve(Normalized("技專-研究類-研1", null), "/x/無標記/a.xlsx", ""));

    [Fact]
    public void School_database_path_falls_back_to_hedb_only_when_legacy_rule_is_empty()
    {
        Assert.Equal("HEDB", DataSourceResolver.Resolve(Normalized("研究類-研9", null), "/x/1120校庫第二次/原始資料/115【校庫】研究類2.xlsx", ""));
        Assert.Equal("STAT", DataSourceResolver.Resolve(Normalized("研究類-研9b", null), "/x/統計處/校庫.xlsx", "STAT"));
    }

    [Theory]
    [InlineData("HEDB", "技專-x", "")]      // manifest 與檔名標記矛盾
    [InlineData("HEDB", "y", "TVEDB")]      // 宣告與路徑判斷矛盾
    [InlineData(null, "高教-z", "TVEDB")]   // 檔名標記與路徑判斷矛盾
    public void Conflicts_are_rejected(string? manifest, string name, string legacy)
    {
        var ex = Assert.Throws<AccountingImportException>(() => DataSourceResolver.Resolve(Normalized(name, manifest), "/x/a.xlsx", legacy));
        Assert.Contains(ex.Issues, i => i.Code == "DataSourceAmbiguous");
    }

    [Fact]
    public void Nothing_resolved_is_rejected_instead_of_empty_string()
    {
        var ex = Assert.Throws<AccountingImportException>(() => DataSourceResolver.Resolve(Normalized("校務類-校15", null), "/x/plain/a.xls", ""));
        Assert.Contains(ex.Issues, i => i.Code == "DataSourceUnresolved");
    }

    [Fact]
    public void Manifest_na_is_ignored()
        => Assert.Equal("TVEDB", DataSourceResolver.Resolve(Normalized("w", "N/A"), "/x/技專/a.xlsx", "TVEDB"));
}
