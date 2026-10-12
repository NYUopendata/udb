using System.Security.Cryptography;
using System.Text.Json;
using IPWeb.AccountingImport.Cli.Queries;

namespace IPWeb.AccountingImport.Cli.Teacher;

public sealed record TeacherPartTimeRecruitmentProcessRow(
    TeacherPartTimeRecruitmentSourceRow Original,
    TeacherPartTimeRecruitmentTargetRow Target, string Status, string Reason);

public sealed class TeacherPartTimeRecruitmentImporter(
    TeacherClassHourWorksheetReader reader,
    TeacherPartTimeRecruitmentContractBoundary boundary,
    IUniversityQueryService universities,
    SqlTeacherPartTimeRecruitmentPersistence? persistence)
{
    private const string ConfigSha =
        "4c5399118ed9fdd3bb39f754aedb71254bd97babc28b83c774a51ef91801ab4a";
    private const string SourcePath =
        "/home/cys/external/plan-work/匯入資料/11410/資訊公開/教育部/人事室/教15.兼任教師聘任情形.xlsx";

    public (int Code, string Json) Import(
        (string File, string Manifest, string Config, string ErrorOutput) source, string target)
    {
        if (target is not ("json" or "mssql"))
            throw new InvalidDataException("教15 target 只能是 json 或 mssql。");
        var originals = ReadSource(source);
        var schoolKeys = new Dictionary<string, string>(StringComparer.Ordinal);
        var referenceIssues = new List<TeacherPartTimeRecruitmentIssue>();
        foreach (var school in originals.Select(row => row.OriginalCells[3]).Distinct(StringComparer.Ordinal))
        {
            try
            {
                var key = universities.GetUniversityKeyByNormalizedId(school)?.UNIVERSITY_KEY;
                if (key is null || key.Length != 12)
                {
                    referenceIssues.AddRange(originals.Where(x => x.OriginalCells[3] == school)
                        .Select(x => new TeacherPartTimeRecruitmentIssue(x.OriginalRowNumber,
                            school, "學校代碼", school, "查無唯一現行校鍵")));
                    continue;
                }
                schoolKeys.Add(school, key);
            }
            catch (InvalidOperationException ex)
            {
                referenceIssues.AddRange(originals.Where(x => x.OriginalCells[3] == school)
                    .Select(x => new TeacherPartTimeRecruitmentIssue(x.OriginalRowNumber,
                        school, "學校代碼", school, "現行參照歧義：" + ex.Message)));
            }
        }
        if (referenceIssues.Count > 0)
            throw TeacherPartTimeRecruitmentValidationError.Create(referenceIssues);
        var targets = boundary.ReconcileSources(originals, schoolKeys);
        if (targets.Count != 882)
            throw new InvalidDataException("教15目標列數不符 147×6。");
        var rows = targets.Select((item, index) => new TeacherPartTimeRecruitmentProcessRow(
            originals[index / 6], item, "preview", "既存衝突未檢查，不能視為可提交")).ToArray();
        if (target == "json") return (0, ResultJson(rows, "preview", 0, "not_run", false));
        if (persistence is null) throw new InvalidOperationException("教15 SQL persistence 不可用。");
        var run = persistence.Commit(rows.Select(x => x with { Status = "ready", Reason = "" }).ToArray(), boundary);
        return (run.ExitCode, ResultJson(run.Rows, run.TransactionStatus, run.Written, "checked", run.ExitCode == 0));
    }

    private IReadOnlyList<TeacherPartTimeRecruitmentSourceRow> ReadSource(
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
            || !Ints(manifest, "columnMapping").SequenceEqual(Enumerable.Range(1, 11))
            || manifest.GetProperty("allowedDataRowTransforms").GetArrayLength() != 0
            || manifest.GetProperty("appliedDataRowTransforms").GetArrayLength() != 0
            || Get(manifest, "dataChecksum") != Get(manifest, "expectedDataChecksum"))
            throw new InvalidDataException("教15 manifest、mapping 或來源範圍不符。");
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
            throw new InvalidDataException("教15轉換報告無效。");
        boundary.VerifyArtifactContract(manifestText, reportText,
            Hash(paths.Config), Hash(paths.File), Hash(reportPath),
            flat.Rows.Select(x => x.RowNumber).ToArray());
        var rows = new TeacherPartTimeRecruitmentSourceRow[147];
        for (var i = 0; i < rows.Length; i++)
        {
            var rowNumber = i + 2;
            if (flat.Rows[i].RowNumber != rowNumber || flat.Rows[i].Cells.Count != 11)
                throw new InvalidDataException($"教15平面第 {rowNumber} 列追溯無效。");
            rows[i] = new(rowNumber, flat.Rows[i].Cells);
        }
        return rows;
    }

    private static string ResultJson(IReadOnlyList<TeacherPartTimeRecruitmentProcessRow> rows,
        string status, int written, string existingConflictCheck, bool committable)
        => JsonSerializer.Serialize(new
        {
            success = status is "preview" or "committed",
            report = "teacher-part-time-recruitment", year = 114,
            source = "MOE", sourceSha256 = TeacherPartTimeRecruitmentContractBoundary.ApprovedSourceSha,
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
