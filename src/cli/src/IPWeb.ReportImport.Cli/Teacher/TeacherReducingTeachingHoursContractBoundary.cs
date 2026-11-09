using System.Globalization;
using System.Text.Json;

namespace IPWeb.ReportImport.Cli.Teacher;

public sealed record TeacherReducingTeachingHoursSourceRow(int OriginalRowNumber,
    string DataSource, IReadOnlyList<string> OriginalCells,
    IReadOnlyList<string>? FlatCells = null)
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

public sealed record TeacherReducingTeachingHoursTargetRow(int SerialNumber, string PeriodKey,
    string DataSource, string UniversityId, string UniversityKey, string IscedId,
    string DepartmentName, string Class, int Reasons, decimal Hours, string Active);
public sealed record TeacherReducingTeachingHoursIssue(int SourceRow, string DataSource,
    string UniversityId, string ColumnName, string RawValue, string Reason,
    IReadOnlyList<string> OriginalCells, string ConflictKey = "", string ExistingValue = "");

public static class TeacherReducingTeachingHoursValidationError
{
    private const string Key = "Teacher21Issues";
    public static InvalidDataException Create(IReadOnlyList<TeacherReducingTeachingHoursIssue> issues)
    {
        var ex = new InvalidDataException("教21-1 驗證失敗：" + string.Join("；",
            issues.Take(3).Select(x => $"原列 {x.SourceRow} {x.ColumnName} {x.Reason}")));
        ex.Data[Key] = issues;
        return ex;
    }
    public static IReadOnlyList<TeacherReducingTeachingHoursIssue>? Issues(Exception ex)
        => ex.Data[Key] as IReadOnlyList<TeacherReducingTeachingHoursIssue>;
}

public sealed class TeacherReducingTeachingHoursContractBoundary
{
    public const string TvedbSha = "5376ca612cad4c5a2ae0aad86fccfc9c683303c152f2dfffbd4fb90d9e23b1ec";
    public const string MoeSha = "fe51bae69b850832f1e7c19c1825c530aba3d5e56b7da3fb6b32473f7b380fd4";
    public const string TvedbId = "teacher-reducing-teaching-hours-114-tvedb";
    public const string MoeId = "teacher-reducing-teaching-hours-114-moe";
    public static readonly string[] Headers = ["學年度", "學期", "學校代碼", "學校名稱",
        "學系代碼", "學系名稱", "聘書職級", "兼任行政職或執行專案計畫", "論文指導教授",
        "教學、研究、服務績效卓著者", "新進或擔任客、講座", "課程安排因素",
        "申請休假、進修或研究等", "借調或合聘教師", "其他"];

    public bool VerifyNormalizedContract(string sourceSha, string configId,
        string sourceSheet, IReadOnlyList<string> headers, int firstSourceRow, int dataRowCount)
    {
        if (!headers.SequenceEqual(Headers, StringComparer.Ordinal)
            || !(sourceSha.Equals(TvedbSha, StringComparison.OrdinalIgnoreCase)
                && configId == TvedbId && sourceSheet == "教21-1" && firstSourceRow == 8 && dataRowCount == 4208
                || sourceSha.Equals(MoeSha, StringComparison.OrdinalIgnoreCase)
                && configId == MoeId && sourceSheet == "Sheet1" && firstSourceRow == 2 && dataRowCount == 7404))
            throw new InvalidDataException("教21-1 核定來源或平面格式不符。");
        return true;
    }

    public bool VerifyArtifactContract(string manifestJson, string reportJson,
        string configSha, string outputSha, string reportSha, IReadOnlyList<int> originalRowNumbers)
    {
        using var md = JsonDocument.Parse(manifestJson);
        using var rd = JsonDocument.Parse(reportJson);
        var m = md.RootElement;
        var r = rd.RootElement;
        var id = m.GetProperty("configId").GetString();
        var tv = id == TvedbId;
        var count = tv ? 4208 : 7404;
        var first = tv ? 8 : 2;
        var map = m.GetProperty("sourceRowMapping");
        if (id is not (TvedbId or MoeId)
            || m.GetProperty("schema").GetString() != "ipweb.teacher.normalized-sheet.v1"
            || m.GetProperty("sourceSha256").GetString() != (tv ? TvedbSha : MoeSha)
            || m.GetProperty("sourceSheet").GetString() != (tv ? "教21-1" : "Sheet1")
            || m.GetProperty("configSha256").GetString() != configSha
            || m.GetProperty("outputSha256").GetString() != outputSha
            || m.GetProperty("validationReportSha256").GetString() != reportSha
            || m.GetProperty("dataRowCount").GetInt32() != count
            || map.GetProperty("kind").GetString() != "contiguous"
            || map.GetProperty("sourceStartRow").GetInt32() != first
            || map.GetProperty("outputStartRow").GetInt32() != 2
            || map.GetProperty("count").GetInt32() != count
            || !originalRowNumbers.SequenceEqual(Enumerable.Range(first, count))
            || r.GetProperty("schema").GetString() != "ipweb.teacher.normalization-validation.v1"
            || !r.GetProperty("success").GetBoolean()
            || r.GetProperty("checks").EnumerateArray().Any(x => !x.GetProperty("passed").GetBoolean()))
            throw new InvalidDataException("教21-1 manifest、report、hash 或原列追溯不符。");
        return true;
    }

