using System.Security.Cryptography;
using System.Text.Json;
using IPWeb.AccountingImport.Cli.Queries;

namespace IPWeb.AccountingImport.Cli.Teacher;

public sealed record TeacherPartTimeHourlyFareProcessRow(
    TeacherPartTimeHourlyFareSourceRow Original, TeacherPartTimeHourlyFareTargetRow Target,
    string Status, string Reason);

public sealed class TeacherPartTimeHourlyFareImporter(
    TeacherClassHourWorksheetReader reader,
    TeacherPartTimeHourlyFareContractBoundary boundary,
    IUniversityQueryService universities,
    ITeacherClassHourReportMasterQuery reportMasters,
    SqlTeacherPartTimeHourlyFarePersistence? persistence)
{
    private static readonly string[] SourceIds = ["tvedb", "hedb"];
    private static readonly string[] ConfigSha = [
        "c979e65fdb024bb3c99ed2f743d9127afb8373b27d6700939e794a428faef98d",
        "26851e8b90a358c9e7e5780944c20736321820653efd58455217a2b87c4237f0"
    ];
    private static readonly string[] SourcePaths = [
        "/home/cys/external/plan-work/匯入資料/11410/資訊公開/教育部/技職司/教13.技專私立學校兼任教師鐘點費.xlsx",
        "/home/cys/external/plan-work/匯入資料/11410/資訊公開/教育部/高教司/教13.高教-私立學校兼任教師鐘點費.xlsx"
    ];

    public (int Code, string Json) Import(
        IReadOnlyList<(string File, string Manifest, string Config)> sources, string target)
    {
        if (sources.Count != 2 || target is not ("json" or "mssql"))
            throw new InvalidDataException("教13需兩份核定平面來源及 json 或 mssql target。");
        var input = new List<TeacherPartTimeHourlyFareSourceRow>(198);
        for (var i = 0; i < 2; i++) input.AddRange(ReadSource(SourceIds[i], i, sources[i]));
        if (input.Count != 198) throw new InvalidDataException("教13來源列數不符 114＋84。");
        var periodKey = reportMasters.GetReportMasterKey("114", "1");
        if (string.IsNullOrWhiteSpace(periodKey) || periodKey.Length > 12)
            throw new TeacherPartTimeHourlyFareValidationException("教13查無唯一 114 上學期期間參照。", input);
        var schoolKeys = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var school in input.Select(x => x.OriginalCells[2]).Distinct(StringComparer.Ordinal))
        {
            try
            {
                var key = universities.GetUniversityKey(school)?.UNIVERSITY_KEY;
                if (key is null || key.Length != 12)
                    throw new TeacherPartTimeHourlyFareValidationException(
                        $"教13校碼 {school} 查無現行校鍵。",
                        input.Where(x => x.OriginalCells[2] == school).ToArray());
                schoolKeys.Add(school, key);
            }
            catch (InvalidOperationException ex)
            {
                throw new TeacherPartTimeHourlyFareValidationException(
                    $"教13校碼 {school} 參照歧義：{ex.Message}",
                    input.Where(x => x.OriginalCells[2] == school).ToArray());
            }
        }
        IReadOnlyList<TeacherPartTimeHourlyFareTargetRow> targets;
        try { targets = boundary.ReconcileSources(input, periodKey, schoolKeys); }
        catch (TeacherPartTimeHourlyFareValidationException ex)
        {
            throw new TeacherPartTimeHourlyFareValidationException(ex.Message, input);
        }
        if (targets.Count != 792) throw new InvalidDataException("教13目標列數不符 198×4。");
        var rows = targets.Select((value, index) => new TeacherPartTimeHourlyFareProcessRow(
            input[index / 4], value, "ready", "")).ToArray();
        if (target == "json") return (0, ResultJson(rows, "preview", 0));
        if (persistence is null) throw new InvalidOperationException("教13 SQL persistence 不可用。");
        var run = persistence.Commit(rows, boundary);
        return (run.ExitCode, ResultJson(run.Rows, run.TransactionStatus, run.Written));
    }

    private IReadOnlyList<TeacherPartTimeHourlyFareSourceRow> ReadSource(string id, int index,
        (string File, string Manifest, string Config) paths)
    {
        var manifestText = File.ReadAllText(paths.Manifest);
        using var doc = JsonDocument.Parse(manifestText);
        var m = doc.RootElement;
        var sheet = id == "tvedb" ? "工作表2" : "工作表1";
        var count = id == "tvedb" ? 114 : 84;
        var reportPath = paths.Manifest.Replace(".manifest.json", ".validation-report.json", StringComparison.Ordinal);
        if (Get(m, "sourcePath") != SourcePaths[index]
            || Path.GetFullPath(Get(m, "outputPath")) != Path.GetFullPath(paths.File)
            || !File.Exists(reportPath)
            || Hash(paths.Config) != ConfigSha[index]
            || m.GetProperty("sourceDataStartRow").GetInt32() != 2
            || m.GetProperty("sourceDataEndRow").GetInt32() != count + 1
            || !Ints(m, "sourceHeaderRows").SequenceEqual([1])
            || !Ints(m, "columnMapping").SequenceEqual(Enumerable.Range(1, 11))
            || m.GetProperty("allowedDataRowTransforms").GetArrayLength() != 0
            || m.GetProperty("appliedDataRowTransforms").GetArrayLength() != 0
            || Get(m, "dataChecksum") != Get(m, "expectedDataChecksum"))
            throw new InvalidDataException($"教13 {id} manifest、mapping 或來源契約不符。");
        var flat = reader.Read(paths.File, sheet);
        boundary.VerifyNormalizedContract(id == "tvedb"
                ? TeacherPartTimeHourlyFareContractBoundary.TvedbSha
                : TeacherPartTimeHourlyFareContractBoundary.HedbSha,
            "teacher-part-time-hourly-fare-114-" + id, sheet, flat.Headers, 2, flat.Rows.Count);
        var reportText = File.ReadAllText(reportPath);
        using var reportDoc = JsonDocument.Parse(reportText);
        var report = reportDoc.RootElement;
        if (Get(report, "schema") != "ipweb.teacher.normalization-validation.v1"
            || Get(report, "sourcePath") != SourcePaths[index]
            || Get(report, "sourceSheet") != sheet
            || Get(report, "configSha256") != ConfigSha[index]
            || report.GetProperty("isolatedRows").GetArrayLength() != 0)
            throw new InvalidDataException($"教13 {id} 轉換報告無效。");
        boundary.VerifyArtifactContract(id, manifestText, reportText,
            Hash(paths.Config), Hash(paths.File), Hash(reportPath),
            flat.Rows.Select(x => x.RowNumber).ToArray());
        var result = new TeacherPartTimeHourlyFareSourceRow[count];
        for (var i = 0; i < count; i++)
        {
            var rowNumber = i + 2;
            if (flat.Rows[i].RowNumber != rowNumber || flat.Rows[i].Cells.Count != 11)
                throw new InvalidDataException($"教13 {id}:{rowNumber} 平面原列追溯無效。");
            result[i] = new(id, rowNumber, flat.Rows[i].Cells);
        }
        return result;
    }

    private static string ResultJson(IReadOnlyList<TeacherPartTimeHourlyFareProcessRow> rows,
        string status, int written)
        => JsonSerializer.Serialize(new
        {
            success = status is "preview" or "committed", report = "teacher-part-time-hourly-fare",
            year = 114, semester = "上", transactionStatus = status,
            sources = SourceIds.Select(id => new
            {
                source = id, sourceSha256 = id == "tvedb"
                    ? TeacherPartTimeHourlyFareContractBoundary.TvedbSha
                    : TeacherPartTimeHourlyFareContractBoundary.HedbSha,
                original = rows.Where(x => x.Original.SourceId == id)
                    .Select(x => x.Original.OriginalRowNumber).Distinct().Count(),
                targets = rows.Count(x => x.Original.SourceId == id),
                written = rows.Count(x => x.Original.SourceId == id && x.Status == "written"),
                ignored = rows.Count(x => x.Original.SourceId == id && x.Status == "ignored")
            }),
            totals = new { original = rows.Select(x => (x.Original.SourceId, x.Original.OriginalRowNumber)).Distinct().Count(),
                expanded = rows.Count, written, ignored = rows.Count(x => x.Status == "ignored"),
                rejected = rows.Count(x => x.Status == "rejected"),
                rolledBack = rows.Count(x => x.Status == "rolled_back") },
            rows = rows.Select(x => new
            {
                source = x.Original.SourceId, sourceRowNumber = x.Original.OriginalRowNumber,
                originalCells = x.Original.OriginalCells, status = x.Status,
                reason = x.Reason, target = x.Target
            })
        });

    private static string Get(JsonElement x, string property)
        => x.GetProperty(property).GetString() ?? "";
    private static int[] Ints(JsonElement x, string property)
        => x.GetProperty(property).EnumerateArray().Select(y => y.GetInt32()).ToArray();
    private static string Hash(string path)
        => Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path))).ToLowerInvariant();
}
