using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.Cli.Teacher;

// Contract boundary skeleton. Behavioral tests define the fill that follows RED review.
public sealed record TeacherStudentRatioSourceRow(
    int OriginalRowNumber, string Year, string BuildType, string UniversityType,
    string UniversityId, string UniversityName, string StudentCount,
    string TeacherCount, string Ratio);

public sealed record TeacherStudentRatioTargetRow(
    int OriginalRowNumber, int Year, string UniversityId,
    int StudentCount, int TeacherCount, decimal Ratio,
    string DataSource, string HaveData, string Active);

public sealed class TeacherStudentRatioReadSourceStage
{
    public const string ApprovedSourceSha256 = "2baadbb424016e39a1252107f9aebfd4814dd2a0f3df72d9b5a56aacdc6fce16";
    public const string ApprovedConfigSha256 = "e818e1259d3c1e898b65402a73d33426626c17d2497d68082504bae9ebbd39ab";
    public const string ApprovedConfigId = "teacher-student-ratio-114-stat-summary";
    public static readonly string[] Headers = ["學年度", "設立別", "學校類別", "學校代碼", "學校名稱", "日間學生數", "日間專任教師(含助教)", "日間生師比"];

    private readonly string _approvedSourceSha256;
    private readonly string _approvedConfigSha256;
    public TeacherStudentRatioReadSourceStage(string? approvedSourceSha256 = null, string? approvedConfigSha256 = null)
    {
        _approvedSourceSha256 = approvedSourceSha256 ?? ApprovedSourceSha256;
        _approvedConfigSha256 = approvedConfigSha256 ?? ApprovedConfigSha256;
    }

    public bool IsApprovedSource(string sourceSha256, string configId, string outputSha256)
        => string.Equals(sourceSha256, _approvedSourceSha256, StringComparison.OrdinalIgnoreCase)
           && configId == ApprovedConfigId && IsSha256(outputSha256);

    public IReadOnlyList<int> VerifyManifest(string normalizedPath, string manifestPath, string configPath)
    {
        using var document = JsonDocument.Parse(File.ReadAllText(manifestPath));
        var root = document.RootElement;
        var sourcePath = root.GetProperty("sourcePath").GetString() ?? "";
        var outputPath = root.GetProperty("outputPath").GetString() ?? "";
        var sourceSha = root.GetProperty("sourceSha256").GetString() ?? "";
        var configId = root.GetProperty("configId").GetString() ?? "";
        var outputSha = root.GetProperty("outputSha256").GetString() ?? "";
        if (root.GetProperty("schema").GetString() != "ipweb.teacher.normalized-sheet.v1"
            || !IsApprovedSource(sourceSha, configId, outputSha)
            || root.GetProperty("sourceSheet").GetString() != "工作表1"
            || Path.GetFileName(sourcePath) != "教5.日間學制生師比-以「校」統計.xlsx"
            || !Path.IsPathFullyQualified(sourcePath) || !Path.IsPathFullyQualified(outputPath)
            || !Path.GetFullPath(outputPath).Equals(Path.GetFullPath(normalizedPath), StringComparison.Ordinal)
            || !File.Exists(sourcePath) || !File.Exists(normalizedPath) || !File.Exists(configPath)
            || !Hash(sourcePath).Equals(sourceSha, StringComparison.OrdinalIgnoreCase)
            || !Hash(normalizedPath).Equals(outputSha, StringComparison.OrdinalIgnoreCase)
            || !Hash(configPath).Equals(_approvedConfigSha256, StringComparison.OrdinalIgnoreCase)
            || !Hash(configPath).Equals(root.GetProperty("configSha256").GetString(), StringComparison.OrdinalIgnoreCase)
            || !root.GetProperty("headers").EnumerateArray().Select(v => v.GetString()).SequenceEqual(Headers)
            || !root.GetProperty("columnMapping").EnumerateArray().Select(v => v.GetInt32()).SequenceEqual(Enumerable.Range(1, 8))
            || root.GetProperty("sourceDataStartRow").GetInt32() != 2
            || root.GetProperty("sourceHeaderRows").EnumerateArray().Select(v => v.GetInt32()).Single() != 1
            || root.GetProperty("sourceDataChecksum").GetString() != root.GetProperty("dataChecksum").GetString()
            || root.GetProperty("expectedDataChecksum").GetString() != root.GetProperty("dataChecksum").GetString())
            throw new InvalidDataException("教5 normalized source or manifest does not match the approved source contract.");
        var count = root.GetProperty("dataRowCount").GetInt32();
        var mapping = root.GetProperty("sourceRowMapping");
        var start = mapping.GetProperty("sourceStartRow").GetInt32();
        var end = root.GetProperty("sourceDataEndRow").GetInt32();
        if (count != 147 || mapping.GetProperty("kind").GetString() != "contiguous"
            || mapping.GetProperty("outputStartRow").GetInt32() != 2
            || mapping.GetProperty("count").GetInt32() != count
            || start != 2 || end != 148)
            throw new InvalidDataException("教5 source row mapping is invalid.");
        return Enumerable.Range(start, count).ToArray();
    }

