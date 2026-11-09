using System.Globalization;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace IPWeb.ReportImport.Cli.Teacher;

public sealed record TeacherActualMoreThanBasicHoursSourceRow(
    int OriginalRowNumber, IReadOnlyList<string> OriginalCells, string DataSource)
{
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public string? OriginalSourcePath { get; init; }
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public string? OriginalSourceSheet { get; init; }
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public string? OriginalSourceSha256 { get; init; }
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public int? OriginalSourceRowNumber { get; init; }
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<string>? OriginalSourceCells { get; init; }
}


public sealed record TeacherActualMoreThanBasicHoursTargetRow(
    int SerialNumber, string PeriodKey, string DataSource, string UniversityId,
    string UniversityKey, string IscedId, string DepartmentName, string Class,
    int Reason, int Count, string Active);

public sealed record TeacherActualMoreThanBasicHoursIssue(
    int SourceRow, string DataSource, string ColumnName, string RawValue,
    string Reason, IReadOnlyList<string> OriginalCells);

public static class TeacherActualMoreThanBasicHoursValidationError
{
    private const string Key = "TeacherActualMoreThanBasicHoursIssues";
    public static InvalidDataException Create(IReadOnlyList<TeacherActualMoreThanBasicHoursIssue> issues)
    {
        var ex = new InvalidDataException($"教20-1驗證失敗，共 {issues.Count} 個問題：" +
            string.Join("；", issues.Take(3).Select(x => $"原列 {x.SourceRow} {x.ColumnName}：{x.Reason}")));
        ex.Data[Key] = issues;
        return ex;
    }
    public static IReadOnlyList<TeacherActualMoreThanBasicHoursIssue>? Issues(Exception ex)
        => ex.Data[Key] as IReadOnlyList<TeacherActualMoreThanBasicHoursIssue>;
}

public sealed class TeacherActualMoreThanBasicHoursContractBoundary
{
    public const string TvedbSourceSha = "5376ca612cad4c5a2ae0aad86fccfc9c683303c152f2dfffbd4fb90d9e23b1ec";
    public const string MoeSourceSha = "5517c7a6696078f843f024e55e5b5916a2f24bc3b358ac73b2d509094d5b81e5";
    public const string TvedbConfigId = "teacher-actual-more-than-basic-hours-114-tvedb";
    public const string MoeConfigId = "teacher-actual-more-than-basic-hours-114-moe";
    public static readonly string[] TechHeaders = ["學年度", "學期", "設立別", "學校類別", "學校代碼", "學校名稱",
        "學系代碼", "學系名稱", "聘書職級", "因課程修讀學生人數較多", "因帶領學生校外實習或課程安排",
        "因帶領學生畢業專題或論文指導", "其他"];
    public static readonly string[] MoeHeaders = ["學年度", "學期", "學校代碼", "學校名稱", "學系代碼",
        "學系名稱", "聘書職級", "因課程修讀學生人數較多", "因帶領學生校外實習或課程安排",
        "因帶領學生畢業專題或論文指導", "其他"];
    public static bool IsCollectedRank(string value) => RankIds.ContainsKey(TeacherSourceText.NullToEmpty(value));

    private static readonly Dictionary<string, string> RankIds = new(StringComparer.Ordinal)
    {
        ["教授"] = "Prof", ["副教授"] = "Associate Prof",
        ["助理教授"] = "Assistant Prof", ["講師"] = "Lecturer"
    };

    public string VerifyPeriodReference(string year, string semester, string? resolvedKey)
    {
        var approved = (year, semester) switch
        {
            ("113", "2") => "00001F02B421",
            ("114", "1") => "00002090C5F2",
            _ => null
        };
        if (approved is null || resolvedKey != approved)
            throw new InvalidDataException("教20-1來源年期與核定期間鍵不一致。");
        return resolvedKey;
    }

