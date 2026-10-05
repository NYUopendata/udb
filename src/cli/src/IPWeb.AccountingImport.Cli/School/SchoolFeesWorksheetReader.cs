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
        var sourcePath = provenance.GetProperty("sourcePath").GetString();
        if (string.IsNullOrWhiteSpace(sourcePath) || !Path.IsPathFullyQualified(sourcePath) || !File.Exists(sourcePath))
            throw new FormatException("Manifest original source path must be absolute and readable.");
        if (!Matches(sourcePath, provenance.GetProperty("sourceSha256").GetString()) ||
            !Matches(request.FilePath, provenance.GetProperty("outputSha256").GetString()))
            throw new FormatException("Source or normalized workbook hash mismatch.");
        using var doc = SpreadsheetDocument.Open(request.FilePath, false);
        var part = doc.WorkbookPart ?? throw new FormatException("Missing workbook part.");
        var sheets = part.Workbook?.Sheets?.Elements<Sheet>().ToArray() ?? [];
        var sheet = request.SheetName is null ? sheets.FirstOrDefault()
            : sheets.FirstOrDefault(s => s.Name?.Value == request.SheetName);
        if (sheet?.Id?.Value is null) throw new FormatException("Worksheet not found.");
        var worksheet = (WorksheetPart)part.GetPartById(sheet.Id.Value);
        var shared = part.SharedStringTablePart?.SharedStringTable?.Elements<SharedStringItem>().Select(x => x.InnerText).ToArray() ?? [];
        var physicalRows = worksheet.Worksheet?.Descendants<Row>().ToArray() ?? [];
        if (physicalRows.Length == 0) throw new FormatException("Empty worksheet.");
        var headers = Decode(physicalRows[0], shared);
        var rows = new List<SchoolFeesRawRow>();
        foreach (var row in physicalRows.Skip(1))
        {
            if (row.Elements<Cell>().All(c => c.DataType is null && c.CellValue is null && c.InlineString is null && c.CellFormula is null)) break;
            var cells = Decode(row, shared);
            rows.Add(new((int)(row.RowIndex?.Value ?? 0), cells));
        }
        return new(sourcePath, headers, rows, (clock ?? (() => DateTime.Now))().ToString("yyyy/MM/dd HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture));
    }

    private static bool Matches(string path, string? expected)
    {
        using var stream = File.OpenRead(path);
        return expected is { Length: 64 } && string.Equals(Convert.ToHexString(SHA256.HashData(stream)), expected, StringComparison.OrdinalIgnoreCase);
    }

    private static string[] Decode(Row row, string[] shared)
    {
        var values = new SortedDictionary<int, string>();
        foreach (var cell in row.Elements<Cell>())
        {
            var index = 0;
            foreach (var c in (cell.CellReference?.Value ?? "A").TakeWhile(char.IsLetter)) index = checked(index * 26 + char.ToUpperInvariant(c) - 'A' + 1);
            var text = cell.DataType?.Value == CellValues.SharedString
                ? shared[int.Parse(cell.CellValue?.InnerText ?? "-1")]
                : cell.DataType?.Value == CellValues.InlineString ? cell.InlineString?.InnerText ?? "" : cell.CellValue?.InnerText ?? "";
            values[index - 1] = text.Trim();
        }
        return values.Count == 0 ? [] : Enumerable.Range(0, values.Keys.Max() + 1).Select(i => values.GetValueOrDefault(i, "")).ToArray();
    }
}