    public void VerifyWorkbook(SourceWorkbook original, SourceWorkbook normalized, string expectedDataChecksum)
    {
        if (original.SheetName != "工作表1" || normalized.SheetName != "工作表1"
            || !original.Headers.SequenceEqual(Headers) || !normalized.Headers.SequenceEqual(Headers)
            || original.Rows.Count != 147 || normalized.Rows.Count != 147)
            throw new InvalidDataException("教5 workbook structure differs from the approved 114 source.");
        for (var i = 0; i < 147; i++)
        {
            var raw = original.Rows[i];
            var flat = normalized.Rows[i];
            if (raw.RowNumber != i + 2 || flat.RowNumber != i + 2
                || raw.Cells.Count != 8 || flat.Cells.Count != 8
                || !raw.Cells.SequenceEqual(flat.Cells, StringComparer.Ordinal))
                throw new InvalidDataException($"教5來源第 {i + 2} 列與平面產物不同。");
        }
        var data = normalized.Rows.Select(r => r.Cells.ToArray()).ToArray();
        var json = JsonSerializer.Serialize(data, new JsonSerializerOptions { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping });
        var actualChecksum = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(json))).ToLowerInvariant();
        if (!actualChecksum.Equals(expectedDataChecksum, StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("教5來源資料 checksum 與實際平面列不同。");
    }

    private static bool IsSha256(string text) => text.Length == 64 && text.All(Uri.IsHexDigit);
    private static string Hash(string path) => Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path))).ToLowerInvariant();
}

public sealed class TeacherStudentRatioApplyBusinessRulesStage
{
    public IReadOnlyList<TeacherStudentRatioTargetRow> Execute(IReadOnlyList<TeacherStudentRatioSourceRow> rows)
    {
        if (rows.Count == 0) throw new InvalidDataException("教5 source has no data rows.");
        var seen = new HashSet<string>(StringComparer.Ordinal);
        var result = new List<TeacherStudentRatioTargetRow>(rows.Count);
        foreach (var row in rows)
        {
            var code = row.UniversityId.Trim();
            if (row.OriginalRowNumber < 2 || row.Year != "114"
                || string.IsNullOrWhiteSpace(row.BuildType) || string.IsNullOrWhiteSpace(row.UniversityType)
                || string.IsNullOrWhiteSpace(row.UniversityName) || string.IsNullOrWhiteSpace(code)
                || !seen.Add(code)
                || !int.TryParse(row.StudentCount, NumberStyles.None, CultureInfo.InvariantCulture, out var students)
                || !int.TryParse(row.TeacherCount, NumberStyles.None, CultureInfo.InvariantCulture, out var teachers)
                || !decimal.TryParse(row.Ratio, NumberStyles.Number, CultureInfo.InvariantCulture, out var sourceRatio)
                || sourceRatio < 0m || sourceRatio > 99999999.99m)
                throw new InvalidDataException($"教5來源第 {row.OriginalRowNumber} 列不符合契約。");
            var ratio = decimal.Round(sourceRatio, 2, MidpointRounding.AwayFromZero);
            result.Add(new TeacherStudentRatioTargetRow(row.OriginalRowNumber, 114, code,
                students, teachers, ratio, "STAT", "Y", "N"));
        }
        return result;
    }
}
