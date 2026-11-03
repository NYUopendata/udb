using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.Cli.Teacher;

public sealed record TeacherGrowthRateSourceRow(
    int OriginalRowNumber, string Year, string UniversityId,
    string CurrentCount, string Nearly1Count, string Nearly2Count, string Nearly3Count,
    string CurrentRate, string Nearly1Rate, string Nearly2Rate);

public sealed record TeacherGrowthRateTargetRow(
    int OriginalRowNumber, int Year, string UniversityId,
    int CurrentCount, int Nearly1Count, int Nearly2Count, int Nearly3Count,
    decimal CurrentRate, decimal Nearly1Rate, decimal Nearly2Rate,
    string DataSource, string Regular, string HaveData, string Active);

public sealed class TeacherGrowthRateContractBoundary
{
    public const string ApprovedSourceSha256 = "35f8b69c6637a3ee81a9bf113d7db1109e740777bcf92ee0d731085e4049c6fa";
    public const string ApprovedConfigSha256 = "66c66a6feb2f65cf7470c26a46a676b53e3d2b1c1e8416c975bc3bb71993b3ea";
    public const string ApprovedConfigId = "teacher-growth-rate-114-stat-summary";
    public const string SourceFileName = "教6.近3學年度專任教師數增減比率-以「校」統計.xlsx";
    public const string SheetName = "工作表2";
    public static readonly string[] Headers = [
        "學年度", "設立別", "學校類別", "學校代碼", "學校名稱",
        "專任教師數114學年度", "專任教師數113學年度", "專任教師數112學年度",
        "專任教師數111學年度", "專任教師增減比率114學年度",
        "專任教師增減比率113學年度", "專任教師增減比率112學年度"
    ];

    public bool IsApprovedSource(string sourceSha256, string configSha256, string configId)
        => string.Equals(sourceSha256, ApprovedSourceSha256, StringComparison.OrdinalIgnoreCase)
           && string.Equals(configSha256, ApprovedConfigSha256, StringComparison.OrdinalIgnoreCase)
           && configId == ApprovedConfigId;

    public bool HasExpectedHeaders(IReadOnlyList<string> headers)
        => headers.SequenceEqual(Headers, StringComparer.Ordinal);

    public IReadOnlyList<int> VerifyManifest(string normalizedPath, string manifestPath, string configPath)
    {
        using var document = JsonDocument.Parse(File.ReadAllText(manifestPath));
        var root = document.RootElement;
        var sourcePath = root.GetProperty("sourcePath").GetString() ?? "";
        var outputPath = root.GetProperty("outputPath").GetString() ?? "";
        var sourceSha = root.GetProperty("sourceSha256").GetString() ?? "";
        var configSha = root.GetProperty("configSha256").GetString() ?? "";
        var outputSha = root.GetProperty("outputSha256").GetString() ?? "";
        if (root.GetProperty("schema").GetString() != "ipweb.teacher.normalized-sheet.v1"
            || !IsApprovedSource(sourceSha, configSha, root.GetProperty("configId").GetString() ?? "")
            || root.GetProperty("sourceSheet").GetString() != SheetName
            || Path.GetFileName(sourcePath) != SourceFileName
            || !Path.IsPathFullyQualified(sourcePath) || !Path.IsPathFullyQualified(outputPath)
            || !Path.GetFullPath(outputPath).Equals(Path.GetFullPath(normalizedPath), StringComparison.Ordinal)
            || !File.Exists(sourcePath) || !File.Exists(normalizedPath) || !File.Exists(configPath)
            || !Hash(sourcePath).Equals(sourceSha, StringComparison.OrdinalIgnoreCase)
            || !Hash(normalizedPath).Equals(outputSha, StringComparison.OrdinalIgnoreCase)
            || !Hash(configPath).Equals(configSha, StringComparison.OrdinalIgnoreCase)
            || !root.GetProperty("headers").EnumerateArray().Select(v => v.GetString()).SequenceEqual(Headers)
            || !root.GetProperty("columnMapping").EnumerateArray().Select(v => v.GetInt32()).SequenceEqual(Enumerable.Range(1, 12))
            || root.GetProperty("sourceDataStartRow").GetInt32() != 2
            || root.GetProperty("sourceDataEndRow").GetInt32() != 148
            || root.GetProperty("sourceHeaderRows").EnumerateArray().Select(v => v.GetInt32()).Single() != 1
            || root.GetProperty("sourceDataChecksum").GetString() != root.GetProperty("dataChecksum").GetString()
            || root.GetProperty("expectedDataChecksum").GetString() != root.GetProperty("dataChecksum").GetString())
            throw new InvalidDataException("教6 normalized source or manifest does not match the approved 114 contract.");
        var count = root.GetProperty("dataRowCount").GetInt32();
        var mapping = root.GetProperty("sourceRowMapping");
        if (count != 147 || mapping.GetProperty("kind").GetString() != "contiguous"
            || mapping.GetProperty("outputStartRow").GetInt32() != 2
            || mapping.GetProperty("sourceStartRow").GetInt32() != 2
            || mapping.GetProperty("count").GetInt32() != count)
            throw new InvalidDataException("教6 source row mapping is invalid.");
        return Enumerable.Range(2, count).ToArray();
    }