    public bool VerifyNormalizedContract(string sourceSha, string configId,
        string sourceSheet, IReadOnlyList<string> headers, int firstSourceRow, int dataRowCount)
    {
        var approved = (sourceSha.Equals(TvedbSourceSha, StringComparison.OrdinalIgnoreCase)
            && configId == TvedbConfigId && sourceSheet == "教20-1"
            && headers.SequenceEqual(TechHeaders, StringComparer.Ordinal)
            && firstSourceRow == 8 && dataRowCount == 5456)
            || (sourceSha.Equals(MoeSourceSha, StringComparison.OrdinalIgnoreCase)
            && configId == MoeConfigId && sourceSheet == "工作表3"
            && headers.SequenceEqual(MoeHeaders, StringComparer.Ordinal)
            && firstSourceRow == 2 && dataRowCount == 20497);
        if (!approved) throw new InvalidDataException("教20-1核定來源、工作表、表頭或列範圍不符。");
        return true;
    }

    public bool VerifyArtifactContract(string manifestJson, string reportJson,
        string configSha, string outputSha, string reportSha,
        IReadOnlyList<int> originalRowNumbers)
    {
        using var manifestDoc = JsonDocument.Parse(manifestJson);
        using var reportDoc = JsonDocument.Parse(reportJson);
        var m = manifestDoc.RootElement;
        var report = reportDoc.RootElement;
        var id = Get(m, "configId");
        var tech = id == TvedbConfigId;
        var count = tech ? 5456 : 20497;
        var first = tech ? 8 : 2;
        var sha = tech ? TvedbSourceSha : MoeSourceSha;
        var sheet = tech ? "教20-1" : "工作表3";
        var map = m.GetProperty("sourceRowMapping");
        if (id is not (TvedbConfigId or MoeConfigId)
            || Get(m, "schema") != "ipweb.teacher.normalized-sheet.v1"
            || Get(m, "sourceSha256") != sha || Get(m, "sourceSheet") != sheet
            || Get(m, "configSha256") != configSha || Get(m, "outputSha256") != outputSha
            || Get(m, "validationReportSha256") != reportSha
            || m.GetProperty("dataRowCount").GetInt32() != count
            || Get(map, "kind") != "contiguous" || map.GetProperty("sourceStartRow").GetInt32() != first
            || map.GetProperty("outputStartRow").GetInt32() != 2
            || map.GetProperty("count").GetInt32() != count
            || !originalRowNumbers.SequenceEqual(Enumerable.Range(first, count))
            || Get(report, "schema") != "ipweb.teacher.normalization-validation.v1"
            || !report.GetProperty("success").GetBoolean()
            || report.GetProperty("checks").EnumerateArray().Any(x => !x.GetProperty("passed").GetBoolean()))
            throw new InvalidDataException("教20-1 manifest、雜湊、轉換報告或原列追溯不符。");
        return true;
    }

