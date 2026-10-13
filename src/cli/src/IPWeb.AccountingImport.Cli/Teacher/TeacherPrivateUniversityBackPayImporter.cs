using System.Security.Cryptography;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using IPWeb.AccountingImport.Cli.Queries;

namespace IPWeb.AccountingImport.Cli.Teacher;

public sealed record TeacherPrivateUniversityBackPayProcessRow(
    TeacherPrivateUniversityBackPaySourceRow Original,
    TeacherPrivateUniversityBackPayTargetRow Target, string Status, string Reason);

public sealed class TeacherPrivateUniversityBackPayImporter(
    TeacherClassHourWorksheetReader reader,
    TeacherPrivateUniversityBackPayContractBoundary boundary,
    IUniversityQueryService universities,
    SqlTeacherPrivateUniversityBackPayPersistence? persistence)
{
    private const string SourcePath = "/home/cys/external/plan-work/匯入資料/11410/資訊公開/教育部/人事室/教18.私立學校積欠教師薪資情形.xlsx";
    private const string ConfigSha = "f54b7e441f625c0c57a4eeb37c509aae8374c49d35cdf60567cea058d67c1ed0";

    public (int Code, string Json) Import(
        (string File, string Manifest, string Config, string ErrorOutput) paths, string target)
    {
        if (target is not ("json" or "mssql")) throw new InvalidDataException("教18 target 只能是 json 或 mssql。");
        var originals = ReadSource(paths);
        var issues = new List<TeacherPrivateUniversityBackPayIssue>();
        var schoolKeys = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var school in originals.Select(x => x.OriginalCells[3]).Distinct(StringComparer.Ordinal))
        {
            try
            {
                var key = universities.GetUniversityKeyByNormalizedId(school)?.UNIVERSITY_KEY;
                if (key is null || key.Length != 12)
                    issues.AddRange(originals.Where(x => x.OriginalCells[3] == school)
                        .Select(x => new TeacherPrivateUniversityBackPayIssue(x.OriginalRowNumber,
                            x.OriginalCells, "學校代碼", "查無唯一現行校鍵", "114|MOE|" + school, "")));
                else schoolKeys.Add(school, key);
            }
            catch (InvalidOperationException ex)
            {
                issues.AddRange(originals.Where(x => x.OriginalCells[3] == school)
                    .Select(x => new TeacherPrivateUniversityBackPayIssue(x.OriginalRowNumber,
                        x.OriginalCells, "學校代碼", "現行校參照歧義：" + ex.Message,
                        "114|MOE|" + school, "")));
            }
        }
        IReadOnlyList<TeacherPrivateUniversityBackPayTargetRow> targets = [];
        try { targets = boundary.ReconcileSources(originals, schoolKeys); }
        catch (InvalidDataException ex) when (TeacherPrivateUniversityBackPayValidationError.Issues(ex) is not null)
        {
            foreach (var issue in TeacherPrivateUniversityBackPayValidationError.Issues(ex)!)
            {
                if (issue.Reason == "查無唯一現行校鍵"
                    && issues.Any(x => x.SourceRow == issue.SourceRow && x.ColumnName == issue.ColumnName))
                    continue;
                issues.Add(issue);
            }
        }
        if (issues.Count > 0) throw TeacherPrivateUniversityBackPayValidationError.Create(issues);
        if (targets.Count != 100) throw new InvalidDataException("教18目標列數不符 100。");
        var rows = targets.Select((value, index) => new TeacherPrivateUniversityBackPayProcessRow(
            originals[index], value, "preview", "既存衝突未檢查，不能視為可提交")).ToArray();
        if (target == "json") return (0, ResultJson(rows, "preview", 0, "not_run", false));
        if (persistence is null) throw new InvalidOperationException("教18 SQL persistence 不可用。");
        var run = persistence.Commit(rows.Select(x => x with { Status = "ready", Reason = "" }).ToArray(), boundary);
        return (run.ExitCode, ResultJson(run.Rows, run.TransactionStatus, run.Written, "checked", run.ExitCode == 0));
    }

    private IReadOnlyList<TeacherPrivateUniversityBackPaySourceRow> ReadSource(
        (string File, string Manifest, string Config, string ErrorOutput) paths)
    {
        var manifestText = File.ReadAllText(paths.Manifest);
        using var manifestDoc = JsonDocument.Parse(manifestText);
        var m = manifestDoc.RootElement;
        var reportPath = paths.Manifest.Replace(".manifest.json", ".validation-report.json", StringComparison.Ordinal);
        if (Get(m, "sourcePath") != SourcePath
            || Get(m, "sourceSha256") != TeacherPrivateUniversityBackPayContractBoundary.ApprovedSourceSha
            || Get(m, "configId") != TeacherPrivateUniversityBackPayContractBoundary.ConfigId
            || Get(m, "sourceSheet") != "工作表1"
            || Path.GetFullPath(Get(m, "outputPath")) != Path.GetFullPath(paths.File)
            || !File.Exists(reportPath) || Hash(paths.Config) != ConfigSha
            || Hash(SourcePath) != TeacherPrivateUniversityBackPayContractBoundary.ApprovedSourceSha
            || m.GetProperty("sourceDataStartRow").GetInt32() != 2
            || m.GetProperty("sourceDataEndRow").GetInt32() != 101
            || !Ints(m, "sourceHeaderRows").SequenceEqual([1])
            || !Ints(m, "columnMapping").SequenceEqual(Enumerable.Range(1, 10))
            || m.GetProperty("allowedDataRowTransforms").GetArrayLength() != 0
            || m.GetProperty("appliedDataRowTransforms").GetArrayLength() != 0
            || Get(m, "sourceDataChecksum") != TeacherPrivateUniversityBackPayContractBoundary.ApprovedDataChecksum
            || Get(m, "dataChecksum") != TeacherPrivateUniversityBackPayContractBoundary.ApprovedDataChecksum
            || Get(m, "expectedDataChecksum") != TeacherPrivateUniversityBackPayContractBoundary.ApprovedDataChecksum)
            throw new InvalidDataException("教18 manifest、mapping 或來源範圍不符。");
        var flat = reader.Read(paths.File, "工作表1");
        if (DataChecksum(flat.Rows.Select(x => x.Cells).ToArray())
            != TeacherPrivateUniversityBackPayContractBoundary.ApprovedDataChecksum)
            throw new InvalidDataException("教18平面資料格與核定來源 checksum 不符。");
        boundary.VerifyNormalizedContract(Get(m, "sourceSha256"), Get(m, "configId"),
            Get(m, "sourceSheet"), flat.Headers, 2, flat.Rows.Count);
        var reportText = File.ReadAllText(reportPath);
        using var reportDoc = JsonDocument.Parse(reportText);
        var report = reportDoc.RootElement;
        if (Get(report, "schema") != "ipweb.teacher.normalization-validation.v1"
            || Get(report, "sourcePath") != SourcePath
            || Get(report, "sourceSheet") != "工作表1"
            || Get(report, "configSha256") != ConfigSha
            || report.GetProperty("isolatedRows").GetArrayLength() != 0)
            throw new InvalidDataException("教18轉換報告無效。");
        boundary.VerifyArtifacts(manifestText, reportText, Hash(paths.Config), Hash(paths.File),
            Hash(reportPath), flat.Rows.Select(x => x.RowNumber).ToArray());
        var rows = new TeacherPrivateUniversityBackPaySourceRow[100];
        for (var i = 0; i < rows.Length; i++)
        {
            var rowNumber = i + 2;
            if (flat.Rows[i].RowNumber != rowNumber || flat.Rows[i].Cells.Count != 10)
                throw new InvalidDataException($"教18平面第 {rowNumber} 列追溯無效。");
            rows[i] = new(rowNumber, flat.Rows[i].Cells);
        }
        return rows;
    }

    private static string ResultJson(IReadOnlyList<TeacherPrivateUniversityBackPayProcessRow> rows,
        string status, int written, string existingConflictCheck, bool committable)
        => JsonSerializer.Serialize(new
        {
            success = status is "preview" or "committed", report = "teacher-private-university-back-pay",
            source = "MOE", sourceSha256 = TeacherPrivateUniversityBackPayContractBoundary.ApprovedSourceSha,
            transactionStatus = status, existingConflictCheck, committable,
            totals = new { original = rows.Select(x => x.Original.OriginalRowNumber).Distinct().Count(),
                expanded = rows.Count, written, ignored = rows.Count(x => x.Status == "ignored"),
                rejected = rows.Count(x => x.Status == "rejected") },
            rows = rows.Select(x => new { sourceRowNumber = x.Original.OriginalRowNumber,
                originalCells = x.Original.OriginalCells, status = x.Status,
                reason = x.Reason, target = x.Target })
        });

    private static string Get(JsonElement e, string name) => e.GetProperty(name).GetString() ?? "";
    private static int[] Ints(JsonElement e, string name)
        => e.GetProperty(name).EnumerateArray().Select(x => x.GetInt32()).ToArray();
    private static string Hash(string path)
        => Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path))).ToLowerInvariant();
    private static string DataChecksum(IReadOnlyList<IReadOnlyList<string>> rows)
    {
        var json = JsonSerializer.Serialize(rows, new JsonSerializerOptions
        { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping });
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(json))).ToLowerInvariant();
    }
}
