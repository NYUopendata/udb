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

public sealed class SirdDirectorAndSupervisorListTests : IDisposable
{
    private readonly string dir = Path.Combine(Path.GetTempPath(), "school13-" + Guid.NewGuid().ToString("N"));
    internal static readonly string[] Headers = ["學年度", "學校代碼", "學校名稱", "學校財團法人名稱", "類別", "性別", "姓名", "本屆屆數", "本屆任期起日", "本屆任期迄日"];
    internal static AccountingSeedPipelineContext Context() => new(new("in.xlsx", null, true, "json", null, ReportPersistenceTarget.Json, "new.json"));
    internal static SirdDirectorAndSupervisorListSource Source(string role = "董事", string gender = "男", string year = "114", string id = "0001", string corporate = "法人", string period = "3", string begin = "2022/01/01", string end = "2026/01/01") => new("高教.xlsx", "HEDB", Headers.Select((h, i) => (h, i)).ToDictionary(x => x.i, x => x.h), [new(2, new[] { year, id, "大學", corporate, role, gender, "姓名", period, begin, end }.Select((v, i) => new SirdDirectorAndSupervisorListCell(i, v)).ToArray())]);
    internal static ISirdDirectorAndSupervisorListQueryService Query() { var q = Substitute.For<ISirdDirectorAndSupervisorListQueryService>(); q.GetUniversityKey(Arg.Any<string>()).Returns("  RAWKEY  "); return q; }
    private static SirdDirectorAndSupervisorListRuled Rules(SirdDirectorAndSupervisorListSource s, ISirdDirectorAndSupervisorListQueryService? q = null) => new SirdDirectorAndSupervisorListApplyBusinessRulesStage(q ?? Query(), Context()).Execute(new(s));
    [Theory]
    [InlineData("董事長", "Chairman")]
    [InlineData("董事", "Director")]
    [InlineData("監察人", "Controller")]
    [InlineData("公益監察人", "PublicController")]
    [InlineData("Chairman", "Chairman")]
    [InlineData("Director", "Director")]
    [InlineData("Controller", "Controller")]
    [InlineData("PublicController", "PublicController")]
    public void Four_roles_and_canonical_values_retained(string role, string expected) { Assert.Equal(expected, Assert.Single(Rules(Source(role: role)).Rows).Status); }
    [Theory]
    [InlineData("男", "Male")]
    [InlineData("女", "Female")]
    [InlineData("未知", "未知")]
    public void Gender_only_two_aliases(string source, string target) { Assert.Equal(target, Assert.Single(Rules(Source(gender: source)).Rows).Gender); }
    [Theory]
    [InlineData("秘書")]
    [InlineData("其他")]
    [InlineData("顧問")]
    public void Unknown_role_looks_up_then_filters_without_fake_row(string role) { var q = Query(); var r = Rules(Source(role: role), q); q.Received(1).GetUniversityKey("0001"); Assert.Empty(r.Rows); }
    [Theory]
    [InlineData("董事")]
    [InlineData("秘書")]
    public void Missing_current_school_blocks_even_filtered_roles(string role) { var q = Query(); q.GetUniversityKey("0001").Returns((string?)null); var ex = Assert.Throws<AccountingImportException>(() => Rules(Source(role: role), q)); Assert.Contains(ex.Issues, i => i.Code == "ReferenceNotFound" && i.SourceRowNumber == 2); }
    [Fact] public void Lookup_trim_pad4_and_rawkey_not_trimmed() { var q = Query(); var row = Assert.Single(Rules(Source(id: " 1 "), q).Rows); q.Received(1).GetUniversityKey("0001"); Assert.Equal("  RAWKEY  ", row.UniversityKey); }
    [Theory]
    [InlineData("0114", "114")]
    [InlineData(" +114 ", "114")]
    [InlineData("0", "0")]
    [InlineData("-1", "-1")]
    public void Year_has_legacy_Int32_canonical_target_without_positive_rule(string source, string expected) { Assert.Equal(expected, Assert.Single(Rules(Source(year: source)).Rows).Year); }
    [Theory]
    [InlineData("bad")]
    [InlineData("1.5")]
    [InlineData("2147483648")]
    [InlineData("-1911")]
    public void Invalid_year_or_anchor_fails_filtered_row_after_lookup(string year) { var q = Query(); var ex = Assert.Throws<AccountingImportException>(() => Rules(Source(role: "秘書", year: year), q)); q.Received(1).GetUniversityKey("0001"); Assert.Contains(ex.Issues, i => i.Code == "InvalidYear"); }
    [Theory]
    [InlineData("", "至法人清算完結日止")]
    [InlineData("-", "至法人清算完結日止")]
    [InlineData("至法人清算完結日止", "至法人清算完結日止")]
    [InlineData("45946", "2025/10/16")]
    [InlineData("00000", "1899/12/30")]
    [InlineData("99999", "2173/10/13")]
    [InlineData("1140101", "2025/01/01")]
    [InlineData("114/01/01", "2025//0/1/")]
    [InlineData("2025/01/01", "2025/01/01")]
    [InlineData("2025/1/1", "2025/1/1")]
    [InlineData("2025/02/31", "2025/02/31")]
    [InlineData("2025/01/10 trailing", "2025/01/10")]
    [InlineData("2025/01/01 trailing", "至法人清算完結日止")]
    [InlineData("x2025/01/01", "至法人清算完結日止")]
    [InlineData("114/01/10 trailing", "2025//0/1/")]
    public void Date_preserves_linked_legacy_probe_even_odd_outputs(string value, string expected) { Assert.Equal(expected, SirdDirectorAndSupervisorListLegacyDate.Convert(value)); }
    [Fact] public void ROC_short_slash_date_keeps_FormatException() { Assert.Throws<FormatException>(() => SirdDirectorAndSupervisorListLegacyDate.Convert("99/1/1")); }
    [Fact] public void ROC_six_digits_keeps_Substring_exception() { Assert.Throws<ArgumentOutOfRangeException>(() => SirdDirectorAndSupervisorListLegacyDate.Convert("990101")); }
    [Theory]
    [InlineData("董事")]
    [InlineData("秘書")]
    public void Date_exception_after_lookup_blocks_before_filter(string role) { var q = Query(); var ex = Assert.Throws<AccountingImportException>(() => Rules(Source(role: role, begin: "99/1/1"), q)); q.Received(1).GetUniversityKey("0001"); Assert.Contains(ex.Issues, i => i.Code == "InvalidLegacyDate" && i.Message.Contains("FormatException")); }
    [Theory]
    [InlineData("董事", 1)]
    [InlineData("秘書", 0)]
    public void Corporate_gender_and_date_diagnostics_are_not_blocking(string role, int kept) { var result = Rules(Source(role: role, corporate: "", gender: "", begin: "2020/01/01", end: "2031/01/01")); Assert.Contains(result.Diagnostics, d => d.Code == "EmptyCorporateName"); Assert.Contains(result.Diagnostics, d => d.Code == "EmptyGender"); Assert.Contains(result.Diagnostics, d => d.Code == "BeginBeforeAnchorMinusFourYears"); Assert.Contains(result.Diagnostics, d => d.Code == "EndAfterAnchorPlusFourYears"); Assert.Equal(kept, result.Rows.Count); }
    [Theory]
    [InlineData("2025/11/01", "2025/01/01", "EndBeforeBegin")]
    [InlineData("2025/10/15", "2026/01/01", "AnchorOutsideTerm")]
    public void Invalid_range_is_diagnostic_and_begin_boundary_is_exclusive(string begin, string end, string code) { var r = Rules(Source(begin: begin, end: end)); Assert.Single(r.Rows); Assert.Contains(r.Diagnostics, d => d.Code == code); }
    [Fact] public void Explicit_empty_period_is_dash_and_date_NoDate() { var r = Assert.Single(Rules(Source(period: " ", begin: "", end: "-")).Rows); Assert.Equal("-", r.Period); Assert.Equal("至法人清算完結日止", r.BeginDate); Assert.Equal(r.BeginDate, r.EndDate); }
    [Theory]
    [InlineData("header")]
    [InlineData("cell")]
    [InlineData("duplicate")]
    [InlineData("empty")]
    public void Structural_profile_missing_cells_never_filled(string mode) { var s = Source(); if (mode == "header") s = s with { Headers = s.Headers.Where(x => x.Key != 9).ToDictionary() }; if (mode == "cell") s = s with { Rows = [s.Rows[0] with { Cells = s.Rows[0].Cells.Take(9).ToArray() }] }; if (mode == "duplicate") s = s with { Headers = s.Headers.ToDictionary(x => x.Key, x => x.Key == 9 ? Headers[8] : x.Value) }; if (mode == "empty") s = s with { Rows = [] }; Assert.Throws<AccountingImportException>(() => new SirdDirectorAndSupervisorListValidateStage(Context()).Execute(s)); }
    [Fact] public void Shape_preserves_rows_and_diagnostics() { var diag = new SirdDirectorAndSupervisorListDiagnostic("EmptyGender", 2, "Gender"); var b = new SirdDirectorAndSupervisorListBusinessRow("114", "HEDB", "U", "法人", "Director", "Male", "姓名", "3", "2022/01/01", "2026/01/01"); var r = new SirdDirectorAndSupervisorListShapeTargetStage(Context()).Execute(new("source", [b, b with { Status = "Chairman" }], [diag])); Assert.Equal(["Director", "Chairman"], r.Rows.Select(x => x.Status)); Assert.Equal([diag], r.Diagnostics); }
    [Fact] public void Prepare_has_seventeen_fields_defaults_and_preview_local_sequence() { var row = new SirdDirectorAndSupervisorListTargetRow("114", "HEDB", "U", "法人", "Director", "Male", "姓名", "3", "2022/01/01", "2026/01/01"); var r = new SirdDirectorAndSupervisorListPrepareWriteStage(Context()).Execute(new("source", [row, row], [])); Assert.Equal([0, 1], r.Rows.Select(x => x.RptSeq)); Assert.Equal(17, typeof(SirdDirectorAndSupervisorListPlanRow).GetProperties().Length); Assert.All(r.Rows, p => { Assert.Equal("", p.DirectorAndSupervisorKey); Assert.Equal(1, p.DirectorAndSupervisorSerialKey); Assert.Equal("Y", p.HaveData); Assert.Equal("N", p.Active); Assert.Equal("Robot", p.TrxUserKey); Assert.Equal(1, p.TrxUserSerialKey); }); }
    [Fact] public void Commit_and_project_keep_nonblocking_diagnostics_separate() { var c = Context(); c.SetSourceRowCount(4); var diag = new SirdDirectorAndSupervisorListDiagnostic("EmptyCorporateName", 2, "CorporateName"); var plan = new SirdDirectorAndSupervisorListWritePlan(true, "source", [], [diag]); var p = Substitute.For<ISirdDirectorAndSupervisorListPersistence>(); p.Commit(plan, c.Request).Returns(new SirdDirectorAndSupervisorListPersistenceResult("json", 3, 0, "a.json", false)); var committed = new SirdDirectorAndSupervisorListCommitStage(p, c).Execute(plan); p.Received(1).Commit(plan, c.Request); var r = new SirdDirectorAndSupervisorListProjectResultStage(c).Execute(committed); Assert.True(r.Success); Assert.Empty(r.Issues); Assert.Equal([diag], r.Diagnostics); Assert.Equal(4, r.SourceRowCount); Assert.Equal(3, r.PreparedRowCount); }
    [Fact] public void DataTable_has_eighteen_typed_columns_only_Name_nullable() { using var t = SirdDirectorAndSupervisorListDataTable.Create([new(0, "000000000001", 1, "114", "HEDB", "U", "法人", "Director", "Male", null, "3", "2022/01/01", "2026/01/01", "Y", "N", "2026/10/06 00:00:00", "Robot", 1)]); Assert.Equal(18, t.Columns.Count); Assert.Equal(typeof(string), t.Columns["YEAR"]!.DataType); Assert.Equal(3, t.Columns["PERIOD"]!.MaxLength); Assert.All(t.Columns.Cast<DataColumn>(), c => Assert.Equal(c.ColumnName == "NAME", c.AllowDBNull)); Assert.Equal(DBNull.Value, Assert.Single(t.Rows.Cast<DataRow>())["NAME"]); }
    [Theory]
    [InlineData("高教-教育部.xlsx", "HEDB")]
    [InlineData("技專-教育部.xlsx", "TVEDB")]
    [InlineData("高教-技專-教育部.xlsx", "TVEDB")]
    [InlineData("統計處-教育部.xlsx", "STAT")]
    [InlineData("會計處-教育部.xlsx", "")]
    [InlineData("教育部.xlsx", "")]
    public void Read_classifies_original_path_not_normalized_filename(string original, string expected)
    { var q = Workbook(original); var source = new SirdDirectorAndSupervisorListReadSourceStage(new(q)).Execute(q); Assert.Equal(expected, source.DataSource); Assert.Single(source.Rows); Assert.Equal("114", source.Rows[0].Cells[0].Value); }
    [Theory]
    [InlineData("hash")]
    [InlineData("path")]
    [InlineData("symlink")]
    [InlineData("missing")]
    public void Manifest_hash_path_and_symlink_fail_before_source_read(string mode)
    { var q = Workbook("高教.xlsx"); if (mode == "hash") File.AppendAllText(q.FilePath, "bad"); if (mode == "path") q = q with { FilePath = q.SourceManifestPath! }; if (mode == "symlink") { var link = Path.Combine(dir, "linked.xlsx"); File.CreateSymbolicLink(link, q.FilePath); q = q with { FilePath = link }; } if (mode == "missing") q = q with { SourceManifestPath = null }; Assert.Throws<AccountingImportException>(() => new SirdDirectorAndSupervisorListReadSourceStage(new(q)).Execute(q)); }
    [Theory]
    [InlineData("formula")]
    [InlineData("merged")]
    [InlineData("numericformat")]
    public void Unsupported_workbook_shape_fails(string mode)
    { var q = Workbook("高教.xlsx", mode); Assert.Throws<AccountingImportException>(() => new SirdDirectorAndSupervisorListReadSourceStage(new(q)).Execute(q)); }
    [Fact]
    public void Physical_missing_cell_and_explicit_blank_remain_distinguishable()
    { var q = Workbook("高教.xlsx", "missingblank"); var row = Assert.Single(new SirdDirectorAndSupervisorListReadSourceStage(new(q)).Execute(q).Rows); Assert.DoesNotContain(row.Cells, c => c.Column == 6); Assert.True(Assert.Single(row.Cells.Where(c => c.Column == 7)).IsBlank); }
    [Fact]
    public void Numeric_General_exponent_uses_integer_display_value()
    { var q = Workbook("高教.xlsx", "exponent"); var row = Assert.Single(new SirdDirectorAndSupervisorListReadSourceStage(new(q)).Execute(q).Rows); Assert.Equal("100", row.Cells.Single(c => c.Column == 3).Value); }
    [Fact]
    public void Empty_physical_row_terminates_source()
    { var q = Workbook("高教.xlsx", "stop"); Assert.Single(new SirdDirectorAndSupervisorListReadSourceStage(new(q)).Execute(q).Rows); }
    internal ImportRequest Workbook(string originalName, string mode = "")
    {
        Directory.CreateDirectory(dir); var original = Path.Combine(dir, originalName); var copy = Path.Combine(dir, "技專-normalized.xlsx"); var manifest = Path.Combine(dir, "manifest.json");
        using (var doc = SpreadsheetDocument.Create(original, SpreadsheetDocumentType.Workbook))
        { var b = doc.AddWorkbookPart(); b.Workbook = new Workbook(); var part = b.AddNewPart<WorksheetPart>(); var data = new SheetData(); part.Worksheet = new Worksheet(data); var hs = new Row { RowIndex = 1 }; for (var i = 0; i < Headers.Length; i++) hs.Append(new Cell { CellReference = $"{(char)('A' + i)}1", DataType = CellValues.InlineString, InlineString = new InlineString(new Text(Headers[i])) }); data.Append(hs); var row = new Row { RowIndex = 2 }; var values = new[] { "114", "0001", "大學", "法人", "董事", "男", "姓名", "3", "2022/01/01", "2026/01/01" }; for (var i = 0; i < values.Length; i++) { if (mode == "missingblank" && i == 6) continue; var cell = new Cell { CellReference = $"{(char)('A' + i)}2", DataType = CellValues.InlineString, InlineString = new InlineString(new Text(values[i])) }; if (mode == "missingblank" && i == 7) cell = new Cell { CellReference = "H2" }; if (mode == "formula" && i == 3) cell.CellFormula = new CellFormula("1+1"); if (mode is "exponent" or "numericformat" && i == 3) { cell = new Cell { CellReference = "D2", CellValue = new CellValue(mode == "exponent" ? "1E+2" : "12") }; if (mode == "numericformat") { var styles = b.AddNewPart<WorkbookStylesPart>(); styles.Stylesheet = new Stylesheet(new CellFormats(new CellFormat { NumberFormatId = 4 })); } } row.Append(cell); } data.Append(row); if (mode == "merged") part.Worksheet.Append(new MergeCells(new MergeCell { Reference = "A3:B3" })); if (mode == "stop") { data.Append(new Row { RowIndex = 3 }); var last = (Row)row.CloneNode(true); last.RowIndex = 4; foreach (var c in last.Elements<Cell>()) c.CellReference = c.CellReference!.Value!.Replace("2", "4"); data.Append(last); } b.Workbook.Append(new Sheets(new Sheet { Name = "工作表2", Id = b.GetIdOfPart(part), SheetId = 1 })); b.Workbook.Save(); }
        File.Copy(original, copy); string Hash(string p) => Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(p))); File.WriteAllText(manifest, JsonSerializer.Serialize(new { schema = "ipweb.school.sird-director-and-supervisor-list.source-manifest.v1", sourcePath = original, sourceSha256 = Hash(original), outputPath = copy, outputSha256 = Hash(copy) })); return new(copy, null, true, "json", manifest, ReportPersistenceTarget.Json, Path.Combine(dir, "out.json"));
    }
    public void Dispose() { if (Directory.Exists(dir)) Directory.Delete(dir, true); }
}
