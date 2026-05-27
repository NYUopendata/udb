using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public sealed class MoePartTimeStudentAssistantImplementationWorksheetReader
{
    public MoePartTimeStudentAssistantImplementationSourceWorkbook Read(MoePartTimeStudentAssistantImplementationImportRequest request)
    {
        if (!File.Exists(request.FilePath))
        {
            throw new MoePartTimeStudentAssistantImplementationImportException(
            [
                new("FileNotFound", $"File not found: {request.FilePath}", null, null),
            ]);
        }

        using var document = SpreadsheetDocument.Open(request.FilePath, false);
        var workbookPart = document.WorkbookPart ?? throw new MoePartTimeStudentAssistantImplementationImportException(
        [
            new("InvalidWorkbook", "Workbook part is missing.", null, null),
        ]);

        var sheet = SelectSheet(workbookPart, request.SheetName);
        var worksheetPart = (WorksheetPart)workbookPart.GetPartById(sheet.Id!.Value!);
        var rows = ReadRows(workbookPart, worksheetPart).ToArray();
        if (rows.Length == 0)
        {
            throw new MoePartTimeStudentAssistantImplementationImportException(
            [
                new("EmptyWorksheet", $"Worksheet '{sheet.Name}' has no rows.", null, null),
            ]);
        }

        var sheetName = sheet.Name?.Value ?? request.SheetName ?? "Sheet1";
        if (TryReadFlatWorkbook(request.FilePath, sheetName, rows, out var flatWorkbook))
        {
            return flatWorkbook;
        }

        if (TryReadImplementationWorkbook(request.FilePath, sheetName, rows, out var rawWorkbook))
        {
            return rawWorkbook;
        }

        return ReadFallbackWorkbook(request.FilePath, sheetName, rows);
    }

    private static bool TryReadFlatWorkbook(
        string filePath,
        string sheetName,
        IReadOnlyList<MoePartTimeStudentAssistantImplementationWorksheetRow> rows,
        out MoePartTimeStudentAssistantImplementationSourceWorkbook workbook)
    {
        for (var index = 0; index < rows.Count; index++)
        {
            var headers = TrimTrailingEmpty(rows[index].Cells).ToArray();
            if (headers.Length == 0 || !MoePartTimeStudentAssistantImplementationHeaderMapBuilder.ContainsAllRequiredHeaders(headers))
            {
                continue;
            }

            workbook = new MoePartTimeStudentAssistantImplementationSourceWorkbook(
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

    private static bool TryReadImplementationWorkbook(
        string filePath,
        string sheetName,
        IReadOnlyList<MoePartTimeStudentAssistantImplementationWorksheetRow> rows,
        out MoePartTimeStudentAssistantImplementationSourceWorkbook workbook)
    {
        for (var rowIndex = 0; rowIndex < rows.Count; rowIndex++)
        {
            var startColumn = FindImplementationHeaderStart(rows, rowIndex);
            if (startColumn < 0)
            {
                continue;
            }

            var headers = MoePartTimeStudentAssistantImplementationHeaderMapBuilder.LegacyHeaders.ToArray();
            var mappedRows = new List<MoePartTimeStudentAssistantImplementationWorksheetRow>();
            var lastYear = string.Empty;
            for (var dataIndex = rowIndex + 3; dataIndex < rows.Count; dataIndex++)
            {
                var source = rows[dataIndex];
                var cells = Enumerable.Range(0, headers.Length)
                    .Select(offset => GetCell(source.Cells, startColumn + offset))
                    .ToArray();
                var row = new MoePartTimeStudentAssistantImplementationWorksheetRow(source.RowNumber, cells);
                if (IsBlank(row.Cells) || IsMetadataRow(row.Cells))
                {
                    break;
                }

                var normalized = NormalizeDataRow(row, ref lastYear);
                if (normalized is null)
                {
                    continue;
                }

                mappedRows.Add(normalized);
            }

            workbook = new MoePartTimeStudentAssistantImplementationSourceWorkbook(
                filePath,
                sheetName,
                headers,
                mappedRows,
                "moe_part_time_student_assistant_implementation_header_block");
            return true;
        }

        workbook = default!;
        return false;
    }

    private static MoePartTimeStudentAssistantImplementationSourceWorkbook ReadFallbackWorkbook(
        string filePath,
        string sheetName,
        IReadOnlyList<MoePartTimeStudentAssistantImplementationWorksheetRow> rows)
    {
        var headerIndex = Array.FindIndex(rows.ToArray(), row => CountNonBlankCells(row.Cells) >= 2);
        if (headerIndex < 0)
        {
            headerIndex = 0;
        }

        var headers = TrimTrailingEmpty(rows[headerIndex].Cells).ToArray();
        return new MoePartTimeStudentAssistantImplementationSourceWorkbook(
            filePath,
            sheetName,
            headers,
            ReadDataRows(rows, headerIndex + 1, headers.Length).ToArray(),
            "unknown");
    }

    private static int FindImplementationHeaderStart(
        IReadOnlyList<MoePartTimeStudentAssistantImplementationWorksheetRow> rows,
        int rowIndex)
    {
        if (rowIndex + 2 >= rows.Count)
        {
            return -1;
        }

        var current = rows[rowIndex].Cells.Select(HeaderMapBuilder.Normalize).ToArray();
        var next = rows[rowIndex + 1].Cells.Select(HeaderMapBuilder.Normalize).ToArray();
        var nextNext = rows[rowIndex + 2].Cells.Select(HeaderMapBuilder.Normalize).ToArray();

        for (var index = 0; index < current.Length; index++)
        {
            if (!string.Equals(current[index], HeaderMapBuilder.Normalize("學年度"), StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            var currentSlice = current.Skip(index).ToArray();
            var nextSlice = next.Skip(index).ToArray();
            var nextNextSlice = nextNext.Skip(index).ToArray();
            if (currentSlice.Contains(HeaderMapBuilder.Normalize("工讀助學金"), StringComparer.OrdinalIgnoreCase) &&
                currentSlice.Contains(HeaderMapBuilder.Normalize("生活助學金"), StringComparer.OrdinalIgnoreCase) &&
                nextSlice.Contains(HeaderMapBuilder.Normalize("純助學型"), StringComparer.OrdinalIgnoreCase) &&
                nextSlice.Contains(HeaderMapBuilder.Normalize("附服務負擔型"), StringComparer.OrdinalIgnoreCase) &&
                nextNextSlice.Contains(HeaderMapBuilder.Normalize("人數"), StringComparer.OrdinalIgnoreCase) &&
                nextNextSlice.Contains(HeaderMapBuilder.Normalize("金額"), StringComparer.OrdinalIgnoreCase) &&
                nextNextSlice.Contains(HeaderMapBuilder.Normalize("時數"), StringComparer.OrdinalIgnoreCase))
            {
                return index;
            }
        }

        return -1;
    }

    private static IEnumerable<MoePartTimeStudentAssistantImplementationWorksheetRow> ReadDataRows(
        IReadOnlyList<MoePartTimeStudentAssistantImplementationWorksheetRow> rows,
        int startIndex,
        int columnCount)
    {
        var lastYear = string.Empty;
        for (var index = startIndex; index < rows.Count; index++)
        {
            var row = PadOrTrim(rows[index], columnCount);
            if (IsBlank(row.Cells) || IsMetadataRow(row.Cells))
            {
                break;
            }

            var normalized = NormalizeDataRow(row, ref lastYear);
            if (normalized is null)
            {
                continue;
            }

            yield return normalized;
        }
    }

    private static MoePartTimeStudentAssistantImplementationWorksheetRow? NormalizeDataRow(
        MoePartTimeStudentAssistantImplementationWorksheetRow row,
        ref string lastYear)
    {
        var cells = row.Cells.Select(static cell => cell.Trim()).ToArray();
        var hasExplicitYear = !string.IsNullOrWhiteSpace(cells[0]);
        if (!hasExplicitYear)
        {
            cells[0] = lastYear;
        }

        if (IsAggregateOrSpacerRow(cells))
        {
            return null;
        }

        if (hasExplicitYear)
        {
            lastYear = cells[0];
        }

        return row with { Cells = cells };
    }

    private static bool IsAggregateOrSpacerRow(IReadOnlyList<string> cells)
        => string.IsNullOrWhiteSpace(GetCell(cells, 3)) &&
           string.IsNullOrWhiteSpace(GetCell(cells, 4)) &&
           cells.Skip(5).All(string.IsNullOrWhiteSpace);

    private static string GetCell(IReadOnlyList<string> cells, int index)
        => index >= 0 && index < cells.Count ? cells[index].Trim() : string.Empty;

    private static Sheet SelectSheet(WorkbookPart workbookPart, string? sheetName)
    {
        var workbook = workbookPart.Workbook ?? throw new MoePartTimeStudentAssistantImplementationImportException(
        [
            new("InvalidWorkbook", "Workbook metadata is missing.", null, null),
        ]);
        var sheets = workbook.Sheets?.Elements<Sheet>().ToArray() ?? [];
        if (sheets.Length == 0)
        {
            throw new MoePartTimeStudentAssistantImplementationImportException(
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
            ?? throw new MoePartTimeStudentAssistantImplementationImportException(
            [
                new("SheetNotFound", $"Worksheet '{sheetName}' was not found.", null, null),
            ]);
    }

    private static IEnumerable<MoePartTimeStudentAssistantImplementationWorksheetRow> ReadRows(WorkbookPart workbookPart, WorksheetPart worksheetPart)
    {
        var worksheet = worksheetPart.Worksheet ?? throw new MoePartTimeStudentAssistantImplementationImportException(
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
                yield return new MoePartTimeStudentAssistantImplementationWorksheetRow((int)(row.RowIndex?.Value ?? 0), []);
                continue;
            }

            var values = new string[maxIndex + 1];
            for (var index = 0; index <= maxIndex; index++)
            {
                values[index] = cells.GetValueOrDefault(index, string.Empty);
            }

            yield return new MoePartTimeStudentAssistantImplementationWorksheetRow((int)(row.RowIndex?.Value ?? 0), values);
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
                .ElementAtOrDefault(sharedStringIndex)?
                .InnerText ?? string.Empty;
        }

        if (cell.DataType?.Value == CellValues.InlineString)
        {
            return cell.InlineString?.Text?.Text ?? cell.InnerText ?? string.Empty;
        }

        return cell.CellValue?.InnerText ?? string.Empty;
    }

    private static int ColumnIndex(string? reference)
    {
        if (string.IsNullOrWhiteSpace(reference))
        {
            return 0;
        }

        var column = 0;
        foreach (var ch in reference)
        {
            if (!char.IsLetter(ch))
            {
                break;
            }

            column *= 26;
            column += char.ToUpperInvariant(ch) - 'A' + 1;
        }

        return Math.Max(0, column - 1);
    }

    private static MoePartTimeStudentAssistantImplementationWorksheetRow PadOrTrim(
        MoePartTimeStudentAssistantImplementationWorksheetRow row,
        int columnCount)
    {
        var cells = new string[columnCount];
        for (var index = 0; index < columnCount; index++)
        {
            cells[index] = index < row.Cells.Count ? row.Cells[index] : string.Empty;
        }

        return row with { Cells = cells };
    }

    private static IEnumerable<string> TrimTrailingEmpty(IReadOnlyList<string> cells)
    {
        var end = cells.Count - 1;
        while (end >= 0 && string.IsNullOrWhiteSpace(cells[end]))
        {
            end--;
        }

        for (var index = 0; index <= end; index++)
        {
            yield return cells[index].Trim();
        }
    }

    private static bool IsBlank(IReadOnlyList<string> cells)
        => cells.All(string.IsNullOrWhiteSpace);

    private static bool IsMetadataRow(IReadOnlyList<string> cells)
    {
        var first = cells.FirstOrDefault()?.Trim() ?? string.Empty;
        return first.StartsWith("註", StringComparison.Ordinal) ||
               first.StartsWith("備註", StringComparison.Ordinal) ||
               first.StartsWith("資料來源", StringComparison.Ordinal) ||
               first.StartsWith("統計說明", StringComparison.Ordinal);
    }

    private static int CountNonBlankCells(IReadOnlyList<string> cells)
        => cells.Count(static cell => !string.IsNullOrWhiteSpace(cell));
}
