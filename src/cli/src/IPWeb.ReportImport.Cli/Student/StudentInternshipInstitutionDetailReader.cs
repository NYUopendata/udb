using System.Security.Cryptography;
using System.Text.Json;
using DocumentFormat.OpenXml.Packaging;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.ReportImport.Cli.Student;

public sealed partial class StudentInternshipInstitutionWorksheetReader
{
    private static StudentInternshipInstitutionSourceWorkbook ReadDetail(StudentInternshipInstitutionImportRequest request)
    {
        try
        {
            Require(request.SourceProfile == "institution-details-v1" && request.DataSource == "HEDB", "Explicit institution-details-v1 / HEDB profile is required.");
            Require(!string.IsNullOrWhiteSpace(request.SourceManifestPath) && !string.IsNullOrWhiteSpace(request.ConfigPath), "Manifest and normalization config are required.");
            using var document = JsonDocument.Parse(File.ReadAllText(request.SourceManifestPath!));
            var manifest = document.RootElement;
            if (manifest.TryGetProperty("validationReportPath", out _) || manifest.TryGetProperty("validationReportSha256", out _))
            {
                var verified = Infrastructure.Normalization.NormalizedWorkbookProvenance.Verify(request.FilePath, request.SourceManifestPath!, request.ConfigPath,
                    "student", StudentInternshipInstitutionHeaderMapBuilder.LegacyHeaders);
                Require(verified.OutputSheet == request.SheetName, "Requested output sheet differs.");
                Require(verified.Rows.All(row => row.OriginalRows.Count == 1), "Institution detail requires one original row per normalized row.");
                return new(request.FilePath, verified.OutputSheet, verified.Headers,
                    verified.Rows.Select(row => new StudentInternshipInstitutionWorksheetRow(row.RowNumber, row.Cells)).ToArray(),
                    "normalized_original_details_v1", request.SourceProfile, request.DataSource)
                {
                    OriginalRows = verified.Rows.ToDictionary(row => row.RowNumber, row => new StudentInternshipInstitutionOriginalRow(
                        verified.OriginalPath, verified.OriginalSheet, row.OriginalRows[0].RowNumber, row.OriginalRows[0].Cells))
                };
            }
            Require(manifest.GetProperty("schema").GetString() == "ipweb.student.normalized-sheet.v1", "Manifest schema mismatch.");
            Require(manifest.GetProperty("normalizationSuccess").GetBoolean(), "Normalization did not succeed.");
            string Text(string name) => manifest.GetProperty(name).GetString() ?? "";
            var sourcePath = Text("sourcePath");
            Require(Path.GetFullPath(sourcePath) != Path.GetFullPath(request.FilePath), "Canonical source and normalized output must be distinct files.");
            Require(Path.GetFullPath(Text("outputPath")) == Path.GetFullPath(request.FilePath), "Manifest output path mismatch.");
            Require(Text("outputSheet") == request.SheetName, "Manifest output sheet mismatch.");
            CheckHash(request.FilePath, Text("outputSha256"));
            CheckHash(sourcePath, Text("sourceSha256"));
            CheckHash(request.ConfigPath!, Text("configSha256"));
            using var configDocument = JsonDocument.Parse(File.ReadAllText(request.ConfigPath!));
            var config = configDocument.RootElement;
            Require(config.GetProperty("schema").GetString() == "ipweb.student.normalization-config.v1", "Config schema mismatch.");
            var mapping = config.GetProperty("mappings").EnumerateArray().Single(item => item.GetProperty("id").GetString() == Text("configId"));
            var headers = StudentInternshipInstitutionHeaderMapBuilder.LegacyHeaders;
            Require(mapping.GetProperty("headers").EnumerateArray().Select(item => item.GetString()).SequenceEqual(headers), "Config headers mismatch.");
            Require(manifest.GetProperty("headers").EnumerateArray().Select(item => item.GetString()).SequenceEqual(headers), "Manifest headers mismatch.");
            var count = manifest.GetProperty("dataRowCount").GetInt32();
            var rowMapping = manifest.GetProperty("sourceRowMapping");
            Require(rowMapping.GetProperty("kind").GetString() == "contiguous" && rowMapping.GetProperty("sourceStartRow").GetInt32() == 2 && rowMapping.GetProperty("outputStartRow").GetInt32() == 2 && rowMapping.GetProperty("count").GetInt32() == count, "Manifest row mapping mismatch.");
            Require(manifest.GetProperty("sourceDataStartRow").GetInt32() == 2 && manifest.GetProperty("sourceDataEndRow").GetInt32() == count + 1, "Manifest source range mismatch.");
            var canonical = ReadCanonicalRows(sourcePath, Text("sourceSheet"), count);
            var normalized = ReadCanonicalRows(request.FilePath, Text("outputSheet"), count);
            Require(canonical[0].Cells.SequenceEqual(headers) && normalized[0].Cells.SequenceEqual(headers), "Canonical header row mismatch.");
            for (var index = 0; index < canonical.Length; index++)
                Require(canonical[index].Cells.SequenceEqual(normalized[index].Cells), $"Canonical/output cell mismatch at row {index + 1}.");
            return new(request.FilePath, request.SheetName!, headers, normalized.Skip(1).ToArray(), "canonical_institution_details_v1", request.SourceProfile, request.DataSource);
        }
        catch (StudentInternshipInstitutionImportException) { throw; }
        catch (Exception ex) when (ex is not OutOfMemoryException)
        {
            throw new StudentInternshipInstitutionImportException([new("InvalidDetailManifest", ex.Message, null, null)]);
        }
    }

    private static StudentInternshipInstitutionWorksheetRow[] ReadCanonicalRows(string file, string sheetName, int count)
    {
        using var document = SpreadsheetDocument.Open(file, false);
        var workbook = document.WorkbookPart!;
        var sheet = SelectSheet(workbook, sheetName);
        var part = (WorksheetPart)workbook.GetPartById(sheet.Id!.Value!);
        var rows = ReadRows(workbook, part, preserveValues: true).ToArray();
        Require(rows.Length == count + 1, "Physical row count mismatch; no rows may be dropped.");
        for (var index = 0; index < rows.Length; index++)
        {
            Require(rows[index].RowNumber == index + 1 && rows[index].Cells.Count <= 15, "Canonical input requires contiguous rows and exactly 15 columns.");
            rows[index] = PadOrTrim(rows[index], 15);
        }
        return rows;
    }

    private static void CheckHash(string file, string expected)
    {
        using var stream = File.OpenRead(file);
        Require(Convert.ToHexString(SHA256.HashData(stream)).Equals(expected, StringComparison.OrdinalIgnoreCase), $"SHA256 mismatch: {file}");
    }

    private static void Require(bool condition, string message)
    {
        if (!condition) throw new StudentInternshipInstitutionImportException([new("InvalidDetailManifest", message, null, null)]);
    }
}
