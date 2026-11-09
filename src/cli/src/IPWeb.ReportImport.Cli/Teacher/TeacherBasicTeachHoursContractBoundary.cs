using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace IPWeb.ReportImport.Cli.Teacher;

public sealed record TeacherBasicTeachHoursSourceRow(int OriginalRowNumber,
    IReadOnlyList<string> OriginalCells, string DataSource);

public sealed record TeacherBasicTeachHoursTargetRow(int SerialNumber, string PeriodKey,
    string DataSource, string UniversityId, string UniversityKey, string Class,
    decimal Hours, string Active);

public sealed record TeacherBasicTeachHoursIssue(int SourceRow, string DataSource,
    string UniversityId, string ColumnName, string RawValue, string Reason,
    string ConflictKey, string ExistingValue, IReadOnlyList<string> OriginalCells);

public static class TeacherBasicTeachHoursValidationError
{
    private const string Key = "TeacherBasicTeachHoursIssues";

    public static InvalidDataException Create(IReadOnlyList<TeacherBasicTeachHoursIssue> issues)
    {
        var ex = new InvalidDataException($"教19驗證失敗，共 {issues.Count} 個問題：" +
            string.Join("；", issues.Take(3).Select(x => $"原列 {x.SourceRow} {x.ColumnName}：{x.Reason}")));
        ex.Data[Key] = issues;
        return ex;
    }

    public static IReadOnlyList<TeacherBasicTeachHoursIssue>? Issues(Exception ex)
        => ex.Data[Key] as IReadOnlyList<TeacherBasicTeachHoursIssue>;
}

public sealed class TeacherBasicTeachHoursContractBoundary
{
    public const string TvedbSourceSha = "5376ca612cad4c5a2ae0aad86fccfc9c683303c152f2dfffbd4fb90d9e23b1ec";
    public const string MoeSourceSha = "f576f80fad35e4fad230f3ac283d4db82276486315d582807df0307b3fe80539";
    public const string TvedbConfigId = "teacher-basic-teach-hours-114-tvedb";
    public const string MoeConfigId = "teacher-basic-teach-hours-114-moe";
    public static readonly string[] TvedbHeaders = ["學年度", "學期", "設立別", "學校類別",
        "學校代碼", "學校名稱", "教授", "副教授", "助理教授", "講師"];
    public static readonly string[] MoeHeaders = ["學年度", "學期", "學校代碼", "學校名稱",
        "教授", "副教授", "助理教授", "講師"];
    public static readonly string[] Classes = ["Prof", "Associate Prof", "Assistant Prof", "Lecturer"];
    private static readonly Regex HourPattern = new(@"^\d{1,8}(?:\.\d{1,2})?$", RegexOptions.CultureInvariant);

    public bool VerifyNormalizedContract(string sourceSha, string configId,
        string sourceSheet, IReadOnlyList<string> headers, int firstSourceRow, int dataRowCount)
    {
        var tvedb = sourceSha.Equals(TvedbSourceSha, StringComparison.OrdinalIgnoreCase)
            && configId == TvedbConfigId && sourceSheet == "教19"
            && headers.SequenceEqual(TvedbHeaders, StringComparer.Ordinal)
            && firstSourceRow == 6 && dataRowCount == 147;
        var moe = sourceSha.Equals(MoeSourceSha, StringComparison.OrdinalIgnoreCase)
            && configId == MoeConfigId && sourceSheet == "工作表2"
            && headers.SequenceEqual(MoeHeaders, StringComparer.Ordinal)
            && firstSourceRow == 2 && dataRowCount == 149;
        if (!tvedb && !moe)
            throw new InvalidDataException("教19核定來源、工作表、表頭或列範圍不符。");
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
        var tvedb = id == TvedbConfigId;
        var count = tvedb ? 147 : 149;
        var start = tvedb ? 6 : 2;
        var sha = tvedb ? TvedbSourceSha : MoeSourceSha;
        var sheet = tvedb ? "教19" : "工作表2";
        var map = m.GetProperty("sourceRowMapping");
        if (id is not (TvedbConfigId or MoeConfigId)
            || Get(m, "schema") != "ipweb.teacher.normalized-sheet.v1"
            || Get(m, "sourceSha256") != sha || Get(m, "sourceSheet") != sheet
            || Get(m, "configSha256") != configSha || Get(m, "outputSha256") != outputSha
            || Get(m, "validationReportSha256") != reportSha
            || m.GetProperty("dataRowCount").GetInt32() != count
            || Get(map, "kind") != "contiguous" || map.GetProperty("sourceStartRow").GetInt32() != start
            || map.GetProperty("outputStartRow").GetInt32() != 2
            || map.GetProperty("count").GetInt32() != count
            || !originalRowNumbers.SequenceEqual(Enumerable.Range(start, count))
            || Get(report, "schema") != "ipweb.teacher.normalization-validation.v1"
            || !report.GetProperty("success").GetBoolean()
            || report.GetProperty("checks").EnumerateArray().Any(x => !x.GetProperty("passed").GetBoolean()))
            throw new InvalidDataException("教19 manifest、雜湊、轉換報告或原列追溯不符。");
        return true;
    }