    public IReadOnlyList<TeacherReducingTeachingHoursTargetRow> Shape(
        TeacherReducingTeachingHoursSourceRow source, string periodKey, string universityKey, bool currentSource = false)
    {
        IReadOnlyList<string> c = (source.FlatCells ?? source.OriginalCells).Select(TeacherSourceText.NullToEmpty).ToArray();
        var school = c.ElementAtOrDefault(2) ?? "";
        TeacherReducingTeachingHoursIssue Issue(string column, string raw, string reason)
            => new(source.OriginalRowNumber, source.DataSource, school, column, raw, reason, source.OriginalCells);
        var errors = new List<TeacherReducingTeachingHoursIssue>();
        if ((source.DataSource is not ("TVEDB" or "MOE") && !(currentSource && source.DataSource == "HEDB")) || c.Count != 15)
            throw TeacherReducingTeachingHoursValidationError.Create([Issue("欄數", c.Count.ToString(), "非標準來源列")]);
        var semester = c[1] == "下" ? "2" : c[1] == "上" ? "1" : c[1];
        if (currentSource ? !CurrentTeacherPeriod.IsValid(c[0], semester) : (c[0], semester) is not (("113", "2") or ("114", "1")))
            errors.Add(Issue("學年度", c[0] + "/" + c[1], "期間不在 11410 範圍"));
        if (school.Length != 4 || school.Any(x => !char.IsAsciiLetterOrDigit(x)))
            errors.Add(Issue("學校代碼", school, "校碼須為四碼英數"));
        if (periodKey.Length != 12) errors.Add(Issue("學年度", c[0], "查無唯一有效期間"));
        if (universityKey.Length != 12) errors.Add(Issue("學校代碼", school, "查無唯一現行校鍵"));
        var dep = c[4].Trim();
        var name = c[5].Trim();
        if ((dep.Length == 0 && !(currentSource && source.DataSource == "HEDB")) || dep.Length > 12) errors.Add(Issue("學系代碼", c[4], "學系代碼空白或過長"));
        if (name.Length == 0 || name.Length > 150) errors.Add(Issue("學系名稱", c[5], "學系名稱空白或過長"));
        var rank = c[6].Trim() switch
        {
            "教授" => "Prof", "副教授" => "Associate Prof", "助理教授" => "Assistant Prof",
            "講師" => "lecturer", _ => ""
        };
        if (rank.Length == 0) errors.Add(Issue("聘書職級", c[6], "未知職級"));
        var hours = new decimal[8];
        for (var i = 0; i < 8; i++)
        {
            var raw = c[i + 7];
            if (!decimal.TryParse(raw, NumberStyles.AllowDecimalPoint,
                    CultureInfo.InvariantCulture, out var v) || v < 0 || v > 99999999.99m
                || Math.Abs(v - Math.Round(v, 2, MidpointRounding.AwayFromZero)) > 0.000000000001m)
                errors.Add(Issue(Headers[i + 7], raw, "時數須為非負 decimal(10,2)，不可任意捨入"));
            else hours[i] = Math.Round(v, 2, MidpointRounding.AwayFromZero);
        }
        if (source.DataSource == "TVEDB" && source.OriginalCells.Count >= 18)
        {
            var subtotal = source.OriginalCells[9];
            if (!decimal.TryParse(subtotal, NumberStyles.AllowDecimalPoint,
                    CultureInfo.InvariantCulture, out var total)
                || Math.Abs(total - hours.Sum()) > 0.000000000001m)
                errors.Add(Issue("小計", subtotal, "技職小計與八原因合計不符"));
        }
        if (errors.Count > 0) throw TeacherReducingTeachingHoursValidationError.Create(errors);
        return Enumerable.Range(1, 8).Select(i => new TeacherReducingTeachingHoursTargetRow(
            1, periodKey, source.DataSource, school, universityKey, dep, name,
            rank, i, hours[i - 1], "N")).ToArray();
    }

