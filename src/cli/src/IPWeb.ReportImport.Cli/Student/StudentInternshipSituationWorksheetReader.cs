using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using IPWeb.ReportImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.ReportImport.Cli.Student;

public sealed class StudentInternshipSituationWorksheetReader
{
    private static readonly int[] SituationColumnOffsets = [0, 3, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20, 21, 22];

    public StudentInternshipSituationSourceWorkbook Read(StudentInternshipSituationImportRequest request)
    {
        if (request.SourceProfile is not null) return ReadPeriodDetails(request);
        if (!File.Exists(request.FilePath))
        {
            throw new StudentInternshipSituationImportException(
            [
                new("FileNotFound", $"File not found: {request.FilePath}", null, null),
            ]);
        }

        using var document = SpreadsheetDocument.Open(request.FilePath, false);
        var workbookPart = document.WorkbookPart ?? throw new StudentInternshipSituationImportException(
        [
            new("InvalidWorkbook", "Workbook part is missing.", null, null),
        ]);

        var sheet = SelectSheet(workbookPart, request.SheetName);
        var worksheetPart = (WorksheetPart)workbookPart.GetPartById(sheet.Id!.Value!);
        var rows = ReadRows(workbookPart, worksheetPart).ToArray();
        if (rows.Length == 0)
        {
            throw new StudentInternshipSituationImportException(
            [
                new("EmptyWorksheet", $"Worksheet '{sheet.Name}' has no rows.", null, null),
            ]);
        }

        var sheetName = sheet.Name?.Value ?? request.SheetName ?? "Sheet1";
        if (TryReadFlatWorkbook(request.FilePath, sheetName, rows, out var flatWorkbook))
        {
            return flatWorkbook;
        }

        if (TryReadSituationWorkbook(request.FilePath, sheetName, rows, out var rawWorkbook))
        {
            return rawWorkbook;
        }

        return ReadFallbackWorkbook(request.FilePath, sheetName, rows);
    }

    internal const string PeriodDetailsProfile = "period-details-v1";
    internal static readonly string[] PeriodDetailsHeaders = ["學年度", "學校代碼", "學校名稱", "學系代碼", "學系名稱", "學制名稱", "實習期間", "人次男", "人次女", "實習時數"];

    private static StudentInternshipSituationSourceWorkbook ReadPeriodDetails(StudentInternshipSituationImportRequest request)
    {
        try
        {
            if (request.SourceProfile != PeriodDetailsProfile || request.DataSource != "HEDB"
                || string.IsNullOrWhiteSpace(request.SourceManifestPath) || string.IsNullOrWhiteSpace(request.ConfigPath))
                throw new InvalidDataException("period-details-v1 requires --data-source HEDB, --manifest and --config.");
            var verified = Infrastructure.Normalization.NormalizedWorkbookProvenance.Verify(request.FilePath,
                request.SourceManifestPath, request.ConfigPath, "student", PeriodDetailsHeaders);
            using var manifest = System.Text.Json.JsonDocument.Parse(File.ReadAllText(request.SourceManifestPath));
            using var config = System.Text.Json.JsonDocument.Parse(File.ReadAllText(request.ConfigPath));
            var id = manifest.RootElement.GetProperty("configId").GetString();
            var mapping = config.RootElement.GetProperty("mappings").EnumerateArray().Single(m => m.GetProperty("id").GetString() == id);
            if (mapping.GetProperty("target").GetProperty("dataSource").GetString() != request.DataSource
                || request.SheetName is not null && request.SheetName != verified.OutputSheet
                || verified.Rows.Any(row => row.OriginalRows.Count != 1))
                throw new InvalidDataException("Declared HEDB source, standard worksheet or original row binding differs.");
            return new(verified.OriginalPath, verified.OutputSheet, verified.Headers,
                verified.Rows.Select(row => new StudentInternshipSituationWorksheetRow(row.OriginalRows[0].RowNumber, row.Cells)).ToArray(), PeriodDetailsProfile)
            {
                OriginalRows = verified.Rows.ToDictionary(row => row.OriginalRows[0].RowNumber,
                    row => new StudentInternshipSituationOriginalRow(verified.OriginalPath, verified.OriginalSheet, row.OriginalRows[0].RowNumber, row.OriginalRows[0].Cells))
            };
        }
        catch (Exception ex) when (ex is not OutOfMemoryException)
        {
            throw new StudentInternshipSituationImportException([new("InvalidNormalizedInput", ex.Message, null, null)]);
        }
    }

