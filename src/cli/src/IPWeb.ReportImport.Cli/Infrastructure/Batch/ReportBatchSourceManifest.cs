using System.Text.Json;
using IPWeb.ReportImport.Cli.Accounting;

namespace IPWeb.ReportImport.Cli.Infrastructure.Batch;

/// <summary>從標準化 manifest 取得批次來源追溯：原件檔名與 SHA-256。</summary>
public static class ReportBatchSourceManifest
{
    public static (string FileName, string Sha256) Read(string? manifestPath)
    {
        string? name = null, sha = null;
        try
        {
            using var manifest = JsonDocument.Parse(File.ReadAllText(manifestPath ?? ""));
            if (manifest.RootElement.TryGetProperty("sourcePath", out var path) && path.ValueKind == JsonValueKind.String) name = Path.GetFileName(path.GetString());
            if (manifest.RootElement.TryGetProperty("sourceSha256", out var hash) && hash.ValueKind == JsonValueKind.String) sha = hash.GetString();
        }
        catch (Exception ex) when (ex is IOException or JsonException or UnauthorizedAccessException or ArgumentException) { }
        if (string.IsNullOrWhiteSpace(name) || sha is not { Length: 64 } || !sha.All(Uri.IsHexDigit))
            throw new AccountingImportException([new("BatchSourceManifestInvalid", "manifest須提供來源檔名與SHA-256。", null, null)]);
        return (name, sha.ToLowerInvariant());
    }
}