    public IReadOnlyList<TeacherReducingTeachingHoursTargetRow> ReconcileSources(
        IReadOnlyList<TeacherReducingTeachingHoursSourceRow> sources,
        IReadOnlyDictionary<string, string> periodKeys,
        IReadOnlyDictionary<string, string> universityKeys)
    {
        var targets = new List<TeacherReducingTeachingHoursTargetRow>();
        var errors = new List<TeacherReducingTeachingHoursIssue>();
        var seen = new HashSet<(string Source, string Period, string SchoolKey, string Isced,
            string Department, string Rank)>();
        foreach (var source in sources)
        {
            IReadOnlyList<string> c = (source.FlatCells ?? source.OriginalCells).Select(TeacherSourceText.NullToEmpty).ToArray();
            if (c.Count != 15)
            {
                errors.Add(new(source.OriginalRowNumber, source.DataSource, "", "欄數", c.Count.ToString(), "非標準列", source.OriginalCells));
                continue;
            }
            var semester = c[1] == "下" ? "2" : c[1] == "上" ? "1" : c[1];
            var periodKey = periodKeys.GetValueOrDefault(c[0] + ":" + semester) ?? "";
            var schoolKey = universityKeys.GetValueOrDefault(c[2]) ?? "";
            var rank = c[6].Trim() switch
            {
                "教授" => "Prof", "副教授" => "Associate Prof", "助理教授" => "Assistant Prof",
                "講師" => "lecturer", _ => c[6].Trim()
            };
            var key = (Source: source.DataSource, Period: periodKey, SchoolKey: schoolKey,
                Isced: c[4].Trim(), Department: c[5].Trim(), Rank: rank);
            if (!seen.Add(key)) errors.Add(new(source.OriginalRowNumber, source.DataSource, c[2],
                "來源鍵", string.Join("|", key.Source, key.Period, key.SchoolKey, key.Isced,
                    key.Department, key.Rank), "來源期間、系所、職級重複", source.OriginalCells));
            try { targets.AddRange(Shape(source,
                periodKey, schoolKey)); }
            catch (InvalidDataException ex) when (TeacherReducingTeachingHoursValidationError.Issues(ex) is { } found)
            { errors.AddRange(found); }
        }
        if (errors.Count > 0) throw TeacherReducingTeachingHoursValidationError.Create(errors);
        return targets;
    }

    public string ClassifyExistingGroup(IReadOnlyList<TeacherReducingTeachingHoursTargetRow> incoming,
        IReadOnlyList<TeacherReducingTeachingHoursTargetRow> oldKeyRows,
        IReadOnlyList<TeacherReducingTeachingHoursTargetRow> currentKeyRows)
    {
        if (incoming.Count != 8 || incoming.Select(x => x.Reasons).Distinct().Count() != 8
            || oldKeyRows.Count > 0 && currentKeyRows.Count > 0) return "rejected";
        var existing = oldKeyRows.Count > 0 ? oldKeyRows : currentKeyRows;
        if (existing.Count == 0) return "inserted";
        if (existing.Count != 8 || existing.Select(x => x.Reasons).Distinct().Count() != 8)
            return "rejected";
        var byReason = existing.ToDictionary(x => x.Reasons);
        return incoming.All(x => byReason.TryGetValue(x.Reasons, out var old)
            && x.SerialNumber == old.SerialNumber && x.PeriodKey == old.PeriodKey
            && x.DataSource == old.DataSource && x.IscedId == old.IscedId
            && x.DepartmentName == old.DepartmentName && x.Class == old.Class
            && x.Hours == old.Hours) ? "ignored" : "rejected";
    }

    public string ProjectIssuesCsv(IReadOnlyList<TeacherReducingTeachingHoursIssue> issues)
    {
        static string Csv(string x)
        {
            if (x.Length > 0 && "=+-@".Contains(x[0], StringComparison.Ordinal)) x = "'" + x;
            return "\"" + x.Replace("\"", "\"\"", StringComparison.Ordinal) + "\"";
        }
        var lines = new List<string> { "source_row,data_source,university_id,column_name,raw_value,reason,conflict_key,existing_value,original_cells_json" };
        lines.AddRange(issues.Select(x => string.Join(",", new[] { x.SourceRow.ToString(CultureInfo.InvariantCulture),
            x.DataSource, x.UniversityId, x.ColumnName, x.RawValue, x.Reason,
            x.ConflictKey, x.ExistingValue,
            JsonSerializer.Serialize(x.OriginalCells) }.Select(Csv))));
        return string.Join("\n", lines) + "\n";
    }
}
