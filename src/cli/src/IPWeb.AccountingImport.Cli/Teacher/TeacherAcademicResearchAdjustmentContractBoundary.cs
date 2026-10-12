using System.Globalization;
using System.Text;
using System.Text.Json;

namespace IPWeb.AccountingImport.Cli.Teacher;

public sealed record TeacherAcademicResearchAdjustmentSourceRow(int OriginalRowNumber, IReadOnlyList<string> OriginalCells);
public sealed record TeacherAcademicResearchAdjustmentTargetRow(int SerialNumber, string PeriodKey,
    string DataSource, string UniversityId, string UniversityKey, string Adjustment,
    string Payment, string Agreement, string Active);
public sealed record TeacherAcademicResearchAdjustmentIssue(int SourceRow, string UniversityId,
    string ColumnName, string RawValue, string Reason, string ConflictKey, string ExistingValue);

public static class TeacherAcademicResearchAdjustmentValidationError
{
    private const string Key = "TeacherAcademicResearchAdjustmentIssues";
    public static InvalidDataException Create(IReadOnlyList<TeacherAcademicResearchAdjustmentIssue> issues)
    {
        var ex = new InvalidDataException($"教17驗證失敗，共 {issues.Count} 個問題：" +
            string.Join("；", issues.Take(3).Select(x => $"原列 {x.SourceRow} {x.ColumnName}：{x.Reason}")));
        ex.Data[Key] = issues;
        return ex;
    }
    public static IReadOnlyList<TeacherAcademicResearchAdjustmentIssue>? Issues(Exception ex)
        => ex.Data[Key] as IReadOnlyList<TeacherAcademicResearchAdjustmentIssue>;
}

public sealed class TeacherAcademicResearchAdjustmentContractBoundary
{
    public const string ApprovedSourceSha = "797f3eb2b172044d58103fb6ddaaaed8e54e3eb69b67fef5ecf22c80b9ef0149";
    public const string ConfigId = "teacher-academic-research-adjustment-114-moe";
    public static readonly string[] Headers = ["學年度", "學期", "設立別", "學校類別", "學校代碼",
        "學校名稱", "是否調整", "支給數額調整情形", "經教師協議同意調整"];

    public bool VerifyNormalizedContract(string sourceSha, string configId, string sourceSheet,
        IReadOnlyList<string> headers, int firstSourceRow, int dataRowCount)
    {
        if (!sourceSha.Equals(ApprovedSourceSha, StringComparison.OrdinalIgnoreCase)
            || configId != ConfigId || sourceSheet != "工作表1" || firstSourceRow != 2
            || dataRowCount != 200 || !headers.SequenceEqual(Headers, StringComparer.Ordinal))
            throw new InvalidDataException("教17核定來源、工作表、表頭或列範圍不符。");
        return true;
    }

    public bool VerifyArtifactContract(string manifestJson, string reportJson, string configSha,
        string outputSha, string reportSha, IReadOnlyList<int> originalRowNumbers)
    {
        using var manifestDoc = JsonDocument.Parse(manifestJson);
        using var reportDoc = JsonDocument.Parse(reportJson);
        var m = manifestDoc.RootElement; var report = reportDoc.RootElement;
        var map = m.GetProperty("sourceRowMapping");
        if (Get(m, "schema") != "ipweb.teacher.normalized-sheet.v1"
            || Get(m, "configId") != ConfigId || Get(m, "sourceSha256") != ApprovedSourceSha
            || Get(m, "sourceSheet") != "工作表1" || Get(m, "configSha256") != configSha
            || Get(m, "outputSha256") != outputSha || Get(m, "validationReportSha256") != reportSha
            || m.GetProperty("dataRowCount").GetInt32() != 200
            || Get(map, "kind") != "contiguous" || map.GetProperty("sourceStartRow").GetInt32() != 2
            || map.GetProperty("outputStartRow").GetInt32() != 2 || map.GetProperty("count").GetInt32() != 200
            || !originalRowNumbers.SequenceEqual(Enumerable.Range(2, 200))
            || !report.GetProperty("success").GetBoolean()
            || report.GetProperty("checks").EnumerateArray().Any(x => !x.GetProperty("passed").GetBoolean()))
            throw new InvalidDataException("教17 manifest、雜湊、報告或原列映射不符。");
        return true;
    }

