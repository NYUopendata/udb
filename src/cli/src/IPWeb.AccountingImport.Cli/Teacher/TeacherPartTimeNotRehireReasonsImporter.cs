using System.Security.Cryptography;
using System.Text.Json;
using IPWeb.AccountingImport.Cli.Queries;

namespace IPWeb.AccountingImport.Cli.Teacher;

public sealed record TeacherPartTimeNotRehireProcessRow(
    TeacherPartTimeNotRehireSourceRow Original,
    TeacherPartTimeNotRehireTargetRow Target, string Status, string Reason);

public sealed class TeacherPartTimeNotRehireReasonsImporter(
    TeacherClassHourWorksheetReader reader,
    TeacherPartTimeNotRehireReasonsContractBoundary boundary,
    IUniversityQueryService universities,
    SqlTeacherPartTimeNotRehirePersistence? persistence)
{
    private const string ConfigSha =
        "70c904f7bab35d7d0993993fb8336ae6d33cd651514221734fc7ab86515e4d93";
    private const string SourcePath =
        "/home/cys/external/plan-work/匯入資料/11410/資訊公開/教育部/人事室/教16.兼任教師不予再聘理由.xlsx";

    public (int Code, string Json) Import(
        (string File, string Manifest, string Config, string ErrorOutput) source, string target)
    {
        if (target is not ("json" or "mssql"))
            throw new InvalidDataException("教16 target 只能是 json 或 mssql。");
        var originals = ReadSource(source);
        var schoolKeys = new Dictionary<string, string>(StringComparer.Ordinal);
        var referenceIssues = new List<TeacherPartTimeNotRehireIssue>();
        foreach (var school in originals.Select(row => row.OriginalCells[3]).Distinct(StringComparer.Ordinal))
        {
            try
            {
                var key = universities.GetUniversityKeyByNormalizedId(school)?.UNIVERSITY_KEY;
                if (key is null || key.Length != 12)
                {
                    referenceIssues.AddRange(originals.Where(x => x.OriginalCells[3] == school)
                        .Select(x => new TeacherPartTimeNotRehireIssue(x.OriginalRowNumber,
                            school, "學校代碼", school, "查無唯一現行校鍵")));
                    continue;
                }
                schoolKeys.Add(school, key);
            }
            catch (InvalidOperationException ex)
            {
                referenceIssues.AddRange(originals.Where(x => x.OriginalCells[3] == school)
                    .Select(x => new TeacherPartTimeNotRehireIssue(x.OriginalRowNumber,
                        school, "學校代碼", school, "現行參照歧義：" + ex.Message)));
            }
        }
        if (referenceIssues.Count > 0)
            throw TeacherPartTimeNotRehireValidationError.Create(referenceIssues);
        var targets = boundary.ReconcileSources(originals, schoolKeys);
        if (targets.Count != 2646)
            throw new InvalidDataException("教16目標列數不符 147×18。");
        var rows = targets.Select((item, index) => new TeacherPartTimeNotRehireProcessRow(
            originals[index / 18], item, "preview", "既存衝突未檢查，不能視為可提交")).ToArray();
        if (target == "json") return (0, ResultJson(rows, "preview", 0, "not_run", false));
        if (persistence is null) throw new InvalidOperationException("教16 SQL persistence 不可用。");
        var run = persistence.Commit(rows.Select(x => x with { Status = "ready", Reason = "" }).ToArray(), boundary);
        return (run.ExitCode, ResultJson(run.Rows, run.TransactionStatus, run.Written, "checked", run.ExitCode == 0));
    }

    private IReadOnlyList<TeacherPartTimeNotRehireSourceRow> ReadSource(
        (string File, string Manifest, string Config, string ErrorOutput) paths)
    {
        var manifestText = File.ReadAllText(paths.Manifest);
        using var manifestDoc = JsonDocument.Parse(manifestText);
        var manifest = manifestDoc.RootElement;
        var reportPath = paths.Manifest.Replace(
            ".manifest.json", ".validation-report.json", StringComparison.Ordinal);
        if (Get(manifest, "sourcePath") != SourcePath
            || Path.GetFullPath(Get(manifest, "outputPath")) != Path.GetFullPath(paths.File)
            || !File.Exists(reportPath) || Hash(paths.Config) != ConfigSha
            || manifest.GetProperty("sourceDataStartRow").GetInt32() != 2
            || manifest.GetProperty("sourceDataEndRow").GetInt32() != 148
            || !Ints(manifest, "sourceHeaderRows").SequenceEqual([1])
            || !Ints(manifest, "columnMapping").SequenceEqual(Enumerable.Range(1, 24))
            || manifest.GetProperty("allowedDataRowTransforms").GetArrayLength() != 0
            || manifest.GetProperty("appliedDataRowTransforms").GetArrayLength() != 0
            || Get(manifest, "dataChecksum") != Get(manifest, "expectedDataChecksum"))
            throw new InvalidDataException("教16 manifest、mapping 或來源範圍不符。");
        var flat = reader.Read(paths.File, "工作表1");
        boundary.VerifyNormalizedContract(Get(manifest, "sourceSha256"), Get(manifest, "configId"),
            Get(manifest, "sourceSheet"), flat.Headers, 2, flat.Rows.Count);
        var reportText = File.ReadAllText(reportPath);
        using var reportDoc = JsonDocument.Parse(reportText);
        var report = reportDoc.RootElement;
        if (Get(report, "schema") != "ipweb.teacher.normalization-validation.v1"
            || Get(report, "sourcePath") != SourcePath
            || Get(report, "sourceSheet") != "工作表1"
            || Get(report, "configSha256") != ConfigSha
            || report.GetProperty("isolatedRows").GetArrayLength() != 0)
            throw new InvalidDataException("教16轉換報告無效。");
        boundary.VerifyArtifactContract(manifestText, reportText,
            Hash(paths.Config), Hash(paths.File), Hash(reportPath),
            flat.Rows.Select(x => x.RowNumber).ToArray());
        var rows = new TeacherPartTimeNotRehireSourceRow[147];
        for (var i = 0; i < rows.Length; i++)
        {
            var rowNumber = i + 2;
            if (flat.Rows[i].RowNumber != rowNumber || flat.Rows[i].Cells.Count != 24)
                throw new InvalidDataException($"教16平面第 {rowNumber} 列追溯無效。");
            rows[i] = new(rowNumber, flat.Rows[i].Cells);
        }
        return rows;
    }

    private static string ResultJson(IReadOnlyList<TeacherPartTimeNotRehireProcessRow> rows,
        string status, int written, string existingConflictCheck, bool committable)
        => JsonSerializer.Serialize(new
        {
            success = status is "preview" or "committed",
            report = "teacher-part-time-not-rehire-reasons", year = 114,
            source = "MOE", sourceSha256 = TeacherPartTimeNotRehireReasonsContractBoundary.ApprovedSourceSha,
            transactionStatus = status, existingConflictCheck, committable,
            totals = new
            {
                original = rows.Select(row => row.Original.OriginalRowNumber).Distinct().Count(),
                expanded = rows.Count, written,
                ignored = rows.Count(row => row.Status == "ignored"),
                rejected = rows.Count(row => row.Status == "rejected"),
                rolledBack = rows.Count(row => row.Status == "rolled_back")
            },
            rows = rows.Select(row => new
            {
                sourceRowNumber = row.Original.OriginalRowNumber,
                originalCells = row.Original.OriginalCells,
                status = row.Status, reason = row.Reason, target = row.Target
            })
        });

    private static string Get(JsonElement element, string name)
        => element.GetProperty(name).GetString() ?? "";
    private static int[] Ints(JsonElement element, string name)
        => element.GetProperty(name).EnumerateArray().Select(item => item.GetInt32()).ToArray();
    private static string Hash(string path)
        => Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path))).ToLowerInvariant();
}
