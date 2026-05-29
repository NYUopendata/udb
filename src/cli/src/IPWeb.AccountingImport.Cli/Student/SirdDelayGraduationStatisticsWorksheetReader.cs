using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public sealed class SirdDelayGraduationStatisticsWorksheetReader
{
    public SirdDelayGraduationStatisticsSourceWorkbook Read(
        SirdDelayGraduationStatisticsImportRequest request)
    {
        if (!File.Exists(request.FilePath))
        {
            throw new SirdDelayGraduationStatisticsImportException(
            [
                new("FileNotFound", $"File not found: {request.FilePath}", null, null),
            ]);
        }

        using var document = SpreadsheetDocument.Open(request.FilePath, false);
        var workbookPart = document.WorkbookPart ?? throw new SirdDelayGraduationStatisticsImportException(
        [
            new("InvalidWorkbook", "Workbook part is missing.", null, null),
        ]);

        var sheet = SelectSheet(workbookPart, request.SheetName);
        var worksheetPart = (WorksheetPart)workbookPart.GetPartById(sheet.Id!.Value!);
        var rows = ReadRows(workbookPart, worksheetPart).ToArray();
        if (rows.Length == 0)
        {
            throw new SirdDelayGraduationStatisticsImportException(
            [
                new("EmptyWorksheet", $"Worksheet '{sheet.Name}' has no rows.", null, null),
            ]);
        }

        var sheetName = sheet.Name?.Value ?? request.SheetName ?? "Sheet1";
        if (TryReadFlatWorkbook(request.FilePath, sheetName, rows, out var flatWorkbook))
        {
            return flatWorkbook;
        }

        return ReadFallbackWorkbook(request.FilePath, sheetName, rows);
    }

    private static bool TryReadFlatWorkbook(
        string filePath,
        string sheetName,
        IReadOnlyList<SirdDelayGraduationStatisticsWorksheetRow> rows,
        out SirdDelayGraduationStatisticsSourceWorkbook workbook)
    {
        for (var index = 0; index < rows.Count; index++)
        {
            var headers = TrimTrailingEmpty(rows[index].Cells).ToArray();
            if (headers.Length == 0 ||
                !SirdDelayGraduationStatisticsHeaderMapBuilder.ContainsAllRequiredHeaders(headers))
            {
                continue;
            }

            workbook = new SirdDelayGraduationStatisticsSourceWorkbook(
                filePath,
                sheetName,
                headers,
                ReadDataRows(rows, index + 1, headers.Length).ToArray(),
                "scanned_flat_headers");
            return true;
        }

        workbook = default!;
        return false;
    }

    private static SirdDelayGraduationStatisticsSourceWorkbook ReadFallbackWorkbook(
        string filePath,
        string sheetName,
        IReadOnlyList<SirdDelayGraduationStatisticsWorksheetRow> rows)
    {
        var headerIndex = Array.FindIndex(rows.ToArray(), row => CountNonBlankCells(row.Cells) >= 2);
        if (headerIndex < 0)
        {
            headerIndex = 0;
        }

        var headers = TrimTrailingEmpty(rows[headerIndex].Cells).ToArray();
        return new SirdDelayGraduationStatisticsSourceWorkbook(
            filePath,
            sheetName,
            headers,
            ReadDataRows(rows, headerIndex + 1, headers.Length).ToArray(),
            "unknown");
    }

    private static IEnumerable<SirdDelayGraduationStatisticsWorksheetRow> ReadDataRows(
        IReadOnlyList<SirdDelayGraduationStatisticsWorksheetRow> rows,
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

    private static Sheet SelectSheet(WorkbookPart workbookPart, string? sheetName)
    {
        var workbook = workbookPart.Workbook ?? throw new SirdDelayGraduationStatisticsImportException(
        [
            new("InvalidWorkbook", "Workbook metadata is missing.", null, null),
        ]);
        var sheets = workbook.Sheets?.Elements<Sheet>().ToArray() ?? [];
        if (sheets.Length == 0)
        {
            throw new SirdDelayGraduationStatisticsImportException(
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
               throw new SirdDelayGraduationStatisticsImportException(
               [
                   new("SheetNotFound", $"Worksheet '{sheetName}' was not found.", null, null),
               ]);
    }

    private static IEnumerable<SirdDelayGraduationStatisticsWorksheetRow> ReadRows(
        WorkbookPart workbookPart,
        WorksheetPart worksheetPart)
    {
        var worksheet = worksheetPart.Worksheet ?? throw new SirdDelayGraduationStatisticsImportException(
        [
            new("InvalidWorksheet", "Worksheet metadata is missing.", null, null),
        ]);

        foreach (var row in worksheet.Descendants<Row>())
        {
            var cells = new Dictionary<int, string>();
            var maxIndex = -1;
            foreach (var cell in row.Elements<Cell>())
            {
                var index = GetColumnIndex(cell.CellReference?.Value);
                if (index < 0)
                {
                    continue;
                }

                maxIndex = Math.Max(maxIndex, index);
                cells[index] = GetCellValue(workbookPart, cell);
            }

            var values = Enumerable.Range(0, maxIndex + 1)
                .Select(index => cells.TryGetValue(index, out var value) ? value : string.Empty)
                .ToArray();
            yield return new SirdDelayGraduationStatisticsWorksheetRow((int)row.RowIndex!.Value, values);
        }
    }

    private static string GetCellValue(WorkbookPart workbookPart, Cell cell)
    {
        if (cell.DataType?.Value == CellValues.SharedString &&
            int.TryParse(cell.CellValue?.InnerText, out var sharedIndex) &&
            workbookPart.SharedStringTablePart?.SharedStringTable is { } sharedStringTable &&
            sharedIndex >= 0 &&
            sharedIndex < sharedStringTable.Count())
        {
            return sharedStringTable.ElementAt(sharedIndex).InnerText.Trim();
        }

        if (cell.DataType?.Value == CellValues.InlineString)
        {
            return cell.InlineString?.Text?.Text?.Trim() ??
                   cell.InlineString?.InnerText?.Trim() ??
                   cell.InnerText?.Trim() ??
                   string.Empty;
        }

        return cell.InnerText?.Trim() ?? string.Empty;
    }

    private static int GetColumnIndex(string? cellReference)
    {
        if (string.IsNullOrWhiteSpace(cellReference))
        {
            return -1;
        }

        var column = 0;
        foreach (var ch in cellReference.ToUpperInvariant())
        {
            if (ch is < 'A' or > 'Z')
            {
                break;
            }

            column = (column * 26) + (ch - 'A' + 1);
        }

        return column - 1;
    }

    private static bool IsMetadataRow(IReadOnlyList<string> cells)
        => cells.Any(static cell =>
            cell.Contains("統計說明", StringComparison.OrdinalIgnoreCase) ||
            cell.StartsWith("註", StringComparison.OrdinalIgnoreCase) ||
            cell.StartsWith("備註", StringComparison.OrdinalIgnoreCase) ||
            cell.StartsWith("資料來源", StringComparison.OrdinalIgnoreCase));

    private static bool IsBlank(IReadOnlyList<string> cells)
        => cells.All(static cell => string.IsNullOrWhiteSpace(cell));

    private static int CountNonBlankCells(IReadOnlyList<string> cells)
        => cells.Count(static cell => !string.IsNullOrWhiteSpace(cell));

    private static IEnumerable<string> TrimTrailingEmpty(IReadOnlyList<string> cells)
    {
        var end = cells.Count;
        while (end > 0 && string.IsNullOrWhiteSpace(cells[end - 1]))
        {
            end--;
        }

        for (var index = 0; index < end; index++)
        {
            yield return cells[index].Trim();
        }
    }

    private static SirdDelayGraduationStatisticsWorksheetRow PadOrTrim(
        SirdDelayGraduationStatisticsWorksheetRow row,
        int columnCount)
    {
        if (row.Cells.Count == columnCount)
        {
            return row;
        }

        var cells = row.Cells.Take(columnCount)
            .Concat(Enumerable.Repeat(string.Empty, Math.Max(0, columnCount - row.Cells.Count)))
            .ToArray();
        return new SirdDelayGraduationStatisticsWorksheetRow(row.RowNumber, cells);
    }
}
