using System.Text.Json;
using IPWeb.ReportImport.Cli.Accounting;

namespace IPWeb.ReportImport.Cli.Infrastructure.Normalization;

/// <summary>
/// 資料來源判斷（契約 shared.data_source_resolution）：依序採 manifest dataSource、標準化檔名來源標記、各命令原有路徑判斷
/// （原判斷為空且原件路徑含「校庫」時視為 HEDB）。互相矛盾或皆無結果即拒絕，不回傳空字串。
/// </summary>
public static class DataSourceResolver
{
    private static readonly (string Tag, string Code)[] Tags =
        [("高教", "HEDB"), ("技專", "TVEDB"), ("統計處", "STAT"), ("會計處", "ACCOUNTING"), ("教育部", "MOE")];

    public static string Resolve(string? normalizedFilePath, string? originalPath, string? legacyResult)
    {
        var manifest = ManifestDataSource(normalizedFilePath);
        var tag = FileNameTag(normalizedFilePath);
        if (manifest is not null && tag is not null && manifest != tag)
            throw Fail("DataSourceAmbiguous", $"manifest 來源 {manifest} 與標準化檔名標記 {tag} 不同。");
        var declared = manifest ?? tag;
        var inferred = !string.IsNullOrWhiteSpace(legacyResult) ? legacyResult.Trim()
            : originalPath is not null && originalPath.Contains("校庫", StringComparison.Ordinal) ? "HEDB" : null;
        if (declared is not null && inferred is not null && declared != inferred)
            throw Fail("DataSourceAmbiguous", $"宣告來源 {declared} 與路徑判斷 {inferred} 不同（原件：{originalPath}）。");
        return declared ?? inferred
            ?? throw Fail("DataSourceUnresolved", $"無法判斷資料來源：manifest 未記錄、標準化檔名無來源標記，原件路徑也無法判定（{originalPath}）。");
    }

    /// <summary>標準化檔名開頭的來源標記（例如「高教-…normalized.xlsx」）。</summary>
    public static string? FileNameTag(string? normalizedFilePath)
    {
        if (string.IsNullOrWhiteSpace(normalizedFilePath)) return null;
        var name = Path.GetFileName(normalizedFilePath);
        foreach (var (tag, code) in Tags)
            if (name.StartsWith(tag + "-", StringComparison.Ordinal)) return code;
        return null;
    }

    /// <summary>同目錄同主檔名的 .manifest.json 所記錄的 dataSource；未記錄或為 N/A 時回傳 null。</summary>
    public static string? ManifestDataSource(string? normalizedFilePath)
    {
        if (string.IsNullOrWhiteSpace(normalizedFilePath) || !normalizedFilePath.EndsWith(".normalized.xlsx", StringComparison.OrdinalIgnoreCase)) return null;
        var manifest = normalizedFilePath[..^".normalized.xlsx".Length] + ".manifest.json";
        if (!File.Exists(manifest)) return null;
        using var document = JsonDocument.Parse(File.ReadAllText(manifest));
        return document.RootElement.TryGetProperty("dataSource", out var value) && value.ValueKind == JsonValueKind.String
            && value.GetString() is { Length: > 0 } text && text != "N/A" ? text.Trim() : null;
    }

    private static AccountingImportException Fail(string code, string message) => new([new(code, message, null, "DataSource")]);
}