    public IReadOnlyList<TeacherAcademicResearchAdjustmentTargetRow> Shape(
        TeacherAcademicResearchAdjustmentSourceRow source, string periodKey, string universityKey)
    {
        var c = source.OriginalCells; var school = c.Count > 4 ? c[4] : "";
        var issues = new List<TeacherAcademicResearchAdjustmentIssue>();
        void Add(int j, string reason) => issues.Add(new(source.OriginalRowNumber, school,
            Headers[j], c.Count > j ? c[j] : "", reason, "", ""));
        if (c.Count != 9)
        {
            issues.Add(new(source.OriginalRowNumber, school, "欄數", c.Count.ToString(CultureInfo.InvariantCulture),
                "須為九欄", "", ""));
            throw TeacherAcademicResearchAdjustmentValidationError.Create(issues);
        }
        if (!((c[0] == "113" && c[1] == "下") || (c[0] == "114" && c[1] == "上")))
            Add(0, "本批僅接受 113 下或 114 上");
        if (school.Length != 4 || school.Any(x => !char.IsAsciiLetterOrDigit(x))) Add(4, "學校代碼須為四碼英數");
        if (periodKey.Length != 12) Add(0, "查無唯一有效期間鍵");
        if (universityKey.Length != 12)
            Add(4, "查無唯一現行校鍵");
        if (c[6] is not ("是" or "否")) Add(6, "是否調整只接受是或否");
        if (c[7] is not ("調高" or "調低" or "-")) Add(7, "支給數額只接受調高、調低或-");
        if (c[8] is not ("全部完成" or "部分完成" or "-")) Add(8, "協議狀態只接受全部完成、部分完成或-");
        if (c[6] == "是" && c[7] == "-") Add(7, "已調整須為調高或調低");
        if (c[6] == "否" && (c[7] == "調高" || c[7] == "調低")) Add(7, "未調整須為-");
        if (c[6] == "是" && c[8] == "-") Add(8, "已調整須有完成狀態");
        if (c[6] == "否" && (c[8] == "全部完成" || c[8] == "部分完成")) Add(8, "未調整須為-");
        if (issues.Count > 0) throw TeacherAcademicResearchAdjustmentValidationError.Create(issues);
        return [new(1, periodKey, "MOE", school, universityKey, c[6] == "是" ? "Y" : "N",
            c[7] == "調高" ? "h" : c[7] == "調低" ? "l" : "-",
            c[8] == "全部完成" ? "finished" : c[8] == "部分完成" ? "partially_finished" : "-", "N")];
    }

