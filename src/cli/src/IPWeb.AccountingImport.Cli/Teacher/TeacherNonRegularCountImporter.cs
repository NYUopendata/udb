using System.Security.Cryptography;
using System.Text.Json;
using IPWeb.AccountingImport.Cli.Queries;

namespace IPWeb.AccountingImport.Cli.Teacher;

public sealed class TeacherNonRegularCountImporter(
    TeacherClassHourWorksheetReader reader,
    TeacherNonRegularCountContractBoundary boundary,
    IUniversityQueryService universities,
    SqlTeacherNonRegularCountPersistence? persistence)
{
    private static readonly string[] SourceIds = ["tvedb", "hedb-main", "hedb-correction"];
    private static readonly string[] ConfigSha = [
        "9712fb3d58c16fc55fbb5749702da353d6bb9e68ee3e59cc2cbc42ecc4612823",
        "eb3e497721c2707f8d8c60fa6f0efd93304345cb030d3166ee9240ca990065a5",
        "94bcde5f4ad6ef411104114bf61a264e57e31b6970deec387bb3e0383bb19ae1"
    ];

    public (int ExitCode, string Json) Import(
        IReadOnlyList<(string File, string Manifest, string Config)> sources, string target)
    {
        if (sources.Count != 3 || target is not ("json" or "mssql"))
            throw new InvalidDataException("教11需三份核定平面來源及 json 或 mssql target。");
        var input = new List<TeacherNonRegularCountSourceRow>(447);
        for (var i = 0; i < 3; i++)
        {
            try { input.AddRange(ReadSource(SourceIds[i], ConfigSha[i], sources[i])); }
            catch (Exception ex) when (ex is IOException or JsonException or InvalidDataException
                or KeyNotFoundException or ArgumentException)
            {
                if (ex is TeacherNonRegularCountValidationException) throw;
                throw new InvalidDataException(
                    $"教11 {SourceIds[i]} 平面來源／manifest／report 結構錯誤：{ex.Message}", ex);
            }
        }
        var rows = boundary.ReconcileSources(input).ToArray();
        if (rows.Length != 447 || rows.Count(x => x.Status == "ready") != 441
            || rows.Count(x => x.Status == "superseded") != 3
            || rows.Count(x => x.Status == "excluded") != 3)
            throw new InvalidDataException("教11來源修正／排除後筆數不符合鎖定契約。");

        var prepared = PrepareUniversityKeys(rows, universities);
        if (target == "json") return (0, ResultJson(prepared, "preview", 0));
        if (persistence is null) throw new InvalidOperationException("教11 SQL persistence 不可用。");
        var run = persistence.Commit(prepared, boundary);
        return (run.ExitCode, ResultJson(run.Rows, run.TransactionStatus, run.Written));
    }

    public static TeacherNonRegularCountProcessRow[] PrepareUniversityKeys(
        IReadOnlyList<TeacherNonRegularCountProcessRow> rows,
        IUniversityQueryService universities)
    {
        var schoolKeys = new Dictionary<string, string>(StringComparer.Ordinal);
        var prepared = rows.Select(row =>
        {
            if (row.Target is null) return row;
            var id = row.Target.UniversityId;
            if (!schoolKeys.TryGetValue(id, out var key))
            {
                try
                {
                    key = universities.GetUniversityKey(id)?.UNIVERSITY_KEY ?? "";
                }
                catch (InvalidOperationException ex)
                {
                    throw new TeacherNonRegularCountValidationException(
                        $"教11學校代碼 {id} 的來源主檔參照不唯一：{ex.Message}",
                        rows.Where(x => x.Target?.UniversityId == id).Select(x => x.Original));
                }
                if (key.Length != 12)
                    throw new TeacherNonRegularCountValidationException(
                        $"教11學校代碼 {id} 查無有效來源主檔參照。",
                        rows.Where(x => x.Target?.UniversityId == id).Select(x => x.Original));
                schoolKeys.Add(id, key);
            }
            return row with { Target = row.Target with { UniversityKey = key } };
        }).ToArray();
        var collisions = prepared.Where(x => x.Target is not null)
            .GroupBy(x => (x.Target!.UniversityKey, x.Target.TeacherType));
        foreach (var group in collisions)
            if (group.Count() > 1)
                throw new TeacherNonRegularCountValidationException(
                    "教11來源自然鍵碰撞：" + string.Join(", ",
                        group.Select(x => $"{x.Original.SourceId}:{x.Original.OriginalRowNumber}")),
                    group.Select(x => x.Original));
        return prepared;
    }

    private IReadOnlyList<TeacherNonRegularCountSourceRow> ReadSource(string id,
        string configSha, (string File, string Manifest, string Config) paths)
    {
        using var doc = JsonDocument.Parse(File.ReadAllText(paths.Manifest));
        var m = doc.RootElement;
        var configId = "teacher-nonregular-count-114-" + id;
        var sourceSha = id switch
        {
            "tvedb" => TeacherNonRegularCountContractBoundary.TvedbSha,
            "hedb-main" => TeacherNonRegularCountContractBoundary.HedbMainSha,
            _ => TeacherNonRegularCountContractBoundary.HedbCorrectionSha
        };
        var sheet = id == "hedb-main" ? "工作表2" : "工作表1";
        var count = id switch { "tvedb" => 219, "hedb-main" => 222, _ => 6 };
        var sourcePath = Str(m, "sourcePath");
        var reportPath = paths.Manifest.Replace(".manifest.json", ".validation-report.json", StringComparison.Ordinal);
        if (Str(m, "schema") != "ipweb.teacher.normalized-sheet.v1"
            || Str(m, "configId") != configId || Str(m, "sourceSheet") != sheet
            || !Path.IsPathFullyQualified(sourcePath) || !File.Exists(sourcePath)
            || !Path.GetFullPath(Str(m, "outputPath")).Equals(Path.GetFullPath(paths.File), StringComparison.Ordinal)
            || !File.Exists(reportPath)
            || Hash(sourcePath) != sourceSha || Str(m, "sourceSha256") != sourceSha
            || Hash(paths.Config) != configSha || Str(m, "configSha256") != configSha
            || Hash(paths.File) != Str(m, "outputSha256")
            || Hash(reportPath) != Str(m, "validationReportSha256")
            || m.GetProperty("dataRowCount").GetInt32() != count
            || m.GetProperty("sourceDataStartRow").GetInt32() != 2
            || m.GetProperty("sourceDataEndRow").GetInt32() != count + 1
            || !Ints(m, "sourceHeaderRows").SequenceEqual([1])
            || !Ints(m, "columnMapping").SequenceEqual(Enumerable.Range(1, 13))
            || m.GetProperty("allowedDataRowTransforms").GetArrayLength() != 0
            || m.GetProperty("appliedDataRowTransforms").GetArrayLength() != 0)
            throw new InvalidDataException($"教11 {id} 來源或產物不符合核定契約。");
        var mapping = m.GetProperty("sourceRowMapping");
        if (Str(mapping, "kind") != "contiguous"
            || mapping.GetProperty("sourceStartRow").GetInt32() != 2
            || mapping.GetProperty("outputStartRow").GetInt32() != 2
            || mapping.GetProperty("count").GetInt32() != count)
            throw new InvalidDataException($"教11 {id} 原列追溯不符。");
        using var reportDoc = JsonDocument.Parse(File.ReadAllText(reportPath));
        var report = reportDoc.RootElement;
        if (Str(report, "schema") != "ipweb.teacher.normalization-validation.v1"
            || !report.GetProperty("success").GetBoolean()
            || Str(report, "sourcePath") != sourcePath
            || Str(report, "sourceSheet") != sheet
            || Str(report, "configSha256") != configSha
            || report.GetProperty("isolatedRows").GetArrayLength() != 0)
            throw new InvalidDataException($"教11 {id} 轉換報告無效。");
        var flat = reader.Read(paths.File, sheet);
        boundary.VerifyNormalizedContract(sourceSha, configId, sheet, flat.Headers, 2, flat.Rows.Count);
        var result = new TeacherNonRegularCountSourceRow[count];
        for (var i = 0; i < count; i++)
        {
            var sourceRow = i + 2;
            if (flat.Rows[i].RowNumber != sourceRow || flat.Rows[i].Cells.Count != 13)
                throw new TeacherNonRegularCountValidationException(
                    $"教11 {id} 第 {sourceRow} 列平面產物追溯不符。",
                    [new(id, sourceRow, flat.Rows[i].Cells)]);
            result[i] = new(id, sourceRow, flat.Rows[i].Cells);
        }
        if (Str(m, "dataChecksum") != Str(m, "expectedDataChecksum"))
            throw new InvalidDataException($"教11 {id} 平面資料 checksum 不符。");
        return result;
    }

    private static string ResultJson(IReadOnlyList<TeacherNonRegularCountProcessRow> rows,
        string transactionStatus, int written)
        => JsonSerializer.Serialize(new
        {
            success = transactionStatus is "preview" or "committed",
            report = "teacher-nonregular-count",
            year = 114,
            dataSource = "MOE",
            transactionStatus,
            sources = SourceIds.Select(id => new
            {
                source = id,
                sourceSha256 = id switch
                {
                    "tvedb" => TeacherNonRegularCountContractBoundary.TvedbSha,
                    "hedb-main" => TeacherNonRegularCountContractBoundary.HedbMainSha,
                    _ => TeacherNonRegularCountContractBoundary.HedbCorrectionSha
                },
                sheet = id == "hedb-main" ? "工作表2" : "工作表1",
                original = rows.Count(x => x.Original.SourceId == id),
                ready = rows.Count(x => x.Original.SourceId == id && x.Status == "ready"),
                written = rows.Count(x => x.Original.SourceId == id && x.Status == "written"),
                ignored = rows.Count(x => x.Original.SourceId == id && x.Status == "ignored"),
                superseded = rows.Count(x => x.Original.SourceId == id && x.Status == "superseded"),
                excluded = rows.Count(x => x.Original.SourceId == id && x.Status == "excluded"),
                rejected = rows.Count(x => x.Original.SourceId == id && x.Status == "rejected"),
                rolledBack = rows.Count(x => x.Original.SourceId == id && x.Status == "rolled_back")
            }),
            totals = new
            {
                original = rows.Count,
                ready = rows.Count(x => x.Status == "ready"),
                written,
                ignored = rows.Count(x => x.Status == "ignored"),
                superseded = rows.Count(x => x.Status == "superseded"),
                excluded = rows.Count(x => x.Status == "excluded"),
                rejected = rows.Count(x => x.Status == "rejected"),
                rolledBack = rows.Count(x => x.Status == "rolled_back")
            },
            rows = rows.Select(x => new
            {
                source = x.Original.SourceId,
                sourceRowNumber = x.Original.OriginalRowNumber,
                originalCells = x.Original.OriginalCells,
                status = x.Status,
                reason = x.Reason,
                relatedSource = x.RelatedSourceRowNumber is int relatedRow ? new
                {
                    source = x.Original.SourceId == "hedb-main" ? "hedb-correction" : "hedb-main",
                    sourceRowNumber = relatedRow
                } : null,
                target = x.Target
            })
        });

    private static string Str(JsonElement element, string property)
        => element.GetProperty(property).GetString() ?? "";
    private static int[] Ints(JsonElement element, string property)
        => element.GetProperty(property).EnumerateArray().Select(x => x.GetInt32()).ToArray();
    private static string Hash(string path)
        => Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path))).ToLowerInvariant();
}