    private static bool TryReadFlatWorkbook(
        string filePath,
        string sheetName,
        IReadOnlyList<StudentInternshipSituationWorksheetRow> rows,
        out StudentInternshipSituationSourceWorkbook workbook)
    {
        for (var index = 0; index < rows.Count; index++)
        {
            var headers = TrimTrailingEmpty(rows[index].Cells).ToArray();
            if (headers.Length == 0 || !StudentInternshipSituationHeaderMapBuilder.ContainsAllRequiredHeaders(headers))
            {
                continue;
            }

            workbook = new StudentInternshipSituationSourceWorkbook(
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

    private static bool TryReadSituationWorkbook(
        string filePath,
        string sheetName,
        IReadOnlyList<StudentInternshipSituationWorksheetRow> rows,
        out StudentInternshipSituationSourceWorkbook workbook)
    {
        for (var rowIndex = 0; rowIndex < rows.Count; rowIndex++)
        {
            var startColumn = FindSituationHeaderStart(rows[rowIndex].Cells);
            if (startColumn < 0)
            {
                continue;
            }

            var mappedRows = new List<StudentInternshipSituationWorksheetRow>();
            for (var dataIndex = rowIndex + 3; dataIndex < rows.Count; dataIndex++)
            {
                var source = rows[dataIndex];
                if (IsBlank(source.Cells) || IsMetadataRow(source.Cells))
                {
                    break;
                }

                var cells = SituationColumnOffsets
                    .Select(offset => GetCell(source.Cells, startColumn + offset))
                    .ToArray();

                if (IsBlank(cells))
                {
                    break;
                }

                if (string.IsNullOrWhiteSpace(cells[0]) && cells.Skip(1).All(string.IsNullOrWhiteSpace))
                {
                    continue;
                }

                mappedRows.Add(new StudentInternshipSituationWorksheetRow(source.RowNumber, cells));
            }

            workbook = new StudentInternshipSituationSourceWorkbook(
                filePath,
                sheetName,
                StudentInternshipSituationHeaderMapBuilder.LegacyHeaders,
                mappedRows,
                "student_internship_situation_header_block");
            return true;
        }

        workbook = default!;
        return false;
    }

    private static StudentInternshipSituationSourceWorkbook ReadFallbackWorkbook(
        string filePath,
        string sheetName,
        IReadOnlyList<StudentInternshipSituationWorksheetRow> rows)
    {
        var headerIndex = Array.FindIndex(rows.ToArray(), row => CountNonBlankCells(row.Cells) >= 2);
        if (headerIndex < 0)
        {
            headerIndex = 0;
        }

        var headers = TrimTrailingEmpty(rows[headerIndex].Cells).ToArray();
        return new StudentInternshipSituationSourceWorkbook(
            filePath,
            sheetName,
            headers,
            ReadDataRows(rows, headerIndex + 1, headers.Length).ToArray(),
            "unknown");
    }

    private static int FindSituationHeaderStart(IReadOnlyList<string> cells)
    {
        for (var index = 0; index < cells.Count; index++)
        {
            if (!string.Equals(HeaderMapBuilder.Normalize(cells[index]), HeaderMapBuilder.Normalize("學年度"), StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            var normalizedCandidate = cells.Skip(index).Select(HeaderMapBuilder.Normalize).ToArray();
            if (normalizedCandidate.Contains(HeaderMapBuilder.Normalize("寒假實習"), StringComparer.OrdinalIgnoreCase) &&
                (normalizedCandidate.Contains(HeaderMapBuilder.Normalize("暑期實習"), StringComparer.OrdinalIgnoreCase) ||
                 normalizedCandidate.Contains(HeaderMapBuilder.Normalize("暑假實習"), StringComparer.OrdinalIgnoreCase)) &&
                normalizedCandidate.Contains(HeaderMapBuilder.Normalize("全學年實習"), StringComparer.OrdinalIgnoreCase))
            {
                return index;
            }
        }

        return -1;
    }

    private static IEnumerable<StudentInternshipSituationWorksheetRow> ReadDataRows(
        IReadOnlyList<StudentInternshipSituationWorksheetRow> rows,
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
        var workbook = workbookPart.Workbook ?? throw new StudentInternshipSituationImportException(
        [
            new("InvalidWorkbook", "Workbook metadata is missing.", null, null),
        ]);
        var sheets = workbook.Sheets?.Elements<Sheet>().ToArray() ?? [];
        if (sheets.Length == 0)
        {
            throw new StudentInternshipSituationImportException(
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
            ?? throw new StudentInternshipSituationImportException(
            [
                new("SheetNotFound", $"Worksheet '{sheetName}' was not found.", null, null),
            ]);
    }

    private static IEnumerable<StudentInternshipSituationWorksheetRow> ReadRows(WorkbookPart workbookPart, WorksheetPart worksheetPart)
    {
        var worksheet = worksheetPart.Worksheet ?? throw new StudentInternshipSituationImportException(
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
                yield return new StudentInternshipSituationWorksheetRow((int)(row.RowIndex?.Value ?? 0), []);
                continue;
            }

            var values = new string[maxIndex + 1];
            for (var index = 0; index <= maxIndex; index++)
            {
                values[index] = cells.GetValueOrDefault(index, string.Empty);
            }

            yield return new StudentInternshipSituationWorksheetRow((int)(row.RowIndex?.Value ?? 0), values);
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

    private static StudentInternshipSituationWorksheetRow PadOrTrim(StudentInternshipSituationWorksheetRow row, int columnCount)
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
                firstValue.StartsWith("資料來源", StringComparison.Ordinal) ||
                firstValue.StartsWith("註", StringComparison.Ordinal));
    }

    private static int ColumnIndex(string? cellReference)
    {
        if (string.IsNullOrWhiteSpace(cellReference))
        {
            return 0;
        }

        var result = 0;
        foreach (var value in cellReference)
        {
            if (!char.IsLetter(value))
            {
                break;
            }

            result = checked(result * 26 + (char.ToUpperInvariant(value) - 'A' + 1));
        }

        return Math.Max(0, result - 1);
    }
}

