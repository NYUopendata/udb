using System.Globalization;
using System.Text.Json;
using System.Text;
using IPWeb.Ulist.Application;

namespace IPWeb.Ulist.Infrastructure;

/// <summary>使用唯讀擷取的實體schema檢查候選，不依賴EDMX；不截字或將非法數值改成0。</summary>
public sealed class ImportStorageContract : IImportStorageContract
{
    private sealed record Column(string Name, string Type, int Length, int Precision, int Scale, bool Nullable, bool Identity, bool HasDefault, string? Collation);
    private readonly IReadOnlyDictionary<string, Column[]> tables;
    public ImportStorageContract()
    {
        using var stream = typeof(ImportStorageContract).Assembly.GetManifestResourceStream("ImportStorageSchema.json")!;
        using var json = JsonDocument.Parse(stream);
        tables = json.RootElement.GetProperty("tables").EnumerateObject().ToDictionary(t => t.Name, t => t.Value.GetProperty("columns").EnumerateArray()
            .Select(c => new Column(c.GetProperty("name").GetString()!, c.GetProperty("type_name").GetString()!,
                c.GetProperty("max_length").GetInt32(), c.GetProperty("precision").GetInt32(), c.GetProperty("scale").GetInt32(),
                c.GetProperty("is_nullable").GetBoolean(), c.GetProperty("is_identity").GetBoolean(), c.GetProperty("default_definition").ValueKind != JsonValueKind.Null,
                c.GetProperty("collation_name").GetString())).ToArray());
    }
    public IReadOnlyList<CandidateStorageIssue> Validate(DatabaseCandidate candidate)
    {
        if (!tables.TryGetValue(candidate.Table, out var columns)) throw new InvalidOperationException("UnknownImportTarget");
        if (candidate.Values.Keys.Any(k => columns.All(c => c.Name != k))) throw new InvalidOperationException("UnknownImportColumn");
        var issues = new List<CandidateStorageIssue>();
        foreach (var c in columns)
        {
            var present = candidate.Values.TryGetValue(c.Name, out var value);
            if (c.Identity)
            {
                if (present) throw new InvalidOperationException("IdentityMustBeDatabaseGenerated");
                continue;
            }
            if (value is null)
            {
                if (!c.Nullable && (present || !c.HasDefault)) issues.Add(new(c.Name, "Storage.Required", "資料庫必要欄位不可為NULL"));
                continue;
            }
            if (value is CandidateKey)
            {
                if (c.Type != "nvarchar" || c.Length < 24) throw new InvalidOperationException("InvalidCandidateKeyColumn");
                continue;
            }
            if (c.Type is "nvarchar" or "nchar")
            {
                if (value is not string s) throw new InvalidOperationException("InvalidImportTextType");
                if (c.Length != -1 && s.Length > c.Length / 2) issues.Add(new(c.Name, "Storage.TextLength", $"文字UTF-16長度{s.Length}超過欄位上限{c.Length / 2}；保留原文，不截斷"));
            }
            else if (c.Type == "varchar")
            {
                if (value is not string text) throw new InvalidOperationException("InvalidImportTextType");
                if (c.Collation != "Chinese_Taiwan_Stroke_CI_AS") throw new InvalidOperationException("UnsupportedVarcharCollation");
                Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
                var encoding = Encoding.GetEncoding(950, EncoderFallback.ExceptionFallback, DecoderFallback.ExceptionFallback);
                try
                {
                    if (c.Length != -1 && encoding.GetByteCount(text) > c.Length)
                        issues.Add(new(c.Name, "Storage.TextLength", $"文字Big5位元組長度超過欄位上限{c.Length}；保留原文，不截斷"));
                }
                catch (EncoderFallbackException) { issues.Add(new(c.Name, "Storage.TextEncoding", "文字無法以資料庫Big5編碼無損儲存；保留原文，不替換")); }
            }
            else if (c.Type == "int")
            {
                if (value is not int) throw new InvalidOperationException("InvalidImportIntegerType");
            }
            else if (c.Type is "numeric" or "decimal")
            {
                if (value is not decimal number) throw new InvalidOperationException("InvalidImportDecimalType");
                var limit = 1m;
                for (var i = 0; i < c.Precision - c.Scale; i++) limit *= 10m;
                var stored = decimal.Round(number, c.Scale, MidpointRounding.AwayFromZero);
                if (stored != number) issues.Add(new(c.Name, "Storage.DecimalScale", $"來源數值{number.ToString(CultureInfo.InvariantCulture)}無法以{c.Type}({c.Precision},{c.Scale})無損儲存；拒絕寫入，保留原文，不截斷或捨入"));
                if (stored <= -limit || stored >= limit) issues.Add(new(c.Name, "Storage.DecimalOverflow", $"數值超過{c.Type}({c.Precision},{c.Scale})範圍"));
            }
            else throw new InvalidOperationException("UnsupportedImportColumnType");
        }
        return issues.AsReadOnly();
    }
    public IReadOnlyList<CandidateStorageIssue> DescribeAdjustments(DatabaseCandidate candidate)
    {
        var issues = new List<CandidateStorageIssue>();
        foreach (var c in tables[candidate.Table].Where(c => c.Type is "numeric" or "decimal"))
        {
            if (candidate.Values.GetValueOrDefault(c.Name) is not decimal number) continue;
            var stored = decimal.Round(number, c.Scale, MidpointRounding.AwayFromZero);
            if (stored != number) issues.Add(new(c.Name, "Storage.DecimalRounding", $"來源數值{number.ToString(CultureInfo.InvariantCulture)}將依資料庫精度儲存為{stored.ToString(CultureInfo.InvariantCulture)}"));
        }
        return issues.AsReadOnly();
    }
}
