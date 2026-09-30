using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public sealed class SirdJointDualDegreeStudentsStatisticsWorksheetReader
{
    public SirdJointDualDegreeStudentsStatisticsSourceWorkbook Read(
        SirdJointDualDegreeStudentsStatisticsImportRequest request)
    {
        if (!File.Exists(request.FilePath))
        {
            throw new SirdJointDualDegreeStudentsStatisticsImportException(
            [
                new("FileNotFound", $"File not found: {request.FilePath}", null, null),
            ]);
        }

        using var document = SpreadsheetDocument.Open(request.FilePath, false);
        var workbookPart = document.WorkbookPart ?? throw new SirdJointDualDegreeStudentsStatisticsImportException(
        [
            new("InvalidWorkbook", "Workbook part is missing.", null, null),
        ]);

        var sheet = SelectSheet(workbookPart, request.SheetName);
        var worksheetPart = (WorksheetPart)workbookPart.GetPartById(sheet.Id!.Value!);
        var rows = ReadRows(workbookPart, worksheetPart).ToArray();
        if (rows.Length == 0)
        {
            throw new SirdJointDualDegreeStudentsStatisticsImportException(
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
        IReadOnlyList<SirdJointDualDegreeStudentsStatisticsWorksheetRow> rows,
        out SirdJointDualDegreeStudentsStatisticsSourceWorkbook workbook)
    {
        for (var index = 0; index < rows.Count; index++)
        {
            var headers = TrimTrailingEmpty(rows[index].Cells).ToArray();
            if (headers.Length == 0 ||
                !SirdJointDualDegreeStudentsStatisticsHeaderMapBuilder.ContainsAllRequiredHeaders(headers))
            {
                continue;
            }

            workbook = new SirdJointDualDegreeStudentsStatisticsSourceWorkbook(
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
        IReadOnlyList<SirdJointDualDegreeStudentsStatisticsWorksheetRow> rows,
        out SirdJointDualDegreeStudentsStatisticsSourceWorkbook workbook)
    {
        for (var rowIndex = 0; rowIndex < rows.Count; rowIndex++)
        {
            var startColumn = FindGroupedHeaderStart(rows, rowIndex);
            if (startColumn < 0)
            {
                continue;
            }

            var headers = SirdJointDualDegreeStudentsStatisticsHeaderMapBuilder.GroupedHeaders.ToArray();
            var mappedRows = new List<SirdJointDualDegreeStudentsStatisticsWorksheetRow>();
            for (var dataIndex = rowIndex + 3; dataIndex < rows.Count; dataIndex++)
            {
                var source = rows[dataIndex];
                var cells = Enumerable.Range(0, headers.Length)
                    .Select(offset => GetCell(source.Cells, startColumn + offset))
                    .ToArray();
                var row = new SirdJointDualDegreeStudentsStatisticsWorksheetRow(source.RowNumber, cells);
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

            workbook = new SirdJointDualDegreeStudentsStatisticsSourceWorkbook(
                filePath,
                sheetName,
                headers,
                mappedRows,
                "joint_dual_grouped_headers");
            return true;
        }

        workbook = default!;
        return false;
    }

    private static SirdJointDualDegreeStudentsStatisticsSourceWorkbook ReadFallbackWorkbook(
        string filePath,
        string sheetName,
        IReadOnlyList<SirdJointDualDegreeStudentsStatisticsWorksheetRow> rows)
    {
        var headerIndex = Array.FindIndex(rows.ToArray(), row => CountNonBlankCells(row.Cells) >= 2);
        if (headerIndex < 0)
        {
            headerIndex = 0;
        }

        var headers = TrimTrailingEmpty(rows[headerIndex].Cells).ToArray();
        return new SirdJointDualDegreeStudentsStatisticsSourceWorkbook(
            filePath,
            sheetName,
            headers,
            ReadDataRows(rows, headerIndex + 1, headers.Length).ToArray(),
            "unknown");
    }

    private static int FindGroupedHeaderStart(
        IReadOnlyList<SirdJointDualDegreeStudentsStatisticsWorksheetRow> rows,
        int rowIndex)
    {
        if (rowIndex + 2 >= rows.Count)
        {
            return -1;
        }

        var current = rows[rowIndex].Cells.Select(HeaderMapBuilder.Normalize).ToArray();
        var next = rows[rowIndex + 1].Cells.Select(HeaderMapBuilder.Normalize).ToArray();
        var next2 = rows[rowIndex + 2].Cells.Select(HeaderMapBuilder.Normalize).ToArray();
        var yearHeader = HeaderMapBuilder.Normalize("學年度");
        var degreeHeader = HeaderMapBuilder.Normalize("授予學位");
        var studyHeader = HeaderMapBuilder.Normalize("修讀學生數");
        var totalHeader = HeaderMapBuilder.Normalize("已取得學位之累計學生數");
        var nativeHeader = HeaderMapBuilder.Normalize("本國學生");
        var oppositeHeader = HeaderMapBuilder.Normalize("對方學校學生");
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
            var next2Slice = next2.Skip(index).ToArray();
            if (currentSlice.Contains(HeaderMapBuilder.Normalize("學制代碼"), StringComparer.OrdinalIgnoreCase) &&
                currentSlice.Contains(degreeHeader, StringComparer.OrdinalIgnoreCase) &&
                currentSlice.Contains(studyHeader, StringComparer.OrdinalIgnoreCase) &&
                currentSlice.Contains(totalHeader, StringComparer.OrdinalIgnoreCase) &&
                nextSlice.Contains(nativeHeader, StringComparer.OrdinalIgnoreCase) &&
                nextSlice.Contains(oppositeHeader, StringComparer.OrdinalIgnoreCase) &&
                next2Slice.Contains(maleHeader, StringComparer.OrdinalIgnoreCase) &&
                next2Slice.Contains(femaleHeader, StringComparer.OrdinalIgnoreCase))
            {
                return index;
            }
        }

        return -1;
    }

    private static IEnumerable<SirdJointDualDegreeStudentsStatisticsWorksheetRow> ReadDataRows(
        IReadOnlyList<SirdJointDualDegreeStudentsStatisticsWorksheetRow> rows,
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
        var workbook = workbookPart.Workbook ?? throw new SirdJointDualDegreeStudentsStatisticsImportException(
        [
            new("InvalidWorkbook", "Workbook metadata is missing.", null, null),
        ]);
        var sheets = workbook.Sheets?.Elements<Sheet>().ToArray() ?? [];
        if (sheets.Length == 0)
        {
            throw new SirdJointDualDegreeStudentsStatisticsImportException(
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
               throw new SirdJointDualDegreeStudentsStatisticsImportException(
               [
                   new("SheetNotFound", $"Worksheet '{sheetName}' was not found.", null, null),
               ]);
    }

    private static IEnumerable<SirdJointDualDegreeStudentsStatisticsWorksheetRow> ReadRows(
        WorkbookPart workbookPart,
        WorksheetPart worksheetPart)
    {
        var worksheet = worksheetPart.Worksheet ?? throw new SirdJointDualDegreeStudentsStatisticsImportException(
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
            yield return new SirdJointDualDegreeStudentsStatisticsWorksheetRow((int)row.RowIndex!.Value, values);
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

    private static SirdJointDualDegreeStudentsStatisticsWorksheetRow PadOrTrim(
        SirdJointDualDegreeStudentsStatisticsWorksheetRow row,
        int columnCount)
    {
        if (row.Cells.Count == columnCount)
        {
            return row;
        }

        var cells = row.Cells.Take(columnCount)
            .Concat(Enumerable.Repeat(string.Empty, Math.Max(0, columnCount - row.Cells.Count)))
            .ToArray();
        return new SirdJointDualDegreeStudentsStatisticsWorksheetRow(row.RowNumber, cells);
    }
}
