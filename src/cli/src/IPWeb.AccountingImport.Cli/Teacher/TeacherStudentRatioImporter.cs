using System.Text.Json;
using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.Cli.Teacher;

public sealed record TeacherStudentRatioImportResult(bool Success, int SourceRowCount, int WrittenRowCount,
    string SourceSha256, string SourceSheet, string Target);

public sealed class TeacherStudentRatioImporter(
    TeacherClassHourWorksheetReader reader,
    TeacherStudentRatioReadSourceStage readSource,
    TeacherStudentRatioApplyBusinessRulesStage businessRules,
    IUniversityQueryService universities,
    SqlTeacherStudentRatioPersistence? persistence = null)
{
    public TeacherStudentRatioImportResult Import(string normalizedPath, string manifestPath,
        string configPath, string target, string? outputPath)
    {
        // ReadSource: provenance and original-to-flat validation before reference lookups.
        readSource.VerifyManifest(normalizedPath, manifestPath, configPath);
        using var document = JsonDocument.Parse(File.ReadAllText(manifestPath));
        var root = document.RootElement;
        var originalPath = root.GetProperty("sourcePath").GetString()!;
        var original = reader.Read(originalPath, "工作表1");
        var flat = reader.Read(normalizedPath, "工作表1");
        readSource.VerifyWorkbook(original, flat, root.GetProperty("sourceDataChecksum").GetString()!);

        // Validate: exact row width and traceable row numbers.
        var sourceRows = Validate(flat);
        // ApplyBusinessRules: source ratio and numeric policies.
        var business = businessRules.Execute(sourceRows);
        // ShapeTarget: one source school to one raw target row, with no derived-view formula.
        var shaped = business.ToArray();
        // PrepareWrite: unique source university identity and the write plan.
        var plan = new TeacherStudentRatioPrepareWriteStage(universities).Execute(shaped,
            root.GetProperty("sourceSha256").GetString()!);
        // Commit: JSON preview writes only a local output file; MSSQL uses a single transaction.
        int written;
        if (target == "json")
        {
            if (string.IsNullOrWhiteSpace(outputPath)) throw new InvalidDataException("JSON output path is required.");
            var preview = new {
                schema = "teacher5.raw-import-preview.v1", plan.SourceSha256, SourceSheet = "工作表1",
                rows = plan.Rows.Select(row => new {
                    row.Source.OriginalRowNumber, row.Source.Year, row.Source.UniversityId,
                    row.UniversityKey, row.Source.StudentCount, row.Source.TeacherCount,
                    row.Source.Ratio, row.Source.DataSource, SerialKey = 1,
                    row.Source.HaveData, row.Source.Active, TrxUserKey = "Robot", TrxUserSerialKey = 1
                }).ToArray()
            };
            using var stream = new FileStream(outputPath, FileMode.CreateNew, FileAccess.Write, FileShare.None);
            JsonSerializer.Serialize(stream, preview, new JsonSerializerOptions { WriteIndented = true });
            written = 0;
        }
        else if (target == "mssql")
            written = (persistence ?? throw new InvalidOperationException("MSSQL persistence is unavailable.")).Commit(plan);
        else throw new InvalidDataException("Unsupported teacher ratio target.");
        // ProjectResult: report only rows actually committed to SQL.
        return new(true, sourceRows.Count, written, plan.SourceSha256, "工作表1", target);
    }

    public static IReadOnlyList<TeacherStudentRatioSourceRow> Validate(SourceWorkbook workbook)
    {
        if (workbook.SheetName != "工作表1"
            || !workbook.Headers.SequenceEqual(TeacherStudentRatioReadSourceStage.Headers)
            || workbook.Rows.Count != 147)
            throw new InvalidDataException("教5 normalized source is not the approved 114 layout.");
        var result = new List<TeacherStudentRatioSourceRow>(147);
        foreach (var row in workbook.Rows)
        {
            if (row.Cells.Count != 8 || row.RowNumber != result.Count + 2)
                throw new InvalidDataException($"教5 normalized 第 {row.RowNumber} 列欄數或順序錯誤。");
            var c = row.Cells;
            result.Add(new(row.RowNumber, c[0], c[1], c[2], c[3], c[4], c[5], c[6], c[7]));
        }
        return result;
    }
}
