using System.Globalization;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace IPWeb.AccountingImport.Cli.Teacher;

public sealed record TeacherPartTimeHourlyFareSourceRow(string SourceId, int OriginalRowNumber,
    IReadOnlyList<string> OriginalCells);
public sealed record TeacherPartTimeHourlyFareTargetRow(string PeriodKey, string DataSource,
    string UniversityId, string UniversityKey, string Timings, string SameAsPublicUniversity,
    string Date, string Rank, int Salary, string HaveData, string Active, int SerialKey);

public sealed class TeacherPartTimeHourlyFareContractBoundary
{
    public const string TvedbSha = "d68c66ebd03d0de27dba562e218dec8abed46f553a8becdd869e8501c3928764";
    public const string HedbSha = "3e9e96a139740d2f269191326cbbf15b687b5c53f34894e6f0aad1c206fe215f";
    public static readonly string[] Headers = ["學年度", "學期", "學校代碼", "學校名稱", "授課時間",
        "是否與公立大專校院一致", "現行支給數額規定開始適用之日期", "教授", "副教授", "助理教授", "講師"];
    private static readonly string[] Ranks = ["Prof.", "A.P.", "Asst.Prof.", "lecturer"];
    private static readonly Regex DatePattern = new(
        @"^(?<year>\d{4})[-/](?<month>\d{1,2})[-/](?<day>\d{1,2})(?:\(.*)?$",
        RegexOptions.CultureInvariant | RegexOptions.Compiled);

    public bool VerifyNormalizedContract(string sourceSha256, string configId,
        string sourceSheet, IReadOnlyList<string> headers, int firstRow, int rowCount)
    {
        var expected = configId switch
        {
            "teacher-part-time-hourly-fare-114-tvedb" => (TvedbSha, "工作表2", 114),
            "teacher-part-time-hourly-fare-114-hedb" => (HedbSha, "工作表1", 84),
            _ => ("", "", 0)
        };
        if (!sourceSha256.Equals(expected.Item1, StringComparison.OrdinalIgnoreCase)
            || sourceSheet != expected.Item2 || firstRow != 2 || rowCount != expected.Item3
            || !headers.SequenceEqual(Headers, StringComparer.Ordinal))
            throw new InvalidDataException("教13來源、工作表、表頭或列範圍不符鎖定契約。");
        return true;
    }

    public bool VerifyArtifactContract(string sourceId, string manifestJson, string validationReportJson,
        string configSha256, string outputSha256, string reportSha256,
        IReadOnlyList<int> actualSourceRowNumbers)
    {
        using var doc = JsonDocument.Parse(manifestJson);
        using var reportDoc = JsonDocument.Parse(validationReportJson);
        var m = doc.RootElement;
        var report = reportDoc.RootElement;
        var expected = sourceId switch
        {
            "tvedb" => (TvedbSha, "工作表2", 114),
            "hedb" => (HedbSha, "工作表1", 84),
            _ => ("", "", 0)
        };
        var map = m.GetProperty("sourceRowMapping");
        if (expected.Item3 == 0
            || Get(m, "schema") != "ipweb.teacher.normalized-sheet.v1"
            || Get(m, "configId") != "teacher-part-time-hourly-fare-114-" + sourceId
            || Get(m, "sourceSha256") != expected.Item1 || Get(m, "sourceSheet") != expected.Item2
            || Get(m, "configSha256") != configSha256 || Get(m, "outputSha256") != outputSha256
            || Get(m, "validationReportSha256") != reportSha256
            || m.GetProperty("dataRowCount").GetInt32() != expected.Item3
            || Get(map, "kind") != "contiguous"
            || map.GetProperty("sourceStartRow").GetInt32() != 2
            || map.GetProperty("outputStartRow").GetInt32() != 2
            || map.GetProperty("count").GetInt32() != expected.Item3
            || !actualSourceRowNumbers.SequenceEqual(Enumerable.Range(2, expected.Item3))
            || !report.GetProperty("success").GetBoolean()
            || report.GetProperty("checks").EnumerateArray().Any(x => !x.GetProperty("passed").GetBoolean()))
            throw new InvalidDataException($"教13 {sourceId} manifest、雜湊、報告或原列映射不符。");
        return true;
    }

