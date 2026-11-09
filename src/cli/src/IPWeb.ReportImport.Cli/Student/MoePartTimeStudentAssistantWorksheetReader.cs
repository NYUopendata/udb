using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.ReportImport.Cli.Student;

public sealed class MoePartTimeStudentAssistantWorksheetReader
{
    public MoePartTimeStudentAssistantSourceWorkbook Read(MoePartTimeStudentAssistantImportRequest request)
    {
        if (request.SourceProfile is not null || request.DataSource is not null || request.SourceManifestPath is not null)
        {
            return MoePartTimeStudentAssistantComponents.Read(request);
        }

        if (!File.Exists(request.FilePath))
        {
            throw new MoePartTimeStudentAssistantImportException(
            [
                new("FileNotFound", $"File not found: {request.FilePath}", null, null),
            ]);
        }

        using var document = SpreadsheetDocument.Open(request.FilePath, false);
        var workbookPart = document.WorkbookPart ?? throw new MoePartTimeStudentAssistantImportException(
        [
            new("InvalidWorkbook", "Workbook part is missing.", null, null),
        ]);

        var sheet = SelectSheet(workbookPart, request.SheetName);
        var worksheetPart = (WorksheetPart)workbookPart.GetPartById(sheet.Id!.Value!);
        var rows = ReadRows(workbookPart, worksheetPart).ToArray();
        if (rows.Length == 0)
        {
            throw new MoePartTimeStudentAssistantImportException(
            [
                new("EmptyWorksheet", $"Worksheet '{sheet.Name}' has no rows.", null, null),
            ]);
        }

        var sheetName = sheet.Name?.Value ?? request.SheetName ?? "Sheet1";
        var headers = TrimTrailingEmpty(rows[0].Cells).ToArray();
        if (rows[0].RowNumber != 1 || !MoePartTimeStudentAssistantHeaderMapBuilder.ContainsAllRequiredHeaders(headers))
            throw new MoePartTimeStudentAssistantImportException([new("StandardHeaderRequired", "輸入需由共用正規化工具產生，且標準表頭必須在第一列。", null, null)]);
        return new(request.FilePath, sheetName, headers, ReadDataRows(rows, 1, headers.Length).ToArray(), "importexcel_flat_headers");
    }

    internal static MoePartTimeStudentAssistantWorksheetRow[] ReadPhysical(string path, string sheetName)
    {
        using var document = SpreadsheetDocument.Open(path, false);
        var workbook = document.WorkbookPart ?? throw new InvalidDataException("Workbook part is missing.");
        var sheet = SelectSheet(workbook, sheetName);
        return ReadRows(workbook, (WorksheetPart)workbook.GetPartById(sheet.Id!.Value!), trimValues: false).ToArray();
    }

    private static Sheet SelectSheet(WorkbookPart workbookPart, string? sheetName)
    {
        var workbook = workbookPart.Workbook ?? throw new MoePartTimeStudentAssistantImportException(
        [
            new("InvalidWorkbook", "Workbook metadata is missing.", null, null),
        ]);
        var sheets = workbook.Sheets?.Elements<Sheet>().ToArray() ?? [];
        if (sheets.Length == 0)
        {
            throw new MoePartTimeStudentAssistantImportException(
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
            ?? throw new MoePartTimeStudentAssistantImportException(
            [
                new("SheetNotFound", $"Worksheet '{sheetName}' was not found.", null, null),
            ]);
    }

    private static IEnumerable<MoePartTimeStudentAssistantWorksheetRow> ReadDataRows(
        IReadOnlyList<MoePartTimeStudentAssistantWorksheetRow> rows,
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

    private static IEnumerable<MoePartTimeStudentAssistantWorksheetRow> ReadRows(WorkbookPart workbookPart, WorksheetPart worksheetPart, bool trimValues = true)
    {
        var worksheet = worksheetPart.Worksheet ?? throw new MoePartTimeStudentAssistantImportException(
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
                var value = GetCellText(workbookPart, cell);
                cells[columnIndex] = trimValues ? value.Trim() : value;
            }

            if (maxIndex < 0)
            {
                yield return new MoePartTimeStudentAssistantWorksheetRow((int)(row.RowIndex?.Value ?? 0), []);
                continue;
            }

            var values = new string[maxIndex + 1];
            for (var index = 0; index <= maxIndex; index++)
            {
                values[index] = cells.GetValueOrDefault(index, string.Empty);
            }

            yield return new MoePartTimeStudentAssistantWorksheetRow((int)(row.RowIndex?.Value ?? 0), values);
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

    private static MoePartTimeStudentAssistantWorksheetRow PadOrTrim(MoePartTimeStudentAssistantWorksheetRow row, int columnCount)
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
