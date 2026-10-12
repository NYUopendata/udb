using System.Text.Json;
using System.Text.Encodings.Web;

namespace IPWeb.AccountingImport.Cli.Teacher;

public sealed record TeacherUnqualifiedAcadDirectorSourceRow(
    string SourceId, int OriginalRowNumber, IReadOnlyList<string> OriginalCells);

public sealed record TeacherUnqualifiedAcadDirectorTargetRow(
    string UniversityId, string UniversityKey, string UnitName, string ManagerType,
    string? Comment, string DataSource, int SerialKey, string HaveData, string Active);

public sealed record TeacherUnqualifiedAcadDirectorProcessRow(
    TeacherUnqualifiedAcadDirectorSourceRow Original, string Status, string Reason,
    TeacherUnqualifiedAcadDirectorTargetRow? Target);

public sealed class TeacherUnqualifiedAcadDirectorContractBoundary
{
    public const string TvedbSha = "423143bdb92ad3ced152f18da30ad567fa9a9c9a4e161e752f4787faa92a563d";
    public const string HedbSha = "0d9a73cf5eb5e3431dffe14fa9df8a166857698cc9e50b5b037551af6302f655";
    public static readonly string[] Headers = [
        "學年度", "設立別", "學校類別", "學校代碼", "學校名稱",
        "單位主管類別", "單位名稱", "備註"
    ];

    public bool VerifyNormalizedContract(string sourceSha256, string configId,
        string sourceSheet, IReadOnlyList<string> headers, int firstRow, int rowCount)
    {
        var expected = configId switch
        {
            "teacher-unqualified-acad-director-114-tvedb" => (TvedbSha, "工作表1", 11),
            "teacher-unqualified-acad-director-114-hedb" => (HedbSha, "工作表2", 12),
            _ => ("", "", 0)
        };
        if (!sourceSha256.Equals(expected.Item1, StringComparison.OrdinalIgnoreCase)
            || sourceSheet != expected.Item2 || firstRow != 2 || rowCount != expected.Item3
            || !headers.SequenceEqual(Headers, StringComparer.Ordinal))
            throw new InvalidDataException("教12來源、工作表、表頭或列範圍不符鎖定契約。");
        return true;
    }

    public bool VerifyArtifactContract(string sourceId, string manifestJson,
        string actualOutputSha256, IReadOnlyList<int> actualSourceRowNumbers)
    {
        using var doc = JsonDocument.Parse(manifestJson);
        var m = doc.RootElement;
        var expected = sourceId switch
        {
            "tvedb" => (TvedbSha, "工作表1", 11),
            "hedb" => (HedbSha, "工作表2", 12),
            _ => ("", "", 0)
        };
        var map = m.GetProperty("sourceRowMapping");
        if (sourceId is not ("tvedb" or "hedb")
            || map.GetProperty("kind").GetString() != "contiguous"
            || map.GetProperty("sourceStartRow").GetInt32() != 2
            || map.GetProperty("outputStartRow").GetInt32() != 2
            || map.GetProperty("count").GetInt32() != actualSourceRowNumbers.Count
            || !actualSourceRowNumbers.SequenceEqual(Enumerable.Range(2, actualSourceRowNumbers.Count))
            || m.GetProperty("schema").GetString() != "ipweb.teacher.normalized-sheet.v1"
            || m.GetProperty("configId").GetString() != "teacher-unqualified-acad-director-114-" + sourceId
            || m.GetProperty("sourceSha256").GetString() != expected.Item1
            || m.GetProperty("sourceSheet").GetString() != expected.Item2
            || m.GetProperty("outputSha256").GetString() != actualOutputSha256
            || m.GetProperty("dataRowCount").GetInt32() != expected.Item3)
            throw new InvalidDataException($"教12 {sourceId} manifest 原列映射或產物雜湊不符。");
        return true;
    }

    public TeacherUnqualifiedAcadDirectorTargetRow Shape(
        TeacherUnqualifiedAcadDirectorSourceRow row)
    {
        if (row.OriginalCells.Count != 8 || row.OriginalCells[0] != "114"
            || row.OriginalCells[3].Length != 4
            || row.OriginalCells[3].Any(c => c is not (>= '0' and <= '9' or >= 'A' and <= 'Z')))
            throw new TeacherUnqualifiedAcadDirectorValidationException(
                $"教12 {row.SourceId}:{row.OriginalRowNumber} 年度、校碼或欄數無效。", [row]);
        var type = row.OriginalCells[5] switch
        {
            "學術(學院)主管" => "Col",
            "學術(系、所、學位學程)主管" => "Dept",
            "學術(科)主管" => "Div",
            _ => throw new TeacherUnqualifiedAcadDirectorValidationException(
                $"教12 {row.SourceId}:{row.OriginalRowNumber} 主管類別無效。", [row])
        };
        var unit = row.OriginalCells[6];
        if (string.IsNullOrWhiteSpace(unit) || unit.Length > 200)
            throw new TeacherUnqualifiedAcadDirectorValidationException(
                $"教12 {row.SourceId}:{row.OriginalRowNumber} 單位名稱無效。", [row]);
        var comment = row.OriginalCells[7] ?? "";
        if (comment.Length > 200)
            throw new TeacherUnqualifiedAcadDirectorValidationException(
                $"教12 {row.SourceId}:{row.OriginalRowNumber} 備註超過 nvarchar(200)。", [row]);
        return new(row.OriginalCells[3], "", unit, type, comment, "MOE", 1, "Y", "N");
    }

    public IReadOnlyList<TeacherUnqualifiedAcadDirectorProcessRow> ReconcileSources(
        IReadOnlyList<TeacherUnqualifiedAcadDirectorSourceRow> rows)
    {
        var seen = new Dictionary<(string School, string Unit, string Type),
            TeacherUnqualifiedAcadDirectorSourceRow>();
        var output = new List<TeacherUnqualifiedAcadDirectorProcessRow>(rows.Count);
        foreach (var row in rows)
        {
            if (row.SourceId is not ("tvedb" or "hedb"))
                throw new TeacherUnqualifiedAcadDirectorValidationException(
                    $"教12來源 ID 無效：{row.SourceId}", [row]);
            var target = Shape(row);
            var key = (target.UniversityId, target.UnitName, target.ManagerType);
            if (!seen.TryAdd(key, row))
                throw new TeacherUnqualifiedAcadDirectorValidationException(
                    $"教12來源自然鍵重複：{row.SourceId}:{row.OriginalRowNumber}", [seen[key], row]);
            output.Add(new(row, "ready", "", target));
        }
        return output;
    }

    public string ClassifyExisting(TeacherUnqualifiedAcadDirectorTargetRow incoming,
        TeacherUnqualifiedAcadDirectorTargetRow existing)
    {
        if (incoming.UniversityKey != existing.UniversityKey
            || incoming.UnitName != existing.UnitName
            || incoming.ManagerType != existing.ManagerType
            || incoming.DataSource != existing.DataSource)
            throw new InvalidDataException("教12既存自然鍵不一致。");
        return incoming.Comment == existing.Comment && incoming.SerialKey == existing.SerialKey
            && incoming.HaveData == existing.HaveData ? "ignored" : "rejected";
    }

    public string ProjectIssues(IReadOnlyList<TeacherUnqualifiedAcadDirectorProcessRow> rows)
        => JsonSerializer.Serialize(rows.Where(x => x.Status != "ready").Select(x => new
        {
            x.Original.SourceId, x.Original.OriginalRowNumber, x.Original.OriginalCells,
            x.Status, x.Reason
        }), new JsonSerializerOptions { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping });
}
