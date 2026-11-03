using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using IPWeb.AccountingImport.Cli.Teacher;
using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.UnitTests;
public sealed class StatTeacherIntegrationReaderTests
{
    [Theory]
    [InlineData("blank", 0)]
    [InlineData("emptyString", 2)]
    [InlineData("whitespace", 2)]
    [InlineData("formula", 2)]
    [InlineData("metadata", 2)]
    [InlineData("overwide", 2)]
    public void Physical_blank_is_distinct_from_explicit_strings_formula_and_metadata(string kind, int expected)
    {
        var dir = Directory.CreateTempSubdirectory("teacher-reader-").FullName;
        try
        {
            var path = Path.Combine(dir, "test.xlsx");
            using (var doc = SpreadsheetDocument.Create(path, SpreadsheetDocumentType.Workbook))
            {
                var book = doc.AddWorkbookPart(); book.Workbook = new Workbook(); var sheet = book.AddNewPart<WorksheetPart>();
                var data = new SheetData(); sheet.Worksheet = new Worksheet(data);
                data.Append(new Row(Text("A1", "學年度"), Text("B1", "學校代碼")) { RowIndex = 1 });
                var cell = kind switch
                {
                    "blank" => new Cell { CellReference = "A2" },
                    "formula" => new Cell(new CellFormula("\"\""), new CellValue("")) { CellReference = "A2", DataType = CellValues.String },
                    "metadata" => Text("A2", "備註不是實體空白"),
                    "whitespace" => Text("A2", "  "),
                    _ => Text("A2", ""),
                };
                var second = new Row(cell) { RowIndex = 2 };
                if (kind == "overwide") second.Append(Text("C2", "must-not-be-truncated"));
                data.Append(second);
                data.Append(new Row(Text("A3", "114"), Text("B3", "0001")) { RowIndex = 3 });
                book.Workbook.Append(new Sheets(new Sheet { Id = book.GetIdOfPart(sheet), SheetId = 1, Name = "data" }));
                book.Workbook.Save(); sheet.Worksheet.Save();
            }
            var result = new StatTeacherIntegrationWorksheetReader().Read(new ImportRequest(path, null, true, "json", null));
            Assert.Equal(expected, result.Rows.Count);
            if (kind == "overwide") Assert.Equal("must-not-be-truncated", result.Rows[0].Cells[2]);
        }
        finally { Directory.Delete(dir, true); }
    }
    private static Cell Text(string address, string text) => new(new InlineString(new Text(text))) { CellReference = address, DataType = CellValues.InlineString };
}
