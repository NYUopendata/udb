using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public sealed class StatForeignStudentStatisticsWorksheetReader
{
    private static readonly string[] SupportedSheetNames =
    [
        "學3-1~4",
        "學3-5",
        "學3-7",
    ];

    public IReadOnlyList<StatForeignStudentStatisticsSourceWorkbook> ReadAll(StatForeignStudentStatisticsImportRequest request)
        => ResolveSheetNames(request)
            .Select(sheetName => Read(request with { SheetName = sheetName }))
            .ToArray();

    private static IReadOnlyList<string> ResolveSheetNames(StatForeignStudentStatisticsImportRequest request)
    {
        if (!string.IsNullOrWhiteSpace(request.SheetName))
        {
            return [request.SheetName.Trim()];
        }

        if (!File.Exists(request.FilePath))
        {
            throw new StatForeignStudentStatisticsImportException(
            [
                new("FileNotFound", $"File not found: {request.FilePath}", null, null),
            ]);
        }

        var workbookSheets = ReadSheetNames(request.FilePath);
        var supportedSheets = workbookSheets
            .Where(static sheet => SupportedSheetNames.Contains(sheet, StringComparer.Ordinal))
            .ToArray();

        if (supportedSheets.Length > 0)
        {
            return supportedSheets;
        }

        if (workbookSheets.Length == 0)
        {
            throw new StatForeignStudentStatisticsImportException(
            [
                new("MissingWorksheet", "Workbook has no worksheets.", null, null),
            ]);
        }

        return [workbookSheets[0]];
    }

    private static string[] ReadSheetNames(string filePath)
    {
        if (!File.Exists(filePath))
        {
            return [];
        }

        using var document = SpreadsheetDocument.Open(filePath, false);
        return document.WorkbookPart?.Workbook?.Sheets?.Elements<Sheet>()
            .Select(static sheet => sheet.Name?.Value?.Trim())
            .Where(static name => !string.IsNullOrWhiteSpace(name))
            .Cast<string>()
            .ToArray()
            ?? [];
    }

    private const string RawGroupedSourceShape = "raw-grouped";
    private const string FlatSourceShape = "flat";

    public StatForeignStudentStatisticsSourceWorkbook Read(StatForeignStudentStatisticsImportRequest request)
    {
        if (!File.Exists(request.FilePath))
        {
            throw new StatForeignStudentStatisticsImportException(
            [
                new("FileNotFound", $"File not found: {request.FilePath}", null, null),
            ]);
        }

        using var document = SpreadsheetDocument.Open(request.FilePath, false);
        var workbookPart = document.WorkbookPart ?? throw new StatForeignStudentStatisticsImportException(
        [
            new("InvalidWorkbook", "Workbook part is missing.", null, null),
        ]);

        var sheet = SelectSheet(workbookPart, request.SheetName);
        var worksheetPart = (WorksheetPart)workbookPart.GetPartById(sheet.Id!.Value!);
        var rows = ReadRows(workbookPart, worksheetPart).ToArray();
        if (rows.Length == 0)
        {
            throw new StatForeignStudentStatisticsImportException(
            [
                new("EmptyWorksheet", $"Worksheet '{sheet.Name}' has no rows.", null, null),
            ]);
        }

        var sheetName = sheet.Name?.Value ?? request.SheetName ?? "Sheet1";
        if (TryReadGroupedWorkbook(request.FilePath, sheetName, rows, out var groupedWorkbook))
        {
            return groupedWorkbook;
        }

        if (TryReadFlatWorkbook(request.FilePath, sheetName, rows, out var flatWorkbook))
        {
            return flatWorkbook;
        }

        throw new StatForeignStudentStatisticsImportException(
        [
            new(
                "HeaderRowNotFound",
                $"Unable to resolve supported headers from worksheet '{sheetName}'.",
                null,
                null),
        ]);
    }

    private static bool TryReadFlatWorkbook(
        string filePath,
        string sheetName,
        IReadOnlyList<StatForeignStudentStatisticsWorksheetRow> rows,
        out StatForeignStudentStatisticsSourceWorkbook workbook)
    {
        for (var index = 0; index < Math.Min(rows.Count, 8); index++)
        {
            var headers = TrimTrailingEmpty(rows[index].Cells).ToArray();
            if (!StatForeignStudentStatisticsHeaderMapBuilder.TryBuild(headers, out _, out _))
            {
                continue;
            }

            workbook = new StatForeignStudentStatisticsSourceWorkbook(
                filePath,
                sheetName,
                headers,
                ReadDataRows(rows, index + 1, headers.Length).ToArray(),
                FlatSourceShape);
            return true;
        }

        workbook = default!;
        return false;
    }

    private static bool TryReadGroupedWorkbook(
        string filePath,
        string sheetName,
        IReadOnlyList<StatForeignStudentStatisticsWorksheetRow> rows,
        out StatForeignStudentStatisticsSourceWorkbook workbook)
    {
        for (var index = 0; index < Math.Min(rows.Count - 1, 8); index++)
        {
            var groupHeaders = TrimTrailingEmpty(rows[index].Cells).ToArray();
            var subHeaders = TrimTrailingEmpty(rows[index + 1].Cells).ToArray();
            var headers = CombineGroupedHeaders(groupHeaders, subHeaders).ToArray();
            if (!StatForeignStudentStatisticsHeaderMapBuilder.TryBuild(headers, out _, out _))
            {
                continue;
            }

            workbook = new StatForeignStudentStatisticsSourceWorkbook(
                filePath,
                sheetName,
                headers,
                ReadDataRows(rows, index + 2, headers.Length).ToArray(),
                RawGroupedSourceShape);
            return true;
        }

        workbook = default!;
        return false;
    }

    private static Sheet SelectSheet(WorkbookPart workbookPart, string? sheetName)
    {
        var workbook = workbookPart.Workbook ?? throw new StatForeignStudentStatisticsImportException(
        [
            new("InvalidWorkbook", "Workbook metadata is missing.", null, null),
        ]);
        var sheets = workbook.Sheets?.Elements<Sheet>().ToArray() ?? [];
        if (sheets.Length == 0)
        {
            throw new StatForeignStudentStatisticsImportException(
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
               ?? throw new StatForeignStudentStatisticsImportException(
               [
                   new("SheetNotFound", $"Worksheet '{sheetName}' was not found.", null, null),
               ]);
    }

    private static IEnumerable<StatForeignStudentStatisticsWorksheetRow> ReadRows(
        WorkbookPart workbookPart,
        WorksheetPart worksheetPart)
    {
        var worksheet = worksheetPart.Worksheet ?? throw new StatForeignStudentStatisticsImportException(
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
            yield return new StatForeignStudentStatisticsWorksheetRow((int)(row.RowIndex?.Value ?? 0), values);
        }
    }

    private static IEnumerable<StatForeignStudentStatisticsWorksheetRow> ReadDataRows(
        IReadOnlyList<StatForeignStudentStatisticsWorksheetRow> rows,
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
            yield return StatForeignStudentStatisticsHeaderMapBuilder.CombineGroupedHeader(groupHeader, subHeader);
        }
    }

    private static StatForeignStudentStatisticsWorksheetRow PadOrTrim(
        StatForeignStudentStatisticsWorksheetRow row,
        int columnCount)
    {
        if (row.Cells.Count == columnCount)
        {
            return row;
        }

        var cells = row.Cells.Take(columnCount)
            .Concat(Enumerable.Repeat(string.Empty, Math.Max(0, columnCount - row.Cells.Count)))
            .ToArray();
        return new StatForeignStudentStatisticsWorksheetRow(row.RowNumber, cells);
    }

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
}
