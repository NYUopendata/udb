using System.Security.Cryptography;
using System.Text.Json;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.School;
using IPWeb.AccountingImport.Contracts.Accounting;
namespace IPWeb.AccountingImport.UnitTests;

public sealed class MemberOfTheBoardRelativesByBloodSourceTests : IDisposable
{
    private readonly string dir = Path.Combine(Path.GetTempPath(), "school16-" + Guid.NewGuid().ToString("N"));
    [Theory]
    [InlineData("高教.xlsx")]
    [InlineData("技專.xlsx")]
    [InlineData("統計處.xlsx")]
    [InlineData("plain.xlsx")]
    public void Batch_source_always_MOE_not_filename_classification(string name) { var q = Workbook(name); var s = new MemberOfTheBoardRelativesByBloodReadSourceStage(new(q)).Execute(q); Assert.Equal("MOE", s.DataSource); Assert.Single(s.Rows); Assert.Equal("113", s.Rows[0].Cells[0].Value); }
    [Theory]
    [InlineData("hash")]
    [InlineData("missing")]
    [InlineData("symlink")]
    [InlineData("path")]
    public void Manifest_integrity_precedes_read(string mode) { var q = Workbook(); if (mode == "hash") File.AppendAllText(q.FilePath, "bad"); if (mode == "missing") q = q with { SourceManifestPath = null }; if (mode == "path") q = q with { FilePath = q.SourceManifestPath! }; if (mode == "symlink") { var link = Path.Combine(dir, "link.xlsx"); File.CreateSymbolicLink(link, q.FilePath); q = q with { FilePath = link }; } Assert.Throws<AccountingImportException>(() => new MemberOfTheBoardRelativesByBloodReadSourceStage(new(q)).Execute(q)); }
    [Theory]
    [InlineData("formula")]
    [InlineData("merged")]
    [InlineData("dateformat")]
    public void Unsupported_shapes_require_other_profile(string mode) { var q = Workbook(mode: mode); Assert.Throws<AccountingImportException>(() => new MemberOfTheBoardRelativesByBloodReadSourceStage(new(q)).Execute(q)); }
    [Theory]
    [InlineData("numeric", "100")]
    [InlineData("grouped", "1,000")]
    [InlineData("textformat", "100")]
    public void Approved_numeric_styles_follow_NPOI_formatter(string mode, string expected) { var q = Workbook(mode: mode); var s = new MemberOfTheBoardRelativesByBloodReadSourceStage(new(q)).Execute(q); Assert.Equal(expected, Assert.Single(s.Rows).Cells.Single(c => c.Column == 5).Value); }
    [Fact] public void Physical_blank_stops_at_first_row() { var q = Workbook(mode: "stop"); Assert.Single(new MemberOfTheBoardRelativesByBloodReadSourceStage(new(q)).Execute(q).Rows); }
    internal ImportRequest Workbook(string name = "source.xlsx", string mode = "")
    {
        Directory.CreateDirectory(dir); var original = Path.Combine(dir, name); var copy = Path.Combine(dir, "normalized.xlsx"); var manifest = Path.Combine(dir, "manifest.json");
        using (var doc = SpreadsheetDocument.Create(original, SpreadsheetDocumentType.Workbook)) { var b = doc.AddWorkbookPart(); b.Workbook = new Workbook(); var p = b.AddNewPart<WorksheetPart>(); var data = new SheetData(); p.Worksheet = new Worksheet(data); string[] headers = ["學年度", "設立別", "學校類別", "學校代碼", "學校名稱", "人數"]; string[] values = ["113", "私立", "一般大學", "0001", "大學", "7"]; foreach (var (vals, num) in new[] { (headers, 1), (values, 2) }) { var row = new Row { RowIndex = (uint)num }; for (var i = 0; i < vals.Length; i++) { var cell = new Cell { CellReference = $"{(char)('A' + i)}{num}", DataType = CellValues.InlineString, InlineString = new InlineString(new Text(vals[i])) }; if (num == 2 && i == 5) { if (mode == "formula") cell.CellFormula = new CellFormula("1+1"); if (mode is "numeric" or "grouped" or "textformat" or "dateformat") { cell = new Cell { CellReference = "F2", CellValue = new CellValue(mode == "grouped" ? "1000" : "1E+2") }; var styles = b.AddNewPart<WorkbookStylesPart>(); styles.Stylesheet = new Stylesheet(new CellFormats(new CellFormat { NumberFormatId = mode == "grouped" ? 3U : mode == "textformat" ? 49U : mode == "dateformat" ? 14U : 0U })); } } row.Append(cell); } data.Append(row); } if (mode == "merged") p.Worksheet.Append(new MergeCells(new MergeCell { Reference = "A3:B3" })); if (mode == "stop") { data.Append(new Row { RowIndex = 3 }); var last = (Row)data.Elements<Row>().Last(x => x.RowIndex == 2).CloneNode(true); last.RowIndex = 4; foreach (var c in last.Elements<Cell>()) c.CellReference = c.CellReference!.Value!.Replace("2", "4"); data.Append(last); } b.Workbook.Append(new Sheets(new Sheet { Name = "工作表1", Id = b.GetIdOfPart(p), SheetId = 1 })); b.Workbook.Save(); }
        File.Copy(original, copy); string Hash(string p) => Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(p))); File.WriteAllText(manifest, JsonSerializer.Serialize(new { schema = "ipweb.school.member-of-the-board-relatives-by-blood.source-manifest.v1", profile = "moe-113-hedb-flat", sourcePath = original, sourceSha256 = Hash(original), outputPath = copy, outputSha256 = Hash(copy) })); return new(copy, null, true, "json", manifest, ReportPersistenceTarget.Json, Path.Combine(dir, "out.json"));
    }
    public void Dispose() { if (Directory.Exists(dir)) Directory.Delete(dir, true); }
}
