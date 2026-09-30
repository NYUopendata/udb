using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public sealed class SirdContinuingEducationAndExchangeStudentsStatisticsWorksheetReader
{
    public SirdContinuingEducationAndExchangeStudentsStatisticsSourceWorkbook Read(
        SirdContinuingEducationAndExchangeStudentsStatisticsImportRequest request)
    {
        if (!File.Exists(request.FilePath))
        {
            throw new SirdContinuingEducationAndExchangeStudentsStatisticsImportException(
            [
                new("FileNotFound", $"File not found: {request.FilePath}", null, null),
            ]);
        }

        using var document = SpreadsheetDocument.Open(request.FilePath, false);
        var workbookPart = document.WorkbookPart ?? throw new SirdContinuingEducationAndExchangeStudentsStatisticsImportException(
        [
            new("InvalidWorkbook", "Workbook part is missing.", null, null),
        ]);

        var sheet = SelectSheet(workbookPart, request.SheetName);
        var worksheetPart = (WorksheetPart)workbookPart.GetPartById(sheet.Id!.Value!);
        var rows = ReadRows(workbookPart, worksheetPart).ToArray();
        if (rows.Length == 0)
        {
            throw new SirdContinuingEducationAndExchangeStudentsStatisticsImportException(
            [
                new("EmptyWorksheet", $"Worksheet '{sheet.Name}' has no rows.", null, null),
            ]);
        }

        var sheetName = sheet.Name?.Value ?? request.SheetName ?? "Sheet1";
        if (TryReadFlatWorkbook(request.FilePath, sheetName, rows, out var flatWorkbook))
        {
            return flatWorkbook;
        }

        if (TryReadGroupedHeaderWorkbook(request.FilePath, sheetName, rows, out var groupedWorkbook))
        {
            return groupedWorkbook;
        }

        return ReadFallbackWorkbook(request.FilePath, sheetName, rows);
    }

    private static bool TryReadFlatWorkbook(
        string filePath,
        string sheetName,
        IReadOnlyList<SirdContinuingEducationAndExchangeStudentsStatisticsWorksheetRow> rows,
        out SirdContinuingEducationAndExchangeStudentsStatisticsSourceWorkbook workbook)
    {
        for (var index = 0; index < rows.Count; index++)
        {
            var headers = TrimTrailingEmpty(rows[index].Cells).ToArray();
            if (headers.Length == 0 ||
                !SirdContinuingEducationAndExchangeStudentsStatisticsHeaderMapBuilder.ContainsAllRequiredHeaders(headers))
            {
                continue;
            }

            workbook = new SirdContinuingEducationAndExchangeStudentsStatisticsSourceWorkbook(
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

    private static bool TryReadGroupedHeaderWorkbook(
        string filePath,
        string sheetName,
        IReadOnlyList<SirdContinuingEducationAndExchangeStudentsStatisticsWorksheetRow> rows,
        out SirdContinuingEducationAndExchangeStudentsStatisticsSourceWorkbook workbook)
    {
        for (var rowIndex = 0; rowIndex < rows.Count; rowIndex++)
        {
            var startColumn = FindGroupedHeaderStart(rows, rowIndex);
            if (startColumn < 0)
            {
                continue;
            }

            var headers = SirdContinuingEducationAndExchangeStudentsStatisticsHeaderMapBuilder.GroupedHeaders.ToArray();
            var mappedRows = new List<SirdContinuingEducationAndExchangeStudentsStatisticsWorksheetRow>();
            for (var dataIndex = rowIndex + 2; dataIndex < rows.Count; dataIndex++)
            {
                var source = rows[dataIndex];
                var cells = Enumerable.Range(0, headers.Length)
                    .Select(offset => GetCell(source.Cells, startColumn + offset))
                    .ToArray();
                var row = new SirdContinuingEducationAndExchangeStudentsStatisticsWorksheetRow(source.RowNumber, cells);
                if (IsMetadataRow(row.Cells))
                {
                    break;
                }

                if (IsBlank(row.Cells))
                {
                    continue;
                }

                mappedRows.Add(row);
            }

            workbook = new SirdContinuingEducationAndExchangeStudentsStatisticsSourceWorkbook(
                filePath,
                sheetName,
                headers,
                mappedRows,
                "continuing_education_grouped_headers");
            return true;
        }

        workbook = default!;
        return false;
    }

    private static SirdContinuingEducationAndExchangeStudentsStatisticsSourceWorkbook ReadFallbackWorkbook(
        string filePath,
        string sheetName,
        IReadOnlyList<SirdContinuingEducationAndExchangeStudentsStatisticsWorksheetRow> rows)
    {
        var headerIndex = Array.FindIndex(rows.ToArray(), row => CountNonBlankCells(row.Cells) >= 2);
        if (headerIndex < 0)
        {
            headerIndex = 0;
        }

        var headers = TrimTrailingEmpty(rows[headerIndex].Cells).ToArray();
        return new SirdContinuingEducationAndExchangeStudentsStatisticsSourceWorkbook(
            filePath,
            sheetName,
            headers,
            ReadDataRows(rows, headerIndex + 1, headers.Length).ToArray(),
            "unknown");
    }

    private static int FindGroupedHeaderStart(
        IReadOnlyList<SirdContinuingEducationAndExchangeStudentsStatisticsWorksheetRow> rows,
        int rowIndex)
    {
        if (rowIndex + 1 >= rows.Count)
        {
            return -1;
        }

        var current = rows[rowIndex].Cells.Select(HeaderMapBuilder.Normalize).ToArray();
        var next = rows[rowIndex + 1].Cells.Select(HeaderMapBuilder.Normalize).ToArray();
        var yearHeader = HeaderMapBuilder.Normalize("學年度");
        var semesterHeader = HeaderMapBuilder.Normalize("學期");
        var eduSystemCodeHeader = HeaderMapBuilder.Normalize("學制代碼");
        var dateTypeHeader = HeaderMapBuilder.Normalize("出國進修、交流期間");
        var chineseHeader = HeaderMapBuilder.Normalize("中文名稱");
        var englishHeader = HeaderMapBuilder.Normalize("英文名稱");
        var maleHeader = HeaderMapBuilder.Normalize("男");
        var femaleHeader = HeaderMapBuilder.Normalize("女");

        for (var index = 0; index < current.Length; index++)
        {
            if (!string.Equals(current[index], yearHeader, StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            var currentSlice = current.Skip(index).ToArray();
            var nextSlice = next.Skip(index).ToArray();
            if (currentSlice.Contains(semesterHeader, StringComparer.OrdinalIgnoreCase) &&
                currentSlice.Contains(eduSystemCodeHeader, StringComparer.OrdinalIgnoreCase) &&
                currentSlice.Contains(dateTypeHeader, StringComparer.OrdinalIgnoreCase) &&
                nextSlice.Contains(chineseHeader, StringComparer.OrdinalIgnoreCase) &&
                nextSlice.Contains(englishHeader, StringComparer.OrdinalIgnoreCase) &&
                nextSlice.Contains(maleHeader, StringComparer.OrdinalIgnoreCase) &&
                nextSlice.Contains(femaleHeader, StringComparer.OrdinalIgnoreCase))
            {
                return index;
            }
        }

        return -1;
    }

    private static IEnumerable<SirdContinuingEducationAndExchangeStudentsStatisticsWorksheetRow> ReadDataRows(
        IReadOnlyList<SirdContinuingEducationAndExchangeStudentsStatisticsWorksheetRow> rows,
        int startIndex,
        int columnCount)
    {
        for (var index = startIndex; index < rows.Count; index++)
        {
            var row = PadOrTrim(rows[index], columnCount);
            if (IsMetadataRow(row.Cells))
            {
                break;
            }

            if (IsBlank(row.Cells))
            {
                continue;
            }

            yield return row;
        }
    }

    private static string GetCell(IReadOnlyList<string> cells, int index)
        => index >= 0 && index < cells.Count ? cells[index].Trim() : string.Empty;

    private static Sheet SelectSheet(WorkbookPart workbookPart, string? sheetName)
    {
        var workbook = workbookPart.Workbook ?? throw new SirdContinuingEducationAndExchangeStudentsStatisticsImportException(
        [
            new("InvalidWorkbook", "Workbook metadata is missing.", null, null),
        ]);
        var sheets = workbook.Sheets?.Elements<Sheet>().ToArray() ?? [];
        if (sheets.Length == 0)
        {
            throw new SirdContinuingEducationAndExchangeStudentsStatisticsImportException(
            [
                new("MissingWorksheet", "Workbook has no worksheets.", null, null),
            ]);
        }

        if (string.IsNullOrWhiteSpace(sheetName))
        {
            return sheets[0];
        }

        return sheets.FirstOrDefault(sheet => string.Equals(sheet.Name?.Value, sheetName, StringComparison.Ordinal)) ??
               sheets.FirstOrDefault(sheet => string.Equals(sheet.Name?.Value?.Trim(), sheetName.Trim(), StringComparison.Ordinal)) ??
               throw new SirdContinuingEducationAndExchangeStudentsStatisticsImportException(
               [
                   new("SheetNotFound", $"Worksheet '{sheetName}' was not found.", null, null),
               ]);
    }

    private static IEnumerable<SirdContinuingEducationAndExchangeStudentsStatisticsWorksheetRow> ReadRows(
        WorkbookPart workbookPart,
        WorksheetPart worksheetPart)
    {
        var worksheet = worksheetPart.Worksheet ?? throw new SirdContinuingEducationAndExchangeStudentsStatisticsImportException(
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
                yield return new SirdContinuingEducationAndExchangeStudentsStatisticsWorksheetRow((int)(row.RowIndex?.Value ?? 0), []);
                continue;
            }

            var values = new string[maxIndex + 1];
            for (var index = 0; index <= maxIndex; index++)
            {
                values[index] = cells.GetValueOrDefault(index, string.Empty);
            }

            yield return new SirdContinuingEducationAndExchangeStudentsStatisticsWorksheetRow((int)(row.RowIndex?.Value ?? 0), values);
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

        return cell.InnerText?.Trim() ?? string.Empty;
    }

    private static int ColumnIndex(string? cellReference)
    {
        if (string.IsNullOrWhiteSpace(cellReference))
        {
            return 0;
        }

        var letters = new string(cellReference.TakeWhile(char.IsLetter).ToArray());
        var value = 0;
        foreach (var letter in letters)
        {
            value *= 26;
            value += char.ToUpperInvariant(letter) - 'A' + 1;
        }

        return Math.Max(value - 1, 0);
    }

    private static IReadOnlyList<string> TrimTrailingEmpty(IReadOnlyList<string> cells)
    {
        var result = cells.ToList();
        while (result.Count > 0 && string.IsNullOrWhiteSpace(result[^1]))
        {
            result.RemoveAt(result.Count - 1);
        }

        return result;
    }

    private static SirdContinuingEducationAndExchangeStudentsStatisticsWorksheetRow PadOrTrim(
        SirdContinuingEducationAndExchangeStudentsStatisticsWorksheetRow row,
        int count)
    {
        var values = Enumerable.Range(0, count)
            .Select(index => index < row.Cells.Count ? row.Cells[index].Trim() : string.Empty)
            .ToArray();
        return row with { Cells = values };
    }

    private static bool IsMetadataRow(IReadOnlyList<string> cells)
    {
        var first = cells.FirstOrDefault(static cell => !string.IsNullOrWhiteSpace(cell))?.Trim() ?? string.Empty;
        return first.StartsWith("統計說明", StringComparison.OrdinalIgnoreCase) ||
               first.StartsWith("註", StringComparison.OrdinalIgnoreCase) ||
               first.StartsWith("備註", StringComparison.OrdinalIgnoreCase) ||
               first.StartsWith("資料來源", StringComparison.OrdinalIgnoreCase);
    }

    private static bool IsBlank(IReadOnlyList<string> cells)
        => cells.All(string.IsNullOrWhiteSpace);

    private static int CountNonBlankCells(IReadOnlyList<string> cells)
        => cells.Count(static cell => !string.IsNullOrWhiteSpace(cell));
}
