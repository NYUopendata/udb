using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public sealed class SirdInternationalUniversityCooperationWorksheetReader
{
    public SirdInternationalUniversityCooperationSourceWorkbook Read(SirdInternationalUniversityCooperationImportRequest request)
    {
        if (!File.Exists(request.FilePath))
        {
            throw new SirdInternationalUniversityCooperationImportException(
            [
                new("FileNotFound", $"File not found: {request.FilePath}", null, null),
            ]);
        }

        using var document = SpreadsheetDocument.Open(request.FilePath, false);
        var workbookPart = document.WorkbookPart ?? throw new SirdInternationalUniversityCooperationImportException(
        [
            new("InvalidWorkbook", "Workbook part is missing.", null, null),
        ]);

        var sheet = SelectSheet(workbookPart, request.SheetName);
        var worksheetPart = (WorksheetPart)workbookPart.GetPartById(sheet.Id!.Value!);
        var rows = ReadRows(workbookPart, worksheetPart).ToArray();
        if (rows.Length == 0)
        {
            throw new SirdInternationalUniversityCooperationImportException(
            [
                new("EmptyWorksheet", $"Worksheet '{sheet.Name}' has no rows.", null, null),
            ]);
        }

        var sheetName = sheet.Name?.Value ?? request.SheetName ?? "Sheet1";
        if (TryReadFlatWorkbook(request.FilePath, sheetName, rows, out var flatWorkbook))
        {
            return flatWorkbook;
        }

        if (TryReadGroupedWorkbook(request.FilePath, sheetName, rows, out var groupedWorkbook))
        {
            return groupedWorkbook;
        }

        return ReadFallbackWorkbook(request.FilePath, sheetName, rows);
    }

    private static bool TryReadFlatWorkbook(
        string filePath,
        string sheetName,
        IReadOnlyList<SirdInternationalUniversityCooperationWorksheetRow> rows,
        out SirdInternationalUniversityCooperationSourceWorkbook workbook)
    {
        for (var index = 0; index < rows.Count; index++)
        {
            var headers = TrimTrailingEmpty(rows[index].Cells).ToArray();
            if (headers.Length == 0 || !SirdInternationalUniversityCooperationHeaderMapBuilder.ContainsAllRequiredHeaders(headers))
            {
                continue;
            }

            workbook = new SirdInternationalUniversityCooperationSourceWorkbook(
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

    private static bool TryReadGroupedWorkbook(
        string filePath,
        string sheetName,
        IReadOnlyList<SirdInternationalUniversityCooperationWorksheetRow> rows,
        out SirdInternationalUniversityCooperationSourceWorkbook workbook)
    {
        for (var rowIndex = 0; rowIndex < rows.Count; rowIndex++)
        {
            var startColumn = FindGroupedHeaderStart(rows, rowIndex);
            if (startColumn < 0)
            {
                continue;
            }

            var headers = SirdInternationalUniversityCooperationHeaderMapBuilder.GroupedHeaders.ToArray();
            var mappedRows = new List<SirdInternationalUniversityCooperationWorksheetRow>();
            for (var dataIndex = rowIndex + 2; dataIndex < rows.Count; dataIndex++)
            {
                var source = rows[dataIndex];
                var cells = Enumerable.Range(0, headers.Length)
                    .Select(offset => GetCell(source.Cells, startColumn + offset))
                    .ToArray();
                var row = new SirdInternationalUniversityCooperationWorksheetRow(source.RowNumber, cells);
                if (IsBlank(row.Cells) || IsMetadataRow(row.Cells))
                {
                    break;
                }

                mappedRows.Add(row with { Cells = row.Cells.Select(static cell => cell.Trim()).ToArray() });
            }

            workbook = new SirdInternationalUniversityCooperationSourceWorkbook(
                filePath,
                sheetName,
                headers,
                mappedRows,
                "international_university_cooperation_grouped_headers");
            return true;
        }

        workbook = default!;
        return false;
    }

    private static SirdInternationalUniversityCooperationSourceWorkbook ReadFallbackWorkbook(
        string filePath,
        string sheetName,
        IReadOnlyList<SirdInternationalUniversityCooperationWorksheetRow> rows)
    {
        var headerIndex = Array.FindIndex(rows.ToArray(), row => CountNonBlankCells(row.Cells) >= 2);
        if (headerIndex < 0)
        {
            headerIndex = 0;
        }

        var headers = TrimTrailingEmpty(rows[headerIndex].Cells).ToArray();
        return new SirdInternationalUniversityCooperationSourceWorkbook(
            filePath,
            sheetName,
            headers,
            ReadDataRows(rows, headerIndex + 1, headers.Length).ToArray(),
            "unknown");
    }

    private static int FindGroupedHeaderStart(
        IReadOnlyList<SirdInternationalUniversityCooperationWorksheetRow> rows,
        int rowIndex)
    {
        if (rowIndex + 1 >= rows.Count)
        {
            return -1;
        }

        var current = rows[rowIndex].Cells.Select(HeaderMapBuilder.Normalize).ToArray();
        var next = rows[rowIndex + 1].Cells.Select(HeaderMapBuilder.Normalize).ToArray();

        for (var index = 0; index < current.Length; index++)
        {
            if (!string.Equals(current[index], HeaderMapBuilder.Normalize("學年度"), StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            var currentSlice = current.Skip(index).ToArray();
            var nextSlice = next.Skip(index).ToArray();
            var exchangeHeader = HeaderMapBuilder.Normalize("與國外及兩岸學校進行學術合作交流計畫");
            if (currentSlice.Contains(HeaderMapBuilder.Normalize("與國外及兩岸大學建立姊妹校數"), StringComparer.OrdinalIgnoreCase) &&
                currentSlice.Contains(HeaderMapBuilder.Normalize("建立跨國學位合作(雙聯學制)學校數"), StringComparer.OrdinalIgnoreCase) &&
                currentSlice.Count(value => string.Equals(value, exchangeHeader, StringComparison.OrdinalIgnoreCase)) >= 1 &&
                nextSlice.Contains(HeaderMapBuilder.Normalize("件數"), StringComparer.OrdinalIgnoreCase) &&
                nextSlice.Contains(HeaderMapBuilder.Normalize("金額"), StringComparer.OrdinalIgnoreCase))
            {
                return index;
            }
        }

        return -1;
    }

    private static IEnumerable<SirdInternationalUniversityCooperationWorksheetRow> ReadDataRows(
        IReadOnlyList<SirdInternationalUniversityCooperationWorksheetRow> rows,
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

            yield return row with { Cells = row.Cells.Select(static cell => cell.Trim()).ToArray() };
        }
    }

    private static string GetCell(IReadOnlyList<string> cells, int index)
        => index >= 0 && index < cells.Count ? cells[index].Trim() : string.Empty;

    private static Sheet SelectSheet(WorkbookPart workbookPart, string? sheetName)
    {
        var workbook = workbookPart.Workbook ?? throw new SirdInternationalUniversityCooperationImportException(
        [
            new("InvalidWorkbook", "Workbook metadata is missing.", null, null),
        ]);
        var sheets = workbook.Sheets?.Elements<Sheet>().ToArray() ?? [];
        if (sheets.Length == 0)
        {
            throw new SirdInternationalUniversityCooperationImportException(
            [
                new("MissingWorksheet", "Workbook has no worksheets.", null, null),
            ]);
        }

        if (string.IsNullOrWhiteSpace(sheetName))
        {
            return sheets[0];
        }

        var match = sheets.FirstOrDefault(sheet =>
            string.Equals(sheet.Name?.Value, sheetName, StringComparison.OrdinalIgnoreCase));
        if (match is not null)
        {
            return match;
        }

        throw new SirdInternationalUniversityCooperationImportException(
        [
            new("MissingWorksheet", $"Worksheet '{sheetName}' does not exist.", null, null),
        ]);
    }

    private static IEnumerable<SirdInternationalUniversityCooperationWorksheetRow> ReadRows(
        WorkbookPart workbookPart,
        WorksheetPart worksheetPart)
    {
        var sharedStrings = workbookPart.SharedStringTablePart?.SharedStringTable;
        var worksheet = worksheetPart.Worksheet;
        if (worksheet is null)
        {
            yield break;
        }

        var sheetData = worksheet.GetFirstChild<SheetData>();
        if (sheetData is null)
        {
            yield break;
        }

        foreach (var row in sheetData.Elements<Row>())
        {
            var lastColumn = 0;
            var cells = new List<string>();
            foreach (var cell in row.Elements<Cell>())
            {
                var columnIndex = GetColumnIndex(cell.CellReference?.Value);
                while (lastColumn < columnIndex)
                {
                    cells.Add(string.Empty);
                    lastColumn++;
                }

                cells.Add(GetCellValue(cell, sharedStrings));
                lastColumn++;
            }

            yield return new SirdInternationalUniversityCooperationWorksheetRow(
                checked((int)row.RowIndex!.Value),
                cells);
        }
    }

    private static int GetColumnIndex(string? reference)
    {
        if (string.IsNullOrWhiteSpace(reference))
        {
            return 0;
        }

        var column = 0;
        foreach (var character in reference)
        {
            if (!char.IsLetter(character))
            {
                break;
            }

            column = (column * 26) + (char.ToUpperInvariant(character) - 'A' + 1);
        }

        return Math.Max(0, column - 1);
    }

    private static string GetCellValue(Cell cell, SharedStringTable? sharedStrings)
    {
        var text = cell.CellValue?.InnerText ?? string.Empty;
        if (cell.DataType?.Value == CellValues.SharedString &&
            int.TryParse(text, out var sharedStringIndex) &&
            sharedStrings is not null)
        {
            return sharedStrings.ElementAt(sharedStringIndex).InnerText;
        }

        return cell.InnerText;
    }

    private static bool IsBlank(IReadOnlyList<string> cells) => cells.All(string.IsNullOrWhiteSpace);

    private static bool IsMetadataRow(IReadOnlyList<string> cells)
    {
        var firstValue = cells.FirstOrDefault(static cell => !string.IsNullOrWhiteSpace(cell))?.Trim() ?? string.Empty;
        return firstValue.StartsWith("統計說明", StringComparison.OrdinalIgnoreCase) ||
               firstValue.StartsWith("註", StringComparison.OrdinalIgnoreCase) ||
               firstValue.StartsWith("備註", StringComparison.OrdinalIgnoreCase) ||
               firstValue.StartsWith("資料來源", StringComparison.OrdinalIgnoreCase);
    }

    private static int CountNonBlankCells(IReadOnlyList<string> cells)
        => cells.Count(static cell => !string.IsNullOrWhiteSpace(cell));

    private static SirdInternationalUniversityCooperationWorksheetRow PadOrTrim(
        SirdInternationalUniversityCooperationWorksheetRow row,
        int columnCount)
    {
        var cells = row.Cells.Take(columnCount).ToList();
        while (cells.Count < columnCount)
        {
            cells.Add(string.Empty);
        }

        return row with { Cells = cells };
    }

    private static IReadOnlyList<string> TrimTrailingEmpty(IReadOnlyList<string> cells)
    {
        var lastIndex = cells.Count - 1;
        while (lastIndex >= 0 && string.IsNullOrWhiteSpace(cells[lastIndex]))
        {
            lastIndex--;
        }

        return lastIndex < 0 ? [] : cells.Take(lastIndex + 1).ToArray();
    }
}
