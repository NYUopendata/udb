using System.Security.Cryptography;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.Cli.Teacher;

public sealed record TeacherPromotionImportResult(
    bool Success, int SourceRows, int ExpandedRows, int InsertedRows,
    int IgnoredRows, int IgnoredCountDifferences, string Target);

public sealed class TeacherPromotionImporter(
    TeacherClassHourWorksheetReader reader,
    TeacherPromotionContractBoundary boundary,
    IUniversityQueryService universities,
    SqlTeacherPromotionPersistence? persistence = null)
{
    public TeacherPromotionImportResult Import(
        string technicalFile, string technicalManifest, string higherFile,
        string higherManifest, string configPath, string target, string? outputPath)
    {
        var technical = ReadSource(technicalFile, technicalManifest, configPath,
            "teacher-promotion-113-tvedb-third", "TVEDB", 167);
        var higher = ReadSource(higherFile, higherManifest, configPath,
            "teacher-promotion-113-hedb-third", "HEDB", 145);
        var sourceRows = technical.Concat(higher).ToArray();
        // The batch boundary validates both sources before any writer is called.
        var expanded = new TeacherPromotionBatchBoundary(boundary).ExpandBoth(technical, higher);
        var prepared = Prepare(expanded);
        boundary.ValidatePreparedNaturalKeys(prepared);
        if (target == "json")
        {
            if (string.IsNullOrWhiteSpace(outputPath))
                throw new InvalidDataException("教7 JSON 預覽需要新檔路徑。");
            var preview = new
            {
                schema = "teacher7.raw-import-preview.v1",
                sources = new[] { new { dataSource = "TVEDB", sourceRows = technical.Length },
                                  new { dataSource = "HEDB", sourceRows = higher.Length } },
                sourceRows = sourceRows.Length,
                expandedRows = prepared.Length,
                rows = prepared.Select(row => new
                {
                    row.Source.OriginalRowNumber, row.Source.Year, row.Source.DataSource,
                    row.Source.UniversityId, row.UniversityKey, row.Source.MoeAuthorize,
                    row.Source.OriginalPromotionType, row.Source.PromotionType,
                    row.Source.PromotionStatus, row.Source.Rank, row.Source.Count,
                    TeacherPromotionSerialKey = 1, HaveData = "Y", Active = "N",
                    TrxUserKey = "Robot", TrxUserSerialKey = 1
                }).ToArray()
            };
            using var stream = new FileStream(outputPath, FileMode.CreateNew, FileAccess.Write, FileShare.None);
            JsonSerializer.Serialize(stream, preview, new JsonSerializerOptions { WriteIndented = true });
            return new(true, sourceRows.Length, prepared.Length, 0, 0, 0, target);
        }
        if (target != "mssql") throw new InvalidDataException("教7不支援指定的輸出目標。");
        var result = (persistence ?? throw new InvalidOperationException("教7 SQL 寫入不可用。")).Commit(prepared);
        return new(true, sourceRows.Length, prepared.Length, result.InsertedRows,
            result.IgnoredRows, result.IgnoredCountDifferences, target);
    }

    private TeacherPromotionSourceRow[] ReadSource(
        string normalizedPath, string manifestPath, string configPath,
        string expectedId, string dataSource, int count)
    {
        using var document = JsonDocument.Parse(File.ReadAllText(manifestPath));
        var manifest = document.RootElement;
        var sourcePath = manifest.GetProperty("sourcePath").GetString() ?? "";
        var outputPath = manifest.GetProperty("outputPath").GetString() ?? "";
        var sourceSha = manifest.GetProperty("sourceSha256").GetString() ?? "";
        var outputSha = manifest.GetProperty("outputSha256").GetString() ?? "";
        var configSha = manifest.GetProperty("configSha256").GetString() ?? "";
        var configId = manifest.GetProperty("configId").GetString() ?? "";
        var headers = manifest.GetProperty("headers").EnumerateArray().Select(x => x.GetString() ?? "").ToArray();
        var rows = manifest.GetProperty("dataRowCount").GetInt32();
        var mapping = manifest.GetProperty("sourceRowMapping");
        if (manifest.GetProperty("schema").GetString() != "ipweb.teacher.normalized-sheet.v1"
            || configId != expectedId || rows != count
            || manifest.GetProperty("sourceSheet").GetString() != "工作表1"
            || !Path.IsPathFullyQualified(sourcePath) || !Path.IsPathFullyQualified(outputPath)
            || !Path.GetFullPath(outputPath).Equals(Path.GetFullPath(normalizedPath), StringComparison.Ordinal)
            || !File.Exists(sourcePath) || !File.Exists(normalizedPath) || !File.Exists(configPath)
            || !Hash(sourcePath).Equals(sourceSha, StringComparison.OrdinalIgnoreCase)
            || !Hash(normalizedPath).Equals(outputSha, StringComparison.OrdinalIgnoreCase)
            || !Hash(configPath).Equals(configSha, StringComparison.OrdinalIgnoreCase)
            || manifest.GetProperty("sourceDataStartRow").GetInt32() != 2
            || manifest.GetProperty("sourceDataEndRow").GetInt32() != count + 1
            || !manifest.GetProperty("sourceHeaderRows").EnumerateArray().Select(x => x.GetInt32()).SequenceEqual([1])
            || !manifest.GetProperty("columnMapping").EnumerateArray().Select(x => x.GetInt32()).SequenceEqual(Enumerable.Range(1, 9))
            || mapping.GetProperty("kind").GetString() != "contiguous"
            || mapping.GetProperty("sourceStartRow").GetInt32() != 2
            || mapping.GetProperty("outputStartRow").GetInt32() != 2
            || mapping.GetProperty("count").GetInt32() != count
            || manifest.GetProperty("sourceDataChecksum").GetString() != manifest.GetProperty("dataChecksum").GetString()
            || manifest.GetProperty("expectedDataChecksum").GetString() != manifest.GetProperty("dataChecksum").GetString())
            throw new InvalidDataException($"教7 {dataSource} 平面來源或 manifest 不符核定範圍。");
        boundary.VerifyNormalizedContract(sourceSha, configSha, configId, headers, 2, count);
        var original = reader.Read(sourcePath, "工作表1");
        var flat = reader.Read(normalizedPath, "工作表1");
        if (!boundary.HasExpectedHeaders(original.Headers)
            || !boundary.HasExpectedHeaders(flat.Headers)
            || original.Rows.Count != count || flat.Rows.Count != count)
            throw new InvalidDataException($"教7 {dataSource} 原件或平面表頭與列數不符。");
        for (var i = 0; i < count; i++)
        {
            var a = original.Rows[i];
            var b = flat.Rows[i];
            if (a.RowNumber != i + 2 || b.RowNumber != i + 2
                || a.Cells.Count != 9 || b.Cells.Count != 9
                || !a.Cells.SequenceEqual(b.Cells, StringComparer.Ordinal))
                throw new InvalidDataException($"教7 {dataSource} 原件第 {i + 2} 列與平面產物不同。");
        }
        var serialized = JsonSerializer.Serialize(flat.Rows.Select(r => r.Cells.ToArray()).ToArray(),
            new JsonSerializerOptions { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping });
        var digest = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(serialized))).ToLowerInvariant();
        if (!digest.Equals(manifest.GetProperty("dataChecksum").GetString(), StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException($"教7 {dataSource} 平面資料 checksum 不符。");
        return flat.Rows.Select(row =>
        {
            var c = row.Cells;
            if (c.Count != 9 || string.IsNullOrWhiteSpace(c[2]))
                throw new InvalidDataException($"教7 {dataSource} 第 {row.RowNumber} 列欄位不完整。");
            return new TeacherPromotionSourceRow(row.RowNumber, c[0], dataSource,
                c[1], c[3], c[4], c[5], c[6], c[7], c[8]);
        }).ToArray();
    }

    private TeacherPromotionPreparedRow[] Prepare(IReadOnlyList<TeacherPromotionTargetRow> rows)
    {
        var keys = new Dictionary<string, string>(StringComparer.Ordinal);
        var result = new List<TeacherPromotionPreparedRow>(rows.Count);
        foreach (var row in rows)
        {
            if (!keys.TryGetValue(row.UniversityId, out var key))
            {
                UniversityKeyDto? university;
                try { university = universities.GetUniversityKey(row.UniversityId); }
                catch (InvalidOperationException ex)
                { throw new InvalidDataException($"教7 {row.DataSource} 來源第 {row.OriginalRowNumber} 列學校主檔非唯一。", ex); }
                key = university?.UNIVERSITY_KEY ?? "";
                if (string.IsNullOrWhiteSpace(key))
                    throw new InvalidDataException($"教7 {row.DataSource} 來源第 {row.OriginalRowNumber} 列查無唯一來源學校。");
                keys.Add(row.UniversityId, key);
            }
            result.Add(new(row, key));
        }
        return result.ToArray();
    }

    private static string Hash(string path)
        => Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path))).ToLowerInvariant();
}
