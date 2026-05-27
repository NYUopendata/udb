using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public sealed class SirdCollegeGrandPeopleStatisticsAndDegreeInfoWorksheetReader
{
    public SirdCollegeGrandPeopleStatisticsAndDegreeInfoSourceWorkbook Read(SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportRequest request)
    {
        if (!File.Exists(request.FilePath))
        {
            throw new SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportException(
            [
                new("FileNotFound", $"File not found: {request.FilePath}", null, null),
            ]);
        }

        using var document = SpreadsheetDocument.Open(request.FilePath, false);
        var workbookPart = document.WorkbookPart ?? throw new SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportException(
        [
            new("InvalidWorkbook", "Workbook part is missing.", null, null),
        ]);

        var sheet = SelectSheet(workbookPart, request.SheetName);
        var worksheetPart = (WorksheetPart)workbookPart.GetPartById(sheet.Id!.Value!);
        var rows = ReadRows(workbookPart, worksheetPart).ToArray();
        if (rows.Length == 0)
        {
            throw new SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportException(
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
        IReadOnlyList<SirdCollegeGrandPeopleStatisticsAndDegreeInfoWorksheetRow> rows,
        out SirdCollegeGrandPeopleStatisticsAndDegreeInfoSourceWorkbook workbook)
    {
        for (var index = 0; index < rows.Count; index++)
        {
            var headers = TrimTrailingEmpty(rows[index].Cells).ToArray();
            if (headers.Length == 0 || !SirdCollegeGrandPeopleStatisticsAndDegreeInfoHeaderMapBuilder.ContainsAllRequiredHeaders(headers))
            {
                continue;
            }

            workbook = new SirdCollegeGrandPeopleStatisticsAndDegreeInfoSourceWorkbook(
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
        IReadOnlyList<SirdCollegeGrandPeopleStatisticsAndDegreeInfoWorksheetRow> rows,
        out SirdCollegeGrandPeopleStatisticsAndDegreeInfoSourceWorkbook workbook)
    {
        for (var rowIndex = 0; rowIndex < rows.Count; rowIndex++)
        {
            var startColumn = FindGroupedHeaderStart(rows, rowIndex);
            if (startColumn < 0)
            {
                continue;
            }

            var headers = SirdCollegeGrandPeopleStatisticsAndDegreeInfoHeaderMapBuilder.GroupedHeaders.ToArray();
            var mappedRows = new List<SirdCollegeGrandPeopleStatisticsAndDegreeInfoWorksheetRow>();
            for (var dataIndex = rowIndex + 3; dataIndex < rows.Count; dataIndex++)
            {
                var source = rows[dataIndex];
                var cells = Enumerable.Range(0, headers.Length)
                    .Select(offset => GetCell(source.Cells, startColumn + offset))
                    .ToArray();
                var row = new SirdCollegeGrandPeopleStatisticsAndDegreeInfoWorksheetRow(source.RowNumber, cells);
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

            workbook = new SirdCollegeGrandPeopleStatisticsAndDegreeInfoSourceWorkbook(
                filePath,
                sheetName,
                headers,
                mappedRows,
                "college_grand_grouped_headers");
            return true;
        }

        workbook = default!;
        return false;
    }

    private static SirdCollegeGrandPeopleStatisticsAndDegreeInfoSourceWorkbook ReadFallbackWorkbook(
        string filePath,
        string sheetName,
        IReadOnlyList<SirdCollegeGrandPeopleStatisticsAndDegreeInfoWorksheetRow> rows)
    {
        var headerIndex = Array.FindIndex(rows.ToArray(), row => CountNonBlankCells(row.Cells) >= 2);
        if (headerIndex < 0)
        {
            headerIndex = 0;
        }

        var headers = TrimTrailingEmpty(rows[headerIndex].Cells).ToArray();
        return new SirdCollegeGrandPeopleStatisticsAndDegreeInfoSourceWorkbook(
            filePath,
            sheetName,
            headers,
            ReadDataRows(rows, headerIndex + 1, headers.Length).ToArray(),
            "unknown");
    }

    private static int FindGroupedHeaderStart(
        IReadOnlyList<SirdCollegeGrandPeopleStatisticsAndDegreeInfoWorksheetRow> rows,
        int rowIndex)
    {
        if (rowIndex + 2 >= rows.Count)
        {
            return -1;
        }

        var current = rows[rowIndex].Cells.Select(HeaderMapBuilder.Normalize).ToArray();
        var next = rows[rowIndex + 1].Cells.Select(HeaderMapBuilder.Normalize).ToArray();
        var next2 = rows[rowIndex + 2].Cells.Select(HeaderMapBuilder.Normalize).ToArray();
        var degreeHeader = HeaderMapBuilder.Normalize("畢業授予學位");
        var totalHeader = HeaderMapBuilder.Normalize("畢業總人數");

        for (var index = 0; index < current.Length; index++)
        {
            if (!string.Equals(current[index], HeaderMapBuilder.Normalize("學年度"), StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            var currentSlice = current.Skip(index).ToArray();
            var nextSlice = next.Skip(index).ToArray();
            var next2Slice = next2.Skip(index).ToArray();
            if (currentSlice.Contains(HeaderMapBuilder.Normalize("學制代碼"), StringComparer.OrdinalIgnoreCase) &&
                currentSlice.Contains(HeaderMapBuilder.Normalize("學制班別"), StringComparer.OrdinalIgnoreCase) &&
                currentSlice.Contains(degreeHeader, StringComparer.OrdinalIgnoreCase) &&
                currentSlice.Contains(totalHeader, StringComparer.OrdinalIgnoreCase) &&
                nextSlice.Contains(HeaderMapBuilder.Normalize("中文名稱"), StringComparer.OrdinalIgnoreCase) &&
                nextSlice.Contains(HeaderMapBuilder.Normalize("英文名稱"), StringComparer.OrdinalIgnoreCase) &&
                next2Slice.Contains(HeaderMapBuilder.Normalize("全稱"), StringComparer.OrdinalIgnoreCase) &&
                next2Slice.Contains(HeaderMapBuilder.Normalize("簡稱"), StringComparer.OrdinalIgnoreCase) &&
                next2Slice.Contains(HeaderMapBuilder.Normalize("小計"), StringComparer.OrdinalIgnoreCase) &&
                next2Slice.Contains(HeaderMapBuilder.Normalize("男"), StringComparer.OrdinalIgnoreCase) &&
                next2Slice.Contains(HeaderMapBuilder.Normalize("女"), StringComparer.OrdinalIgnoreCase))
            {
                return index;
            }
        }

        return -1;
    }

    private static IEnumerable<SirdCollegeGrandPeopleStatisticsAndDegreeInfoWorksheetRow> ReadDataRows(
        IReadOnlyList<SirdCollegeGrandPeopleStatisticsAndDegreeInfoWorksheetRow> rows,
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
        var workbook = workbookPart.Workbook ?? throw new SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportException(
        [
            new("InvalidWorkbook", "Workbook metadata is missing.", null, null),
        ]);
        var sheets = workbook.Sheets?.Elements<Sheet>().ToArray() ?? [];
        if (sheets.Length == 0)
        {
            throw new SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportException(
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
               throw new SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportException(
               [
                   new("SheetNotFound", $"Worksheet '{sheetName}' was not found.", null, null),
               ]);
    }

    private static IEnumerable<SirdCollegeGrandPeopleStatisticsAndDegreeInfoWorksheetRow> ReadRows(WorkbookPart workbookPart, WorksheetPart worksheetPart)
    {
        var worksheet = worksheetPart.Worksheet ?? throw new SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportException(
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
                yield return new SirdCollegeGrandPeopleStatisticsAndDegreeInfoWorksheetRow((int)(row.RowIndex?.Value ?? 0), []);
                continue;
            }

            var values = new string[maxIndex + 1];
            for (var index = 0; index <= maxIndex; index++)
            {
                values[index] = cells.GetValueOrDefault(index, string.Empty);
            }

            yield return new SirdCollegeGrandPeopleStatisticsAndDegreeInfoWorksheetRow((int)(row.RowIndex?.Value ?? 0), values);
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

    private static SirdCollegeGrandPeopleStatisticsAndDegreeInfoWorksheetRow PadOrTrim(
        SirdCollegeGrandPeopleStatisticsAndDegreeInfoWorksheetRow row,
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
