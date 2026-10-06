using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.School;

namespace IPWeb.AccountingImport.Cli.School;

public sealed class TeacherTeachingRatioWorksheetReader
{
    private static readonly int[] CourseNetworkColumnOffsets = [0, 1, 4, 6, 7, 8, 9, 10, 11];

    public TeacherTeachingRatioSourceWorkbook Read(TeacherTeachingRatioImportRequest request)
    {
        var originalPath = ValidateManifest(request, out var projected);
        if (!File.Exists(request.FilePath))
        {
            throw new SchoolImportException(
            [
                new("FileNotFound", $"File not found: {request.FilePath}", null, null),
            ]);
        }

        using var document = SpreadsheetDocument.Open(request.FilePath, false);
        var workbookPart = document.WorkbookPart ?? throw new SchoolImportException(
        [
            new("InvalidWorkbook", "Workbook part is missing.", null, null),
        ]);

        var sheet = SelectSheet(workbookPart, request.SheetName);
        var worksheetPart = (WorksheetPart)workbookPart.GetPartById(sheet.Id!.Value!);
        var rows = ReadRows(workbookPart, worksheetPart).ToArray();
        if (rows.Length == 0)
        {
            throw new SchoolImportException(
            [
                new("EmptyWorksheet", $"Worksheet '{sheet.Name}' has no rows.", null, null),
            ]);
        }

        var sheetName = sheet.Name?.Value ?? request.SheetName ?? "Sheet1";
        if (TryReadFlatWorkbook(originalPath, sheetName, rows, out var flatWorkbook))
        {
            return RestoreProjectionRows(request, flatWorkbook);
        }

        if (projected) throw new SchoolImportException([new("InvalidSourceManifest", "Output headers mismatch: projection requires the declared flat worksheet.", null, null)]);

        if (TryReadCourseNetworkWorkbook(originalPath, sheetName, rows, out var courseNetworkWorkbook))
        {
            return courseNetworkWorkbook;
        }

        return ReadFallbackWorkbook(originalPath, sheetName, rows);
    }

    private static string ValidateManifest(TeacherTeachingRatioImportRequest request, out bool projected)
    {
        projected = false;
        if (string.IsNullOrWhiteSpace(request.SourceManifestPath)) return request.FilePath;
        try
        {
            using var document = JsonDocument.Parse(File.ReadAllText(request.SourceManifestPath));
            var root = document.RootElement;
            projected = root.GetProperty("schema").GetString() == "ipweb.school.normalized-sheet.v1";
            if (!projected && root.GetProperty("schema").GetString() != "ipweb.school.teacher-teaching-ratio.source-manifest.v1") throw new InvalidDataException("Manifest schema mismatch.");
            var original = root.GetProperty("sourcePath").GetString()!;
            var output = root.GetProperty("outputPath").GetString()!;
            var paths = projected
                ? new[] { original, output, Path.GetFullPath(request.SourceManifestPath), root.GetProperty("configPath").GetString()! }
                : new[] { original, output, Path.GetFullPath(request.SourceManifestPath) };
            if (paths.Any(p => !Path.IsPathFullyQualified(p)) || paths.Select(Path.GetFullPath).Distinct(StringComparer.Ordinal).Count() != paths.Length || Path.GetFullPath(output) != Path.GetFullPath(request.FilePath)) throw new InvalidDataException("Manifest paths must be distinct absolute paths matching input.");
            foreach (var path in paths)
            {
                if (new FileInfo(path).LinkTarget is not null) throw new InvalidDataException("Symlinks are not supported.");
                for (var parent = Directory.GetParent(path); parent is not null; parent = parent.Parent)
                    if (parent.LinkTarget is not null) throw new InvalidDataException("Symlink directories are not supported.");
            }
            var sourceBytes = File.ReadAllBytes(original);
            var outputBytes = File.ReadAllBytes(output);
            var sourceHash = Convert.ToHexString(SHA256.HashData(sourceBytes));
            var outputHash = Convert.ToHexString(SHA256.HashData(outputBytes));
            if (!sourceHash.Equals(root.GetProperty("sourceSha256").GetString(), StringComparison.OrdinalIgnoreCase) || !outputHash.Equals(root.GetProperty("outputSha256").GetString(), StringComparison.OrdinalIgnoreCase)) throw new InvalidDataException("Source and normalized SHA mismatch.");
            if (projected) ValidateProjectionConfig(root);
            else if (!sourceBytes.AsSpan().SequenceEqual(outputBytes)) throw new InvalidDataException("Source and normalized bytes mismatch.");
            return original;
        }
        catch (Exception ex) when (ex is InvalidDataException or IOException or UnauthorizedAccessException or JsonException or InvalidOperationException or KeyNotFoundException or ArgumentException)
        {
            throw new SchoolImportException([new("InvalidSourceManifest", ex.Message, null, null)]);
        }
    }

