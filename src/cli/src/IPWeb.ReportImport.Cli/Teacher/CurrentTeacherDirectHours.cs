using System.Text.Json;
using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.ReportImport.Cli.Teacher;

public sealed record CurrentTeacherRowDiagnostic(int SourceRow, string ColumnName, string RawValue,
    string Reason, string Disposition, IReadOnlyList<string> OriginalCells)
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


/// <summary>標準個人列的彙總與診斷，無原始 Excel 格式判斷。</summary>
public static class CurrentTeacherDirectHours
{
    public static IReadOnlyList<TeacherActualMoreThanBasicHoursProcessGroup> Prepare20(
        IReadOnlyList<WorksheetRow> rows, Func<IReadOnlyList<string>, string> period,
        IReadOnlyDictionary<string, string> schools, IList<CurrentTeacherRowDiagnostic> diagnostics)
    {
        var boundary = new TeacherActualMoreThanBasicHoursContractBoundary();
        CollectDiagnostics(rows, true, diagnostics);
        var effective = rows.Where(row => TeacherActualMoreThanBasicHoursContractBoundary.IsCollectedRank(row.Cells[6]));
        var result = new List<TeacherActualMoreThanBasicHoursProcessGroup>();
        var errors = new List<TeacherActualMoreThanBasicHoursIssue>();
        foreach (var group in effective.GroupBy(r => Key(r.Cells)))
        {
            var sources = group.Select(r => new TeacherActualMoreThanBasicHoursSourceRow(r.RowNumber, r.Cells, "HEDB") { OriginalSourcePath = r.OriginalSourcePath,
                OriginalSourceSheet = r.OriginalSourceSheet, OriginalSourceSha256 = r.OriginalSourceSha256,
                OriginalSourceRowNumber = r.OriginalSourceRowNumber, OriginalSourceCells = r.OriginalSourceCells }).ToArray();
            var c = sources[0].OriginalCells;
            try { result.Add(new(sources, boundary.ShapeGroup(sources, period(c), schools[c[2]], true), "ready", "")); }
            catch (InvalidDataException ex) when (TeacherActualMoreThanBasicHoursValidationError.Issues(ex) is { } found)
            { errors.AddRange(found); }
        }
        if (errors.Count > 0) throw TeacherActualMoreThanBasicHoursValidationError.Create(errors);
        return result;
    }

    public static IReadOnlyList<TeacherReducingTeachingHoursProcessRow> Prepare21(
        IReadOnlyList<WorksheetRow> rows, Func<IReadOnlyList<string>, string> period,
        IReadOnlyDictionary<string, string> schools, IList<CurrentTeacherRowDiagnostic> diagnostics)
    {
        var boundary = new TeacherReducingTeachingHoursContractBoundary();
        CollectDiagnostics(rows, false, diagnostics);
        var result = new List<TeacherReducingTeachingHoursProcessRow>();
        var errors = new List<TeacherReducingTeachingHoursIssue>();
        foreach (var group in rows.GroupBy(r => Key(r.Cells)))
        {
            var sources = group.Select(r => new TeacherReducingTeachingHoursSourceRow(r.RowNumber, "HEDB", r.Cells) { OriginalSourcePath = r.OriginalSourcePath,
                OriginalSourceSheet = r.OriginalSourceSheet, OriginalSourceSha256 = r.OriginalSourceSha256,
                OriginalSourceRowNumber = r.OriginalSourceRowNumber, OriginalSourceCells = r.OriginalSourceCells }).ToArray();
            var targets = new List<TeacherReducingTeachingHoursTargetRow>();
            var before = errors.Count;
            foreach (var source in sources)
            {
                var c = source.OriginalCells;
                try { targets.AddRange(boundary.Shape(source, period(c), schools[c[2]], true)); }
                catch (InvalidDataException ex) when (TeacherReducingTeachingHoursValidationError.Issues(ex) is { } found)
                { errors.AddRange(found); }
            }
            if (errors.Count != before) continue;
            foreach (var reason in targets.GroupBy(x => x.Reasons))
            {
                var hours = reason.Sum(x => x.Hours);
                if (hours > 99999999.99m)
                {
                    errors.AddRange(sources.Select(s => new TeacherReducingTeachingHoursIssue(s.OriginalRowNumber,
                        s.DataSource, s.OriginalCells[2], TeacherReducingTeachingHoursContractBoundary.Headers[reason.Key + 6],
                        s.OriginalCells[reason.Key + 6], "聚合時數超出 decimal(10,2)", s.OriginalCells)));
                    continue;
                }
                result.Add(new(sources[0], reason.First() with { Hours = hours }, "ready", "", sources));
            }
        }
        if (errors.Count > 0) throw TeacherReducingTeachingHoursValidationError.Create(errors);
        return result;
    }

