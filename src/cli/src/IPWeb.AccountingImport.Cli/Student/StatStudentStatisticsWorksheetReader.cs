using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public sealed class StatStudentStatisticsWorksheetReader
{
    private const string FlatSourceShape = "importexcel_flat_headers";
    private const string RawNormalSourceShape = "stat_p3_student_count_header_block";
    private const string RawGraduateSourceShape = "stat_p3_graduate_student_grouped_header_block";

    public StatStudentStatisticsSourceWorkbook Read(StatStudentStatisticsImportRequest request)
    {
        if (!File.Exists(request.FilePath))
        {
            throw new StatStudentStatisticsImportException(
            [
                new("FileNotFound", $"File not found: {request.FilePath}", null, null),
            ]);
        }

        using var document = SpreadsheetDocument.Open(request.FilePath, false);
        var workbookPart = document.WorkbookPart ?? throw new StatStudentStatisticsImportException(
        [
            new("InvalidWorkbook", "Workbook part is missing.", null, null),
        ]);

        var sheet = SelectSheet(workbookPart, request.SheetName);
        var worksheetPart = (WorksheetPart)workbookPart.GetPartById(sheet.Id!.Value!);
        var rows = ReadRows(workbookPart, worksheetPart).ToArray();
        if (rows.Length == 0)
        {
            throw new StatStudentStatisticsImportException(
            [
                new("EmptyWorksheet", $"Worksheet '{sheet.Name}' has no rows.", null, null),
            ]);
        }

        var sheetName = sheet.Name?.Value ?? request.SheetName ?? "Sheet1";
        if (TryReadFlatOrSingleHeaderWorkbook(request.FilePath, sheetName, rows, out var flatWorkbook))
        {
            return flatWorkbook;
        }

        if (TryReadGroupedWorkbook(request.FilePath, sheetName, rows, out var groupedWorkbook))
        {
            return groupedWorkbook;
        }

        var fallbackIndex = Array.FindIndex(rows, row => CountNonBlankCells(row.Cells) >= 2);
        if (fallbackIndex < 0)
        {
            fallbackIndex = 0;
        }

        var fallbackHeaders = TrimTrailingEmpty(rows[fallbackIndex].Cells).ToArray();
        return new StatStudentStatisticsSourceWorkbook(
            request.FilePath,
            sheetName,
            fallbackHeaders,
            ReadDataRows(rows, fallbackIndex + 1, fallbackHeaders.Length).ToArray(),
            "unknown");
    }

    private static Sheet SelectSheet(WorkbookPart workbookPart, string? sheetName)
    {
        var workbook = workbookPart.Workbook ?? throw new StatStudentStatisticsImportException(
        [
            new("InvalidWorkbook", "Workbook metadata is missing.", null, null),
        ]);
        var sheets = workbook.Sheets?.Elements<Sheet>().ToArray() ?? [];
        if (sheets.Length == 0)
        {
            throw new StatStudentStatisticsImportException(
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
            ?? throw new StatStudentStatisticsImportException(
            [
                new("SheetNotFound", $"Worksheet '{sheetName}' was not found.", null, null),
            ]);
    }

    private static IEnumerable<StatStudentStatisticsWorksheetRow> ReadDataRows(
        IReadOnlyList<StatStudentStatisticsWorksheetRow> rows,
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

    private static IEnumerable<StatStudentStatisticsWorksheetRow> ReadRows(WorkbookPart workbookPart, WorksheetPart worksheetPart)
    {
        var worksheet = worksheetPart.Worksheet ?? throw new StatStudentStatisticsImportException(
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
                yield return new StatStudentStatisticsWorksheetRow((int)(row.RowIndex?.Value ?? 0), []);
                continue;
            }

            var values = new string[maxIndex + 1];
            for (var index = 0; index <= maxIndex; index++)
            {
                values[index] = cells.GetValueOrDefault(index, string.Empty);
            }

            yield return new StatStudentStatisticsWorksheetRow((int)(row.RowIndex?.Value ?? 0), values);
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

    private static StatStudentStatisticsWorksheetRow PadOrTrim(StatStudentStatisticsWorksheetRow row, int columnCount)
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
               first.StartsWith("備註", StringComparison.Ordinal);
    }

    private static int CountNonBlankCells(IReadOnlyList<string> cells)
        => cells.Count(static cell => !string.IsNullOrWhiteSpace(cell));

    private static bool TryReadFlatOrSingleHeaderWorkbook(
        string filePath,
        string sheetName,
        IReadOnlyList<StatStudentStatisticsWorksheetRow> rows,
        out StatStudentStatisticsSourceWorkbook workbook)
    {
        for (var index = 0; index < Math.Min(rows.Count, 8); index++)
        {
            var headers = TrimTrailingEmpty(rows[index].Cells).ToArray();
            if (!StatStudentStatisticsHeaderMapBuilder.TryBuild(headers, out _, out _, out _))
            {
                continue;
            }

            workbook = new StatStudentStatisticsSourceWorkbook(
                filePath,
                sheetName,
                headers,
                ReadDataRows(rows, index + 1, headers.Length).ToArray(),
                index == 0 ? FlatSourceShape : RawNormalSourceShape);
            return true;
        }

        workbook = default!;
        return false;
    }

    private static bool TryReadGroupedWorkbook(
        string filePath,
        string sheetName,
        IReadOnlyList<StatStudentStatisticsWorksheetRow> rows,
        out StatStudentStatisticsSourceWorkbook workbook)
    {
        for (var index = 0; index < Math.Min(rows.Count - 1, 8); index++)
        {
            var groupHeaders = TrimTrailingEmpty(rows[index].Cells).ToArray();
            var subHeaders = TrimTrailingEmpty(rows[index + 1].Cells).ToArray();
            var headers = CombineGroupedHeaders(groupHeaders, subHeaders).ToArray();
            if (!StatStudentStatisticsHeaderMapBuilder.TryBuild(headers, out _, out var sliceMode, out _) ||
                sliceMode != StatStudentStatisticsSliceMode.Graduate)
            {
                continue;
            }

            workbook = new StatStudentStatisticsSourceWorkbook(
                filePath,
                sheetName,
                headers,
                ReadDataRows(rows, index + 2, headers.Length).ToArray(),
                RawGraduateSourceShape);
            return true;
        }

        workbook = default!;
        return false;
    }

    private static IEnumerable<string> CombineGroupedHeaders(
        IReadOnlyList<string> groupHeaders,
        IReadOnlyList<string> subHeaders)
    {
        var currentGroup = string.Empty;
        var currentGroupCarries = false;
        var width = Math.Max(groupHeaders.Count, subHeaders.Count);
        for (var index = 0; index < width; index++)
        {
            var hasGroupHeader = index < groupHeaders.Count && !string.IsNullOrWhiteSpace(groupHeaders[index]);
            var subHeader = index < subHeaders.Count ? subHeaders[index] : string.Empty;

            if (hasGroupHeader)
            {
                currentGroup = groupHeaders[index];
                currentGroupCarries = !string.IsNullOrWhiteSpace(subHeader);
            }

            var groupHeader = hasGroupHeader
                ? groupHeaders[index]
                : currentGroupCarries
                    ? currentGroup
                    : string.Empty;

            yield return string.IsNullOrWhiteSpace(groupHeader)
                ? subHeader.Trim()
                : string.IsNullOrWhiteSpace(subHeader)
                    ? groupHeader.Trim()
                    : $"{groupHeader.Trim()}{subHeader.Trim()}";
        }
    }
}
