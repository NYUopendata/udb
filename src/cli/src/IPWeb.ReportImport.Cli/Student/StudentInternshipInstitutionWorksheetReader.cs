using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using IPWeb.ReportImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.ReportImport.Cli.Student;

public sealed partial class StudentInternshipInstitutionWorksheetReader
{
    private static readonly int[] InternshipInstitutionColumnOffsets = [0, 3, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17];

    public StudentInternshipInstitutionSourceWorkbook Read(StudentInternshipInstitutionImportRequest request)
    {
        if (request.SourceProfile is not null) return ReadDetail(request);

        if (!File.Exists(request.FilePath))
        {
            throw new StudentInternshipInstitutionImportException(
            [
                new("FileNotFound", $"File not found: {request.FilePath}", null, null),
            ]);
        }

        using var document = SpreadsheetDocument.Open(request.FilePath, false);
        var workbookPart = document.WorkbookPart ?? throw new StudentInternshipInstitutionImportException(
        [
            new("InvalidWorkbook", "Workbook part is missing.", null, null),
        ]);

        var sheet = SelectSheet(workbookPart, request.SheetName);
        var worksheetPart = (WorksheetPart)workbookPart.GetPartById(sheet.Id!.Value!);
        var rows = ReadRows(workbookPart, worksheetPart).ToArray();
        if (rows.Length == 0)
        {
            throw new StudentInternshipInstitutionImportException(
            [
                new("EmptyWorksheet", $"Worksheet '{sheet.Name}' has no rows.", null, null),
            ]);
        }

        var sheetName = sheet.Name?.Value ?? request.SheetName ?? "Sheet1";
        if (TryReadFlatWorkbook(request.FilePath, sheetName, rows, out var flatWorkbook))
        {
            return flatWorkbook;
        }

        if (TryReadInternshipInstitutionWorkbook(request.FilePath, sheetName, rows, out var rawWorkbook))
        {
            return rawWorkbook;
        }

        return ReadFallbackWorkbook(request.FilePath, sheetName, rows);
    }

