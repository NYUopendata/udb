using System.Globalization;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace IPWeb.AccountingImport.Cli.Teacher;

public sealed record TeacherNonRegularCountSourceRow(
    string SourceId, int OriginalRowNumber, IReadOnlyList<string> OriginalCells);

public sealed record TeacherNonRegularCountTargetRow(
    string UniversityId, string UniversityKey, string DataSource, string TeacherType,
    int RegularTeacher, int NonRegularTeacher, int Prof, int Ap,
    int AsstProf, int Instructor, string Ratio);

public sealed record TeacherNonRegularCountProcessRow(
    TeacherNonRegularCountSourceRow Original, string Status, string Reason,
    TeacherNonRegularCountTargetRow? Target, int? RelatedSourceRowNumber = null);

public sealed class TeacherNonRegularCountContractBoundary
{
    public const string TvedbSha = "fd04033afcfaf4a34b2c6110fb2b33e723fb3a1fa8b91c3448fddbc9635dd9e9";
    public const string HedbMainSha = "fb1dd3f63b13a4e9641d80355c1a6342e49522606159371e33d88295805ad3cc";
    public const string HedbCorrectionSha = "67ccc74cec06ffc644b84ee0984510e17c3747bbcf1f7d50dac0ce9d84a6ca52";
    public static readonly string[] Headers = [
        "學年度", "設立別", "學校類別", "學校代碼", "學校名稱", "教師類別",
        "專任教師數(不含其它教師)", "編制外總數", "編制外教授", "編制外副教授",
        "編制外助理教授", "編制外講師", "編制外專任教師比率%"
    ];

    public bool VerifyNormalizedContract(string sourceSha256, string configId,
        string sourceSheet, IReadOnlyList<string> headers, int firstRow, int rowCount)
    {
        var source = configId switch
        {
            "teacher-nonregular-count-114-tvedb" => (TvedbSha, "工作表1", 219),
            "teacher-nonregular-count-114-hedb-main" => (HedbMainSha, "工作表2", 222),
            "teacher-nonregular-count-114-hedb-correction" => (HedbCorrectionSha, "工作表1", 6),
            _ => ("", "", 0)
        };
        if (!sourceSha256.Equals(source.Item1, StringComparison.OrdinalIgnoreCase)
            || sourceSheet != source.Item2 || firstRow != 2 || rowCount != source.Item3
            || !headers.SequenceEqual(Headers, StringComparer.Ordinal))
            throw new InvalidDataException("教11來源、mapping、sheet、表頭或列範圍不符核定契約。");
        return true;
    }

    public IReadOnlyList<TeacherNonRegularCountProcessRow> ReconcileSources(
        IReadOnlyList<TeacherNonRegularCountSourceRow> rows)
    {
        var result = new List<TeacherNonRegularCountProcessRow>(rows.Count);
        var main = new Dictionary<string, TeacherNonRegularCountSourceRow>(StringComparer.Ordinal);
        var correction = new Dictionary<string, TeacherNonRegularCountSourceRow>(StringComparer.Ordinal);
        foreach (var row in rows)
        {
            if (row.OriginalCells.Count != 13 || row.OriginalCells[0] != "114")
                throw new TeacherNonRegularCountValidationException(
                    $"教11 {row.SourceId} 第 {row.OriginalRowNumber} 列欄數或年度無效。", [row]);
            if (row.SourceId is not ("tvedb" or "hedb-main" or "hedb-correction"))
                throw new TeacherNonRegularCountValidationException("教11來源 ID 不在核定三份來源內。", [row]);
            var key = SourceKey(row);
            var index = row.SourceId == "hedb-correction" ? correction : main;
            if (!index.TryAdd(row.SourceId + ":" + key, row))
                throw new TeacherNonRegularCountValidationException(
                    $"教11來源內自然鍵重複：{row.SourceId} 第 {row.OriginalRowNumber} 列。",
                    [index[row.SourceId + ":" + key], row]);
        }
        foreach (var item in correction)
        {
            var key = item.Key.Split(':', 2)[1];
            if (!key.StartsWith("1085|", StringComparison.Ordinal)
                && !key.StartsWith("1125|", StringComparison.Ordinal))
                throw new TeacherNonRegularCountValidationException($"教11未核准修正鍵：{key}。", [item.Value]);
            if (key.StartsWith("1125|", StringComparison.Ordinal)
                && !main.ContainsKey("hedb-main:" + key))
                throw new TeacherNonRegularCountValidationException(
                    $"教11修正檔 1125 無高教主檔對應列：{key}。", [item.Value]);
            if (key.StartsWith("1085|", StringComparison.Ordinal)
                && main.ContainsKey("hedb-main:" + key))
                throw new TeacherNonRegularCountValidationException(
                    $"教11修正檔 1085 應為新增鍵：{key}。",
                    [main["hedb-main:" + key], item.Value]);
        }
        foreach (var row in rows)
        {
            var key = SourceKey(row);
            if (row.SourceId == "hedb-main" && key.StartsWith("1195|", StringComparison.Ordinal))
            {
                result.Add(new(row, "excluded", "使用者核定排除高教主檔 1195 三列", null));
                continue;
            }
            if (row.SourceId == "hedb-main" && correction.ContainsKey("hedb-correction:" + key))
            {
                var replacing = correction["hedb-correction:" + key];
                result.Add(new(row, "superseded",
                    $"高教修正檔第 {replacing.OriginalRowNumber} 列覆蓋同校碼及教師類別原列",
                    null, replacing.OriginalRowNumber));
                continue;
            }
            var previous = row.SourceId == "hedb-correction"
                && main.TryGetValue("hedb-main:" + key, out var old) ? old : null;
            try
            {
                result.Add(new(row, "ready", previous is null ? "" :
                    $"覆蓋高教主檔第 {previous.OriginalRowNumber} 列", Shape(row),
                    previous?.OriginalRowNumber));
            }
            catch (InvalidDataException ex)
            {
                throw new TeacherNonRegularCountValidationException(ex.Message, [row]);
            }
        }
        return result;
    }

