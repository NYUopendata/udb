using System.Security.Cryptography;
using System.Text.Json;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;

namespace IPWeb.ReportImport.Cli.Infrastructure.Normalization;

public sealed record ProvenanceOriginalRow(int RowNumber, IReadOnlyList<string> Cells);
public sealed record ProvenanceOutputRow(int RowNumber, IReadOnlyList<string> Cells, IReadOnlyList<ProvenanceOriginalRow> OriginalRows);
public sealed record VerifiedNormalizedWorkbook(string OriginalPath, string OriginalSheet, string OutputPath,
    string OutputSheet, IReadOnlyList<string> Headers, IReadOnlyList<ProvenanceOutputRow> Rows);

/// <summary>驗證共用正規化產物與原件追溯紀錄；不重新執行欄位投影或數值轉換。</summary>
public static class NormalizedWorkbookProvenance
{
    public static VerifiedNormalizedWorkbook Verify(string file, string manifestPath, string? configPath,
        string domain, IReadOnlyList<string>? expectedHeaders = null)
    {
        using var manifestDocument = JsonDocument.Parse(File.ReadAllText(manifestPath));
        var m = manifestDocument.RootElement;
        Require(Text(m, "schema") == $"ipweb.{domain}.normalized-sheet.v1", "Manifest schema mismatch.");
        Require(m.GetProperty("normalizationSuccess").GetBoolean(), "Normalization did not succeed.");
        var originalPath = Text(m, "sourcePath");
        Require(Path.IsPathFullyQualified(originalPath) && Path.GetFullPath(originalPath) != Path.GetFullPath(file), "Original and output paths must be distinct.");
        Require(SamePath(file, Text(m, "outputPath")), "Output path binding mismatch.");
        configPath ??= Text(m, "configPath");
        CheckHash(originalPath, Text(m, "sourceSha256"));
        CheckHash(file, Text(m, "outputSha256"));
        CheckHash(configPath, Text(m, "configSha256"));
        var reportPath = Text(m, "validationReportPath");
        CheckHash(reportPath, Text(m, "validationReportSha256"));
        using var reportDocument = JsonDocument.Parse(File.ReadAllText(reportPath));
        using var configDocument = JsonDocument.Parse(File.ReadAllText(configPath));
        var report = reportDocument.RootElement;
        var config = configDocument.RootElement;
        Require(Text(config, "schema") == $"ipweb.{domain}.normalization-config.v1", "Config schema mismatch.");
        var mapping = config.GetProperty("mappings").EnumerateArray().Single(item => Text(item, "id") == Text(m, "configId"));
        if (m.TryGetProperty("configMapping", out var boundMapping))
            Require(System.Text.Json.Nodes.JsonNode.DeepEquals(System.Text.Json.Nodes.JsonNode.Parse(boundMapping.GetRawText()),
                System.Text.Json.Nodes.JsonNode.Parse(mapping.GetRawText())), "Manifest configMapping differs from selected config mapping.");
        Require(Text(report, "schema") == $"ipweb.{domain}.normalization-validation.v1" && report.GetProperty("success").GetBoolean(), "Validation report failed.");
        Require(report.GetProperty("checks").GetArrayLength() > 0 && report.GetProperty("checks").EnumerateArray().All(check => check.GetProperty("passed").GetBoolean()), "Validation report contains failed checks.");
        Require(SamePath(Text(report, "manifestPath"), manifestPath), "Report/manifest path mismatch.");
        foreach (var field in new[] { "sourcePath", "sourceSha256", "sourceSheet", "configSha256", "outputPath", "outputSha256" })
            Require(Text(report, field) == Text(m, field), $"Report {field} binding mismatch.");
        var headers = Strings(m.GetProperty("headers"));
        Require(headers.SequenceEqual(Strings(mapping.GetProperty("headers"))) && (expectedHeaders is null || headers.SequenceEqual(expectedHeaders)), "Declared standard headers mismatch.");
        Require(Text(mapping, "sheetName") == Text(m, "sourceSheet"), "Config source sheet mismatch.");
        var output = ReadRows(file, Text(m, "outputSheet"), standardOutput: true);
        Require(output.Values.All(row => row.Length <= headers.Length), "Standard output contains extra columns.");
        var count = m.GetProperty("dataRowCount").GetInt32();
        Require(count > 0 && output.Count == count + 1 && output.TryGetValue(1, out var header) && Pad(header, headers.Length).SequenceEqual(headers), "Output header/count mismatch.");
        var readableOriginal = originalPath;
        if (m.TryGetProperty("sourceConversion", out var conversion))
        {
            Require(Path.GetExtension(originalPath).Equals(".xls", StringComparison.OrdinalIgnoreCase)
                && Text(conversion, "kind") == "libreoffice_xls_to_xlsx" && !string.IsNullOrWhiteSpace(Text(conversion, "toolVersion")), "Unsupported source conversion.");
            var reportConversion = report.GetProperty("sourceConversion");
            foreach (var field in new[] { "kind", "toolVersion", "convertedPath", "convertedSha256" })
                Require(Text(conversion, field) == Text(reportConversion, field), "Report source conversion mismatch.");
            readableOriginal = Text(conversion, "convertedPath");
            Require(Path.IsPathFullyQualified(readableOriginal) && !SamePath(readableOriginal, originalPath) && !SamePath(readableOriginal, file), "Converted workbook path must be distinct.");
            CheckHash(readableOriginal, Text(conversion, "convertedSha256"));
        }
        else Require(!report.TryGetProperty("sourceConversion", out _), "Unbound source conversion report.");
        var original = ReadRows(readableOriginal, Text(m, "sourceSheet"));
        var originalRows = new Dictionary<int, ProvenanceOriginalRow>();
        foreach (var item in report.GetProperty("sourceDataRows").EnumerateArray())
        {
            var number = item.GetProperty("sourceRowNumber").GetInt32();
            var cells = Strings(item.GetProperty("sourceValues"));
            Require(original.TryGetValue(number, out var actual) && Pad(actual, cells.Length).SequenceEqual(cells), $"Original source ledger mismatch at row {number}.");
            Require(originalRows.TryAdd(number, new(number, cells)), "Duplicate source ledger row.");
        }
        var coordinates = RowCoordinates(m.GetProperty("sourceRowMapping"), count);
        var reportCoordinates = RowCoordinates(report.GetProperty("sourceRowMapping"), count);
        Require(coordinates.All(pair => reportCoordinates.TryGetValue(pair.Key, out var value) && value.SequenceEqual(pair.Value)), "Report row mapping mismatch.");
        Require(coordinates.Values.SelectMany(numbers => numbers).ToHashSet().SetEquals(originalRows.Keys), "Original ledger does not cover exactly the mapped source rows.");
        CheckColumnDeclarations(mapping, report, headers);
        var result = new List<ProvenanceOutputRow>();
        var seen = new HashSet<int>();
        foreach (var item in report.GetProperty("normalizedDataRows").EnumerateArray())
        {
            var number = item.GetProperty("outputRowNumber").GetInt32();
            var cells = Strings(item.GetProperty("outputValues"));
            var sourceRows = item.GetProperty("sourceRows").EnumerateArray().Select(value => value.GetInt32()).ToArray();
            Require(seen.Add(number) && cells.Length == headers.Length && output.TryGetValue(number, out var actual)
                && Pad(actual, headers.Length).SequenceEqual(cells), $"Normalized output ledger mismatch at row {number}.");
            Require(coordinates.TryGetValue(number, out var declared) && declared.SequenceEqual(sourceRows), "Output/source coordinate mismatch.");
            result.Add(new(number, cells, sourceRows.Select(row => originalRows[row]).ToArray()));
        }
        Require(result.Count == count && seen.SetEquals(Enumerable.Range(2, count)), "Output ledger coverage mismatch.");
        return new(originalPath, Text(m, "sourceSheet"), file, Text(m, "outputSheet"), headers, result.OrderBy(row => row.RowNumber).ToArray());
    }

