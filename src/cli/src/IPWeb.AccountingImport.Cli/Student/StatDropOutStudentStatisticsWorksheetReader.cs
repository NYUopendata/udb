using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public sealed class StatDropOutStudentStatisticsWorksheetReader
{
    public StatDropOutStudentStatisticsSourceWorkbook Read(StatDropOutStudentStatisticsImportRequest request)
    {
        if (!File.Exists(request.FilePath))
        {
            throw new StatDropOutStudentStatisticsImportException(
            [
                new("FileNotFound", $"File not found: {request.FilePath}", null, null),
            ]);
        }

        using var document = SpreadsheetDocument.Open(request.FilePath, false);
        var workbookPart = document.WorkbookPart ?? throw new StatDropOutStudentStatisticsImportException(
        [
            new("InvalidWorkbook", "Workbook part is missing.", null, null),
        ]);

        var sheet = SelectSheet(workbookPart, request.SheetName);
        var worksheetPart = (WorksheetPart)workbookPart.GetPartById(sheet.Id!.Value!);
        var rows = ReadRows(workbookPart, worksheetPart).ToArray();
        if (rows.Length == 0)
        {
            throw new StatDropOutStudentStatisticsImportException(
            [
                new("EmptyWorksheet", $"Worksheet '{sheet.Name}' has no rows.", null, null),
            ]);
        }

        var mergedCells = ReadMergedCells(worksheetPart).ToArray();
        var sheetName = sheet.Name?.Value ?? request.SheetName ?? "Sheet1";

        for (var index = 0; index < rows.Length; index++)
        {
            var headers = TrimTrailingEmpty(rows[index].Cells).ToArray();
            if (!StatDropOutStudentStatisticsHeaderMapBuilder.ContainsAllRequiredHeaders(headers))
            {
                continue;
            }

            return new StatDropOutStudentStatisticsSourceWorkbook(
                request.FilePath,
                sheetName,
                headers,
                ReadDataRows(rows, index + 1, headers.Length).ToArray(),
                "importexcel_flat_headers");
        }

        for (var index = 0; index <= rows.Length - 3; index++)
        {
            var headers = CombineGroupedHeaders(rows, index, 3, mergedCells).ToArray();
            if (!StatDropOutStudentStatisticsHeaderMapBuilder.ContainsAllRequiredHeaders(headers))
            {
                continue;
            }

            return new StatDropOutStudentStatisticsSourceWorkbook(
                request.FilePath,
                sheetName,
                headers,
                ReadDataRows(rows, index + 3, headers.Length).ToArray(),
                "stat_p2_drop_out_student_grouped_header_block");
        }

        var fallbackIndex = Array.FindIndex(rows, row => CountNonBlankCells(row.Cells) >= 2);
        if (fallbackIndex < 0)
        {
            fallbackIndex = 0;
        }

        var fallbackHeaders = TrimTrailingEmpty(rows[fallbackIndex].Cells).ToArray();
        return new StatDropOutStudentStatisticsSourceWorkbook(
            request.FilePath,
            sheetName,
            fallbackHeaders,
            ReadDataRows(rows, fallbackIndex + 1, fallbackHeaders.Length).ToArray(),
            "unknown");
    }

    private static Sheet SelectSheet(WorkbookPart workbookPart, string? sheetName)
    {
        var workbook = workbookPart.Workbook ?? throw new StatDropOutStudentStatisticsImportException(
        [
            new("InvalidWorkbook", "Workbook metadata is missing.", null, null),
        ]);
        var sheets = workbook.Sheets?.Elements<Sheet>().ToArray() ?? [];
        if (sheets.Length == 0)
        {
            throw new StatDropOutStudentStatisticsImportException(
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
            ?? throw new StatDropOutStudentStatisticsImportException(
            [
                new("SheetNotFound", $"Worksheet '{sheetName}' was not found.", null, null),
            ]);
    }

    private static IEnumerable<StatDropOutStudentStatisticsWorksheetRow> ReadDataRows(
        IReadOnlyList<StatDropOutStudentStatisticsWorksheetRow> rows,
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

    private static IEnumerable<StatDropOutStudentStatisticsWorksheetRow> ReadRows(WorkbookPart workbookPart, WorksheetPart worksheetPart)
    {
        var worksheet = worksheetPart.Worksheet ?? throw new StatDropOutStudentStatisticsImportException(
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
                yield return new StatDropOutStudentStatisticsWorksheetRow((int)(row.RowIndex?.Value ?? 0), []);
                continue;
            }

            var values = new string[maxIndex + 1];
            for (var index = 0; index <= maxIndex; index++)
            {
                values[index] = cells.GetValueOrDefault(index, string.Empty);
            }

            yield return new StatDropOutStudentStatisticsWorksheetRow((int)(row.RowIndex?.Value ?? 0), values);
        }
    }

    private static IEnumerable<MergedCellRange> ReadMergedCells(WorksheetPart worksheetPart)
    {
        var mergeCells = worksheetPart.Worksheet?.Elements<MergeCells>().FirstOrDefault();
        if (mergeCells is null)
        {
            yield break;
        }

        foreach (var cell in mergeCells.Elements<MergeCell>())
        {
            if (string.IsNullOrWhiteSpace(cell.Reference?.Value))
            {
                continue;
            }

            yield return MergedCellRange.Parse(cell.Reference!.Value!);
        }
    }

    private static IEnumerable<string> CombineGroupedHeaders(
        IReadOnlyList<StatDropOutStudentStatisticsWorksheetRow> rows,
        int startIndex,
        int headerRowCount,
        IReadOnlyList<MergedCellRange> mergedCells)
    {
        var headerRows = rows.Skip(startIndex).Take(headerRowCount).ToArray();
        var headerRowNumbers = headerRows.Select(static row => row.RowNumber).ToHashSet();
        var maxIndex = headerRows.Max(static row => row.Cells.Count) - 1;
        foreach (var range in mergedCells)
        {
            if (range.IntersectsAny(headerRowNumbers))
            {
                maxIndex = Math.Max(maxIndex, range.EndColumnIndex);
            }
        }

        var rowLookup = rows.ToDictionary(static row => row.RowNumber);
        var combined = new string[maxIndex + 1];
        for (var columnIndex = 0; columnIndex <= maxIndex; columnIndex++)
        {
            var parts = new List<string>();
            foreach (var row in headerRows)
            {
                var value = GetMaterializedHeaderCellValue(rowLookup, row.RowNumber, columnIndex, mergedCells).Trim();
                if (!string.IsNullOrWhiteSpace(value) &&
                    (parts.Count == 0 || !string.Equals(parts[^1], value, StringComparison.Ordinal)))
                {
                    parts.Add(value);
                }
            }

            combined[columnIndex] = string.Concat(parts);
        }

        return TrimTrailingEmpty(combined);
    }

    private static string GetMaterializedHeaderCellValue(
        IReadOnlyDictionary<int, StatDropOutStudentStatisticsWorksheetRow> rowLookup,
        int rowNumber,
        int columnIndex,
        IReadOnlyList<MergedCellRange> mergedCells)
    {
        if (rowLookup.TryGetValue(rowNumber, out var row) && columnIndex < row.Cells.Count && !string.IsNullOrWhiteSpace(row.Cells[columnIndex]))
        {
            return row.Cells[columnIndex];
        }

        foreach (var range in mergedCells)
        {
            if (!range.Contains(rowNumber, columnIndex))
            {
                continue;
            }

            if (rowLookup.TryGetValue(range.StartRow, out var startRow) && range.StartColumnIndex < startRow.Cells.Count)
            {
                return startRow.Cells[range.StartColumnIndex];
            }
        }

        return string.Empty;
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

    private static StatDropOutStudentStatisticsWorksheetRow PadOrTrim(
        StatDropOutStudentStatisticsWorksheetRow row,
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

    private sealed record MergedCellRange(
        int StartRow,
        int EndRow,
        int StartColumnIndex,
        int EndColumnIndex)
    {
        public bool Contains(int rowNumber, int columnIndex)
            => rowNumber >= StartRow && rowNumber <= EndRow && columnIndex >= StartColumnIndex && columnIndex <= EndColumnIndex;

        public bool IntersectsAny(IReadOnlySet<int> rowNumbers)
            => rowNumbers.Any(rowNumber => rowNumber >= StartRow && rowNumber <= EndRow);

        public static MergedCellRange Parse(string reference)
        {
            var parts = reference.Split(':', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
            var start = ParseCellReference(parts[0]);
            var end = parts.Length == 1 ? start : ParseCellReference(parts[1]);
            return new MergedCellRange(start.RowNumber, end.RowNumber, start.ColumnIndex, end.ColumnIndex);
        }

        private static (int RowNumber, int ColumnIndex) ParseCellReference(string reference)
        {
            var column = new string(reference.TakeWhile(char.IsLetter).ToArray());
            var row = new string(reference.SkipWhile(char.IsLetter).ToArray());
            return (int.Parse(row), ColumnIndex(column));
        }
    }
}