    public string FormatRatio(string rawPercentagePoints)
    {
        if (!decimal.TryParse(rawPercentagePoints,
                NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint | NumberStyles.AllowExponent,
                CultureInfo.InvariantCulture, out var value) || value < 0)
            throw new InvalidDataException($"教11比率「{rawPercentagePoints}」不是非負十進位百分點。");
        var text = decimal.Round(value, 2, MidpointRounding.AwayFromZero)
            .ToString("0.##", CultureInfo.InvariantCulture);
        if (text.Length > 6) throw new InvalidDataException($"教11比率「{rawPercentagePoints}」超過 varchar(6)。");
        return text;
    }

    public string ClassifyExisting(TeacherNonRegularCountTargetRow incoming,
        TeacherNonRegularCountTargetRow existing)
    {
        if (incoming.UniversityKey != existing.UniversityKey
            || incoming.DataSource != existing.DataSource
            || incoming.TeacherType != existing.TeacherType)
            throw new InvalidDataException("教11既存比對自然鍵不一致。");
        return incoming.RegularTeacher == existing.RegularTeacher
            && incoming.NonRegularTeacher == existing.NonRegularTeacher
            && incoming.Prof == existing.Prof && incoming.Ap == existing.Ap
            && incoming.AsstProf == existing.AsstProf && incoming.Instructor == existing.Instructor
            && decimal.TryParse(incoming.Ratio, NumberStyles.Number,
                CultureInfo.InvariantCulture, out var incomingRatio)
            && decimal.TryParse(existing.Ratio, NumberStyles.Number,
                CultureInfo.InvariantCulture, out var existingRatio)
            && incomingRatio == existingRatio
            ? "ignored" : "rejected";
    }

    public string ProjectIssues(IReadOnlyList<TeacherNonRegularCountProcessRow> rows)
        => JsonSerializer.Serialize(rows.Where(x => x.Status != "ready").Select(x => new
        {
            source = x.Original.SourceId,
            sourceRowNumber = x.Original.OriginalRowNumber,
            originalCells = x.Original.OriginalCells,
            status = x.Status,
            reason = x.Reason
        }), new JsonSerializerOptions { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping });

    private TeacherNonRegularCountTargetRow Shape(TeacherNonRegularCountSourceRow row)
    {
        var cells = row.OriginalCells;
        var kind = cells[5] switch
        {
            "專案教學人員" => "Project",
            "專業技術人員" => "Technical",
            "專業技術教師" => "TechnicalTeacher",
            _ => throw new InvalidDataException($"教11 {row.SourceId} 第 {row.OriginalRowNumber} 列教師類別無效：{cells[5]}")
        };
        var counts = Enumerable.Range(6, 6).Select(index =>
        {
            if (!int.TryParse(cells[index], NumberStyles.None, CultureInfo.InvariantCulture, out var count))
                throw new InvalidDataException($"教11 {row.SourceId} 第 {row.OriginalRowNumber} 列第 {index + 1} 欄不是非負整數：{cells[index]}");
            return count;
        }).ToArray();
        return new(SchoolCode(row), "", "MOE", kind,
            counts[0], counts[1], counts[2], counts[3], counts[4], counts[5], FormatRatio(cells[12]));
    }

    private static string SourceKey(TeacherNonRegularCountSourceRow row)
        => SchoolCode(row) + "|" + row.OriginalCells[5];

    private static string SchoolCode(TeacherNonRegularCountSourceRow row)
    {
        var code = row.OriginalCells[3];
        if (code.Length != 4 || code.Any(c => c is not (>= '0' and <= '9' or >= 'A' and <= 'Z')))
            throw new TeacherNonRegularCountValidationException(
                $"教11 {row.SourceId} 第 {row.OriginalRowNumber} 列學校代碼須為四位 ASCII 大寫英數：{code}", [row]);
        return code;
    }
}
