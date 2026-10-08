using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using IPWeb.AccountingImport.Cli.Teacher;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class TeacherClassHourReaderTests
{
    [Fact]
    public void Normalized_reader_preserves_cell_whitespace_and_equal_rows()
    {
        using var fixture = new WorkbookFixture();
        var workbook = new TeacherClassHourWorksheetReader().Read(fixture.Path, "教1");
        Assert.Equal(["學年度", "姓名"], workbook.Headers);
        Assert.Equal(2, workbook.Rows.Count);
        Assert.Equal(" 某師 ", workbook.Rows[0].Cells[1]);
        Assert.Equal(" 某師 ", workbook.Rows[1].Cells[1]);
        Assert.Equal([2, 3], workbook.Rows.Select(r => r.RowNumber));
    }

    [Fact]
    public void Reader_rejects_wrong_normalized_sheet_instead_of_falling_back()
    {
        using var fixture = new WorkbookFixture();
        Assert.ThrowsAny<Exception>(() => new TeacherClassHourWorksheetReader().Read(fixture.Path, "教4-1"));
    }

    private sealed class WorkbookFixture : IDisposable
    {
        private readonly string _folder = Directory.CreateTempSubdirectory("teacher-class-hour-reader-").FullName;
        public string Path => System.IO.Path.Combine(_folder, "normalized.xlsx");
        public WorkbookFixture()
        {
            using var doc = SpreadsheetDocument.Create(Path, SpreadsheetDocumentType.Workbook);
            var book = doc.AddWorkbookPart(); book.Workbook = new Workbook();
            var sheet = book.AddNewPart<WorksheetPart>();
            var data = new SheetData(); sheet.Worksheet = new Worksheet(data);
            data.Append(new Row(Text("A1", "學年度"), Text("B1", "姓名")) { RowIndex = 1 });
            data.Append(new Row(Text("A2", "114"), Text("B2", " 某師 ")) { RowIndex = 2 });
            data.Append(new Row(Text("A3", "114"), Text("B3", " 某師 ")) { RowIndex = 3 });
            book.Workbook.Append(new Sheets(new Sheet { Id = book.GetIdOfPart(sheet), SheetId = 1, Name = "教1" }));
            book.Workbook.Save(); sheet.Worksheet.Save();
        }
        private static Cell Text(string address, string text) => new(new InlineString(new Text(text) { Space = SpaceProcessingModeValues.Preserve })) { CellReference = address, DataType = CellValues.InlineString };
        public void Dispose() => Directory.Delete(_folder, recursive: true);
    }
}