    public IReadOnlyList<TeacherActualMoreThanBasicHoursTargetRow> ShapeGroup(
        IReadOnlyList<TeacherActualMoreThanBasicHoursSourceRow> rows,
        string periodKey, string universityKey, bool currentSource = false)
    {
        if (rows.Count == 0) return [];
        var first = rows[0];
        var tech = first.DataSource == "TVEDB";
        var width = tech ? TechHeaders.Length : MoeHeaders.Length;
        var codeIndex = tech ? 4 : 2;
        var deptIndex = tech ? 7 : 5;
        var rankIndex = tech ? 8 : 6;
        var reasonStart = tech ? 9 : 7;
        var issues = new List<TeacherActualMoreThanBasicHoursIssue>();
        var totals = new long[4];
        string? groupKey = null;
        foreach (var row in rows)
        {
            IReadOnlyList<string> cells = row.OriginalCells.Select(TeacherSourceText.NullToEmpty).ToArray();
            TeacherActualMoreThanBasicHoursIssue Issue(string column, string raw, string reason)
                => new(row.OriginalRowNumber, row.DataSource, column, raw, reason, row.OriginalCells);
            if ((row.DataSource is not ("TVEDB" or "MOE") && !(currentSource && row.DataSource == "HEDB")) || row.DataSource != first.DataSource
                || cells.Count != width)
            {
                issues.Add(Issue("欄數", cells.Count.ToString(CultureInfo.InvariantCulture), "來源別或欄數不符"));
                continue;
            }
            var validPeriod = currentSource ? CurrentTeacherPeriod.IsValid(cells[0], cells[1]) : tech
                ? (cells[0], cells[1]) is ("113", "下") or ("114", "上")
                : (cells[0], cells[1]) is ("113", "2") or ("114", "1");
            if (!validPeriod) issues.Add(Issue("學年度", cells[0] + "/" + cells[1], "本批只接受 113 下／2 或 114 上／1"));
            if (string.IsNullOrEmpty(periodKey)) issues.Add(Issue("學年度", cells[0], "查無唯一有效期間鍵"));
            if (string.IsNullOrEmpty(universityKey)) issues.Add(Issue("學校代碼", cells[codeIndex], "查無唯一現行校鍵"));
            if (cells[codeIndex].Length != 4 || !cells[codeIndex].All(char.IsAsciiLetterOrDigit))
                issues.Add(Issue("學校代碼", cells[codeIndex], "學校代碼須為四碼英數"));
            if (string.IsNullOrWhiteSpace(cells[codeIndex + 1]))
                issues.Add(Issue("學校名稱", cells[codeIndex + 1], "校名不可空白"));
            if (string.IsNullOrWhiteSpace(cells[tech ? 6 : 4])) issues.Add(Issue("學系代碼", cells[tech ? 6 : 4], "系碼不可空白"));
            if (cells[tech ? 6 : 4].Length > 12)
                issues.Add(Issue("學系代碼", cells[tech ? 6 : 4], "系碼超出正式欄長"));
            if (string.IsNullOrWhiteSpace(cells[deptIndex])) issues.Add(Issue("學系名稱", cells[deptIndex], "系名不可空白"));
            if (cells[deptIndex].Trim().Length > 150) issues.Add(Issue("學系名稱", cells[deptIndex], "系名超出正式欄長"));
            var rank = cells[rankIndex];
            if (!RankIds.ContainsKey(rank)) continue;
            var key = string.Join("|", cells[0], cells[1], cells[codeIndex], cells[codeIndex + 1],
                cells[tech ? 6 : 4], cells[deptIndex].Trim(), rank);
            if (groupKey is not null && key != groupKey)
                issues.Add(Issue("學系名稱", cells[deptIndex], "來源群混入不同七欄鍵"));
            groupKey ??= key;
            for (var i = 0; i < 4; i++)
            {
                var raw = cells[reasonStart + i];
                if (tech)
                {
                    if (!int.TryParse(raw, NumberStyles.None, CultureInfo.InvariantCulture, out var value)
                        || value < 0)
                        issues.Add(Issue(TechHeaders[reasonStart + i], raw, "原因須為非負 SQL int 整數"));
                    else totals[i] += value;
                }
                else if (raw == "是") totals[i]++;
                else if (raw != "") issues.Add(Issue(MoeHeaders[reasonStart + i], raw, "個別原因只能是「是」或空白"));
            }
        }
        if (tech && rows.Count != 1)
            issues.Add(new(first.OriginalRowNumber, first.DataSource, "學系代碼", "",
                "技職預聚合來源群不可重複", first.OriginalCells));
        if (totals.Any(x => x > int.MaxValue))
            issues.Add(new(first.OriginalRowNumber, first.DataSource, "原因", "",
                "聚合原因超出 SQL int 範圍", first.OriginalCells));
        if (issues.Count > 0) throw TeacherActualMoreThanBasicHoursValidationError.Create(issues);
        var f = first.OriginalCells.Select(TeacherSourceText.NullToEmpty).ToArray();
        if (!RankIds.ContainsKey(f[rankIndex])) return [];
        return Enumerable.Range(1, 4).Select(reason => new TeacherActualMoreThanBasicHoursTargetRow(
            1, periodKey, first.DataSource, f[codeIndex], universityKey,
            f[tech ? 6 : 4], f[deptIndex].Trim(), RankIds[f[rankIndex]], reason,
            (int)totals[reason - 1], "N")).ToArray();
    }

