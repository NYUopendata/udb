using System.Globalization;
using System.Text;
using System.Text.Json;

namespace IPWeb.AccountingImport.Cli.Teacher;

public sealed record TeacherPartTimeRecruitmentSourceRow(int OriginalRowNumber,
    IReadOnlyList<string> OriginalCells);

public sealed record TeacherPartTimeRecruitmentTargetRow(int SerialNumber, int Year,
    string DataSource, string UniversityId, string UniversityKey, string Situation, string MajorJob,
    int Count, string Active);

public sealed record TeacherPartTimeRecruitmentIssue(int SourceRow, string UniversityId,
    string ColumnName, string RawValue, string Reason);

public static class TeacherPartTimeRecruitmentValidationError
{
    private const string Key = "TeacherPartTimeRecruitmentIssues";

    public static InvalidDataException Create(IReadOnlyList<TeacherPartTimeRecruitmentIssue> issues)
    {
        var ex = new InvalidDataException($"教15來源驗證失敗，共 {issues.Count} 個問題：" +
            string.Join("；", issues.Take(3).Select(x => $"原列 {x.SourceRow} {x.ColumnName}：{x.Reason}")));
        ex.Data[Key] = issues;
        return ex;
    }

    public static IReadOnlyList<TeacherPartTimeRecruitmentIssue>? Issues(Exception ex)
        => ex.Data[Key] as IReadOnlyList<TeacherPartTimeRecruitmentIssue>;
}

public sealed class TeacherPartTimeRecruitmentContractBoundary
{
    public const string ApprovedSourceSha =
        "494c45288f94d18e919ddc801a873b5cb84a4be489531276b4ede23b65a5603c";
    public const string ConfigId = "teacher-part-time-recruitment-114-moe";
    public static readonly string[] Headers =
    [
        "學年度", "設立別", "學校類別", "學校代碼", "學校名稱",
        "具本職不予再聘人數", "未具本職不予再聘人數",
        "具本職再聘人數", "未具本職再聘人數",
        "具本職新聘人數", "未具本職新聘人數"
    ];

    public bool VerifyNormalizedContract(string sourceSha256, string configId,
        string sourceSheet, IReadOnlyList<string> headers, int firstRow, int rowCount)
    {
        if (!sourceSha256.Equals(ApprovedSourceSha, StringComparison.OrdinalIgnoreCase)
            || configId != ConfigId || sourceSheet != "工作表1" || firstRow != 2
            || rowCount != 147 || !headers.SequenceEqual(Headers, StringComparer.Ordinal))
            throw new InvalidDataException("教15核定來源、工作表、表頭或列範圍不符。");
        return true;
    }

    public bool VerifyArtifactContract(string manifestJson, string validationReportJson,
        string configSha256, string outputSha256, string reportSha256,
        IReadOnlyList<int> actualSourceRowNumbers)
    {
        using var manifestDoc = JsonDocument.Parse(manifestJson);
        using var reportDoc = JsonDocument.Parse(validationReportJson);
        var m = manifestDoc.RootElement;
        var report = reportDoc.RootElement;
        var map = m.GetProperty("sourceRowMapping");
        if (Get(m, "schema") != "ipweb.teacher.normalized-sheet.v1"
            || Get(m, "configId") != ConfigId
            || Get(m, "sourceSha256") != ApprovedSourceSha
            || Get(m, "sourceSheet") != "工作表1"
            || Get(m, "configSha256") != configSha256
            || Get(m, "outputSha256") != outputSha256
            || Get(m, "validationReportSha256") != reportSha256
            || m.GetProperty("dataRowCount").GetInt32() != 147
            || Get(map, "kind") != "contiguous"
            || map.GetProperty("sourceStartRow").GetInt32() != 2
            || map.GetProperty("outputStartRow").GetInt32() != 2
            || map.GetProperty("count").GetInt32() != 147
            || !actualSourceRowNumbers.SequenceEqual(Enumerable.Range(2, 147))
            || !report.GetProperty("success").GetBoolean()
            || report.GetProperty("checks").EnumerateArray().Any(x => !x.GetProperty("passed").GetBoolean()))
            throw new InvalidDataException("教15 manifest、雜湊、報告或原列映射不符。");
        return true;
    }