    public void VerifyWorkbook(SourceWorkbook original, SourceWorkbook normalized, string expectedDataChecksum)
    {
        if (original.SheetName != SheetName || normalized.SheetName != SheetName
            || !HasExpectedHeaders(original.Headers) || !HasExpectedHeaders(normalized.Headers)
            || original.Rows.Count != 147 || normalized.Rows.Count != 147)
            throw new InvalidDataException("教6 workbook structure differs from the approved source.");
        for (var i = 0; i < 147; i++)
        {
            var raw = original.Rows[i];
            var flat = normalized.Rows[i];
            if (raw.RowNumber != i + 2 || flat.RowNumber != i + 2
                || raw.Cells.Count != 12 || flat.Cells.Count != 12
                || !raw.Cells.SequenceEqual(flat.Cells, StringComparer.Ordinal))
                throw new InvalidDataException($"教6來源第 {i + 2} 列與平面產物不同。");
        }
        var data = normalized.Rows.Select(r => r.Cells.ToArray()).ToArray();
        var json = JsonSerializer.Serialize(data, new JsonSerializerOptions { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping });
        var actualChecksum = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(json))).ToLowerInvariant();
        if (!actualChecksum.Equals(expectedDataChecksum, StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("教6來源資料 checksum 與實際平面列不同。");
    }

    public IReadOnlyList<TeacherGrowthRateTargetRow> ApplyBusinessRules(
        IReadOnlyList<TeacherGrowthRateSourceRow> rows)
    {
        if (rows.Count == 0) throw new InvalidDataException("教6 source has no data rows.");
        var seen = new HashSet<string>(StringComparer.Ordinal);
        var result = new List<TeacherGrowthRateTargetRow>(rows.Count);
        foreach (var row in rows)
        {
            var code = row.UniversityId;
            if (row.OriginalRowNumber < 2 || row.Year != "114"
                || code.Length != 4 || string.IsNullOrWhiteSpace(code) || !seen.Add(code)
                || !TryCount(row.CurrentCount, out var current)
                || !TryCount(row.Nearly1Count, out var nearly1)
                || !TryCount(row.Nearly2Count, out var nearly2)
                || !TryCount(row.Nearly3Count, out var nearly3)
                || !TryRate(row.CurrentRate, out var currentRate)
                || !TryRate(row.Nearly1Rate, out var nearly1Rate)
                || !TryRate(row.Nearly2Rate, out var nearly2Rate))
                throw new InvalidDataException($"教6來源第 {row.OriginalRowNumber} 列不符合契約。");
            result.Add(new(row.OriginalRowNumber, 114, code, current, nearly1, nearly2, nearly3,
                currentRate, nearly1Rate, nearly2Rate, "STAT", "Full", "Y", "N"));
        }
        return result;
    }

    public bool IsExistingBatchDuplicate(
        int year, string dataSource, string universityKey, string regular,
        IReadOnlyCollection<(int Year, string DataSource, string UniversityKey, string Regular)> existing)
        => existing.Any(row => row.Year == year && row.DataSource == dataSource
                               && row.UniversityKey == universityKey && row.Regular == regular);

    private static bool TryCount(string value, out int count)
        => int.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out count) && count >= 0;

    private static bool TryRate(string value, out decimal rate)
    {
        rate = 0;
        if (!decimal.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out var parsed)
            || parsed is < -999999.9999m or > 999999.9999m)
            return false;
        rate = decimal.Round(parsed, 4, MidpointRounding.AwayFromZero);
        return true;
    }

    private static string Hash(string path)
        => Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path))).ToLowerInvariant();
}