    public string ClassifyExistingGroup(
        IReadOnlyList<TeacherActualMoreThanBasicHoursTargetRow> incoming,
        IReadOnlyList<TeacherActualMoreThanBasicHoursTargetRow> existing)
    {
        if (!Complete(incoming)) return "rejected";
        if (existing.Count == 0) return "inserted";
        if (!Complete(existing)) return "rejected";
        var old = existing.ToDictionary(x => x.Reason);
        return incoming.All(x => old.TryGetValue(x.Reason, out var y)
            && SameBusinessKey(x, y, oldKey: false) && x.Count == y.Count)
            ? "ignored" : "rejected";
    }

    public string ClassifyOldKeyGroup(string universityId,
        IReadOnlyList<TeacherActualMoreThanBasicHoursTargetRow> incoming,
        IReadOnlyList<TeacherActualMoreThanBasicHoursTargetRow> oldKey,
        IReadOnlyList<TeacherActualMoreThanBasicHoursTargetRow> currentKey)
    {
        if (oldKey.Count == 0) return ClassifyExistingGroup(incoming, currentKey);
        if (currentKey.Count > 0 || !Complete(incoming) || !Complete(oldKey)
            || incoming.Any(x => x.UniversityId != universityId)
            || oldKey.Select(x => x.UniversityKey).Distinct(StringComparer.Ordinal).Count() != 1)
            return "rejected";
        var old = oldKey.ToDictionary(x => x.Reason);
        return incoming.All(x => old.TryGetValue(x.Reason, out var y)
            && SameBusinessKey(x, y, oldKey: true) && x.Count == y.Count)
            ? "ignored_legacy_key" : "rejected";
    }

    public string ProjectIssuesCsv(IReadOnlyList<TeacherActualMoreThanBasicHoursIssue> issues)
    {
        var output = new StringBuilder("source_row,data_source,original_cells_json,column_name,raw_value,reason\n");
        foreach (var issue in issues.OrderBy(x => x.SourceRow).ThenBy(x => x.ColumnName, StringComparer.Ordinal))
        {
            var fields = new[] { issue.SourceRow.ToString(CultureInfo.InvariantCulture), issue.DataSource,
                JsonSerializer.Serialize(issue.OriginalCells,
                    new JsonSerializerOptions { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping }),
                issue.ColumnName, issue.RawValue, issue.Reason };
            output.AppendLine(string.Join(',', fields.Select((value, i) => Csv(value, i != 2))));
        }
        return output.ToString();
    }

    private static bool Complete(IReadOnlyList<TeacherActualMoreThanBasicHoursTargetRow> rows)
        => rows.Count == 4 && rows.Select(x => x.Reason).Order().SequenceEqual([1, 2, 3, 4]);

    private static bool SameBusinessKey(TeacherActualMoreThanBasicHoursTargetRow a,
        TeacherActualMoreThanBasicHoursTargetRow b, bool oldKey)
        => a.SerialNumber == b.SerialNumber && a.PeriodKey == b.PeriodKey
            && a.DataSource == b.DataSource && (oldKey || a.UniversityKey == b.UniversityKey)
            && a.IscedId == b.IscedId && a.DepartmentName == b.DepartmentName
            && a.Class == b.Class && a.Reason == b.Reason;

    private static string Csv(string value, bool display)
    {
        if (display && value.TrimStart(' ', '\t', '\r', '\n') is { Length: > 0 } trimmed
            && trimmed[0] is '=' or '+' or '-' or '@') value = "'" + value;
        return value.IndexOfAny([',', '"', '\r', '\n']) >= 0
            ? '"' + value.Replace("\"", "\"\"", StringComparison.Ordinal) + '"' : value;
    }

    private static string Get(JsonElement e, string name) => e.GetProperty(name).GetString() ?? "";
}
