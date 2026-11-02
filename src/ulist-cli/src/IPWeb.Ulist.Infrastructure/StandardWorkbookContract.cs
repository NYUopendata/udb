using System.Security.Cryptography;
using System.Text.Json;
using IPWeb.Ulist.Application;

namespace IPWeb.Ulist.Infrastructure;

/// <summary>建置時內嵌同一份標準表契約；執行時不依賴repository或本機絕對路徑。</summary>
public sealed class StandardWorkbookContract
{
    public string Sha256 { get; }
    public IReadOnlyList<StandardSheetSchema> Sheets { get; }
    public StandardWorkbookContract()
    {
        using var stream = typeof(StandardWorkbookContract).Assembly.GetManifestResourceStream("StandardWorkbookContract.json")!;
        using var buffer = new MemoryStream();
        stream.CopyTo(buffer);
        var bytes = buffer.ToArray();
        Sha256 = Convert.ToHexStringLower(SHA256.HashData(bytes));
        using var json = JsonDocument.Parse(bytes);
        Sheets = Array.AsReadOnly(json.RootElement.GetProperty("sheets").EnumerateArray().Select(sheet =>
        {
            var headers = sheet.GetProperty("headers").EnumerateArray().Select(h => h.GetString()!).ToArray();
            return new StandardSheetSchema(sheet.GetProperty("name").GetString()!, headers,
                headers.Select(h => sheet.GetProperty("cell_types").GetProperty(h).GetString()!));
        }).ToArray());
    }
}
