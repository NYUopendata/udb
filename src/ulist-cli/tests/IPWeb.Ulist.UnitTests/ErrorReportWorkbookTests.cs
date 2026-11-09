using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.Validation;
using ImportExcel.Kernal;
using ImportExcel.Queries.ErrorExport;
using IPWeb.Ulist.Application;
using IPWeb.Ulist.Infrastructure;

namespace IPWeb.Ulist.UnitTests;

public sealed class ErrorReportWorkbookTests : IDisposable
{
    private readonly string root = Path.Combine(Path.GetTempPath(), "ulist-error-report-test-" + Guid.NewGuid().ToString("N"));
    public ErrorReportWorkbookTests() => Directory.CreateDirectory(root);
    public void Dispose() => Directory.Delete(root, true);

    public static IEnumerable<object[]> LegacyReportTypes() => new Type[]
    {
        typeof(ExpertiseErrorList), typeof(CanNotImportManager), typeof(CanNotImportEduSystem),
        typeof(CanNotImportTeacher), typeof(UniversityWebAddressError), typeof(DepartmentNotHaveManager),
        typeof(DepartmentInfoError), typeof(DepartmentWebAddressError), typeof(EduSystemInfoError),
        typeof(AdminManagerInfoError), typeof(CollegeNotHaveManager), typeof(DepartmentManagerInfoError),
        typeof(UnitTeacherInfoError), typeof(DepartmentTeacherInfoError), typeof(UnitInfoError), typeof(UnitWebAddressError)
    }.Select(t => new object[] { t });

    [Theory]
    [MemberData(nameof(LegacyReportTypes))]
    public void EveryLegacyColumnAndAtomicValueRetainsItsPositionInActualWorkbook(Type legacyType)
    {
        var legacy = Activator.CreateInstance(legacyType)!;
        var headers = (string[])legacyType.GetProperty("Headers")!.GetValue(legacy)!;
        var modelType = legacyType.BaseType!.GetGenericArguments().Single();
        var model = (ValueObject)Activator.CreateInstance(modelType)!;
        foreach (var property in modelType.GetProperties()) property.SetValue(model, "原值:" + property.Name);
        var values = model.GetAtomicValues().Select(v => (string?)v).ToArray();
        var definition = ErrorReportCatalog.Get(legacyType.Name);
        Assert.Equal(headers, definition.Headers);
        var file = Path.Combine(root, legacyType.Name + ".xlsx");
        Assert.True(new ErrorReportWorkbookWriter().Write(file, [new(legacyType.Name, [values])]));
        using var document = SpreadsheetDocument.Open(file, false);
        Assert.Empty(new OpenXmlValidator().Validate(document));
        var wb = document.WorkbookPart!;
        var sheet = Assert.Single(wb.Workbook!.Sheets!.Elements<Sheet>());
        Assert.Equal(definition.SheetName, sheet.Name!.Value);
        var rows = ((WorksheetPart)wb.GetPartById(sheet.Id!)).Worksheet!.Descendants<Row>().ToArray();
        Assert.Equal(2, rows.Length);
        Assert.Equal(headers, rows[0].Elements<Cell>().Select(c => c.InnerText));
        Assert.Equal(values, rows[1].Elements<Cell>().Select(c => c.InnerText));
        Assert.All(rows.SelectMany(r => r.Elements<Cell>()), cell =>
        {
            Assert.Equal(CellValues.InlineString, cell.DataType!.Value);
            Assert.Null(cell.CellFormula);
        });
        Assert.Null(wb.WorkbookStylesPart);
    }

    [Fact]
    public void ReportOrderUsesActualLegacyListAndDoesNotAddDormantModel()
    {
        var names = new[] { "學術專長錯誤", "學術主管無法匯入", "學制無法匯入", "教師無法匯入", "學校網址連結無效",
            "學系無任何主管", "學系資料欄位格式錯誤", "學系網址連結無效", "學制資料欄位格式錯誤", "行政主管資料欄位格式錯誤",
            "學院無任何學院主管", "學系主管資料欄位格式錯誤", "一級行政單位教師資料欄位格式錯誤", "學系教師資料欄位格式錯誤",
            "行政單位及各類中心基本資料表欄位格式錯誤", "行政單位及各類中心網址連結無效",
            // New sheets appended after the 16 legacy sheets, so the legacy order and columns stay unchanged.
            "學校資料錯誤", "校區資料錯誤", "學院資料錯誤", "學院主管資料欄位格式錯誤", "院聘教師資料欄位格式錯誤" };
        Assert.Equal(names, ErrorReportCatalog.All.Select(d => d.SheetName));
        Assert.Equal(214, ErrorReportCatalog.All.Take(16).Sum(d => d.Headers.Count));
        Assert.Equal(268, ErrorReportCatalog.All.Sum(d => d.Headers.Count));
        var sheets = ErrorReportCatalog.All.Reverse().Select(d => new ErrorReportSheet(d.Id,
            [Enumerable.Repeat<string?>("值", d.Headers.Count)])).ToArray();
        var file = Path.Combine(root, "all.xlsx");
        new ErrorReportWorkbookWriter().Write(file, sheets);
        using var doc = SpreadsheetDocument.Open(file, false);
        Assert.Equal(names, doc.WorkbookPart!.Workbook!.Sheets!.Elements<Sheet>().Select(s => s.Name!.Value));
        Assert.Throws<ArgumentException>(() => new ErrorReportSheet("CanNotImportDepartment", []));
    }