    public IReadOnlyList<TeacherAcademicResearchAdjustmentTargetRow> ReconcileSources(
        IReadOnlyList<TeacherAcademicResearchAdjustmentSourceRow> sources,
        IReadOnlyDictionary<string, string> periodKeys, IReadOnlyDictionary<string, string> universityKeys)
    {
        var result = new List<TeacherAcademicResearchAdjustmentTargetRow>(sources.Count);
        var issues = new List<TeacherAcademicResearchAdjustmentIssue>();
        var seen = new Dictionary<string, int>(StringComparer.Ordinal);
        foreach (var source in sources)
        {
            var c = source.OriginalCells;
            var school = c.Count > 4 ? c[4] : "";
            var year = c.Count > 0 ? c[0] : "";
            var semester = c.Count > 1 ? c[1] : "";
            var sourceKey = string.Join("|", year, semester, school);
            if (seen.TryGetValue(sourceKey, out var first))
                issues.Add(new(source.OriginalRowNumber, school, Headers[4], school,
                    $"來源業務鍵重複，首次出現於原列 {first}", sourceKey, ""));
            else seen.Add(sourceKey, source.OriginalRowNumber);
            var hasPeriod = periodKeys.TryGetValue(year + ":" + semester, out var period);
            var hasSchool = universityKeys.TryGetValue(school, out var university);
            if (!hasPeriod) issues.Add(new(source.OriginalRowNumber, school, Headers[0], year + "/" + semester,
                "查無唯一有效期間鍵", sourceKey, ""));
            if (!hasSchool) issues.Add(new(source.OriginalRowNumber, school, Headers[4], school,
                "查無唯一現行校鍵", sourceKey, ""));
            try
            {
                var shaped = Shape(source, period ?? "000000000000", university ?? "000000000000");
                if (hasPeriod && hasSchool) result.AddRange(shaped);
            }
            catch (InvalidDataException ex) when (TeacherAcademicResearchAdjustmentValidationError.Issues(ex) is not null)
            { issues.AddRange(TeacherAcademicResearchAdjustmentValidationError.Issues(ex)!); }
        }
        if (issues.Count > 0) throw TeacherAcademicResearchAdjustmentValidationError.Create(issues);
        return result;
    }

    public string ClassifyExisting(TeacherAcademicResearchAdjustmentTargetRow incoming,
        TeacherAcademicResearchAdjustmentTargetRow? existing)
    {
        if (existing is null) return "inserted";
        if (incoming.SerialNumber != existing.SerialNumber || incoming.PeriodKey != existing.PeriodKey
            || incoming.DataSource != existing.DataSource || incoming.UniversityKey != existing.UniversityKey)
            throw new InvalidDataException("教17既存業務鍵不一致。");
        return incoming.Adjustment == existing.Adjustment && incoming.Payment == existing.Payment
            && incoming.Agreement == existing.Agreement ? "ignored" : "rejected";
    }

    public bool EnsureNoOldKeyConflict(string universityId, string currentKey,
        IReadOnlyDictionary<string, int> oldKeyCounts)
    {
        if (oldKeyCounts.Count == 0) return true;
        var detail = string.Join("、", oldKeyCounts.OrderBy(x => x.Key, StringComparer.Ordinal)
            .Select(x => $"舊鍵 {x.Key} 既存 {x.Value} 筆"));
        throw new InvalidDataException($"教17校碼 {universityId} 現行鍵 {currentKey} 與 {detail} 衝突。");
    }

    public string ProjectIssuesCsv(IReadOnlyList<TeacherAcademicResearchAdjustmentIssue> issues)
    {
        var b = new StringBuilder("source_row,university_id,column_name,raw_value,reason,conflict_key,existing_value\n");
        foreach (var x in issues.OrderBy(x => x.SourceRow).ThenBy(x => Array.IndexOf(Headers, x.ColumnName))
                     .ThenBy(x => x.Reason, StringComparer.Ordinal).ThenBy(x => x.ConflictKey, StringComparer.Ordinal))
        {
            b.Append(x.SourceRow > 0 ? x.SourceRow.ToString(CultureInfo.InvariantCulture) : "");
            b.Append(',').Append(Csv(x.UniversityId)); b.Append(',').Append(Csv(x.ColumnName));
            b.Append(',').Append(Csv(x.RawValue)); b.Append(',').Append(Csv(x.Reason));
            b.Append(',').Append(Csv(x.ConflictKey)); b.Append(',').Append(Csv(x.ExistingValue)).Append('\n');
        }
        return b.ToString();
    }

    private static string Get(JsonElement e, string name) => e.GetProperty(name).GetString() ?? "";
    private static string Csv(string value) => value.IndexOfAny([',', '"', '\r', '\n']) >= 0
        ? '"' + value.Replace("\"", "\"\"", StringComparison.Ordinal) + '"' : value;
}
