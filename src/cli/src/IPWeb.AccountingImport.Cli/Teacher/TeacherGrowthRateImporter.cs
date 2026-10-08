using System.Text.Json;
using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.Cli.Teacher;

public sealed record TeacherGrowthRateImportResult(bool Success, int SourceRowCount, int WrittenRowCount,
    string SourceSha256, string SourceSheet, string Target);

public sealed class TeacherGrowthRateImporter(
    TeacherClassHourWorksheetReader reader,
    TeacherGrowthRateContractBoundary boundary,
    IUniversityQueryService universities,
    SqlTeacherGrowthRatePersistence? persistence = null)
{
    public TeacherGrowthRateImportResult Import(string normalizedPath, string manifestPath,
        string configPath, string target, string? outputPath)
    {
        // ReadSource: provenance and original-to-flat comparison precede reference lookups.
        boundary.VerifyManifest(normalizedPath, manifestPath, configPath);
        using var document = JsonDocument.Parse(File.ReadAllText(manifestPath));
        var root = document.RootElement;
        var sourcePath = root.GetProperty("sourcePath").GetString()!;
        var original = reader.Read(sourcePath, TeacherGrowthRateContractBoundary.SheetName);
        var flat = reader.Read(normalizedPath, TeacherGrowthRateContractBoundary.SheetName);
        boundary.VerifyWorkbook(original, flat, root.GetProperty("sourceDataChecksum").GetString()!);

        // Validate, ApplyBusinessRules and ShapeTarget keep one raw row per source row.
        var sourceRows = Validate(flat);
        var business = boundary.ApplyBusinessRules(sourceRows);
        var shaped = business.ToArray();
        // PrepareWrite resolves source master identities without using SBRD display state.
        var plan = new TeacherGrowthRatePrepareWriteStage(universities).Execute(
            shaped, root.GetProperty("sourceSha256").GetString()!);

        int written;
        if (target == "json")
        {
            if (string.IsNullOrWhiteSpace(outputPath)) throw new InvalidDataException("JSON output path is required.");
            var preview = new {
                schema = "teacher6.raw-import-preview.v1", plan.SourceSha256,
                SourceSheet = TeacherGrowthRateContractBoundary.SheetName,
                rows = plan.Rows.Select(row => new {
                    row.Source.OriginalRowNumber, row.Source.Year, row.Source.UniversityId,
                    row.UniversityKey, row.Source.CurrentCount, row.Source.Nearly1Count,
                    row.Source.Nearly2Count, row.Source.Nearly3Count,
                    row.Source.CurrentRate, row.Source.Nearly1Rate, row.Source.Nearly2Rate,
                    row.Source.DataSource, row.Source.Regular, SerialKey = 1,
                    row.Source.HaveData, row.Source.Active, TrxUserKey = "Robot", TrxUserSerialKey = 1
                }).ToArray()
            };
            using var stream = new FileStream(outputPath, FileMode.CreateNew, FileAccess.Write, FileShare.None);
            JsonSerializer.Serialize(stream, preview, new JsonSerializerOptions { WriteIndented = true });
            written = 0;
        }
        else if (target == "mssql")
            written = (persistence ?? throw new InvalidOperationException("MSSQL persistence is unavailable.")).Commit(plan);
        else throw new InvalidDataException("Unsupported teacher growth rate target.");
        return new(true, sourceRows.Count, written, plan.SourceSha256,
            TeacherGrowthRateContractBoundary.SheetName, target);
    }

    public static IReadOnlyList<TeacherGrowthRateSourceRow> Validate(SourceWorkbook workbook)
    {
        if (workbook.SheetName != TeacherGrowthRateContractBoundary.SheetName
            || !new TeacherGrowthRateContractBoundary().HasExpectedHeaders(workbook.Headers)
            || workbook.Rows.Count != 147)
            throw new InvalidDataException("教6 normalized source is not the approved 114 layout.");
        var result = new List<TeacherGrowthRateSourceRow>(147);
        foreach (var row in workbook.Rows)
        {
            if (row.Cells.Count != 12 || row.RowNumber != result.Count + 2
                || string.IsNullOrWhiteSpace(row.Cells[1]) || string.IsNullOrWhiteSpace(row.Cells[2])
                || string.IsNullOrWhiteSpace(row.Cells[4]))
                throw new InvalidDataException($"教6 normalized 第 {row.RowNumber} 列欄數或必填欄錯誤。");
            var c = row.Cells;
            result.Add(new(row.RowNumber, c[0], c[3], c[5], c[6], c[7], c[8], c[9], c[10], c[11]));
        }
        return result;
    }
}