    private static void CheckColumnDeclarations(JsonElement mapping, JsonElement report, string[] headers)
    {
        if (mapping.TryGetProperty("physicalProjection", out _) || mapping.TryGetProperty("unpivot", out _) || mapping.TryGetProperty("projection", out _))
        {
            Require(report.TryGetProperty("sourceRowLedger", out _), "Projection source ledger is required.");
            return;
        }
        var columns = mapping.TryGetProperty("columnMapping", out var declared)
            ? declared.EnumerateArray().Select(value => value.ValueKind == JsonValueKind.Null ? (int?)null : value.GetInt32()).ToArray()
            : Enumerable.Range(1, headers.Length).Select(value => (int?)value).ToArray();
        Require(columns.Length == headers.Length, "Column declaration width mismatch.");
        var ledger = report.GetProperty("columnMappings").EnumerateArray().ToArray();
        Require(ledger.Length == headers.Length, "Column ledger width mismatch.");
        for (var index = 0; index < columns.Length; index++)
        {
            var entry = ledger[index];
            var source = entry.GetProperty("sourceColumn");
            Require(entry.GetProperty("outputColumn").GetInt32() == index + 1 && Text(entry, "outputHeader") == headers[index]
                && (source.ValueKind == JsonValueKind.Null ? null : (int?)source.GetInt32()) == columns[index], "Column ledger declaration mismatch.");
            if (columns[index] is null)
            {
                var missing = mapping.GetProperty("missingColumns").EnumerateArray().Single(item => item.GetProperty("outputColumn").GetInt32() == index + 1);
                Require(Text(missing, "reason") == Text(entry, "reason"), "Missing-column reason mismatch.");
            }
        }
    }