    private static void ValidateProjectionConfig(JsonElement root)
    {
        if (root.GetProperty("projectionVersion").GetInt32() != 1) throw new InvalidDataException("Projection version mismatch.");
        var configPath = root.GetProperty("configPath").GetString()!;
        var bytes = File.ReadAllBytes(configPath);
        if (!Convert.ToHexString(SHA256.HashData(bytes)).Equals(root.GetProperty("configSha256").GetString(), StringComparison.OrdinalIgnoreCase)) throw new InvalidDataException("Config SHA mismatch.");
        using var config = JsonDocument.Parse(bytes);
        if (config.RootElement.GetProperty("schema").GetString() != "ipweb.school.normalization-config.v1") throw new InvalidDataException("Config schema mismatch.");
        var id = root.GetProperty("configId").GetString()!;
        var mappings = config.RootElement.GetProperty("mappings").EnumerateArray().Where(m => m.GetProperty("id").GetString() == id).ToArray();
        if (!id.StartsWith("school17-", StringComparison.Ordinal) || mappings.Length != 1) throw new InvalidDataException("Config mapping not found.");
        var mapping = mappings[0];
        if (!JsonNode.DeepEquals(JsonNode.Parse(mapping.GetRawText()), JsonNode.Parse(root.GetProperty("configMapping").GetRawText()))) throw new InvalidDataException("Config mapping mismatch.");
        if (mapping.GetProperty("target").GetProperty("table").GetString() != "SIRD_REGULAR_ADJUNCT_TEACHER_RATIO") throw new InvalidDataException("Config target mismatch.");
        if (!mapping.TryGetProperty("projection", out _) || mapping.GetProperty("sheetName").GetString() != root.GetProperty("sourceSheet").GetString()) throw new InvalidDataException("Config mapping mismatch.");
        var headers = root.GetProperty("headers").EnumerateArray().Select(x => x.GetString()).ToArray();
        if (!headers.SequenceEqual(TeacherTeachingRatioHeaderMapBuilder.LegacyHeaders) || !mapping.GetProperty("headers").EnumerateArray().Select(x => x.GetString()).SequenceEqual(headers)) throw new InvalidDataException("Output headers mismatch.");
    }

    private static TeacherTeachingRatioSourceWorkbook RestoreProjectionRows(TeacherTeachingRatioImportRequest request, TeacherTeachingRatioSourceWorkbook workbook)
    {
        if (string.IsNullOrWhiteSpace(request.SourceManifestPath)) return workbook;
        try
        {
            using var manifest = JsonDocument.Parse(File.ReadAllText(request.SourceManifestPath));
            var root = manifest.RootElement;
            if (root.GetProperty("schema").GetString() != "ipweb.school.normalized-sheet.v1") return workbook;
            if (root.GetProperty("outputSheet").GetString() != workbook.SheetName) throw new InvalidDataException("Output sheet mismatch.");
            if (root.GetProperty("dataRowCount").GetInt32() != workbook.Rows.Count) throw new InvalidDataException("Output row count mismatch.");
            if (!root.GetProperty("headers").EnumerateArray().Select(x => x.GetString()).SequenceEqual(workbook.Headers)) throw new InvalidDataException("Output headers mismatch.");
            var sourceRows = root.GetProperty("sourceRowNumbers").EnumerateArray().Select(x => x.GetInt32()).ToArray();
            var headerRows = root.GetProperty("sourceHeaderRows").EnumerateArray().Select(x => x.GetInt32()).ToArray();
            if (headerRows.Length == 0 || sourceRows.Length != workbook.Rows.Count || sourceRows.Any(n => n <= headerRows.Max()) || !sourceRows.SequenceEqual(sourceRows.Distinct().Order())) throw new InvalidDataException("Source row mapping mismatch.");
            return workbook with { Rows = workbook.Rows.Select((row, index) => row with { RowNumber = sourceRows[index] }).ToArray() };
        }
        catch (Exception ex) when (ex is InvalidDataException or IOException or UnauthorizedAccessException or JsonException or InvalidOperationException or KeyNotFoundException or ArgumentException)
        {
            throw new SchoolImportException([new("InvalidSourceManifest", ex.Message, null, null)]);
        }
    }

    private static bool TryReadFlatWorkbook(
        string filePath,
        string sheetName,
        IReadOnlyList<TeacherTeachingRatioWorksheetRow> rows,
        out TeacherTeachingRatioSourceWorkbook workbook)
    {
        for (var index = 0; index < rows.Count; index++)
        {
            var headers = TrimTrailingEmpty(rows[index].Cells).ToArray();
            if (headers.Length == 0 || !TeacherTeachingRatioHeaderMapBuilder.ContainsAllRequiredHeaders(headers))
            {
                continue;
            }

            workbook = new TeacherTeachingRatioSourceWorkbook(
                filePath,
                sheetName,
                headers,
                ReadDataRows(rows, index + 1, headers.Length).ToArray(),
                "importexcel_flat_headers");
            return true;
        }

        workbook = default!;
        return false;
    }

