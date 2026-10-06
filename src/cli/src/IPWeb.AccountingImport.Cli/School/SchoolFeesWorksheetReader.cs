using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.School;
using System.Security.Cryptography;
using System.Text.Json;

namespace IPWeb.AccountingImport.Cli.School;

public sealed class SchoolFeesWorksheetReader(Func<DateTime>? clock = null)
{
    public SchoolFeesWorkbook Read(ImportRequest request)
    {
        if (request.Target == ReportPersistenceTarget.Json && !string.IsNullOrWhiteSpace(request.OutputPath))
        {
            var output = Path.GetFullPath(request.OutputPath);
            if (File.Exists(output) || Directory.Exists(output) || new FileInfo(output).LinkTarget is not null)
                throw new FormatException("JSON output must be a new file; existing output is never overwritten.");
        }
        if (string.IsNullOrWhiteSpace(request.SourceManifestPath)) throw new FormatException("Source manifest is required.");
        using var manifest = JsonDocument.Parse(File.ReadAllText(request.SourceManifestPath));
        var provenance = manifest.RootElement;
        if (provenance.GetProperty("schema").GetString() != "ipweb.school.normalized-sheet.v1")
            throw new FormatException("Unsupported normalized manifest schema.");
        var sourcePath = RequireFile(provenance, "sourcePath");
        if (!Matches(sourcePath, provenance.GetProperty("sourceSha256").GetString()) ||
            !Matches(request.FilePath, provenance.GetProperty("outputSha256").GetString()))
            throw new FormatException("Source or normalized workbook hash mismatch.");
        var configPath = RequireFile(provenance, "configPath");
        if (!Matches(configPath, provenance.GetProperty("configSha256").GetString()))
            throw new FormatException("Normalization config hash mismatch.");
        using var config = JsonDocument.Parse(File.ReadAllText(configPath));
        if (config.RootElement.GetProperty("schema").GetString() != "ipweb.school.normalization-config.v1")
            throw new FormatException("Unsupported normalization config schema.");
        var configId = provenance.GetProperty("configId").GetString();
        var expectedHeaders = configId switch
        {
            "school-fees-charges-standards-hedb" => new[] { "學年度", "學校代碼", "學校名稱", "學系代碼", "學系名稱", "學制代碼", "學制班別", "學費收費基準", "雜費收費基準", "備註" },
            "school-fees-charges-standards-tvedb" => new[] { "學年度", "學校代碼", "學校名稱", "學系代碼", "學系名稱", "學制名稱", "學費收費基準", "雜費收費基準", "備註" },
            _ => throw new FormatException("Unsupported school fees normalized profile.")
        };
        var mappings = config.RootElement.GetProperty("mappings").EnumerateArray()
            .Where(m => m.GetProperty("id").GetString() == configId).ToArray();
        if (mappings.Length != 1 || !JsonElement.DeepEquals(mappings[0], provenance.GetProperty("configMapping")))
            throw new FormatException("Manifest config mapping does not match the verified config file.");
        var mapping = mappings[0];
        var sourceSheet = provenance.GetProperty("sourceSheet").GetString();
        var outputSheet = provenance.GetProperty("outputSheet").GetString();
        if (string.IsNullOrWhiteSpace(outputSheet) || sourceSheet != mapping.GetProperty("sheetName").GetString() ||
            outputSheet != sourceSheet || (request.SheetName is not null && request.SheetName != outputSheet) ||
            provenance.GetProperty("outputPath").GetString() != Path.GetFullPath(request.FilePath))
            throw new FormatException("Manifest workbook path or worksheet binding mismatch.");
        if (!provenance.GetProperty("headers").EnumerateArray().Select(h => h.GetString()).SequenceEqual(expectedHeaders) ||
            !mapping.GetProperty("headers").EnumerateArray().Select(h => h.GetString()).SequenceEqual(expectedHeaders))
            throw new FormatException("Normalized profile header binding mismatch.");
        var expectedRowCount = provenance.GetProperty("dataRowCount").GetInt32();
        if (expectedRowCount < 1) throw new FormatException("Normalized profile requires data rows.");
        using var doc = SpreadsheetDocument.Open(request.FilePath, false);
        var part = doc.WorkbookPart ?? throw new FormatException("Missing workbook part.");
        var sheets = part.Workbook?.Sheets?.Elements<Sheet>().ToArray() ?? [];
        var sheet = sheets.SingleOrDefault(s => s.Name?.Value == outputSheet);
        if (sheet?.Id?.Value is null) throw new FormatException("Worksheet not found.");
        var worksheet = (WorksheetPart)part.GetPartById(sheet.Id.Value);
        var shared = part.SharedStringTablePart?.SharedStringTable?.Elements<SharedStringItem>().Select(x => x.InnerText).ToArray() ?? [];
        var physicalRows = worksheet.Worksheet?.Descendants<Row>().ToArray() ?? [];
        if (worksheet.Worksheet!.Descendants<MergeCell>().Any() || worksheet.Worksheet.Descendants<CellFormula>().Any())
            throw new FormatException("Normalized workbook must not contain merged cells or formulas.");
        if (physicalRows.Length != expectedRowCount + 1)
            throw new FormatException("Normalized data row count does not match manifest.");
        for (var index = 0; index < physicalRows.Length; index++)
        {
            var row = physicalRows[index];
            if (row.RowIndex?.Value != (uint)index + 1)
                throw new FormatException("Normalized rows must be contiguous starting at row 1.");
            var cells = row.Elements<Cell>().ToArray();
            if (cells.Length != expectedHeaders.Length || cells.Select(c => c.CellReference?.Value).Distinct(StringComparer.Ordinal).Count() != cells.Length)
                throw new FormatException("Normalized rows must have exact column width and unique cell references.");
            for (var column = 0; column < cells.Length; column++)
                if (cells[column].CellReference?.Value != $"{(char)('A' + column)}{index + 1}")
                    throw new FormatException("Normalized cell references must match ordered row and column positions.");
            if (index > 0 && cells.All(c => c.DataType is null && c.CellValue is null && c.InlineString is null))
                throw new FormatException("Normalized workbook contains a physical blank data row.");
        }
        var headers = Decode(physicalRows[0], shared, trim: false);
        if (!headers.SequenceEqual(expectedHeaders)) throw new FormatException("Normalized workbook headers do not match the fixed profile.");
        var rows = physicalRows.Skip(1).Select(row => new SchoolFeesRawRow((int)row.RowIndex!.Value, Decode(row, shared))).ToList();
        return new(sourcePath, headers, rows, (clock ?? (() => DateTime.Now))().ToString("yyyy/MM/dd HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture));
    }

    private static string RequireFile(JsonElement manifest, string property)
    {
        var path = manifest.GetProperty(property).GetString();
        if (string.IsNullOrWhiteSpace(path) || !Path.IsPathFullyQualified(path) || !File.Exists(path))
            throw new FormatException($"Manifest {property} must be absolute and readable.");
        return path;
    }

    private static bool Matches(string path, string? expected)
    {
        using var stream = File.OpenRead(path);
        return expected is { Length: 64 } && string.Equals(Convert.ToHexString(SHA256.HashData(stream)), expected, StringComparison.OrdinalIgnoreCase);
    }

    private static string[] Decode(Row row, string[] shared, bool trim = true)
    {
        var values = new SortedDictionary<int, string>();
        foreach (var cell in row.Elements<Cell>())
        {
            var index = 0;
            foreach (var c in (cell.CellReference?.Value ?? "A").TakeWhile(char.IsLetter)) index = checked(index * 26 + char.ToUpperInvariant(c) - 'A' + 1);
            var text = cell.DataType?.Value == CellValues.SharedString
                ? shared[int.Parse(cell.CellValue?.InnerText ?? "-1")]
                : cell.DataType?.Value == CellValues.InlineString ? cell.InlineString?.InnerText ?? "" : cell.CellValue?.InnerText ?? "";
            values[index - 1] = trim ? text.Trim() : text;
        }
        return values.Count == 0 ? [] : Enumerable.Range(0, values.Keys.Max() + 1).Select(i => values.GetValueOrDefault(i, "")).ToArray();
    }
}