    private static string Key(IReadOnlyList<string> cells)
        => JsonSerializer.Serialize(cells.Take(7).Select(TeacherSourceText.NullToEmpty).ToArray());

    public static void CollectDiagnostics(IReadOnlyList<WorksheetRow> rows, bool is20,
        IList<CurrentTeacherRowDiagnostic> diagnostics)
    {
        var headers = is20 ? TeacherActualMoreThanBasicHoursContractBoundary.MoeHeaders : TeacherReducingTeachingHoursContractBoundary.Headers;
        void Add(CurrentTeacherRowDiagnostic item)
        {
            if (!diagnostics.Any(d => d.SourceRow == item.SourceRow && d.ColumnName == item.ColumnName && d.Disposition == item.Disposition)) diagnostics.Add(item);
        }
        foreach (var row in rows)
        {
            if (is20 && !TeacherActualMoreThanBasicHoursContractBoundary.IsCollectedRank(row.Cells[6]))
            {
                Add(AttachSource(new(row.RowNumber, "聘書職級", row.Cells[6],
                    "僅收教授、副教授、助理教授及講師；文字 NULL 視為空白，此列不在蒐集範圍", "excluded", row.Cells), row));
                continue;
            }
            for (var i = 0; i < row.Cells.Count; i++)
                if (row.Cells[i].Length > 0 && TeacherSourceText.NullToEmpty(row.Cells[i]).Length == 0)
                    Add(AttachSource(new(row.RowNumber, headers[i], row.Cells[i], "文字 NULL 轉成空白", "warning", row.Cells), row));
        }
    }

    public static CurrentTeacherRowDiagnostic AttachSource(CurrentTeacherRowDiagnostic diagnostic, WorksheetRow row)
        => diagnostic with { OriginalSourcePath = row.OriginalSourcePath,
            OriginalSourceSheet = row.OriginalSourceSheet, OriginalSourceSha256 = row.OriginalSourceSha256,
            OriginalSourceRowNumber = row.OriginalSourceRowNumber, OriginalSourceCells = row.OriginalSourceCells };

    public static TeacherEmploymentCounselorSourceRow CounselorSource(WorksheetRow r)
        => new(r.RowNumber, "HEDB", r.Cells[0], r.Cells[1], r.Cells[2], r.Cells[3], r.Cells[4], r.Cells[5], r.Cells[6], r.Cells[7],
            r.OriginalSourceSha256 ?? "", r.OriginalSourceSheet ?? "")
        { OriginalSourcePath = r.OriginalSourcePath, OriginalSourceSheet = r.OriginalSourceSheet,
            OriginalSourceSha256 = r.OriginalSourceSha256, OriginalSourceRowNumber = r.OriginalSourceRowNumber,
            OriginalSourceCells = r.OriginalSourceCells };

    public static void CollectCounselorDiagnostics(IReadOnlyList<TeacherEmploymentCounselorProcessRow> processed,
        IReadOnlyDictionary<int, WorksheetRow> sourceRows, IList<CurrentTeacherRowDiagnostic> diagnostics)
    {
        foreach (var row in processed.Where(row => row.錯誤原因.Length > 0))
        {
            var source = sourceRows[row.Original.OriginalRowNumber];
            diagnostics.Add(AttachSource(new(source.RowNumber, "輔導人員數/就業輔導人員數",
                row.Original.Counselor + "/" + row.Original.EmploymentCounselor, row.錯誤原因,
                row.Target is null ? "error" : "warning", source.Cells), source));
        }
    }

    public static string? ExportDiagnostics(string file, string sheet,
        IReadOnlyList<CurrentTeacherRowDiagnostic> diagnostics)
    {
        if (diagnostics.Count == 0) return null;
        var path = Path.GetFullPath(file) + ".diagnostics." + DateTime.UtcNow.ToString("yyyyMMddHHmmssfff") + "." + Guid.NewGuid().ToString("N") + ".json";
        using var stream = new FileStream(path, FileMode.CreateNew);
        JsonSerializer.Serialize(stream, new { schema = "ipweb.teacher.current-diagnostics.v1",
            sourceFile = Path.GetFullPath(file), sourceSheet = sheet,
            sourceLocation = diagnostics.All(row => row.OriginalSourceCells is not null) ? "original workbook; canonical cells retained separately" : "canonical; original provenance unavailable for legacy input",
            rows = diagnostics }, new JsonSerializerOptions { WriteIndented = true });
        return path;
    }
}