    private static bool TryReadFlatWorkbook(
        string filePath,
        string sheetName,
        IReadOnlyList<StudentInternshipInstitutionWorksheetRow> rows,
        out StudentInternshipInstitutionSourceWorkbook workbook)
    {
        for (var index = 0; index < rows.Count; index++)
        {
            var headers = TrimTrailingEmpty(rows[index].Cells).ToArray();
            if (headers.Length == 0 || !StudentInternshipInstitutionHeaderMapBuilder.ContainsAllRequiredHeaders(headers))
            {
                continue;
            }

            workbook = new StudentInternshipInstitutionSourceWorkbook(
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

    private static bool TryReadInternshipInstitutionWorkbook(
        string filePath,
        string sheetName,
        IReadOnlyList<StudentInternshipInstitutionWorksheetRow> rows,
        out StudentInternshipInstitutionSourceWorkbook workbook)
    {
        for (var rowIndex = 0; rowIndex < rows.Count; rowIndex++)
        {
            var startColumn = FindInternshipInstitutionHeaderStart(rows[rowIndex].Cells);
            if (startColumn < 0)
            {
                continue;
            }

            var mappedRows = new List<StudentInternshipInstitutionWorksheetRow>();
            for (var dataIndex = rowIndex + 2; dataIndex < rows.Count; dataIndex++)
            {
                var source = rows[dataIndex];
                if (IsBlank(source.Cells) || IsMetadataRow(source.Cells))
                {
                    break;
                }

                var cells = InternshipInstitutionColumnOffsets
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

                mappedRows.Add(new StudentInternshipInstitutionWorksheetRow(source.RowNumber, cells));
            }

            workbook = new StudentInternshipInstitutionSourceWorkbook(
                filePath,
                sheetName,
                StudentInternshipInstitutionHeaderMapBuilder.LegacyHeaders,
                mappedRows,
                "student_internship_institution_header_block");
            return true;
        }

        workbook = default!;
        return false;
    }

    private static StudentInternshipInstitutionSourceWorkbook ReadFallbackWorkbook(
        string filePath,
        string sheetName,
        IReadOnlyList<StudentInternshipInstitutionWorksheetRow> rows)
    {
        var headerIndex = Array.FindIndex(rows.ToArray(), row => CountNonBlankCells(row.Cells) >= 2);
        if (headerIndex < 0)
        {
            headerIndex = 0;
        }

        var headers = TrimTrailingEmpty(rows[headerIndex].Cells).ToArray();
        return new StudentInternshipInstitutionSourceWorkbook(
            filePath,
            sheetName,
            headers,
            ReadDataRows(rows, headerIndex + 1, headers.Length).ToArray(),
            "unknown");
    }

    private static int FindInternshipInstitutionHeaderStart(IReadOnlyList<string> cells)
    {
        for (var index = 0; index < cells.Count; index++)
        {
            if (!string.Equals(HeaderMapBuilder.Normalize(cells[index]), HeaderMapBuilder.Normalize("學年度"), StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            var normalizedCandidate = cells.Skip(index).Select(HeaderMapBuilder.Normalize).ToArray();
            if (normalizedCandidate.Contains(HeaderMapBuilder.Normalize("實習機構數"), StringComparer.OrdinalIgnoreCase) &&
                normalizedCandidate.Contains(HeaderMapBuilder.Normalize("投保情形(人次)"), StringComparer.OrdinalIgnoreCase) &&
                normalizedCandidate.Contains(HeaderMapBuilder.Normalize("實習待遇(人次)"), StringComparer.OrdinalIgnoreCase))
            {
                return index;
            }
        }

        return -1;
    }

    private static IEnumerable<StudentInternshipInstitutionWorksheetRow> ReadDataRows(
        IReadOnlyList<StudentInternshipInstitutionWorksheetRow> rows,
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
        var workbook = workbookPart.Workbook ?? throw new StudentInternshipInstitutionImportException(
        [
            new("InvalidWorkbook", "Workbook metadata is missing.", null, null),
        ]);
        var sheets = workbook.Sheets?.Elements<Sheet>().ToArray() ?? [];
        if (sheets.Length == 0)
        {
            throw new StudentInternshipInstitutionImportException(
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
            ?? throw new StudentInternshipInstitutionImportException(
            [
                new("SheetNotFound", $"Worksheet '{sheetName}' was not found.", null, null),
            ]);
    }

    private static IEnumerable<StudentInternshipInstitutionWorksheetRow> ReadRows(WorkbookPart workbookPart, WorksheetPart worksheetPart, bool preserveValues = false)
    {
        var worksheet = worksheetPart.Worksheet ?? throw new StudentInternshipInstitutionImportException(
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
                var text = GetCellText(workbookPart, cell);
                cells[columnIndex] = preserveValues ? text : text.Trim();
            }

            if (maxIndex < 0)
            {
                yield return new StudentInternshipInstitutionWorksheetRow((int)(row.RowIndex?.Value ?? 0), []);
                continue;
            }

            var values = new string[maxIndex + 1];
            for (var index = 0; index <= maxIndex; index++)
            {
                values[index] = cells.GetValueOrDefault(index, string.Empty);
            }

            yield return new StudentInternshipInstitutionWorksheetRow((int)(row.RowIndex?.Value ?? 0), values);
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

    private static StudentInternshipInstitutionWorksheetRow PadOrTrim(StudentInternshipInstitutionWorksheetRow row, int columnCount)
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

        var column = 0;
        foreach (var character in cellReference.ToUpperInvariant())
        {
            if (character is < 'A' or > 'Z')
            {
                break;
            }

            column = (column * 26) + (character - 'A' + 1);
        }

        return Math.Max(column - 1, 0);
    }
}