    private static bool TryReadCourseNetworkWorkbook(
        string filePath,
        string sheetName,
        IReadOnlyList<TeacherTeachingRatioWorksheetRow> rows,
        out TeacherTeachingRatioSourceWorkbook workbook)
    {
        for (var rowIndex = 0; rowIndex < rows.Count; rowIndex++)
        {
            var startColumn = FindCourseNetworkHeaderStart(rows[rowIndex].Cells);
            if (startColumn < 0)
            {
                continue;
            }

            var mappedRows = new List<TeacherTeachingRatioWorksheetRow>();
            for (var dataIndex = rowIndex + 3; dataIndex < rows.Count; dataIndex++)
            {
                var source = rows[dataIndex];
                if (IsBlank(source.Cells) || IsMetadataRow(source.Cells))
                {
                    break;
                }

                var cells = CourseNetworkColumnOffsets
                    .Select(offset => GetCell(source.Cells, startColumn + offset))
                    .ToArray();

                if (IsBlank(cells))
                {
                    break;
                }

                if (string.IsNullOrWhiteSpace(cells[0]) &&
                    cells.Skip(3).All(string.IsNullOrWhiteSpace))
                {
                    continue;
                }

                mappedRows.Add(new TeacherTeachingRatioWorksheetRow(source.RowNumber, cells));
            }

            workbook = new TeacherTeachingRatioSourceWorkbook(
                filePath,
                sheetName,
                TeacherTeachingRatioHeaderMapBuilder.LegacyHeaders,
                mappedRows,
                "course_network_school17_header_block");
            return true;
        }

        workbook = default!;
        return false;
    }

    private static TeacherTeachingRatioSourceWorkbook ReadFallbackWorkbook(
        string filePath,
        string sheetName,
        IReadOnlyList<TeacherTeachingRatioWorksheetRow> rows)
    {
        var headerIndex = Array.FindIndex(rows.ToArray(), row => CountNonBlankCells(row.Cells) >= 2);
        if (headerIndex < 0)
        {
            headerIndex = 0;
        }

        var headers = TrimTrailingEmpty(rows[headerIndex].Cells).ToArray();
        return new TeacherTeachingRatioSourceWorkbook(
            filePath,
            sheetName,
            headers,
            ReadDataRows(rows, headerIndex + 1, headers.Length).ToArray(),
            "unknown");
    }