    private static Dictionary<int, int[]> RowCoordinates(JsonElement mapping, int count)
    {
        var result = new Dictionary<int, int[]>();
        if (Text(mapping, "kind") == "contiguous")
        {
            Require(mapping.GetProperty("outputStartRow").GetInt32() == 2 && mapping.GetProperty("count").GetInt32() == count, "Contiguous row count mismatch.");
            var start = mapping.GetProperty("sourceStartRow").GetInt32();
            Require(start > 0, "Invalid source start row.");
            for (var index = 0; index < count; index++) result.Add(index + 2, [start + index]);
        }
        else
        {
            Require(Text(mapping, "kind") == "explicit", "Complete source row mapping is required.");
            foreach (var item in mapping.GetProperty("rows").EnumerateArray())
            {
                var rows = item.GetProperty("sourceRows").EnumerateArray().Select(value => value.GetInt32()).ToArray();
                Require(rows.Length > 0 && rows.All(row => row > 0) && rows.Distinct().Count() == rows.Length, "Invalid source row coordinates.");
                result.Add(item.GetProperty("outputRow").GetInt32(), rows);
            }
            Require(result.Count == count && result.Keys.ToHashSet().SetEquals(Enumerable.Range(2, count)), "Explicit row coverage mismatch.");
        }
        return result;
    }

    private static Dictionary<int, string[]> ReadRows(string path, string sheetName, bool standardOutput = false)
    {
        using var document = SpreadsheetDocument.Open(path, false);
        var book = document.WorkbookPart ?? throw new InvalidDataException("Missing workbook part.");
        var selected = book.Workbook.Sheets!.Elements<Sheet>().Single(sheet => sheet.Name?.Value == sheetName);
        var worksheet = ((WorksheetPart)book.GetPartById(selected.Id!.Value!)).Worksheet;
        Require(!standardOutput || !worksheet.Descendants<MergeCell>().Any(), "Standard output must not contain merged cells.");
        var shared = book.SharedStringTablePart?.SharedStringTable?.Elements<SharedStringItem>().Select(item => item.InnerText).ToArray() ?? [];
        var rows = new Dictionary<int, string[]>();
        foreach (var row in worksheet.Descendants<Row>())
        {
            var cells = new SortedDictionary<int, string>();
            foreach (var cell in row.Elements<Cell>())
            {
                Require(!standardOutput || (cell.CellFormula is null && cell.DataType is not null
                    && (cell.DataType.Value == CellValues.InlineString || cell.DataType.Value == CellValues.SharedString || cell.DataType.Value == CellValues.String)),
                    "Standard output requires text cells without formulas.");
                var column = 0;
                foreach (var c in (cell.CellReference?.Value ?? "").TakeWhile(char.IsLetter)) column = checked(column * 26 + char.ToUpperInvariant(c) - 'A' + 1);
                Require(column > 0, "Invalid physical cell coordinate.");
                var value = cell.CellValue?.InnerText ?? "";
                if (cell.DataType?.Value == CellValues.SharedString) value = shared[int.Parse(value)];
                else if (cell.DataType?.Value == CellValues.InlineString) value = cell.InlineString?.InnerText ?? "";
                Require(cells.TryAdd(column - 1, value), "Duplicate physical cell coordinate.");
            }
            var width = cells.Count == 0 ? 0 : cells.Keys.Max() + 1;
            Require(rows.TryAdd(checked((int)row.RowIndex!.Value), Enumerable.Range(0, width).Select(index => cells.GetValueOrDefault(index, "")).ToArray()), "Duplicate physical source row.");
        }
        return rows;
    }

    private static string[] Pad(IReadOnlyList<string> values, int width)
    {
        Require(values.Skip(width).All(string.IsNullOrEmpty), "Ledger omits nonempty source columns.");
        return Enumerable.Range(0, width).Select(index => index < values.Count ? values[index] : "").ToArray();
    }
    private static string[] Strings(JsonElement array) => array.EnumerateArray().Select(value => value.GetString() ?? "").ToArray();
    private static string Text(JsonElement element, string name) => element.GetProperty(name).GetString() ?? "";
    private static bool SamePath(string first, string second) => Path.GetFullPath(first) == Path.GetFullPath(second);
    private static void CheckHash(string file, string expected)
    {
        using var stream = File.OpenRead(file);
        Require(Convert.ToHexString(SHA256.HashData(stream)).Equals(expected, StringComparison.OrdinalIgnoreCase), $"SHA256 mismatch: {file}");
    }
    private static void Require(bool condition, string message)
    {
        if (!condition) throw new InvalidDataException(message);
    }
}
