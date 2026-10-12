using System.Globalization;
using System.Text;
using System.Text.Json;

namespace IPWeb.AccountingImport.Cli.Teacher;

public sealed record TeacherPartTimeNotRehireSourceRow(int OriginalRowNumber,
    IReadOnlyList<string> OriginalCells);

public sealed record TeacherPartTimeNotRehireTargetRow(int SerialNumber, int Year,
    string DataSource, string UniversityId, string UniversityKey, string Reason,
    int Count, string Active);

public sealed record TeacherPartTimeNotRehireIssue(int SourceRow, string UniversityId,
    string ColumnName, string RawValue, string Reason);

public static class TeacherPartTimeNotRehireValidationError
{
    private const string Key = "TeacherPartTimeNotRehireIssues";

    public static InvalidDataException Create(IReadOnlyList<TeacherPartTimeNotRehireIssue> issues)
    {
        var ex = new InvalidDataException($"教16來源驗證失敗，共 {issues.Count} 個問題：" +
            string.Join("；", issues.Take(3).Select(x => $"原列 {x.SourceRow} {x.ColumnName}：{x.Reason}")));
        ex.Data[Key] = issues;
        return ex;
    }

    public static IReadOnlyList<TeacherPartTimeNotRehireIssue>? Issues(Exception ex)
        => ex.Data[Key] as IReadOnlyList<TeacherPartTimeNotRehireIssue>;
}

public sealed class TeacherPartTimeNotRehireReasonsContractBoundary
{
    public const string ApprovedSourceSha =
        "b7ff9ca17cad678b7268f5c42666fe54524cad7a7972960cfc9a536ae05cf8b9";
    public const string ConfigId = "teacher-part-time-not-rehire-reasons-114-moe";
    public static readonly string[] Headers =
    [
        "學年度", "設立別", "學校類別", "學校代碼", "學校名稱", "總計",
        "僅規劃單一學期開課", "課程調整無開課需求", "兼任教師專業與課程不符",
        "原開設課程改由專任教師授課", "原開設課程改由其他兼任教師授課",
        "轉任校內專任教師", "轉任校內其他職務", "無繼續任教意願",
        "教學滿意度不佳", "因學生選課人數未達開課標準",
        "轉任其他學校(機關或組織)專任職務", "兼任教師本職機關未同意授課",
        "未能配合課程安排時間", "兼任教師個人健康因素",
        "兼任教師個人生涯規劃", "經學校聘任程序審議後，未通過聘任",
        "死亡", "其他因素"
    ];

    public bool VerifyNormalizedContract(string sourceSha256, string configId,
        string sourceSheet, IReadOnlyList<string> headers, int firstRow, int rowCount)
    {
        if (!sourceSha256.Equals(ApprovedSourceSha, StringComparison.OrdinalIgnoreCase)
            || configId != ConfigId || sourceSheet != "工作表1" || firstRow != 2
            || rowCount != 147 || !headers.SequenceEqual(Headers, StringComparer.Ordinal))
            throw new InvalidDataException("教16核定來源、工作表、表頭或列範圍不符。");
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
            throw new InvalidDataException("教16 manifest、雜湊、報告或原列映射不符。");
        return true;
    }

    public IReadOnlyList<TeacherPartTimeNotRehireTargetRow> Shape(
        TeacherPartTimeNotRehireSourceRow row, string universityKey)
    {
        var issues = new List<TeacherPartTimeNotRehireIssue>();
        var cells = row.OriginalCells;
        string school = cells.Count > 3 ? cells[3] : "";
        if (cells.Count != 24)
        {
            issues.Add(new(row.OriginalRowNumber, school, "欄數", cells.Count.ToString(CultureInfo.InvariantCulture),
                "須為 24 欄"));
            throw TeacherPartTimeNotRehireValidationError.Create(issues);
        }
        if (cells[0] != "114") issues.Add(new(row.OriginalRowNumber, school, Headers[0], cells[0], "學年度須為 114"));
        if (school.Length != 4 || school.Any(ch => !char.IsAsciiLetterOrDigit(ch)))
            issues.Add(new(row.OriginalRowNumber, school, Headers[3], school, "學校代碼須為四碼英數"));
        if (universityKey.Length != 12)
            issues.Add(new(row.OriginalRowNumber, school, Headers[3], school, "查無唯一現行校鍵"));
        var counts = new int[19];
        for (var i = 5; i < 24; i++)
        {
            if (!int.TryParse(cells[i], NumberStyles.None, CultureInfo.InvariantCulture, out var count)
                || count < 0)
                issues.Add(new(row.OriginalRowNumber, school, Headers[i], cells[i], "須為 SQL int 範圍的非負整數"));
            else counts[i - 5] = count;
        }
        if (issues.Count == 0 && counts[0] != counts.Skip(1).Sum(x => (long)x))
            issues.Add(new(row.OriginalRowNumber, school, Headers[5], cells[5], "總計不等於 18 個理由之和"));
        if (issues.Count > 0) throw TeacherPartTimeNotRehireValidationError.Create(issues);
        return Enumerable.Range(1, 18).Select(reason => new TeacherPartTimeNotRehireTargetRow(
            1, 114, "MOE", school, universityKey,
            reason.ToString(CultureInfo.InvariantCulture), counts[reason], "N")).ToArray();
    }

    public IReadOnlyList<TeacherPartTimeNotRehireTargetRow> ReconcileSources(
        IReadOnlyList<TeacherPartTimeNotRehireSourceRow> rows,
        IReadOnlyDictionary<string, string> universityKeys)
    {
        var targets = new List<TeacherPartTimeNotRehireTargetRow>(rows.Count * 18);
        var issues = new List<TeacherPartTimeNotRehireIssue>();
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
            catch (InvalidDataException ex) when (TeacherPartTimeNotRehireValidationError.Issues(ex) is not null)
            {
                issues.AddRange(TeacherPartTimeNotRehireValidationError.Issues(ex)!);
            }
        }
        if (issues.Count > 0) throw TeacherPartTimeNotRehireValidationError.Create(issues);
        return targets;
    }

    public string ClassifyExisting(TeacherPartTimeNotRehireTargetRow incoming,
        TeacherPartTimeNotRehireTargetRow existing)
    {
        if (incoming.SerialNumber != existing.SerialNumber || incoming.Year != existing.Year
            || incoming.DataSource != existing.DataSource || incoming.UniversityKey != existing.UniversityKey
            || incoming.Reason != existing.Reason)
            throw new InvalidDataException("教16既存業務鍵不一致。");
        return incoming.Count == existing.Count ? "ignored" : "rejected";
    }

    public bool EnsureNoOldKeyConflict(string universityId, string currentKey,
        IReadOnlyDictionary<string, int> oldKeyCounts)
    {
        if (oldKeyCounts.Count == 0) return true;
        var detail = string.Join("、", oldKeyCounts.OrderBy(x => x.Key, StringComparer.Ordinal)
            .Select(x => $"舊鍵 {x.Key} 既存 {x.Value} 筆"));
        throw new InvalidDataException($"教16校碼 {universityId} 現行鍵 {currentKey} 與 {detail} 衝突，整批拒絕。");
    }

    public string ProjectIssuesCsv(IReadOnlyList<TeacherPartTimeNotRehireIssue> issues)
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
