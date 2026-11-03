using System.Globalization;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace IPWeb.AccountingImport.Cli.Teacher;

public sealed record TeacherWorkingAfterRetirementSourceRow(
    int OriginalRowNumber, IReadOnlyList<string> OriginalCells);

public sealed record TeacherWorkingAfterRetirementTargetRow(
    int SerialNumber, int Year, string DataSource, string UniversityId,
    string UniversityKey, string Position, int Count, string Active);

public sealed class TeacherWorkingAfterRetirementContractBoundary
{
    public const string ApprovedSourceSha =
        "bc5b6389e6fdc025fc1ae8ad8b37d70a80593b6a71d1e305ad94f1a7319903bb";
    public const string ConfigId = "teacher-working-after-retirement-114-moe";
    public static readonly string[] Headers =
    [
        "學年度", "設立別", "學校類別", "學校代碼", "學校名稱", "小計",
        "再任專任教師人數", "再任專任職技人員人數", "再任專任研究人員人數"
    ];
    private static readonly string[] Positions = ["regular", "vocational", "research"];

    public bool VerifyNormalizedContract(string sourceSha256, string configId,
        string sourceSheet, IReadOnlyList<string> headers, int firstRow, int rowCount)
    {
        if (!sourceSha256.Equals(ApprovedSourceSha, StringComparison.OrdinalIgnoreCase)
            || configId != ConfigId || sourceSheet != "工作表1" || firstRow != 2
            || rowCount != 100 || !headers.SequenceEqual(Headers, StringComparer.Ordinal))
            throw new InvalidDataException("教14核定來源、工作表、表頭或列範圍不符。");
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
            || m.GetProperty("dataRowCount").GetInt32() != 100
            || Get(map, "kind") != "contiguous"
            || map.GetProperty("sourceStartRow").GetInt32() != 2
            || map.GetProperty("outputStartRow").GetInt32() != 2
            || map.GetProperty("count").GetInt32() != 100
            || !actualSourceRowNumbers.SequenceEqual(Enumerable.Range(2, 100))
            || !report.GetProperty("success").GetBoolean()
            || report.GetProperty("checks").EnumerateArray().Any(x => !x.GetProperty("passed").GetBoolean()))
            throw new InvalidDataException("教14 manifest、雜湊、報告或原列映射不符。");
        return true;
    }

    public IReadOnlyList<TeacherWorkingAfterRetirementTargetRow> Shape(
        TeacherWorkingAfterRetirementSourceRow row, string universityKey)
    {
        var cells = row.OriginalCells;
        if (cells.Count != 9 || cells[0] != "114"
            || cells[3].Length != 4
            || cells[3].Any(ch => !char.IsAsciiLetterOrDigit(ch))
            || string.IsNullOrWhiteSpace(cells[4]) || universityKey.Length != 12)
            throw Error(row, "學年度、校碼、校名、校鍵或欄數無效");
        var numbers = new int[4];
        for (var index = 5; index <= 8; index++)
        {
            if (!int.TryParse(cells[index], NumberStyles.None, CultureInfo.InvariantCulture,
                    out var value) || value < 0)
                throw Error(row, $"{Headers[index]}須為非負整數");
            numbers[index - 5] = value;
        }
        if ((long)numbers[1] + numbers[2] + numbers[3] != numbers[0])
            throw Error(row, "小計不等於三分項合計");
        return Positions.Select((position, index) =>
            new TeacherWorkingAfterRetirementTargetRow(1, 114, "MOE", cells[3],
                universityKey, position, numbers[index + 1], "N")).ToArray();
    }

    public IReadOnlyList<TeacherWorkingAfterRetirementTargetRow> ReconcileSources(
        IReadOnlyList<TeacherWorkingAfterRetirementSourceRow> rows,
        IReadOnlyDictionary<string, string> universityKeys)
    {
        var output = new List<TeacherWorkingAfterRetirementTargetRow>(rows.Count * 3);
        var seen = new Dictionary<(int Serial, int Year, string Source, string SchoolKey, string Position),
            TeacherWorkingAfterRetirementSourceRow>();
        foreach (var row in rows)
        {
            if (row.OriginalCells.Count < 4
                || !universityKeys.TryGetValue(row.OriginalCells[3], out var schoolKey))
                throw Error(row, "學校代碼查無唯一現行參照");
            foreach (var target in Shape(row, schoolKey))
            {
                var key = (target.SerialNumber, target.Year, target.DataSource,
                    target.UniversityKey, target.Position);
                if (!seen.TryAdd(key, row))
                    throw new TeacherWorkingAfterRetirementValidationException(
                        $"教14來源業務鍵重複：原列 {seen[key].OriginalRowNumber} 與 {row.OriginalRowNumber}",
                        [seen[key], row]);
                output.Add(target);
            }
        }
        return output;
    }

    public string ClassifyExisting(TeacherWorkingAfterRetirementTargetRow incoming,
        TeacherWorkingAfterRetirementTargetRow existing)
    {
        if (incoming.SerialNumber != existing.SerialNumber || incoming.Year != existing.Year
            || incoming.DataSource != existing.DataSource
            || incoming.UniversityKey != existing.UniversityKey
            || incoming.Position != existing.Position)
            throw new InvalidDataException("教14既存業務鍵不一致。");
        return incoming.Count == existing.Count ? "ignored" : "rejected";
    }

    public string ProjectIssues(IReadOnlyList<TeacherWorkingAfterRetirementSourceRow> rows,
        string reason)
        => JsonSerializer.Serialize(rows.Select(row => new
        {
            row.OriginalRowNumber, row.OriginalCells, Status = "rejected", Reason = reason
        }), new JsonSerializerOptions { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping });

    private static string Get(JsonElement element, string name)
        => element.GetProperty(name).GetString() ?? "";

    private static TeacherWorkingAfterRetirementValidationException Error(
        TeacherWorkingAfterRetirementSourceRow row, string reason)
        => new($"教14原件第 {row.OriginalRowNumber} 列：{reason}", [row]);
}
