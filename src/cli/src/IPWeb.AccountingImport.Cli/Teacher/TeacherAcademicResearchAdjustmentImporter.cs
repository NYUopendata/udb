using System.Security.Cryptography;
using System.Text.Json;
using IPWeb.AccountingImport.Cli.Queries;

namespace IPWeb.AccountingImport.Cli.Teacher;

public sealed record TeacherAcademicResearchAdjustmentProcessRow(
    TeacherAcademicResearchAdjustmentSourceRow Original,
    TeacherAcademicResearchAdjustmentTargetRow Target, string Status, string Reason);

public sealed class TeacherAcademicResearchAdjustmentImporter(
    TeacherClassHourWorksheetReader reader,
    TeacherAcademicResearchAdjustmentContractBoundary boundary,
    IUniversityQueryService universities,
    ITeacherClassHourReportMasterQuery periods,
    SqlTeacherAcademicResearchAdjustmentPersistence? persistence)
{
    private const string SourcePath = "/home/cys/external/plan-work/匯入資料/11410/資訊公開/教育部/人事室/教17.私立學校調整學術研究加給情形.xlsx";
    private const string ConfigSha = "190f9bee7cd09635b3182f0676918c22d0f2ab6660ad22a0126adfe5037e732d";

    public (int Code, string Json) Import(
        (string File, string Manifest, string Config, string ErrorOutput) paths, string target)
    {
        if (target is not ("json" or "mssql")) throw new InvalidDataException("教17 target 只能是 json 或 mssql。");
        var originals = ReadSource(paths);
        var issues = new List<TeacherAcademicResearchAdjustmentIssue>();
        var periodKeys = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var (year, semester, numeric) in new[] { ("113", "下", "2"), ("114", "上", "1") })
        {
            try
            {
                var key = periods.GetReportMasterKey(year, numeric);
                if (key is null || key.Length != 12)
                    issues.AddRange(originals.Where(x => x.OriginalCells[0] == year && x.OriginalCells[1] == semester)
                        .Select(x => new TeacherAcademicResearchAdjustmentIssue(x.OriginalRowNumber,
                            x.OriginalCells[4], "學年度", year + "/" + semester, "查無唯一有效期間鍵", "", "")));
                else periodKeys.Add(year + ":" + semester, key);
            }
            catch (InvalidOperationException ex)
            {
                issues.AddRange(originals.Where(x => x.OriginalCells[0] == year && x.OriginalCells[1] == semester)
                    .Select(x => new TeacherAcademicResearchAdjustmentIssue(x.OriginalRowNumber,
                        x.OriginalCells[4], "學年度", year + "/" + semester, "期間參照歧義：" + ex.Message, "", "")));
            }
        }
        var schoolKeys = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var school in originals.Select(x => x.OriginalCells[4]).Distinct(StringComparer.Ordinal))
        {
            try
            {
                var key = universities.GetUniversityKeyByNormalizedId(school)?.UNIVERSITY_KEY;
                if (key is null || key.Length != 12)
                    issues.AddRange(originals.Where(x => x.OriginalCells[4] == school)
                        .Select(x => new TeacherAcademicResearchAdjustmentIssue(x.OriginalRowNumber,
                            school, "學校代碼", school, "查無唯一現行校鍵", "", "")));
                else schoolKeys.Add(school, key);
            }
            catch (InvalidOperationException ex)
            {
                issues.AddRange(originals.Where(x => x.OriginalCells[4] == school)
                    .Select(x => new TeacherAcademicResearchAdjustmentIssue(x.OriginalRowNumber,
                        school, "學校代碼", school, "現行校參照歧義：" + ex.Message, "", "")));
            }
        }
        IReadOnlyList<TeacherAcademicResearchAdjustmentTargetRow> targets = [];
        try { targets = boundary.ReconcileSources(originals, periodKeys, schoolKeys); }
        catch (InvalidDataException ex) when (TeacherAcademicResearchAdjustmentValidationError.Issues(ex) is not null)
        {
            foreach (var issue in TeacherAcademicResearchAdjustmentValidationError.Issues(ex)!)
            {
                // The reference query has a more precise missing/ambiguous reason for this cell.
                if (issue.Reason.StartsWith("查無唯一", StringComparison.Ordinal)
                    && issues.Any(x => x.SourceRow == issue.SourceRow && x.ColumnName == issue.ColumnName))
                    continue;
                issues.Add(issue);
            }
        }
        if (issues.Count > 0) throw TeacherAcademicResearchAdjustmentValidationError.Create(issues);
        if (targets.Count != 200) throw new InvalidDataException("教17目標列數不符 200。");
        var rows = targets.Select((value, index) => new TeacherAcademicResearchAdjustmentProcessRow(
            originals[index], value, "preview", "既存衝突未檢查，不能視為可提交")).ToArray();
        if (target == "json") return (0, ResultJson(rows, "preview", 0, "not_run", false));
        if (persistence is null) throw new InvalidOperationException("教17 SQL persistence 不可用。");
        var run = persistence.Commit(rows.Select(x => x with { Status = "ready", Reason = "" }).ToArray(), boundary);
        return (run.ExitCode, ResultJson(run.Rows, run.TransactionStatus, run.Written, "checked", run.ExitCode == 0));
    }

    private IReadOnlyList<TeacherAcademicResearchAdjustmentSourceRow> ReadSource(
        (string File, string Manifest, string Config, string ErrorOutput) paths)
    {
        var manifestText = File.ReadAllText(paths.Manifest);
        using var manifestDoc = JsonDocument.Parse(manifestText);
        var m = manifestDoc.RootElement;
        var reportPath = paths.Manifest.Replace(".manifest.json", ".validation-report.json", StringComparison.Ordinal);
        if (Get(m, "sourcePath") != SourcePath
            || Get(m, "sourceSha256") != TeacherAcademicResearchAdjustmentContractBoundary.ApprovedSourceSha
            || Get(m, "configId") != TeacherAcademicResearchAdjustmentContractBoundary.ConfigId
            || Get(m, "sourceSheet") != "工作表1"
            || Path.GetFullPath(Get(m, "outputPath")) != Path.GetFullPath(paths.File)
            || !File.Exists(reportPath) || Hash(paths.Config) != ConfigSha
            || m.GetProperty("sourceDataStartRow").GetInt32() != 2
            || m.GetProperty("sourceDataEndRow").GetInt32() != 201
            || !Ints(m, "sourceHeaderRows").SequenceEqual([1])
            || !Ints(m, "columnMapping").SequenceEqual(Enumerable.Range(1, 9))
            || m.GetProperty("allowedDataRowTransforms").GetArrayLength() != 0
            || m.GetProperty("appliedDataRowTransforms").GetArrayLength() != 0
            || Get(m, "dataChecksum") != Get(m, "expectedDataChecksum"))
            throw new InvalidDataException("教17 manifest、mapping 或來源範圍不符。");
        var flat = reader.Read(paths.File, "工作表1");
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
            throw new InvalidDataException("教17轉換報告無效。");
        boundary.VerifyArtifactContract(manifestText, reportText,
            Hash(paths.Config), Hash(paths.File), Hash(reportPath),
            flat.Rows.Select(x => x.RowNumber).ToArray());
        var rows = new TeacherAcademicResearchAdjustmentSourceRow[200];
        for (var i = 0; i < rows.Length; i++)
        {
            var rowNumber = i + 2;
            if (flat.Rows[i].RowNumber != rowNumber || flat.Rows[i].Cells.Count != 9)
                throw new InvalidDataException($"教17平面第 {rowNumber} 列追溯無效。");
            rows[i] = new(rowNumber, flat.Rows[i].Cells);
        }
        return rows;
    }

    private static string ResultJson(IReadOnlyList<TeacherAcademicResearchAdjustmentProcessRow> rows,
        string status, int written, string existingConflictCheck, bool committable)
        => JsonSerializer.Serialize(new
        {
            success = status is "preview" or "committed", report = "teacher-academic-research-adjustment",
            source = "MOE", sourceSha256 = TeacherAcademicResearchAdjustmentContractBoundary.ApprovedSourceSha,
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
}
