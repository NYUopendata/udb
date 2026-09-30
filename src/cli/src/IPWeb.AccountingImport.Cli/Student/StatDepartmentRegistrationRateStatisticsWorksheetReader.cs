using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public sealed class StatDepartmentRegistrationRateStatisticsWorksheetReader
{
    public StatDepartmentRegistrationRateStatisticsSourceWorkbook Read(StatDepartmentRegistrationRateStatisticsImportRequest request)
    {
        if (!File.Exists(request.FilePath))
        {
            throw new StatDepartmentRegistrationRateStatisticsImportException(
            [
                new("FileNotFound", $"File not found: {request.FilePath}", null, null),
            ]);
        }

        using var document = SpreadsheetDocument.Open(request.FilePath, false);
        var workbookPart = document.WorkbookPart ?? throw new StatDepartmentRegistrationRateStatisticsImportException(
        [
            new("InvalidWorkbook", "Workbook part is missing.", null, null),
        ]);

        var sheet = SelectSheet(workbookPart, request.SheetName);
        var worksheetPart = (WorksheetPart)workbookPart.GetPartById(sheet.Id!.Value!);
        var rows = ReadRows(workbookPart, worksheetPart).ToArray();
        if (rows.Length == 0)
        {
            throw new StatDepartmentRegistrationRateStatisticsImportException(
            [
                new("EmptyWorksheet", $"Worksheet '{sheet.Name}' has no rows.", null, null),
            ]);
        }

        var sheetName = sheet.Name?.Value ?? request.SheetName ?? "Sheet1";
        for (var index = 0; index < rows.Length; index++)
        {
            var headers = TrimTrailingEmpty(rows[index].Cells).ToArray();
            if (!StatDepartmentRegistrationRateStatisticsHeaderMapBuilder.ContainsAllRequiredHeaders(headers))
            {
                continue;
            }

            return new StatDepartmentRegistrationRateStatisticsSourceWorkbook(
                request.FilePath,
                sheetName,
                headers,
                ReadDataRows(rows, index + 1, headers.Length).ToArray(),
                index == 0 ? "importexcel_flat_headers" : "stat_p3_department_registration_rate_header_block");
        }

        var fallbackIndex = Array.FindIndex(rows, row => CountNonBlankCells(row.Cells) >= 2);
        if (fallbackIndex < 0)
        {
            fallbackIndex = 0;
        }

        var fallbackHeaders = TrimTrailingEmpty(rows[fallbackIndex].Cells).ToArray();
        return new StatDepartmentRegistrationRateStatisticsSourceWorkbook(
            request.FilePath,
            sheetName,
            fallbackHeaders,
            ReadDataRows(rows, fallbackIndex + 1, fallbackHeaders.Length).ToArray(),
            "unknown");
    }

    private static Sheet SelectSheet(WorkbookPart workbookPart, string? sheetName)
    {
        var workbook = workbookPart.Workbook ?? throw new StatDepartmentRegistrationRateStatisticsImportException(
        [
            new("InvalidWorkbook", "Workbook metadata is missing.", null, null),
        ]);
        var sheets = workbook.Sheets?.Elements<Sheet>().ToArray() ?? [];
        if (sheets.Length == 0)
        {
            throw new StatDepartmentRegistrationRateStatisticsImportException(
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
            ?? throw new StatDepartmentRegistrationRateStatisticsImportException(
            [
                new("SheetNotFound", $"Worksheet '{sheetName}' was not found.", null, null),
            ]);
    }

    private static IEnumerable<StatDepartmentRegistrationRateStatisticsWorksheetRow> ReadDataRows(
        IReadOnlyList<StatDepartmentRegistrationRateStatisticsWorksheetRow> rows,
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

    private static IEnumerable<StatDepartmentRegistrationRateStatisticsWorksheetRow> ReadRows(WorkbookPart workbookPart, WorksheetPart worksheetPart)
    {
        var worksheet = worksheetPart.Worksheet ?? throw new StatDepartmentRegistrationRateStatisticsImportException(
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
                yield return new StatDepartmentRegistrationRateStatisticsWorksheetRow((int)(row.RowIndex?.Value ?? 0), []);
                continue;
            }

            var values = new string[maxIndex + 1];
            for (var index = 0; index <= maxIndex; index++)
            {
                values[index] = cells.GetValueOrDefault(index, string.Empty);
            }

            yield return new StatDepartmentRegistrationRateStatisticsWorksheetRow((int)(row.RowIndex?.Value ?? 0), values);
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

    private static StatDepartmentRegistrationRateStatisticsWorksheetRow PadOrTrim(
        StatDepartmentRegistrationRateStatisticsWorksheetRow row,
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
               first.StartsWith("資料來源", StringComparison.Ordinal);
    }

    private static int CountNonBlankCells(IReadOnlyList<string> cells)
        => cells.Count(static cell => !string.IsNullOrWhiteSpace(cell));
}
