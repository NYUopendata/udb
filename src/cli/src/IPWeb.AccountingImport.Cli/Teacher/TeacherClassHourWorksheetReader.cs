using IPWeb.AccountingImport.Contracts.Accounting;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;

namespace IPWeb.AccountingImport.Cli.Teacher;

public sealed class TeacherClassHourWorksheetReader
{
    public SourceWorkbook Read(string path, string sheetName)
    {
        var rows = ReadAllRows(path, sheetName);
        if (rows.Count < 2 || rows[0].RowNumber != 1)
            throw new InvalidDataException("Normalized workbook must have one header row and at least one data row.");
        var headers = rows[0].Cells.ToArray();
        if (headers.Length == 0) throw new InvalidDataException("Normalized headers are empty.");
        return new SourceWorkbook(path, sheetName, headers, rows.Skip(1).ToArray(), null);
    }

    public IReadOnlyList<WorksheetRow> ReadAllRows(string path, string sheetName)
    {
        if (!File.Exists(path)) throw new FileNotFoundException("Workbook was not found.", path);
        using var document = SpreadsheetDocument.Open(path, false);
        var book = document.WorkbookPart ?? throw new InvalidDataException("Normalized workbook part is missing.");
        var workbook = book.Workbook ?? throw new InvalidDataException("Normalized workbook metadata is missing.");
        var sheet = workbook.Sheets?.Elements<Sheet>().SingleOrDefault(s => s.Name?.Value == sheetName)
            ?? throw new InvalidDataException($"Normalized sheet '{sheetName}' was not found.");
        var part = (WorksheetPart)book.GetPartById(sheet.Id?.Value ?? throw new InvalidDataException("Normalized sheet ID is missing."));
        var worksheet = part.Worksheet ?? throw new InvalidDataException("Normalized worksheet data is missing.");
        var rows = worksheet.Descendants<Row>().Select(row => ParseRow(book, row)).ToArray();
        return rows;
    }

    private static WorksheetRow ParseRow(WorkbookPart book, Row row)
    {
        var cells = new SortedDictionary<int, string>();
        foreach (var cell in row.Elements<Cell>())
        {
            var index = ColumnIndex(cell.CellReference?.Value);
            if (cells.ContainsKey(index)) throw new InvalidDataException("Duplicate normalized cell reference.");
            cells[index] = Value(book, cell);
        }
        var width = cells.Count == 0 ? 0 : cells.Keys.Max() + 1;
        var values = new string[width];
        for (var i = 0; i < width; i++) values[i] = cells.GetValueOrDefault(i, "");
        return new WorksheetRow(checked((int)(row.RowIndex?.Value ?? 0)), values);
    }

    private static string Value(WorkbookPart book, Cell cell)
    {
        if (cell.DataType?.Value == CellValues.SharedString)
        {
            if (!int.TryParse(cell.CellValue?.Text, out var index)) throw new InvalidDataException("Invalid shared string index.");
            return book.SharedStringTablePart?.SharedStringTable?.Elements<SharedStringItem>().ElementAtOrDefault(index)?.InnerText
                ?? throw new InvalidDataException("Shared string item is missing.");
        }
        if (cell.DataType?.Value == CellValues.InlineString) return cell.InlineString?.InnerText ?? "";
        if (cell.DataType?.Value == CellValues.Boolean) return cell.CellValue?.Text == "1" ? "TRUE" : "FALSE";
        return cell.CellValue?.Text ?? "";
    }

    private static int ColumnIndex(string? reference)
    {
        if (string.IsNullOrWhiteSpace(reference)) throw new InvalidDataException("Normalized cell reference is missing.");
        var value = 0;
        foreach (var ch in reference)
        {
            if (ch is < 'A' or > 'Z') break;
            value = checked(value * 26 + (ch - 'A' + 1));
        }
        if (value == 0) throw new InvalidDataException("Invalid normalized cell reference.");
        return value - 1;
    }
}