    private static int FindCourseNetworkHeaderStart(IReadOnlyList<string> cells)
    {
        for (var index = 0; index < cells.Count; index++)
        {
            if (!string.Equals(HeaderMapBuilder.Normalize(cells[index]), HeaderMapBuilder.Normalize("學年度"), StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            if (string.Equals(HeaderMapBuilder.Normalize(GetCell(cells, index + 1)), HeaderMapBuilder.Normalize("學期"), StringComparison.OrdinalIgnoreCase) &&
                cells.Skip(index).Take(12).Any(cell => HeaderMapBuilder.Normalize(cell).Contains(HeaderMapBuilder.Normalize("學校統計處代碼"), StringComparison.OrdinalIgnoreCase)) &&
                cells.Skip(index).Take(12).Any(cell => HeaderMapBuilder.Normalize(cell).Contains(HeaderMapBuilder.Normalize("全校課程數"), StringComparison.OrdinalIgnoreCase)))
            {
                return index;
            }
        }

        return -1;
    }

    private static IEnumerable<TeacherTeachingRatioWorksheetRow> ReadDataRows(
        IReadOnlyList<TeacherTeachingRatioWorksheetRow> rows,
        int startIndex,
        int columnCount)
    {
        for (var index = startIndex; index < rows.Count; index++)
        {
            var row = PadOrTrim(rows[index], columnCount);
            if (IsBlank(row.Cells) || IsMetadataRow(row.Cells))
            {
                break;
            }

            yield return row;
        }
    }

    private static Sheet SelectSheet(WorkbookPart workbookPart, string? sheetName)
    {
        var workbook = workbookPart.Workbook ?? throw new SchoolImportException(
        [
            new("InvalidWorkbook", "Workbook metadata is missing.", null, null),
        ]);
        var sheets = workbook.Sheets?.Elements<Sheet>().ToArray() ?? [];
        if (sheets.Length == 0)
        {
            throw new SchoolImportException(
            [
                new("MissingWorksheet", "Workbook has no worksheets.", null, null),
            ]);
        }

        if (string.IsNullOrWhiteSpace(sheetName))
        {
            return sheets[0];
        }

        return sheets.FirstOrDefault(sheet => string.Equals(sheet.Name?.Value, sheetName, StringComparison.Ordinal))
            ?? sheets.FirstOrDefault(sheet => string.Equals(sheet.Name?.Value?.Trim(), sheetName.Trim(), StringComparison.Ordinal))
            ?? throw new SchoolImportException(
            [
                new("SheetNotFound", $"Worksheet '{sheetName}' was not found.", null, null),
            ]);
    }

    private static IEnumerable<TeacherTeachingRatioWorksheetRow> ReadRows(WorkbookPart workbookPart, WorksheetPart worksheetPart)
    {
        var worksheet = worksheetPart.Worksheet ?? throw new SchoolImportException(
        [
            new("InvalidWorksheet", "Worksheet metadata is missing.", null, null),
        ]);

        foreach (var row in worksheet.Descendants<Row>())
        {
            var cells = new Dictionary<int, string>();
            var maxIndex = -1;
            foreach (var cell in row.Elements<Cell>())
            {
                var columnIndex = ColumnIndex(cell.CellReference?.Value);
                maxIndex = Math.Max(maxIndex, columnIndex);
                cells[columnIndex] = GetCellText(workbookPart, cell).Trim();
            }

            if (maxIndex < 0)
            {
                yield return new TeacherTeachingRatioWorksheetRow((int)(row.RowIndex?.Value ?? 0), []);
                continue;
            }

            var values = new string[maxIndex + 1];
            for (var index = 0; index <= maxIndex; index++)
            {
                values[index] = cells.GetValueOrDefault(index, string.Empty);
            }

            yield return new TeacherTeachingRatioWorksheetRow((int)(row.RowIndex?.Value ?? 0), values);
        }
    }

    private static string GetCellText(WorkbookPart workbookPart, Cell cell)
    {
        if (cell.DataType?.Value == CellValues.SharedString &&
            int.TryParse(cell.CellValue?.InnerText, out var sharedStringIndex))
        {
            var sharedStringTable = workbookPart.SharedStringTablePart?.SharedStringTable;
            return sharedStringTable?
                .Elements<SharedStringItem>()
                .ElementAtOrDefault(sharedStringIndex)
                ?.InnerText ?? string.Empty;
        }

        if (cell.DataType?.Value == CellValues.InlineString)
        {
            return cell.InlineString?.InnerText ?? string.Empty;
        }

        if (cell.DataType?.Value == CellValues.Boolean)
        {
            return cell.CellValue?.InnerText == "1" ? "TRUE" : "FALSE";
        }

        return cell.CellValue?.InnerText ?? cell.InnerText ?? string.Empty;
    }

    private static TeacherTeachingRatioWorksheetRow PadOrTrim(TeacherTeachingRatioWorksheetRow row, int columnCount)
    {
        var values = new string[columnCount];
        for (var index = 0; index < columnCount; index++)
        {
            values[index] = index < row.Cells.Count ? row.Cells[index] : string.Empty;
        }

        return row with { Cells = values };
    }

    private static IEnumerable<string> TrimTrailingEmpty(IReadOnlyList<string> values)
    {
        var last = values.Count - 1;
        while (last >= 0 && string.IsNullOrWhiteSpace(values[last]))
        {
            last--;
        }

        for (var index = 0; index <= last; index++)
        {
            yield return values[index];
        }
    }

    private static string GetCell(IReadOnlyList<string> cells, int index)
        => index >= 0 && index < cells.Count ? cells[index].Trim() : string.Empty;

    private static bool IsBlank(IReadOnlyList<string> values) => values.All(string.IsNullOrWhiteSpace);

    private static int CountNonBlankCells(IReadOnlyList<string> values)
        => values.Count(value => !string.IsNullOrWhiteSpace(value));

    private static bool IsMetadataRow(IReadOnlyList<string> values)
    {
        var firstValue = values.FirstOrDefault(value => !string.IsNullOrWhiteSpace(value))?.Trim();
        return firstValue is not null &&
               (firstValue.StartsWith("統計說明", StringComparison.Ordinal) ||
                firstValue.StartsWith("備註", StringComparison.Ordinal) ||
                firstValue.StartsWith("資料來源", StringComparison.Ordinal));
    }

    private static int ColumnIndex(string? cellReference)
    {
        if (string.IsNullOrWhiteSpace(cellReference))
        {
            return 0;
        }

        var index = 0;
        foreach (var current in cellReference.TakeWhile(char.IsLetter))
        {
            index *= 26;
            index += char.ToUpperInvariant(current) - 'A' + 1;
        }

        return Math.Max(index - 1, 0);
    }
}