    public IReadOnlyList<TeacherBasicTeachHoursTargetRow> Shape(
        TeacherBasicTeachHoursSourceRow source, string periodKey, string universityKey, bool currentSource = false)
    {
        var tvedb = source.DataSource == "TVEDB";
        var headers = tvedb ? TvedbHeaders : MoeHeaders;
        var codeIndex = tvedb ? 4 : 2;
        var hourStart = tvedb ? 6 : 4;
        var cells = source.OriginalCells;
        var code = cells.Count > codeIndex ? cells[codeIndex] : "";
        var issues = new List<TeacherBasicTeachHoursIssue>();
        TeacherBasicTeachHoursIssue Issue(string column, string raw, string reason) =>
            new(source.OriginalRowNumber, source.DataSource, code, column, raw, reason,
                "", "", cells);
        if ((source.DataSource is not ("TVEDB" or "MOE") && !(currentSource && source.DataSource == "HEDB")) || cells.Count != headers.Length)
        {
            issues.Add(Issue("欄數", cells.Count.ToString(CultureInfo.InvariantCulture), "來源別或欄數不符"));
            throw TeacherBasicTeachHoursValidationError.Create(issues);
        }
        var validPeriod = currentSource ? CurrentTeacherPeriod.IsValid(cells[0], cells[1]) : tvedb
            ? (cells[0], cells[1]) is ("113", "下") or ("114", "上")
            : (cells[0], cells[1]) is ("113", "2") or ("114", "1");
        if (!validPeriod) issues.Add(Issue("學年度", cells[0] + "/" + cells[1], "本批只接受 113 下／2 或 114 上／1"));
        if (code.Length != 4 || code.Any(ch => !char.IsAsciiLetterOrDigit(ch)))
            issues.Add(Issue("學校代碼", code, "學校代碼須為四碼英數"));
        if (periodKey.Length != 12) issues.Add(Issue("學年度", cells[0] + "/" + cells[1], "查無唯一有效期間鍵"));
        if (universityKey.Length != 12) issues.Add(Issue("學校代碼", code, "查無唯一現行校鍵"));
        var hours = new decimal[4];
        for (var i = 0; i < 4; i++)
        {
            var raw = cells[hourStart + i];
            if (!HourPattern.IsMatch(raw) || !decimal.TryParse(raw, NumberStyles.AllowDecimalPoint,
                    CultureInfo.InvariantCulture, out hours[i]) || hours[i] > 99999999.99m)
                issues.Add(Issue(headers[hourStart + i], raw, "時數須為非負 decimal(10,2)，不可空白、補值或捨入"));
        }
        if (issues.Count > 0) throw TeacherBasicTeachHoursValidationError.Create(issues);
        return Classes.Select((rank, i) => new TeacherBasicTeachHoursTargetRow(1,
            periodKey, source.DataSource, code, universityKey, rank, hours[i], "N")).ToArray();
    }

    public IReadOnlyList<TeacherBasicTeachHoursTargetRow> ReconcileSources(
        IReadOnlyList<TeacherBasicTeachHoursSourceRow> sources,
        IReadOnlyDictionary<string, string> periodKeys,
        IReadOnlyDictionary<string, string> universityKeys)
    {
        var targets = new List<TeacherBasicTeachHoursTargetRow>(sources.Count * 4);
        var issues = new List<TeacherBasicTeachHoursIssue>();
        var seen = new Dictionary<string, int>(StringComparer.Ordinal);
        foreach (var source in sources)
        {
            var tvedb = source.DataSource == "TVEDB";
            var cells = source.OriginalCells;
            var codeIndex = tvedb ? 4 : 2;
            var code = cells.Count > codeIndex ? cells[codeIndex] : "";
            var year = cells.Count > 0 ? cells[0] : "";
            var semester = cells.Count > 1 ? cells[1] : "";
            var normalizedSemester = semester == "下" ? "2" : semester == "上" ? "1" : semester;
            var businessKey = string.Join("|", source.DataSource, year, normalizedSemester, code);
            if (seen.TryGetValue(businessKey, out var first))
                issues.Add(new(source.OriginalRowNumber, source.DataSource, code, "學校代碼", code,
                    $"來源期間校碼重複，首次原列 {first}", businessKey, "", cells));
            else seen.Add(businessKey, source.OriginalRowNumber);
            var period = periodKeys.GetValueOrDefault(year + ":" + normalizedSemester);
            var university = universityKeys.GetValueOrDefault(code);
            try
            {
                var shaped = Shape(source, period ?? "", university ?? "");
                targets.AddRange(shaped);
            }
            catch (InvalidDataException ex) when (TeacherBasicTeachHoursValidationError.Issues(ex) is not null)
            { issues.AddRange(TeacherBasicTeachHoursValidationError.Issues(ex)!); }
        }
        if (issues.Count > 0) throw TeacherBasicTeachHoursValidationError.Create(issues);
        return targets;
    }

