using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using IPWeb.AccountingImport.Contracts.Accounting;

using IPWeb.AccountingImport.Cli.Accounting;

namespace IPWeb.AccountingImport.Cli.Teacher;

public sealed class StatTeacherIntegrationWorksheetReader
{
    public SourceWorkbook Read(ImportRequest request)
    {
        if (!File.Exists(request.FilePath))
        {
            throw new AccountingImportException(
            [
                new("FileNotFound", $"File not found: {request.FilePath}", null, null),
            ]);
        }

        using var document = SpreadsheetDocument.Open(request.FilePath, false);
        var workbookPart = document.WorkbookPart ?? throw new AccountingImportException(
        [
            new("InvalidWorkbook", "Workbook part is missing.", null, null),
        ]);

        var sheet = SelectSheet(workbookPart, request.SheetName);
        var worksheetPart = (WorksheetPart)workbookPart.GetPartById(sheet.Id!.Value!);
        var rows = ReadRows(workbookPart, worksheetPart).ToArray();
        if (rows.Length == 0)
        {
            throw new AccountingImportException(
            [
                new("EmptyWorksheet", $"Worksheet '{sheet.Name}' has no rows.", null, null),
            ]);
        }

        const int headerIndex = 0;
        var headers = TrimTrailingEmpty(rows[headerIndex].Cells).ToArray();
        var dataRows = new List<WorksheetRow>();

        for (var index = headerIndex + 1; index < rows.Length; index++)
        {
            var row = PadMissing(rows[index], headers.Length);
            if (rows[index].Cells.Count == 0)
            {
                break;
            }

            dataRows.Add(row);
        }

        return new SourceWorkbook(
            request.FilePath,
            sheet.Name?.Value ?? request.SheetName ?? "Sheet1",
            headers,
            dataRows,
            request.SourceManifestPath);
    }

    private static Sheet SelectSheet(WorkbookPart workbookPart, string? sheetName)
    {
        var workbook = workbookPart.Workbook ?? throw new AccountingImportException(
        [
            new("InvalidWorkbook", "Workbook metadata is missing.", null, null),
        ]);
        var sheets = workbook.Sheets?.Elements<Sheet>().ToArray() ?? [];
        if (sheets.Length == 0)
        {
            throw new AccountingImportException(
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
            ?? throw new AccountingImportException(
            [
                new("SheetNotFound", $"Worksheet '{sheetName}' was not found.", null, null),
            ]);
    }

    private static IEnumerable<WorksheetRow> ReadRows(WorkbookPart workbookPart, WorksheetPart worksheetPart)
    {
        var worksheet = worksheetPart.Worksheet ?? throw new AccountingImportException(
        [
            new("InvalidWorksheet", "Worksheet metadata is missing.", null, null),
        ]);

        foreach (var row in worksheet.Descendants<Row>())
        {
            if (row.Elements<Cell>().All(c => c.DataType is null && c.CellValue is null && c.InlineString is null && c.CellFormula is null))
            {
                yield return new WorksheetRow((int)(row.RowIndex?.Value ?? 0), []);
                yield break;
            }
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
                yield return new WorksheetRow((int)(row.RowIndex?.Value ?? 0), []);
                continue;
            }

            var values = new string[maxIndex + 1];
            for (var index = 0; index <= maxIndex; index++)
            {
                values[index] = cells.GetValueOrDefault(index, string.Empty);
            }

            yield return new WorksheetRow((int)(row.RowIndex?.Value ?? 0), values);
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

    private static WorksheetRow PadMissing(WorksheetRow row, int columnCount)
    {
        if (row.Cells.Count >= columnCount) return row;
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