    public IReadOnlyList<TeacherPartTimeRecruitmentTargetRow> Shape(
        TeacherPartTimeRecruitmentSourceRow row, string universityKey)
    {
        var issues = new List<TeacherPartTimeRecruitmentIssue>();
        var cells = row.OriginalCells;
        string school = cells.Count > 3 ? cells[3] : "";
        if (cells.Count != 11)
        {
            issues.Add(new(row.OriginalRowNumber, school, "欄數", cells.Count.ToString(CultureInfo.InvariantCulture),
                "須為 11 欄"));
            throw TeacherPartTimeRecruitmentValidationError.Create(issues);
        }
        if (cells[0] != "114") issues.Add(new(row.OriginalRowNumber, school, Headers[0], cells[0], "學年度須為 114"));
        if (school.Length != 4 || school.Any(ch => !char.IsAsciiLetterOrDigit(ch)))
            issues.Add(new(row.OriginalRowNumber, school, Headers[3], school, "學校代碼須為四碼英數"));
        if (universityKey.Length != 12)
            issues.Add(new(row.OriginalRowNumber, school, Headers[3], school, "查無唯一現行校鍵"));
        var counts = new int[6];
        for (var i = 5; i < 11; i++)
        {
            if (!int.TryParse(cells[i], NumberStyles.None, CultureInfo.InvariantCulture, out var count)
                || count < 0)
                issues.Add(new(row.OriginalRowNumber, school, Headers[i], cells[i], "須為 SQL int 範圍的非負整數"));
            else counts[i - 5] = count;
        }
        if (issues.Count > 0) throw TeacherPartTimeRecruitmentValidationError.Create(issues);
        string[] situations = ["fired", "fired", "rehired", "rehired", "new", "new"];
        string[] majorJobs = ["Y", "N", "Y", "N", "Y", "N"];
        return Enumerable.Range(0, 6).Select(i => new TeacherPartTimeRecruitmentTargetRow(
            1, 114, "MOE", school, universityKey, situations[i], majorJobs[i], counts[i], "N")).ToArray();
    }

    public IReadOnlyList<TeacherPartTimeRecruitmentTargetRow> ReconcileSources(
        IReadOnlyList<TeacherPartTimeRecruitmentSourceRow> rows,
        IReadOnlyDictionary<string, string> universityKeys)
    {
        var targets = new List<TeacherPartTimeRecruitmentTargetRow>(rows.Count * 6);
        var issues = new List<TeacherPartTimeRecruitmentIssue>();
        var firstBySchool = new Dictionary<string, int>(StringComparer.Ordinal);
        foreach (var row in rows)
        {
            var school = row.OriginalCells.Count > 3 ? row.OriginalCells[3] : "";
            if (firstBySchool.TryGetValue(school, out var first))
                issues.Add(new(row.OriginalRowNumber, school, Headers[3], school,
                    $"來源業務鍵重複，首次出現於原列 {first}"));
            else firstBySchool.Add(school, row.OriginalRowNumber);
            if (!universityKeys.TryGetValue(school, out var key))
            {
                issues.Add(new(row.OriginalRowNumber, school, Headers[3], school, "查無唯一現行校鍵"));
                continue;
            }
            try { targets.AddRange(Shape(row, key)); }
            catch (InvalidDataException ex) when (TeacherPartTimeRecruitmentValidationError.Issues(ex) is not null)
            {
                issues.AddRange(TeacherPartTimeRecruitmentValidationError.Issues(ex)!);
            }
        }
        if (issues.Count > 0) throw TeacherPartTimeRecruitmentValidationError.Create(issues);
        return targets;
    }

    public string ClassifyExisting(TeacherPartTimeRecruitmentTargetRow incoming,
        TeacherPartTimeRecruitmentTargetRow existing)
    {
        if (incoming.SerialNumber != existing.SerialNumber || incoming.Year != existing.Year
            || incoming.DataSource != existing.DataSource || incoming.UniversityKey != existing.UniversityKey
            || incoming.Situation != existing.Situation || incoming.MajorJob != existing.MajorJob)
            throw new InvalidDataException("教15既存業務鍵不一致。");
        return incoming.Count == existing.Count ? "ignored" : "rejected";
    }

    public bool EnsureNoOldKeyConflict(string universityId, string currentKey,
        IReadOnlyDictionary<string, int> oldKeyCounts)
    {
        if (oldKeyCounts.Count == 0) return true;
        var detail = string.Join("、", oldKeyCounts.OrderBy(x => x.Key, StringComparer.Ordinal)
            .Select(x => $"舊鍵 {x.Key} 既存 {x.Value} 筆"));
        throw new InvalidDataException($"教15校碼 {universityId} 現行鍵 {currentKey} 與 {detail} 衝突，整批拒絕。");
    }

    public string ProjectIssuesCsv(IReadOnlyList<TeacherPartTimeRecruitmentIssue> issues)
    {
        var builder = new StringBuilder("source_row,university_id,column_name,raw_value,reason\n");
        foreach (var issue in issues.OrderBy(x => x.SourceRow)
                     .ThenBy(x => Array.IndexOf(Headers, x.ColumnName))
                     .ThenBy(x => x.Reason, StringComparer.Ordinal))
        {
            builder.Append(issue.SourceRow.ToString(CultureInfo.InvariantCulture));
            builder.Append(',').Append(Csv(issue.UniversityId));
            builder.Append(',').Append(Csv(issue.ColumnName));
            builder.Append(',').Append(Csv(issue.RawValue));
            builder.Append(',').Append(Csv(issue.Reason)).Append('\n');
        }
        return builder.ToString();
    }

    private static string Get(JsonElement element, string name)
        => element.GetProperty(name).GetString() ?? "";

    private static string Csv(string value)
        => value.IndexOfAny([',', '"', '\r', '\n']) >= 0
            ? '"' + value.Replace("\"", "\"\"", StringComparison.Ordinal) + '"'
            : value;
}
