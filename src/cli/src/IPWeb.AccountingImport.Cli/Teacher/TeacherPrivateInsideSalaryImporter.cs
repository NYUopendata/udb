using System.Security.Cryptography;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using IPWeb.AccountingImport.Cli.Queries;

namespace IPWeb.AccountingImport.Cli.Teacher;

public sealed record TeacherPrivateInsideSalaryImportResult(int ExitCode, string Json);

public sealed class TeacherPrivateInsideSalaryImporter(
    TeacherClassHourWorksheetReader reader,
    TeacherPrivateInsideSalaryContractBoundary boundary,
    TeacherPrivateInsideSalaryBatchBoundary batch,
    IUniversityQueryService universities,
    SqlTeacherPrivateInsideSalaryPersistence? persistence = null)
{
    public const string ApprovedConfigSha256 = "0b7886114071b1b5b5357ece9bac159816de254f509aef5aab5aa4f468281776";

    public TeacherPrivateInsideSalaryImportResult Import(string flatPath, string manifestPath,
        string configPath, string target, string? outputPath)
    {
        if (target == "mssql" && !string.IsNullOrWhiteSpace(outputPath))
            throw new InvalidDataException("教9 SQL process result 只輸出至 stdout；--output 僅限 JSON 預覽。");
        var source = ReadSource(flatPath, manifestPath, configPath);
        var shaped = boundary.ProcessRows(source);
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
        TeacherPrivateInsideSalaryBatchRunResult run;
        if (target == "json") run = new(0, "preview", prepared);
        else if (target == "mssql") run = batch.Run(prepared, rows =>
            (persistence ?? throw new InvalidOperationException("教9 SQL 寫入不可用。")).Commit(rows));
        else throw new InvalidDataException("教9輸出目標須為 json 或 mssql。");
        if (run.Rows.Count != 100) throw new InvalidDataException("教9 process result 原列數不守恆。");
        var json = boundary.ProjectResultJson(run.Rows, run.TransactionStatus);
        if (!string.IsNullOrWhiteSpace(outputPath))
        {
            using var stream = new FileStream(outputPath, FileMode.CreateNew, FileAccess.Write, FileShare.None);
            using var writer = new StreamWriter(stream, new UTF8Encoding(false));
            writer.WriteLine(json);
        }
        return new(run.ExitCode, json);
    }

    private TeacherPrivateInsideSalarySourceRow[] ReadSource(string flatPath, string manifestPath, string configPath)
    {
        using var doc = JsonDocument.Parse(File.ReadAllText(manifestPath));
        var m = doc.RootElement;
        var sourcePath = String(m, "sourcePath");
        var outputPath = String(m, "outputPath");
        var sourceSha = String(m, "sourceSha256");
        var reportPath = Path.ChangeExtension(manifestPath, null)!.Replace(".manifest", ".validation-report", StringComparison.Ordinal) + ".json";
        if (String(m, "schema") != "ipweb.teacher.normalized-sheet.v1"
            || String(m, "configId") != TeacherPrivateInsideSalaryContractBoundary.ApprovedConfigId
            || String(m, "sourceSheet") != "工作表1"
            || !Path.IsPathFullyQualified(sourcePath) || !Path.IsPathFullyQualified(outputPath)
            || !Path.GetFullPath(outputPath).Equals(Path.GetFullPath(flatPath), StringComparison.Ordinal)
            || !File.Exists(sourcePath) || !File.Exists(flatPath) || !File.Exists(configPath) || !File.Exists(reportPath)
            || !Hash(sourcePath).Equals(sourceSha, StringComparison.OrdinalIgnoreCase)
            || !Hash(flatPath).Equals(String(m, "outputSha256"), StringComparison.OrdinalIgnoreCase)
            || !Hash(configPath).Equals(String(m, "configSha256"), StringComparison.OrdinalIgnoreCase)
            || !Hash(configPath).Equals(ApprovedConfigSha256, StringComparison.OrdinalIgnoreCase)
            || !Hash(reportPath).Equals(String(m, "validationReportSha256"), StringComparison.OrdinalIgnoreCase)
            || m.GetProperty("dataRowCount").GetInt32() != 100
            || m.GetProperty("sourceDataStartRow").GetInt32() != 2
            || m.GetProperty("sourceDataEndRow").GetInt32() != 101
            || !Ints(m, "sourceHeaderRows").SequenceEqual([1])
            || !Ints(m, "columnMapping").SequenceEqual(Enumerable.Range(1, 15))
            || m.GetProperty("allowedDataRowTransforms").GetArrayLength() != 0
            || m.GetProperty("appliedDataRowTransforms").GetArrayLength() != 0
            || m.GetProperty("valueTransformationCount").GetInt32() + m.GetProperty("valueConversionIssueCount").GetInt32() != 400)
            throw new InvalidDataException("教9來源、mapping、產物或報告不符合核定契約。");
        var mapping = m.GetProperty("sourceRowMapping");
        if (String(mapping, "kind") != "contiguous" || mapping.GetProperty("sourceStartRow").GetInt32() != 2
            || mapping.GetProperty("outputStartRow").GetInt32() != 2 || mapping.GetProperty("count").GetInt32() != 100)
            throw new InvalidDataException("教9 manifest 列號對應不符。");
        var declared = m.GetProperty("declaredValueTransforms");
        if (declared.GetArrayLength() != 1 || !Ints(declared[0], "outputColumns").SequenceEqual([9, 11, 13, 15])
            || String(declared[0], "operation") != "scaleDecimal" || String(declared[0], "sourceScale") != "ratio"
            || String(declared[0], "targetScale") != "percentagePoint" || String(declared[0], "factor") != "100"
            || declared[0].GetProperty("decimalPlaces").GetInt32() != 2
            || String(declared[0], "rounding") != "halfAwayFromZero"
            || String(declared[0], "integerInputFormat") != "integer"
            || String(declared[0], "fractionalInputFormat") != "fixedScale"
            || String(declared[0], "invalid") != "preserveAndReport")
            throw new InvalidDataException("教9 manifest 比率轉換宣告不符。");
        var headers = m.GetProperty("headers").EnumerateArray().Select(x => x.GetString() ?? "").ToArray();
        boundary.VerifyNormalizedContract(sourceSha, String(m, "configId"), headers, 2, 100);
        var original = reader.Read(sourcePath, "工作表1");
        var flat = reader.Read(flatPath, "工作表1");
        if (!original.Headers.SequenceEqual(TeacherPrivateInsideSalaryContractBoundary.Headers)
            || !flat.Headers.SequenceEqual(TeacherPrivateInsideSalaryContractBoundary.Headers)
            || original.Rows.Count != 100 || flat.Rows.Count != 100)
            throw new InvalidDataException("教9原件／平面表頭或列數不符。");
        using var reportDoc = JsonDocument.Parse(File.ReadAllText(reportPath));
        var report = reportDoc.RootElement;
        if (String(report, "schema") != "ipweb.teacher.normalization-validation.v1"
            || !report.GetProperty("success").GetBoolean()
            || String(report, "sourcePath") != sourcePath
            || String(report, "sourceSheet") != "工作表1"
            || String(report, "configSha256") != ApprovedConfigSha256
            || report.GetProperty("valueTransformations").GetArrayLength() != m.GetProperty("valueTransformationCount").GetInt32()
            || report.GetProperty("valueConversionIssues").GetArrayLength() != m.GetProperty("valueConversionIssueCount").GetInt32())
            throw new InvalidDataException("教9轉換報告身分或筆數不符。");
        var reported = new Dictionary<(int Row, int Column), (string Source, string Output)>();
        foreach (var entry in report.GetProperty("valueTransformations").EnumerateArray())
        {
            var row = entry.GetProperty("sourceRowNumber").GetInt32();
            var col = entry.GetProperty("outputColumn").GetInt32();
            if (entry.GetProperty("sourceColumn").GetInt32() != col || !new[] { 9, 11, 13, 15 }.Contains(col)
                || !reported.TryAdd((row, col), (String(entry, "sourceValue"), String(entry, "outputValue"))))
                throw new InvalidDataException("教9轉換報告來源格重複或欄位錯誤。");
        }
        foreach (var entry in report.GetProperty("valueConversionIssues").EnumerateArray())
        {
            var row = entry.GetProperty("sourceRowNumber").GetInt32();
            var col = entry.GetProperty("outputColumn").GetInt32();
            if (entry.GetProperty("sourceColumn").GetInt32() != col || !new[] { 9, 11, 13, 15 }.Contains(col)
                || string.IsNullOrWhiteSpace(String(entry, "reason"))
                || !reported.TryAdd((row, col), (String(entry, "sourceValue"), String(entry, "sourceValue"))))
                throw new InvalidDataException("教9轉換異常報告來源格重複或欄位錯誤。");
        }
        var result = new TeacherPrivateInsideSalarySourceRow[100];
        for (var i = 0; i < 100; i++)
        {
            var a = original.Rows[i]; var b = flat.Rows[i];
            if (a.RowNumber != i + 2 || b.RowNumber != i + 2 || a.Cells.Count != 15 || b.Cells.Count != 15)
                throw new InvalidDataException($"教9來源第 {i + 2} 列欄數或列號不符。");
            for (var col = 1; col <= 15; col++)
            {
                if (new[] { 9, 11, 13, 15 }.Contains(col))
                {
                    if (!reported.TryGetValue((i + 2, col), out var evidence)
                        || evidence.Source != a.Cells[col - 1] || evidence.Output != b.Cells[col - 1])
                        throw new InvalidDataException($"教9來源第 {i + 2} 列第 {col} 欄轉換證據不符。");
                }
                else if (a.Cells[col - 1] != b.Cells[col - 1])
                    throw new InvalidDataException($"教9來源第 {i + 2} 列第 {col} 欄字面異動。");
            }
            result[i] = new(i + 2, sourceSha, "工作表1", a.Cells, b.Cells);
        }
        if (reported.Count != 400 || Checksum(original.Rows.Select(r => r.Cells)) != String(m, "sourceDataChecksum")
            || Checksum(flat.Rows.Select(r => r.Cells)) != String(m, "dataChecksum")
            || String(m, "dataChecksum") != String(m, "expectedDataChecksum"))
            throw new InvalidDataException("教9資料 checksum 或轉換格數不符。");
        return result;
    }

    private static string String(JsonElement e, string name) => e.GetProperty(name).GetString() ?? "";
    private static int[] Ints(JsonElement e, string name) => e.GetProperty(name).EnumerateArray().Select(x => x.GetInt32()).ToArray();
    private static string Hash(string path) => Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path))).ToLowerInvariant();
    private static string Checksum(IEnumerable<IReadOnlyList<string>> rows)
    {
        var json = JsonSerializer.Serialize(rows.Select(x => x.ToArray()).ToArray(),
            new JsonSerializerOptions { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping });
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(json))).ToLowerInvariant();
    }
}
