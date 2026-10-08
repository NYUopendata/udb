using System.Security.Cryptography;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.Cli.Teacher;

public sealed record TeacherEmploymentCounselorImportResult(int ExitCode, string Json);

public sealed class TeacherEmploymentCounselorImporter(
    TeacherClassHourWorksheetReader reader,
    TeacherEmploymentCounselorContractBoundary boundary,
    TeacherEmploymentCounselorBatchBoundary batch,
    IUniversityQueryService universities,
    ITeacherClassHourReportMasterQuery periods,
    SqlTeacherEmploymentCounselorPersistence? persistence = null)
{
    public TeacherEmploymentCounselorImportResult Import(
        string techFile, string techManifest, string hedbFile, string hedbManifest,
        string configPath, string target, string? outputPath)
    {
        if (target == "mssql" && !string.IsNullOrWhiteSpace(outputPath))
            throw new InvalidDataException("教8 SQL process result 只輸出至 stdout；--output 僅限 JSON 預覽。");
        var technical = ReadSource(techFile, techManifest, configPath,
            "teacher-employment-counselor-113-tvedb-third", "TVEDB", "工作表1", 584);
        var higher = ReadSource(hedbFile, hedbManifest, configPath,
            "teacher-employment-counselor-113-hedb-third", "HEDB", "工作表2", 450);
        var technicalRows = boundary.ProcessRows(technical);
        var higherRows = boundary.ProcessRows(higher);
        var prepared = Prepare(technicalRows.Concat(higherRows).ToArray());
        batch.ValidatePreparedNaturalKeys(prepared);
        TeacherEmploymentCounselorBatchRunResult run;
        if (target == "json")
        {
            var preview = technicalRows.Concat(higherRows).ToArray();
            run = new(0, "preview", preview);
        }
        else if (target == "mssql")
        {
            var techPrepared = prepared.Where(x => x.Source.DataSource == "TVEDB").ToArray();
            var hedbPrepared = prepared.Where(x => x.Source.DataSource == "HEDB").ToArray();
            var sources = new[]
            {
                new TeacherEmploymentCounselorBatchSource("TVEDB", true, techPrepared,
                    technicalRows.Where(x => x.Status == "rejected").ToArray()),
                new TeacherEmploymentCounselorBatchSource("HEDB", true, hedbPrepared,
                    higherRows.Where(x => x.Status == "rejected").ToArray())
            };
            run = batch.Run(sources, rows => (persistence ?? throw new InvalidOperationException(
                "教8 SQL 寫入不可用。")).Commit(rows));
        }
        else throw new InvalidDataException("教8輸出目標須為 json 或 mssql。");
        if (run.Rows.Count != technical.Length + higher.Length)
            throw new InvalidDataException("教8 process result 與原件列數不守恆。");
        var json = boundary.ProjectResultJson(run.Rows, run.TransactionStatus);
        if (!string.IsNullOrWhiteSpace(outputPath))
        {
            using var stream = new FileStream(outputPath, FileMode.CreateNew, FileAccess.Write, FileShare.None);
            using var writer = new StreamWriter(stream, new UTF8Encoding(false));
            writer.Write(json);
            writer.WriteLine();
        }
        return new(run.ExitCode, json);
    }

    private TeacherEmploymentCounselorSourceRow[] ReadSource(
        string flatPath, string manifestPath, string configPath,
        string mappingId, string source, string sheet, int count)
    {
        using var doc = JsonDocument.Parse(File.ReadAllText(manifestPath));
        var m = doc.RootElement;
        var sourcePath = m.GetProperty("sourcePath").GetString() ?? "";
        var outputPath = m.GetProperty("outputPath").GetString() ?? "";
        var sourceSha = m.GetProperty("sourceSha256").GetString() ?? "";
        var outputSha = m.GetProperty("outputSha256").GetString() ?? "";
        var configSha = m.GetProperty("configSha256").GetString() ?? "";
        var headers = m.GetProperty("headers").EnumerateArray().Select(x => x.GetString() ?? "").ToArray();
        var rows = m.GetProperty("dataRowCount").GetInt32();
        var map = m.GetProperty("sourceRowMapping");
        if (m.GetProperty("schema").GetString() != "ipweb.teacher.normalized-sheet.v1"
            || m.GetProperty("configId").GetString() != mappingId
            || m.GetProperty("sourceSheet").GetString() != sheet
            || !Path.IsPathFullyQualified(sourcePath) || !Path.IsPathFullyQualified(outputPath)
            || !Path.GetFullPath(outputPath).Equals(Path.GetFullPath(flatPath), StringComparison.Ordinal)
            || !File.Exists(sourcePath) || !File.Exists(flatPath) || !File.Exists(configPath)
            || !Hash(sourcePath).Equals(sourceSha, StringComparison.OrdinalIgnoreCase)
            || !Hash(flatPath).Equals(outputSha, StringComparison.OrdinalIgnoreCase)
            || !Hash(configPath).Equals(configSha, StringComparison.OrdinalIgnoreCase)
            || rows != count || m.GetProperty("sourceDataStartRow").GetInt32() != 2
            || m.GetProperty("sourceDataEndRow").GetInt32() != count + 1
            || !m.GetProperty("sourceHeaderRows").EnumerateArray().Select(x => x.GetInt32()).SequenceEqual([1])
            || !m.GetProperty("columnMapping").EnumerateArray().Select(x => x.GetInt32()).SequenceEqual(Enumerable.Range(1, 8))
            || map.GetProperty("kind").GetString() != "contiguous"
            || map.GetProperty("sourceStartRow").GetInt32() != 2
            || map.GetProperty("outputStartRow").GetInt32() != 2
            || map.GetProperty("count").GetInt32() != count
            || m.GetProperty("sourceDataChecksum").GetString() != m.GetProperty("dataChecksum").GetString()
            || m.GetProperty("expectedDataChecksum").GetString() != m.GetProperty("dataChecksum").GetString())
            throw new InvalidDataException($"教8 {source} 平面來源或 manifest 與核定範圍不符。");
        boundary.VerifyNormalizedContract(sourceSha, configSha, mappingId, headers, 2, count);
        var original = reader.Read(sourcePath, sheet);
        var flat = reader.Read(flatPath, sheet);
        if (!boundary.HasExpectedHeaders(original.Headers) || !boundary.HasExpectedHeaders(flat.Headers)
            || original.Rows.Count != count || flat.Rows.Count != count)
            throw new InvalidDataException($"教8 {source} 原件／平面表頭或列數不符。");
        for (var i = 0; i < count; i++)
        {
            var a = original.Rows[i]; var b = flat.Rows[i];
            if (a.RowNumber != i + 2 || b.RowNumber != i + 2
                || a.Cells.Count != 8 || b.Cells.Count != 8
                || !a.Cells.SequenceEqual(b.Cells, StringComparer.Ordinal))
                throw new InvalidDataException($"教8 {source} 原件第 {i + 2} 列與平面產物字面不同。");
        }
        var serialized = JsonSerializer.Serialize(flat.Rows.Select(r => r.Cells.ToArray()).ToArray(),
            new JsonSerializerOptions { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping });
        var digest = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(serialized))).ToLowerInvariant();
        if (!digest.Equals(m.GetProperty("dataChecksum").GetString(), StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException($"教8 {source} 平面資料 checksum 不符。");
        return flat.Rows.Select(row =>
        {
            var c = row.Cells;
            if (c.Count != 8) throw new InvalidDataException($"教8 {source} 第 {row.RowNumber} 列欄數錯誤。");
            return new TeacherEmploymentCounselorSourceRow(row.RowNumber, source, c[0], c[1],
                c[2], c[3], c[4], c[5], c[6], c[7], sourceSha, sheet);
        }).ToArray();
    }

    private TeacherEmploymentCounselorPreparedRow[] Prepare(
        IReadOnlyList<TeacherEmploymentCounselorProcessRow> rows)
    {
        var schoolKeys = new Dictionary<string, string>(StringComparer.Ordinal);
        var periodKeys = new Dictionary<string, string>(StringComparer.Ordinal);
        var result = new List<TeacherEmploymentCounselorPreparedRow>();
        foreach (var row in rows)
        {
            if (row.Status == "rejected") continue;
            var target = row.Target ?? throw new InvalidDataException("教8有效列缺目標資料。");
            if (!periodKeys.TryGetValue(target.PeriodKey, out var periodKey))
            {
                try { periodKey = periods.GetReportMasterKey("113", target.PeriodKey) ?? ""; }
                catch (InvalidOperationException ex)
                { throw new InvalidDataException($"教8來源第 {row.Original.OriginalRowNumber} 列期間主檔非唯一。", ex); }
                if (periodKey.Length != 12)
                    throw new InvalidDataException($"教8來源第 {row.Original.OriginalRowNumber} 列查無唯一期間主檔。");
                periodKeys.Add(target.PeriodKey, periodKey);
            }
            if (!schoolKeys.TryGetValue(row.Original.UniversityId, out var universityKey))
            {
                UniversityKeyDto? university;
                try { university = universities.GetUniversityKey(row.Original.UniversityId); }
                catch (InvalidOperationException ex)
                { throw new InvalidDataException($"教8來源第 {row.Original.OriginalRowNumber} 列學校主檔非唯一。", ex); }
                universityKey = university?.UNIVERSITY_KEY ?? "";
                if (universityKey.Length != 12)
                    throw new InvalidDataException($"教8來源第 {row.Original.OriginalRowNumber} 列查無唯一來源學校。");
                schoolKeys.Add(row.Original.UniversityId, universityKey);
            }
            result.Add(new(row.Original, target with
            {
                PeriodKey = periodKey,
                UniversityKey = universityKey
            }));
        }
        return result.ToArray();
    }

    private static string Hash(string path)
        => Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path))).ToLowerInvariant();
}