    public IReadOnlyList<TeacherPartTimeHourlyFareTargetRow> Shape(
        TeacherPartTimeHourlyFareSourceRow row, string periodKey, string universityKey)
    {
        var c = row.OriginalCells;
        if (row.SourceId is not ("tvedb" or "hedb") || c.Count != 11
            || c[0] != "114" || c[1] != "上" || c[2].Length != 4
            || c[2].Any(x => x is not (>= '0' and <= '9' or >= 'A' and <= 'Z'))
            || string.IsNullOrWhiteSpace(c[3]) || periodKey.Length > 12 || universityKey.Length > 12)
            throw Error(row, "年度、學期、校碼或欄數無效");
        var timings = c[4] switch
        {
            "日間" => "Day", "夜間" => "Night", _ => throw Error(row, "授課時間無效")
        };
        var same = (row.SourceId, c[5]) switch
        {
            ("tvedb", "-") => "-", ("hedb", "是") => "Y", ("hedb", "否") => "N",
            _ => throw Error(row, "公立校一致旗標無效")
        };
        var date = ConvertDate(row, c[6]);
        var result = new TeacherPartTimeHourlyFareTargetRow[4];
        for (var i = 0; i < 4; i++)
        {
            if (!int.TryParse(c[i + 7], NumberStyles.Integer, CultureInfo.InvariantCulture, out var salary))
                throw Error(row, $"第 {i + 8} 欄{Headers[i + 7]}薪額須為整數");
            result[i] = new(periodKey, row.SourceId == "tvedb" ? "TVEDB" : "HEDB",
                c[2], universityKey, timings, same, date, Ranks[i], salary, "Y", "N", 1);
        }
        return result;
    }

    public IReadOnlyList<TeacherPartTimeHourlyFareTargetRow> ReconcileSources(
        IReadOnlyList<TeacherPartTimeHourlyFareSourceRow> rows, string periodKey,
        IReadOnlyDictionary<string, string> universityKeys)
    {
        var output = new List<TeacherPartTimeHourlyFareTargetRow>(rows.Count * 4);
        var seen = new Dictionary<(string Period, string Source, string University, string Timings, string Rank),
            TeacherPartTimeHourlyFareSourceRow>();
        foreach (var row in rows)
        {
            if (row.OriginalCells.Count < 3 || !universityKeys.TryGetValue(row.OriginalCells[2], out var key))
                throw Error(row, "校碼查無唯一參照");
            foreach (var target in Shape(row, periodKey, key))
            {
                var businessKey = (target.PeriodKey, target.DataSource,
                    target.UniversityKey, target.Timings, target.Rank);
                if (!seen.TryAdd(businessKey, row))
                    throw new TeacherPartTimeHourlyFareValidationException(
                        $"教13來源業務鍵重複：{seen[businessKey].SourceId}:{seen[businessKey].OriginalRowNumber}、{row.SourceId}:{row.OriginalRowNumber}",
                        [seen[businessKey], row]);
                output.Add(target);
            }
        }
        return output;
    }

    public string ClassifyExisting(TeacherPartTimeHourlyFareTargetRow incoming,
        TeacherPartTimeHourlyFareTargetRow existing)
    {
        if (incoming.PeriodKey != existing.PeriodKey || incoming.DataSource != existing.DataSource
            || incoming.UniversityKey != existing.UniversityKey || incoming.Timings != existing.Timings
            || incoming.Rank != existing.Rank)
            throw new InvalidDataException("教13既存業務鍵不一致。");
        return incoming.SameAsPublicUniversity == existing.SameAsPublicUniversity
            && incoming.Date == existing.Date && incoming.Salary == existing.Salary
            ? "ignored" : "rejected";
    }

    public string ProjectIssues(IReadOnlyList<TeacherPartTimeHourlyFareSourceRow> rows, string reason)
        => JsonSerializer.Serialize(rows.Select(row => new
        {
            row.SourceId, row.OriginalRowNumber, row.OriginalCells,
            Status = "rejected", Reason = reason
        }), new JsonSerializerOptions { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping });

    private static string ConvertDate(TeacherPartTimeHourlyFareSourceRow row, string value)
    {
        var m = DatePattern.Match(value);
        if (!m.Success || !int.TryParse(m.Groups["year"].Value, out var year)
            || year < 1912 || !int.TryParse(m.Groups["month"].Value, out var month)
            || !int.TryParse(m.Groups["day"].Value, out var day)
            || month is < 1 or > 12 || day < 1 || day > DateTime.DaysInMonth(year, month))
            throw Error(row, "日期格式或日期值無效");
        var result = (year - 1911).ToString(CultureInfo.InvariantCulture)
            + "/" + m.Groups["month"].Value + "/" + m.Groups["day"].Value;
        if (result.Length > 10) throw Error(row, "日期超過 varchar(10)");
        return result;
    }

    private static string Get(JsonElement x, string property)
        => x.GetProperty(property).GetString() ?? "";

    private static TeacherPartTimeHourlyFareValidationException Error(
        TeacherPartTimeHourlyFareSourceRow row, string reason)
        => new($"教13 {row.SourceId}:{row.OriginalRowNumber} {reason}", [row]);
}
