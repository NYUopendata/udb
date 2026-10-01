using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;

namespace IPWeb.AccountingImport.IntegrationTests;

internal static class TestWorkbookFactory
{
    public static string CreateWorkbook(IReadOnlyList<IReadOnlyList<string>> rows)
        => CreateWorkbook(rows, "財2-1", "會計處私校財2-1.normalized.xlsx");

    public static string CreateWorkbook(
        IReadOnlyList<(string SheetName, IReadOnlyList<IReadOnlyList<string>> Rows)> sheets,
        string fileName)
    {
        var directory = Path.Combine(Path.GetTempPath(), "ipweb-accounting-import-integration", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);
        var path = Path.Combine(directory, fileName);

        using var document = SpreadsheetDocument.Create(path, SpreadsheetDocumentType.Workbook);
        var workbookPart = document.AddWorkbookPart();
        workbookPart.Workbook = new Workbook();
        var workbookSheets = workbookPart.Workbook.AppendChild(new Sheets());

        for (var sheetIndex = 0; sheetIndex < sheets.Count; sheetIndex++)
        {
            var worksheetPart = workbookPart.AddNewPart<WorksheetPart>();
            worksheetPart.Worksheet = new Worksheet(new SheetData());
            workbookSheets.Append(new Sheet
            {
                Id = workbookPart.GetIdOfPart(worksheetPart),
                SheetId = (uint)sheetIndex + 1,
                Name = sheets[sheetIndex].SheetName,
            });

            AppendRows(worksheetPart.Worksheet.GetFirstChild<SheetData>()!, sheets[sheetIndex].Rows);
        }

        workbookPart.Workbook.Save();
        return path;
    }

    public static string CreateWorkbook(
        IReadOnlyList<IReadOnlyList<string>> rows,
        string sheetName,
        string fileName)
    {
        var directory = Path.Combine(Path.GetTempPath(), "ipweb-accounting-import-integration", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);
        var path = Path.Combine(directory, fileName);

        using var document = SpreadsheetDocument.Create(path, SpreadsheetDocumentType.Workbook);
        var workbookPart = document.AddWorkbookPart();
        workbookPart.Workbook = new Workbook();
        var worksheetPart = workbookPart.AddNewPart<WorksheetPart>();
        worksheetPart.Worksheet = new Worksheet(new SheetData());
        var sheets = workbookPart.Workbook.AppendChild(new Sheets());
        sheets.Append(new Sheet
        {
            Id = workbookPart.GetIdOfPart(worksheetPart),
            SheetId = 1,
            Name = sheetName,
        });

        AppendRows(worksheetPart.Worksheet.GetFirstChild<SheetData>()!, rows);

        workbookPart.Workbook.Save();
        return path;
    }

    private static void AppendRows(SheetData sheetData, IReadOnlyList<IReadOnlyList<string>> rows)
    {
        for (var rowIndex = 0; rowIndex < rows.Count; rowIndex++)
        {
            var row = new Row { RowIndex = (uint)rowIndex + 1 };
            for (var columnIndex = 0; columnIndex < rows[rowIndex].Count; columnIndex++)
            {
                row.Append(new Cell
                {
                    CellReference = $"{ColumnName(columnIndex + 1)}{rowIndex + 1}",
                    DataType = CellValues.InlineString,
                    InlineString = new InlineString(new Text(rows[rowIndex][columnIndex])),
                });
            }

            sheetData.Append(row);
        }
    }

    private static string ColumnName(int index)
    {
        var name = string.Empty;
        while (index > 0)
        {
            index--;
            name = (char)('A' + index % 26) + name;
            index /= 26;
        }

        return name;
    }
}
