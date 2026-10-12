using System.Security.Cryptography;
using System.Text.Json;
using IPWeb.AccountingImport.Cli.Queries;

namespace IPWeb.AccountingImport.Cli.Teacher;

public sealed class TeacherUnqualifiedAcadDirectorImporter(
    TeacherClassHourWorksheetReader reader,
    TeacherUnqualifiedAcadDirectorContractBoundary boundary,
    IUniversityQueryService universities,
    SqlTeacherUnqualifiedAcadDirectorPersistence? persistence)
{
    private static readonly string[] SourceIds = ["tvedb", "hedb"];
    private static readonly string[] ConfigSha = [
        "51fd3d4b0f1ccd8b91dce8e10b995fd80c5c9128008f64dcdf2c30d40cd58554",
        "145ef04d698372659cd7e80829b8102ff255227db87ad632692d2989eef55f1b"
    ];
    private static readonly string[] SourcePaths = [
        "/home/cys/external/plan-work/匯入資料/11410/資訊公開/教育部/技職司/教12. 學校學術主管不符合聘任資格統計表-以「校」統計.xlsx",
        "/home/cys/external/plan-work/匯入資料/11410/資訊公開/教育部/高教司/教12. 高教-學校學術主管不符合聘任資格統計表-以「校」統計.xlsx"
    ];

    public (int Code, string Json) Import(
        IReadOnlyList<(string File, string Manifest, string Config)> sources, string target)
    {
        if (sources.Count != 2 || target is not ("json" or "mssql"))
            throw new InvalidDataException("教12需兩份核定平面來源及 json 或 mssql target。");
        var input = new List<TeacherUnqualifiedAcadDirectorSourceRow>(23);
        for (var i = 0; i < 2; i++) input.AddRange(ReadSource(SourceIds[i], i, sources[i]));
        TeacherUnqualifiedAcadDirectorProcessRow[] prepared;
        try
        {
            var rows = boundary.ReconcileSources(input).ToArray();
            if (rows.Length != 23 || rows.Any(x => x.Status != "ready" || x.Target is null))
                throw new InvalidDataException("教12有效來源筆數不符 11＋12 鎖定契約。");
            prepared = PrepareUniversityKeys(rows, universities);
        }
        catch (TeacherUnqualifiedAcadDirectorValidationException ex)
        {
            // A failed row rejects both sources as one batch; retain every loaded original row.
            throw new TeacherUnqualifiedAcadDirectorValidationException(ex.Message, input);
        }
        if (target == "json") return (0, ResultJson(prepared, "preview", 0));
        if (persistence is null) throw new InvalidOperationException("教12 SQL persistence 不可用。");
        var run = persistence.Commit(prepared, boundary);
        return (run.ExitCode, ResultJson(run.Rows, run.TransactionStatus, run.Written));
    }

    public static TeacherUnqualifiedAcadDirectorProcessRow[] PrepareUniversityKeys(
        IReadOnlyList<TeacherUnqualifiedAcadDirectorProcessRow> rows,
        IUniversityQueryService universities)
    {
        var schoolKeys = new Dictionary<string, string>(StringComparer.Ordinal);
        var prepared = rows.Select(row =>
        {
            if (row.Target is null) return row;
            var id = row.Target.UniversityId;
            if (!schoolKeys.TryGetValue(id, out var key))
            {
                try { key = universities.GetUniversityKey(id)?.UNIVERSITY_KEY ?? ""; }
                catch (InvalidOperationException ex)
                {
                    throw new TeacherUnqualifiedAcadDirectorValidationException(
                        $"教12來源學校 {id} 主檔參照歧義：{ex.Message}",
                        rows.Where(x => x.Target?.UniversityId == id).Select(x => x.Original));
                }
                if (key.Length != 12)
                    throw new TeacherUnqualifiedAcadDirectorValidationException(
                        $"教12來源學校 {id} 查無有效主檔參照。",
                        rows.Where(x => x.Target?.UniversityId == id).Select(x => x.Original));
                schoolKeys.Add(id, key);
            }
            return row with { Target = row.Target with { UniversityKey = key } };
        }).ToArray();
        var collisions = prepared.Where(x => x.Target is not null)
            .GroupBy(x => (x.Target!.UniversityKey, x.Target.UnitName, x.Target.ManagerType));
        foreach (var group in collisions)
            if (group.Count() > 1)
                throw new TeacherUnqualifiedAcadDirectorValidationException(
                    "教12來源自然鍵碰撞：" + string.Join(", ",
                        group.Select(x => $"{x.Original.SourceId}:{x.Original.OriginalRowNumber}")),
                    group.Select(x => x.Original));
        return prepared;
    }

    private IReadOnlyList<TeacherUnqualifiedAcadDirectorSourceRow> ReadSource(string id, int index,
        (string File, string Manifest, string Config) paths)
    {
        var manifestText = File.ReadAllText(paths.Manifest);
        using var doc = JsonDocument.Parse(manifestText);
        var m = doc.RootElement;
        var sheet = id == "tvedb" ? "工作表1" : "工作表2";
        var count = id == "tvedb" ? 11 : 12;
        var expectedSourceSha = id == "tvedb"
            ? TeacherUnqualifiedAcadDirectorContractBoundary.TvedbSha
            : TeacherUnqualifiedAcadDirectorContractBoundary.HedbSha;
        var reportPath = paths.Manifest.Replace(".manifest.json", ".validation-report.json", StringComparison.Ordinal);
        var sourcePath = Str(m, "sourcePath");
        if (sourcePath != SourcePaths[index]
            || !Path.GetFullPath(Str(m, "outputPath")).Equals(Path.GetFullPath(paths.File), StringComparison.Ordinal)
            || Hash(paths.Config) != ConfigSha[index] || Str(m, "configSha256") != ConfigSha[index]
            || !File.Exists(reportPath) || Hash(reportPath) != Str(m, "validationReportSha256")
            || m.GetProperty("sourceDataStartRow").GetInt32() != 2
            || m.GetProperty("sourceDataEndRow").GetInt32() != count + 1
            || !Ints(m, "sourceHeaderRows").SequenceEqual([1])
            || !Ints(m, "columnMapping").SequenceEqual(Enumerable.Range(1, 8))
            || m.GetProperty("allowedDataRowTransforms").GetArrayLength() != 0
            || m.GetProperty("appliedDataRowTransforms").GetArrayLength() != 0
            || Str(m, "sourceSha256") != expectedSourceSha
            || Str(m, "dataChecksum") != Str(m, "expectedDataChecksum"))
            throw new InvalidDataException($"教12 {id} manifest／mapping／來源契約不符。");
        using var reportDoc = JsonDocument.Parse(File.ReadAllText(reportPath));
        var report = reportDoc.RootElement;
        if (Str(report, "schema") != "ipweb.teacher.normalization-validation.v1"
            || !report.GetProperty("success").GetBoolean()
            || Str(report, "sourcePath") != sourcePath
            || Str(report, "sourceSheet") != sheet
            || Str(report, "configSha256") != ConfigSha[index]
            || report.GetProperty("isolatedRows").GetArrayLength() != 0)
            throw new InvalidDataException($"教12 {id} 轉換報告無效。");
        var flat = reader.Read(paths.File, sheet);
        boundary.VerifyNormalizedContract(expectedSourceSha,
            "teacher-unqualified-acad-director-114-" + id, sheet, flat.Headers, 2, flat.Rows.Count);
        var sourceRows = flat.Rows.Select(x => x.RowNumber).ToArray();
        boundary.VerifyArtifactContract(id, manifestText, Hash(paths.File), sourceRows);
        var result = new TeacherUnqualifiedAcadDirectorSourceRow[count];
        for (var i = 0; i < count; i++)
        {
            var sourceRow = i + 2;
            if (flat.Rows[i].RowNumber != sourceRow || flat.Rows[i].Cells.Count != 8)
                throw new InvalidDataException($"教12 {id}:{sourceRow} 平面原列追溯無效。");
            result[i] = new(id, sourceRow, flat.Rows[i].Cells);
        }
        return result;
    }

    private static string ResultJson(IReadOnlyList<TeacherUnqualifiedAcadDirectorProcessRow> rows,
        string transactionStatus, int written)
        => JsonSerializer.Serialize(new
        {
            success = transactionStatus is "preview" or "committed",
            report = "teacher-unqualified-acad-director", year = 114, dataSource = "MOE",
            transactionStatus,
            sources = SourceIds.Select(id => new
            {
                source = id,
                sourceSha256 = id == "tvedb"
                    ? TeacherUnqualifiedAcadDirectorContractBoundary.TvedbSha
                    : TeacherUnqualifiedAcadDirectorContractBoundary.HedbSha,
                original = rows.Count(x => x.Original.SourceId == id),
                written = rows.Count(x => x.Original.SourceId == id && x.Status == "written"),
                ignored = rows.Count(x => x.Original.SourceId == id && x.Status == "ignored")
            }),
            totals = new { original = rows.Count, written,
                ignored = rows.Count(x => x.Status == "ignored"),
                rejected = rows.Count(x => x.Status == "rejected"),
                rolledBack = rows.Count(x => x.Status == "rolled_back") },
            rows = rows.Select(x => new
            {
                source = x.Original.SourceId, sourceRowNumber = x.Original.OriginalRowNumber,
                originalCells = x.Original.OriginalCells, status = x.Status,
                reason = x.Reason, target = x.Target
            })
        });

    private static string Str(JsonElement x, string property)
        => x.GetProperty(property).GetString() ?? "";
    private static int[] Ints(JsonElement x, string property)
        => x.GetProperty(property).EnumerateArray().Select(y => y.GetInt32()).ToArray();
    private static string Hash(string path)
        => Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path))).ToLowerInvariant();
}
