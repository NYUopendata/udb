using System.Data;
using System.Security.Cryptography;
using System.Text.Json;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Cli.School;
using IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.School;
using NSubstitute;
namespace IPWeb.AccountingImport.UnitTests;

public sealed class SirdOpenDataWebsiteListTests : IDisposable
{
    private readonly string dir = Path.Combine(Path.GetTempPath(), "school14-" + Guid.NewGuid().ToString("N"));
    internal static readonly string[] Headers = ["學年度", "學校代碼", "學校名稱", "課程資訊公開網址", "採購案件公告網址", "學校資訊公開網址"];
    internal static AccountingSeedPipelineContext Context() => new(new("in.xlsx", null, true, "json", null, ReportPersistenceTarget.Json, "new.json"));
    internal static SirdOpenDataWebsiteListSource Source(string year = "114", string id = "0001", string course = " https://例子.invalid/a b?q=甲&x=1 ", string purchase = "p", string ir = "i", bool optional = false) { var h = Headers.ToList(); var values = new List<string> { year, id, "大學", course, purchase, ir }; if (optional) { h.Insert(4, "採購案件公告網址2"); values.Insert(4, ""); } return new("高教.xlsx", "HEDB", h.Select((v, i) => (v, i)).ToDictionary(x => x.i, x => x.v), [new(2, values.Select((v, i) => new SirdOpenDataWebsiteListCell(i, v)).ToArray())]); }
    internal static ISirdOpenDataWebsiteListQueryService Query() { var q = Substitute.For<ISirdOpenDataWebsiteListQueryService>(); q.GetUniversityKey(Arg.Any<string>()).Returns("U"); return q; }
    private static SirdOpenDataWebsiteListRuled Rules(SirdOpenDataWebsiteListSource s, ISirdOpenDataWebsiteListQueryService? q = null) => new SirdOpenDataWebsiteListApplyBusinessRulesStage(q ?? Query(), Context(), options: new(SkipUrlChecks: true)).Execute(new(s));
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Physical_URL_order_and_optional_blank_are_preserved(bool optional) { var r = Rules(Source(optional: optional)); Assert.Equal(optional ? ["COURSE", "PURCHASE2", "PURCHASE", "IR"] : ["COURSE", "PURCHASE", "IR"], r.Rows.Select(x => x.Category)); Assert.Equal("https://例子.invalid/a b?q=甲&x=1", r.Rows[0].WebAddress); if (optional) Assert.Equal("", r.Rows[1].WebAddress); Assert.Single(r.Diagnostics, d => d.Code == "URL_ACCESSIBILITY_NOT_EVALUATED"); }
    [Fact] public void Permuted_URL_headers_expand_in_physical_order() { var s = Source(); s = s with { Headers = s.Headers.ToDictionary(x => x.Key, x => x.Key == 3 ? "學校資訊公開網址" : x.Key == 5 ? "課程資訊公開網址" : x.Value) }; Assert.Equal(["IR", "PURCHASE", "COURSE"], Rules(s).Rows.Select(x => x.Category)); }
    [Fact] public void Three_empty_URLs_become_dash_without_blocking_or_network_claim() { var r = Rules(Source(course: " ", purchase: "", ir: "")); Assert.Equal(3, r.Rows.Count); Assert.All(r.Rows, x => Assert.Equal("-", x.WebAddress)); Assert.Equal(3, r.Diagnostics.Count(d => d.Code == "BlankUrl")); Assert.Single(r.Diagnostics, d => d.Code == "URL_ACCESSIBILITY_NOT_EVALUATED"); }
    [Theory]
    [InlineData("1", "0001")]
    [InlineData(" 12 ", "0012")]
    [InlineData("12345", "12345")]
    public void Lookup_Trim_Pad4_without_truncation(string source, string expected) { var q = Query(); var r = Rules(Source(id: source), q); q.Received(1).GetUniversityKey(expected); Assert.All(r.Rows, x => Assert.Equal("U", x.UniversityKey)); }
    [Fact] public void Lookup_missing_keeps_legacy_empty_key() { var q = Query(); q.GetUniversityKey("0001").Returns(""); var r = Rules(Source(), q); Assert.Equal(3, r.Rows.Count); Assert.All(r.Rows, x => Assert.Equal("", x.UniversityKey)); }
    [Theory]
    [InlineData("0114", 114)]
    [InlineData(" +114 ", 114)]
    [InlineData("0", 0)]
    [InlineData("-1", -1)]
    [InlineData("2147483647", 2147483647)]
    [InlineData("-2147483648", -2147483648)]
    public void Strict_signed_year_conversion_without_positive_rule(string source, int expected) { var r = new SirdOpenDataWebsiteListShapeTargetStage(Context()).Execute(Rules(Source(year: source))); Assert.Equal(3, r.Rows.Count); Assert.All(r.Rows, x => Assert.Equal(expected, x.Year)); }
    [Theory]
    [InlineData("bad")]
    [InlineData("1.5")]
    [InlineData("2147483648")]
    [InlineData("")]
    public void Invalid_year_fails_only_after_whole_workbook_lookup(string year) { var s = Source(year: year); s = s with { Rows = [s.Rows[0], s.Rows[0] with { RowNumber = 3, Cells = s.Rows[0].Cells.Select(c => c.Column == 1 ? c with { Value = "2" } : c).ToArray() }] }; var q = Query(); q.GetUniversityKey("0002").Returns(""); var ruled = Rules(s, q); q.Received(1).GetUniversityKey("0002"); var ex = Assert.Throws<AccountingImportException>(() => new SirdOpenDataWebsiteListShapeTargetStage(Context()).Execute(ruled)); Assert.Contains(ex.Issues, i => i.Code == "InvalidYear"); }
    [Fact] public void Late_query_exception_precedes_first_invalid_year() { var s = Source(year: "bad"); s = s with { Rows = [s.Rows[0], s.Rows[0] with { RowNumber = 3, Cells = s.Rows[0].Cells.Select(c => c.Column == 1 ? c with { Value = "2" } : c).ToArray() }] }; var q = Query(); q.GetUniversityKey("0002").Returns(_ => throw new InvalidOperationException("late lookup")); var ex = Assert.Throws<InvalidOperationException>(() => Rules(s, q)); Assert.Equal("late lookup", ex.Message); q.Received(1).GetUniversityKey("0001"); }
    [Theory]
    [InlineData("header")]
    [InlineData("cell")]
    [InlineData("duplicate")]
    [InlineData("unknown")]
    [InlineData("empty")]
    public void Structural_profile_is_complete_and_never_guessed(string mode) { var s = Source(); if (mode == "header") s = s with { Headers = s.Headers.Where(x => x.Key != 5).ToDictionary() }; if (mode == "cell") s = s with { Rows = [s.Rows[0] with { Cells = s.Rows[0].Cells.Take(5).ToArray() }] }; if (mode == "duplicate") s = s with { Headers = s.Headers.ToDictionary(x => x.Key, x => x.Key == 5 ? Headers[4] : x.Value) }; if (mode == "unknown") s = s with { Headers = s.Headers.ToDictionary(x => x.Key, x => x.Key == 5 ? "別的網址" : x.Value) }; if (mode == "empty") s = s with { Rows = [] }; Assert.Throws<AccountingImportException>(() => new SirdOpenDataWebsiteListValidateStage(Context()).Execute(s)); }
    [Fact] public void Optional_seven_cell_profile_validates_without_invented_category() { var s = Source(optional: true); var r = new SirdOpenDataWebsiteListValidateStage(Context()).Execute(s); Assert.Same(s, r.Source); Assert.Contains(Rules(r.Source).Rows, x => x.Category == "PURCHASE2"); }
    [Fact] public void Prepare_twelve_fields_defaults_preview_sequence_and_diagnostics() { var row = new SirdOpenDataWebsiteListTargetRow(114, "HEDB", "U", "COURSE", "url"); var diag = new SirdOpenDataWebsiteListDiagnostic("URL_ACCESSIBILITY_NOT_EVALUATED", 0, "URL"); var r = new SirdOpenDataWebsiteListPrepareWriteStage(Context()).Execute(new("source", [row, row], [diag])); Assert.Equal([0, 1], r.Rows.Select(x => x.RptSeq)); Assert.Equal(12, typeof(SirdOpenDataWebsiteListPlanRow).GetProperties().Length); Assert.Equal([diag], r.Diagnostics); Assert.All(r.Rows, p => { Assert.Equal("", p.OpenDataWebsiteKey); Assert.Equal(1, p.OpenDataWebsiteSerialKey); Assert.Equal("Y", p.HaveData); Assert.Equal("N", p.Active); Assert.Equal("Robot", p.TrxUserKey); Assert.Equal(1, p.TrxUserSerialKey); }); }
    [Fact] public void Commit_and_project_nonblocking_diagnostic_is_visible() { var c = Context(); c.SetSourceRowCount(2); var diag = new SirdOpenDataWebsiteListDiagnostic("URL_ACCESSIBILITY_NOT_EVALUATED", 0, "URL"); var plan = new SirdOpenDataWebsiteListWritePlan(true, "source", [], [diag]); var p = Substitute.For<ISirdOpenDataWebsiteListPersistence>(); p.Commit(plan, c.Request).Returns(new SirdOpenDataWebsiteListPersistenceResult("json", 6, 0, "a.json", false)); var committed = new SirdOpenDataWebsiteListCommitStage(p, c).Execute(plan); p.Received(1).Commit(plan, c.Request); var r = new SirdOpenDataWebsiteListProjectResultStage(c).Execute(committed); Assert.True(r.Success); Assert.Empty(r.Issues); Assert.Equal([diag], r.Diagnostics); Assert.Equal(2, r.SourceRowCount); Assert.Equal(6, r.PreparedRowCount); }
    [Fact] public void DataTable_exact_thirteen_columns_int_year_and_no_nullable() { using var t = SirdOpenDataWebsiteListDataTable.Create([new(0, "000000000001", 1, 114, "HEDB", "U", "COURSE", "url", "Y", "N", "2026/10/06 00:00:00", "Robot", 1)]); Assert.Equal(13, t.Columns.Count); Assert.Equal(typeof(int), t.Columns["YEAR"]!.DataType); Assert.Equal(250, t.Columns["WEB_ADDRESS"]!.MaxLength); Assert.All(t.Columns.Cast<DataColumn>(), c => Assert.False(c.AllowDBNull)); }
    [Fact] public void Parent_directory_cannot_classify_original_basename() { var q = Workbook("plain.xlsx"); var folder = Path.Combine(dir, "高教"); Directory.CreateDirectory(folder); var old = Path.Combine(dir, "plain.xlsx"); var relocated = Path.Combine(folder, "plain.xlsx"); File.Move(old, relocated); var obj = JsonSerializer.Deserialize<Dictionary<string, string>>(File.ReadAllText(q.SourceManifestPath!))!; obj["sourcePath"] = relocated; File.WriteAllText(q.SourceManifestPath!, JsonSerializer.Serialize(obj)); var source = new SirdOpenDataWebsiteListReadSourceStage(new(q)).Execute(q); Assert.Equal("", source.DataSource); }
    [Theory]
    [InlineData("高教-教育部.xlsx", "HEDB")]
    [InlineData("技專-教育部.xlsx", "TVEDB")]
    [InlineData("高教-技專-教育部.xlsx", "TVEDB")]
    [InlineData("統計處-教育部.xlsx", "STAT")]
    [InlineData("會計處-教育部.xlsx", "")]
    [InlineData("教育部.xlsx", "")]
    public void Read_classifies_original_basename_not_normalized_filename(string original, string expected)
    { var q = Workbook(original); var source = new SirdOpenDataWebsiteListReadSourceStage(new(q)).Execute(q); Assert.Equal(expected, source.DataSource); Assert.Single(source.Rows); Assert.Equal("114", source.Rows[0].Cells[0].Value); }
    [Theory]
    [InlineData("hash")]
    [InlineData("path")]
    [InlineData("symlink")]
    [InlineData("missing")]
    public void Manifest_hash_path_and_symlink_fail_before_source_read(string mode)
    { var q = Workbook("高教.xlsx"); if (mode == "hash") File.AppendAllText(q.FilePath, "bad"); if (mode == "path") q = q with { FilePath = q.SourceManifestPath! }; if (mode == "symlink") { var link = Path.Combine(dir, "linked.xlsx"); File.CreateSymbolicLink(link, q.FilePath); q = q with { FilePath = link }; } if (mode == "missing") q = q with { SourceManifestPath = null }; Assert.Throws<AccountingImportException>(() => new SirdOpenDataWebsiteListReadSourceStage(new(q)).Execute(q)); }
    [Theory]
    [InlineData("formula")]
    [InlineData("merged")]
    [InlineData("numericformat")]
    public void Unsupported_workbook_shape_fails(string mode)
    { var q = Workbook("高教.xlsx", mode); Assert.Throws<AccountingImportException>(() => new SirdOpenDataWebsiteListReadSourceStage(new(q)).Execute(q)); }
    [Fact]
    public void Physical_missing_cell_and_explicit_blank_remain_distinguishable()
    { var q = Workbook("高教.xlsx", "missingblank"); var row = Assert.Single(new SirdOpenDataWebsiteListReadSourceStage(new(q)).Execute(q).Rows); Assert.DoesNotContain(row.Cells, c => c.Column == 4); Assert.True(Assert.Single(row.Cells.Where(c => c.Column == 5)).IsBlank); }
    [Fact]
    public void Numeric_General_exponent_uses_integer_display_value()
    { var q = Workbook("高教.xlsx", "exponent"); var row = Assert.Single(new SirdOpenDataWebsiteListReadSourceStage(new(q)).Execute(q).Rows); Assert.Equal("100", row.Cells.Single(c => c.Column == 3).Value); }
    [Fact]
    public void Empty_physical_row_terminates_source()
    { var q = Workbook("高教.xlsx", "stop"); Assert.Single(new SirdOpenDataWebsiteListReadSourceStage(new(q)).Execute(q).Rows); }
    internal ImportRequest Workbook(string originalName, string mode = "")
    {
        Directory.CreateDirectory(dir); var original = Path.Combine(dir, originalName); var copy = Path.Combine(dir, "技專-normalized.xlsx"); var manifest = Path.Combine(dir, "manifest.json");
        using (var doc = SpreadsheetDocument.Create(original, SpreadsheetDocumentType.Workbook))
        { var b = doc.AddWorkbookPart(); b.Workbook = new Workbook(); var part = b.AddNewPart<WorksheetPart>(); var data = new SheetData(); part.Worksheet = new Worksheet(data); var hs = new Row { RowIndex = 1 }; for (var i = 0; i < Headers.Length; i++) hs.Append(new Cell { CellReference = $"{(char)('A' + i)}1", DataType = CellValues.InlineString, InlineString = new InlineString(new Text(Headers[i])) }); data.Append(hs); var row = new Row { RowIndex = 2 }; var values = new[] { "114", "0001", "大學", " https://例子.invalid/a b ", "https://purchase.invalid", "https://ir.invalid" }; for (var i = 0; i < values.Length; i++) { if (mode == "missingblank" && i == 4) continue; var cell = new Cell { CellReference = $"{(char)('A' + i)}2", DataType = CellValues.InlineString, InlineString = new InlineString(new Text(values[i])) }; if (mode == "missingblank" && i == 5) cell = new Cell { CellReference = "F2" }; if (mode == "formula" && i == 3) cell.CellFormula = new CellFormula("1+1"); if (mode is "exponent" or "numericformat" && i == 3) { cell = new Cell { CellReference = "D2", CellValue = new CellValue(mode == "exponent" ? "1E+2" : "12") }; if (mode == "numericformat") { var styles = b.AddNewPart<WorkbookStylesPart>(); styles.Stylesheet = new Stylesheet(new CellFormats(new CellFormat { NumberFormatId = 4 })); } } row.Append(cell); } data.Append(row); if (mode == "merged") part.Worksheet.Append(new MergeCells(new MergeCell { Reference = "A3:B3" })); if (mode == "stop") { data.Append(new Row { RowIndex = 3 }); var last = (Row)row.CloneNode(true); last.RowIndex = 4; foreach (var c in last.Elements<Cell>()) c.CellReference = c.CellReference!.Value!.Replace("2", "4"); data.Append(last); } b.Workbook.Append(new Sheets(new Sheet { Name = "工作表2", Id = b.GetIdOfPart(part), SheetId = 1 })); b.Workbook.Save(); }
        File.Copy(original, copy); string Hash(string p) => Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(p))); File.WriteAllText(manifest, JsonSerializer.Serialize(new { schema = "ipweb.school.sird-opendata-website-list.source-manifest.v1", sourcePath = original, sourceSha256 = Hash(original), outputPath = copy, outputSha256 = Hash(copy) })); return new(copy, null, true, "json", manifest, ReportPersistenceTarget.Json, Path.Combine(dir, "out.json"));
    }
    public void Dispose() { if (Directory.Exists(dir)) Directory.Delete(dir, true); }
}
