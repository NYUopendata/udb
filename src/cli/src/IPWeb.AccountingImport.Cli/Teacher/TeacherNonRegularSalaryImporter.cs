using System.Security.Cryptography;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using IPWeb.AccountingImport.Cli.Queries;

namespace IPWeb.AccountingImport.Cli.Teacher;

public sealed class TeacherNonRegularSalaryImporter(
    TeacherClassHourWorksheetReader reader,
    TeacherNonRegularSalaryContractBoundary boundary,
    IUniversityQueryService universities,
    SqlTeacherNonRegularSalaryPersistence? persistence = null)
{
    private const string TvedbConfigSha = "981691c3397342b0e94d1a418ba08f7a76924c64b133478f217a6db282f6d217";
    private const string HedbConfigSha = "df0c1a81aeb79582205e70acb95c52b0da5d8316806318801fab370bdda0c9fd";

    public (int ExitCode, string Json) Import(string flatPath, string manifestPath,
        string configPath, string target, bool previewRows = false)
    {
        var (dataSource, source) = ReadSource(flatPath, manifestPath, configPath);
        var shaped = boundary.ProcessRows(dataSource, source);
        if (shaped.Any(x => x.Reason.Contains("來源批金額或比率驗證失敗", StringComparison.Ordinal)
            || x.Reason.Contains("金額", StringComparison.Ordinal)
            || x.Reason.Contains("比率", StringComparison.Ordinal))
            && shaped.All(x => x.Status == "rejected"))
            return (2, boundary.ProjectResultJson(shaped, "rejected"));

        var keys = new Dictionary<string, string?>(StringComparer.Ordinal);
        var prepared = boundary.ResolveSchools(shaped, id =>
        {
            if (!keys.TryGetValue(id, out var key))
            {
                key = universities.GetUniversityKey(id)?.UNIVERSITY_KEY;
                keys.Add(id, key);
            }
            return key?.Length == 12 ? key : null;
        });
        boundary.ValidatePreparedNaturalKeys(prepared);
        if (target == "json") return (0, boundary.ProjectResultJson(prepared, "preview", previewRows));
        if (target == "mssql")
        {
            if (persistence is null) throw new InvalidOperationException("教10 SQL persistence 不可用。");
            var run = boundary.RunSourceBatch(prepared, persistence.Commit);
            return (run.ExitCode, boundary.ProjectResultJson(run.Rows, run.TransactionStatus));
        }
        throw new InvalidDataException("教10 target 須為 json 或 mssql。");
    }

    private (string DataSource, TeacherNonRegularSalarySourceRow[] Rows) ReadSource(
        string flatPath, string manifestPath, string configPath)
    {
        using var doc = JsonDocument.Parse(File.ReadAllText(manifestPath));
        var m = doc.RootElement;
        var configId = Str(m, "configId");
        var isTvedb = configId == TeacherNonRegularSalaryContractBoundary.TvedbConfigId;
        var isHedb = configId == TeacherNonRegularSalaryContractBoundary.HedbConfigId;
        if (!isTvedb && !isHedb) throw new InvalidDataException("教10 mapping ID 不在核定來源內。");
        var sourceSha = isTvedb ? TeacherNonRegularSalaryContractBoundary.TvedbSourceSha256
            : TeacherNonRegularSalaryContractBoundary.HedbSourceSha256;
        var configSha = isTvedb ? TvedbConfigSha : HedbConfigSha;
        var dataSource = isTvedb ? "TVEDB" : "HEDB";
        var sheetName = isTvedb ? "教10" : "★教10-給校庫 (修正)";
        var start = isTvedb ? 7 : 5;
        var count = isTvedb ? 119 : 148;
        var sourcePath = Str(m, "sourcePath");
        var outputPath = Str(m, "outputPath");
        var reportPath = Path.ChangeExtension(manifestPath, null)!
            .Replace(".manifest", ".validation-report", StringComparison.Ordinal) + ".json";
        if (Str(m, "schema") != "ipweb.teacher.normalized-sheet.v1"
            || Str(m, "sourceSheet") != sheetName
            || !Path.IsPathFullyQualified(sourcePath) || !Path.IsPathFullyQualified(outputPath)
            || !Path.GetFullPath(outputPath).Equals(Path.GetFullPath(flatPath), StringComparison.Ordinal)
            || !File.Exists(sourcePath) || !File.Exists(flatPath) || !File.Exists(configPath) || !File.Exists(reportPath)
            || !Hash(sourcePath).Equals(sourceSha, StringComparison.OrdinalIgnoreCase)
            || !Str(m, "sourceSha256").Equals(sourceSha, StringComparison.OrdinalIgnoreCase)
            || !Hash(flatPath).Equals(Str(m, "outputSha256"), StringComparison.OrdinalIgnoreCase)
            || !Hash(configPath).Equals(configSha, StringComparison.OrdinalIgnoreCase)
            || !Str(m, "configSha256").Equals(configSha, StringComparison.OrdinalIgnoreCase)
            || !Hash(reportPath).Equals(Str(m, "validationReportSha256"), StringComparison.OrdinalIgnoreCase)
            || m.GetProperty("dataRowCount").GetInt32() != count
            || m.GetProperty("sourceDataStartRow").GetInt32() != start
            || m.GetProperty("sourceDataEndRow").GetInt32() != start + count - 1
            || !Ints(m, "sourceHeaderRows").SequenceEqual([2, 3, 4])
            || !Ints(m, "columnMapping").SequenceEqual(Enumerable.Range(1, 14)))
            throw new InvalidDataException("教10來源、mapping、產物或報告雜湊不符核定契約。");

        var allowed = Strings(m, "allowedDataRowTransforms");
        var applied = Strings(m, "appliedDataRowTransforms");
        var expectedTransforms = isTvedb ? new[] { "skipLeadingSourceRows" } : [];
        if (!allowed.SequenceEqual(expectedTransforms) || !applied.SequenceEqual(expectedTransforms))
            throw new InvalidDataException("教10資料列轉換宣告不符。");
        var mapping = m.GetProperty("sourceRowMapping");
        if (Str(mapping, "kind") != "contiguous" || mapping.GetProperty("sourceStartRow").GetInt32() != start
            || mapping.GetProperty("outputStartRow").GetInt32() != 2
            || mapping.GetProperty("count").GetInt32() != count)
            throw new InvalidDataException("教10來源列號對照不符。");
        if (isTvedb && (m.GetProperty("declaredLeadingSourceRowsToSkip").GetInt32() != 2
            || m.GetProperty("skippedSourceRowCount").GetInt32() != 2))
            throw new InvalidDataException("教10技職說明列略過證據不符。");

        using var reportDoc = JsonDocument.Parse(File.ReadAllText(reportPath));
        var report = reportDoc.RootElement;
        if (Str(report, "schema") != "ipweb.teacher.normalization-validation.v1"
            || !report.GetProperty("success").GetBoolean()
            || Str(report, "sourcePath") != sourcePath || Str(report, "sourceSheet") != sheetName
            || Str(report, "configSha256") != configSha)
            throw new InvalidDataException("教10轉換報告身分或驗證狀態不符。");
        if (isTvedb)
        {
            var skipped = report.GetProperty("skippedRows").EnumerateArray().ToArray();
            if (skipped.Length != 2 || skipped[0].GetProperty("sourceRowNumber").GetInt32() != 5
                || skipped[1].GetProperty("sourceRowNumber").GetInt32() != 6
                || skipped.Any(x => string.IsNullOrWhiteSpace(Str(x, "reason"))))
                throw new InvalidDataException("教10技職來源說明列追溯不符。");
            var originalRows = reader.ReadAllRows(sourcePath, sheetName).ToDictionary(x => x.RowNumber);
            foreach (var item in skipped)
            {
                var line = item.GetProperty("sourceRowNumber").GetInt32();
                if (!originalRows.TryGetValue(line, out var skippedOriginal)
                    || !item.GetProperty("sourceValues").EnumerateArray()
                        .Select(x => x.GetString() ?? "").All(value => value == skippedOriginal.Cells[0])
                    || item.GetProperty("sourceValues").GetArrayLength() != (line == 5 ? 1 : 14))
                    throw new InvalidDataException($"教10技職來源第 {line} 列略過原值不符。");
            }
        }
        var flat = reader.Read(flatPath, sheetName);
        boundary.VerifyNormalizedContract(sourceSha, configId, sheetName, flat.Headers, start, flat.Rows.Count);
        var original = reader.ReadAllRows(sourcePath, sheetName).ToDictionary(x => x.RowNumber);
        var result = new TeacherNonRegularSalarySourceRow[count];
        for (var i = 0; i < count; i++)
        {
            var sourceRow = start + i;
            if (flat.Rows[i].RowNumber != i + 2 || !original.TryGetValue(sourceRow, out var actual))
                throw new InvalidDataException($"教10來源第 {sourceRow} 列不存在或平面列號不符。");
            var sourceCells = Pad(actual.Cells);
            var flatCells = Pad(flat.Rows[i].Cells);
            if (!sourceCells.SequenceEqual(flatCells, StringComparer.Ordinal))
                throw new InvalidDataException($"教10來源第 {sourceRow} 列原格與平面表不符。");
            result[i] = new(sourceRow, sourceSha, sheetName, sourceCells, flatCells);
        }
        if (Checksum(result.Select(x => x.OriginalCells)) != Str(m, "sourceDataChecksum")
            || Checksum(result.Select(x => x.FlatCells)) != Str(m, "dataChecksum")
            || Str(m, "dataChecksum") != Str(m, "expectedDataChecksum"))
            throw new InvalidDataException("教10原格或平面資料 checksum 不符。");
        return (dataSource, result);
    }

    private static string[] Pad(IReadOnlyList<string> cells)
    {
        if (cells.Count > 14) throw new InvalidDataException("教10資料欄數超過 14。");
        return Enumerable.Range(0, 14).Select(i => i < cells.Count ? cells[i] : "").ToArray();
    }
    private static string Str(JsonElement item, string name) => item.GetProperty(name).GetString() ?? "";
    private static int[] Ints(JsonElement item, string name) => item.GetProperty(name).EnumerateArray().Select(x => x.GetInt32()).ToArray();
    private static string[] Strings(JsonElement item, string name) => item.GetProperty(name).EnumerateArray().Select(x => x.GetString() ?? "").ToArray();
    private static string Hash(string path) => Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path))).ToLowerInvariant();
    private static string Checksum(IEnumerable<IReadOnlyList<string>> rows)
    {
        var json = JsonSerializer.Serialize(rows.Select(x => x.ToArray()).ToArray(),
            new JsonSerializerOptions { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping });
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(json))).ToLowerInvariant();
    }
}