    public string ClassifyExisting(TeacherBasicTeachHoursTargetRow incoming,
        TeacherBasicTeachHoursTargetRow? existing)
    {
        if (existing is null) return "inserted";
        if (incoming.SerialNumber != existing.SerialNumber || incoming.PeriodKey != existing.PeriodKey
            || incoming.DataSource != existing.DataSource || incoming.UniversityKey != existing.UniversityKey
            || incoming.Class != existing.Class)
            return "rejected";
        return incoming.Hours == existing.Hours ? "ignored" : "rejected";
    }

    public string ClassifyCurrentKeyGroup(
        IReadOnlyList<TeacherBasicTeachHoursTargetRow> incoming,
        IReadOnlyList<TeacherBasicTeachHoursTargetRow> existing)
    {
        if (incoming.Count != 4 || incoming.Select(x => x.Class).Distinct(StringComparer.Ordinal).Count() != 4)
            return "rejected";
        if (existing.Count == 0) return "inserted";
        if (existing.Count != 4 || existing.Select(x => x.Class).Distinct(StringComparer.Ordinal).Count() != 4)
            return "rejected";
        var byClass = existing.ToDictionary(x => x.Class, StringComparer.Ordinal);
        return incoming.All(x => byClass.TryGetValue(x.Class, out var old)
            && ClassifyExisting(x, old) == "ignored") ? "ignored" : "rejected";
    }

    public string ClassifyOldKeyGroup(string universityId,
        IReadOnlyList<TeacherBasicTeachHoursTargetRow> incoming,
        IReadOnlyList<TeacherBasicTeachHoursTargetRow> oldKeyRows,
        IReadOnlyList<TeacherBasicTeachHoursTargetRow> currentKeyRows)
    {
        if (oldKeyRows.Count == 0) return ClassifyCurrentKeyGroup(incoming, currentKeyRows);
        if (currentKeyRows.Count != 0 || incoming.Count != 4 || oldKeyRows.Count != 4
            || oldKeyRows.Select(x => x.UniversityKey).Distinct(StringComparer.Ordinal).Count() != 1
            || incoming.Select(x => x.UniversityId).Distinct(StringComparer.Ordinal).SingleOrDefault() != universityId)
            return "rejected";
        var byClass = oldKeyRows.GroupBy(x => x.Class).ToDictionary(x => x.Key, x => x.ToArray());
        return incoming.All(x => byClass.TryGetValue(x.Class, out var old)
            && old.Length == 1 && old[0].Hours == x.Hours
            && old[0].SerialNumber == x.SerialNumber && old[0].PeriodKey == x.PeriodKey
            && old[0].DataSource == x.DataSource) ? "ignored_legacy_key" : "rejected";
    }

    public string ProjectIssuesCsv(IReadOnlyList<TeacherBasicTeachHoursIssue> issues)
    {
        var sb = new StringBuilder("source_row,data_source,university_id,original_cells_json,column_name,raw_value,reason,conflict_key,existing_value\n");
        foreach (var issue in issues.OrderBy(x => x.SourceRow).ThenBy(x => x.ColumnName, StringComparer.Ordinal))
        {
            var fields = new[] { issue.SourceRow > 0 ? issue.SourceRow.ToString(CultureInfo.InvariantCulture) : "",
                issue.DataSource, issue.UniversityId, JsonSerializer.Serialize(issue.OriginalCells),
                issue.ColumnName, issue.RawValue, issue.Reason, issue.ConflictKey, issue.ExistingValue };
            sb.AppendLine(string.Join(",", fields.Select((field, index) => Csv(field, index != 3))));
        }
        return sb.ToString();
    }

    private static string Csv(string value, bool displayField)
    {
        if (displayField && value.TrimStart(' ', '\t', '\r', '\n') is { Length: > 0 } display
            && display[0] is '=' or '+' or '-' or '@') value = "'" + value;
        return value.IndexOfAny([',', '"', '\r', '\n']) >= 0
            ? '"' + value.Replace("\"", "\"\"", StringComparison.Ordinal) + '"' : value;
    }
    private static string Get(JsonElement e, string name) => e.GetProperty(name).GetString() ?? "";
}