    [Fact]
    public void NullSpaceEmptyAndLiteralTextAreDistinctAndIdenticalSourceRowsAreNotDeduplicated()
    {
        string?[] values = [null, "", " ", "=SUM(A1:A2)", "&amp;", "  原文\n", "000012"];
        var sheet = new ErrorReportSheet("UniversityWebAddressError", [values, values]);
        values[0] = "呼叫後修改不能污染快照";
        var file = Path.Combine(root, "literal.xlsx");
        new ErrorReportWorkbookWriter().Write(file, [sheet]);
        using var doc = SpreadsheetDocument.Open(file, false);
        var rows = doc.WorkbookPart!.WorksheetParts.Single().Worksheet!.Descendants<Row>().Skip(1).ToArray();
        Assert.Equal(2, rows.Length);
        foreach (var row in rows)
            Assert.Equal(new[] { " ", "", " ", "=SUM(A1:A2)", "&amp;", "  原文\n", "000012" }, row.Elements<Cell>().Select(c => c.InnerText));
        Assert.Empty(doc.WorkbookPart.WorksheetParts.Single().Worksheet!.Descendants<CellFormula>());
    }

    [Fact]
    public void EmptySheetsAndEntirelyEmptyWorkbookAreOmitted()
    {
        var file = Path.Combine(root, "empty.xlsx");
        Assert.False(new ErrorReportWorkbookWriter().Write(file, [new("CanNotImportTeacher", [])]));
        Assert.Empty(Directory.GetFiles(root));
        var row = Enumerable.Repeat<string?>("值", 7);
        Assert.True(new ErrorReportWorkbookWriter().Write(file,
            [new("CanNotImportTeacher", []), new("UniversityWebAddressError", [row])]));
        using var doc = SpreadsheetDocument.Open(file, false);
        Assert.Equal("學校網址連結無效", Assert.Single(doc.WorkbookPart!.Workbook!.Sheets!.Elements<Sheet>()).Name!.Value);
    }

    [Theory]
    [InlineData("duplicate")]
    [InlineData("width")]
    [InlineData("length")]
    [InlineData("xml")]
    public void InvalidReportFailsWithoutPublishingOrLeavingTemporaryFiles(string kind)
    {
        var file = Path.Combine(root, "invalid.xlsx");
        var exception = Record.Exception(() =>
        {
            var values = Enumerable.Repeat<string?>("值", kind == "width" ? 6 : 7).ToArray();
            if (kind == "length") values[0] = new string('文', 32768);
            if (kind == "xml") values[0] = "invalid\u0001";
            var sheet = new ErrorReportSheet("UniversityWebAddressError", [values]);
            new ErrorReportWorkbookWriter().Write(file, kind == "duplicate" ? [sheet, sheet] : [sheet]);
        });
        if (kind == "xml") Assert.IsType<System.Xml.XmlException>(exception);
        else Assert.IsType<ArgumentException>(exception);
        Assert.Empty(Directory.GetFileSystemEntries(root));
    }

    [Fact]
    public void ExistingOutputIsNeverOverwritten()
    {
        var file = Path.Combine(root, "existing.xlsx");
        File.WriteAllText(file, "original");
        var sheet = new ErrorReportSheet("UniversityWebAddressError", [Enumerable.Repeat<string?>("值", 7)]);
        Assert.Throws<ArgumentException>(() => new ErrorReportWorkbookWriter().Write(file, [sheet]));
        Assert.Equal("original", File.ReadAllText(file));
        Assert.Single(Directory.GetFileSystemEntries(root));
    }
}
