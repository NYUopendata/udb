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

public sealed class ForeignLanguageTeacherAndStudentTests : IDisposable
{
    private readonly string dir = Path.Combine(Path.GetTempPath(), "school15-" + Guid.NewGuid().ToString("N"));
    internal static readonly string[] Headers = ["學年度", "學校代碼", "學校名稱", "新制學系代碼", "學系名稱", "學制代碼", "學制班別名稱", "授課語言", "本國學生男", "本國學生女", "境外學生男", "境外學生女", "專任師資", "兼任師資"];
    internal static AccountingSeedPipelineContext Context() => new(new("in.xlsx", null, true, "json", null, ReportPersistenceTarget.Json, "new.json"));
    internal static ForeignLanguageTeacherAndStudentSource Source(bool tech = false, string year = "113", string id = "1")
    { var h = Headers.ToList(); var v = new List<string> { year, id, "大學", "03143040", "學系", "RD1", "博士班", "英語", "1", "2", "3", "4", "5", "6" }; if (tech) { h.RemoveRange(12, 2); v.RemoveRange(12, 2); h.RemoveAt(6); v.RemoveAt(6); h[5] = "學制名稱"; v[5] = "博士班"; } return new(tech ? "技專.xlsx" : "高教.xlsx", tech ? "TVEDB" : "HEDB", h.Select((x, i) => (x, i)).ToDictionary(x => x.i, x => x.x), [new(2, v.Select((x, i) => new ForeignLanguageTeacherAndStudentCell(i, x)).ToArray())]); }
    internal static IForeignLanguageTeacherAndStudentQueryService Query() { var q = Substitute.For<IForeignLanguageTeacherAndStudentQueryService>(); q.GetUniversityKey(Arg.Any<string>()).Returns("U"); q.GetSystemKeyByCode(Arg.Any<string>()).Returns("CODE"); q.GetSystemKeyByName(Arg.Any<string>()).Returns("NAME"); q.GetReportMasterKey(Arg.Any<string>(), "1").Returns(x => " M" + x.ArgAt<string>(0) + " "); return q; }
    private static ForeignLanguageTeacherAndStudentRuled Rules(ForeignLanguageTeacherAndStudentSource s, IForeignLanguageTeacherAndStudentQueryService? q = null) => new ForeignLanguageTeacherAndStudentApplyBusinessRulesStage(q ?? Query(), Context()).Execute(new(s));
    private static ForeignLanguageTeacherAndStudentSource Set(ForeignLanguageTeacherAndStudentSource s, string header, string value) { var col = s.Headers.Single(x => x.Value == header).Key; return s with { Rows = [s.Rows[0] with { Cells = s.Rows[0].Cells.Select(c => c.Column == col ? c with { Value = value } : c).ToArray() }] }; }
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Two_profiles_keep_source_counts_and_missing_teacher_model_defaults(bool tech) { var q = Query(); var r = Assert.Single(Rules(Source(tech), q).Rows); Assert.Equal(tech ? "NAME" : "CODE", r.EduSystemId); Assert.Equal((1, 2, 3, 4, tech ? 0 : 5, tech ? 0 : 6), (r.DomesticStudentMaleCount, r.DomesticStudentFemaleCount, r.ForeignStudentMaleCount, r.ForeignStudentFemaleCount, r.FullTimeTeacher, r.PartTimeTeacher)); Assert.Equal(" M113 ", r.ReportMasterKey); q.Received(1).GetReportMasterKey("113", "1"); if (!tech) q.DidNotReceive().GetSystemKeyByName(Arg.Any<string>()); }
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Both_system_headers_follow_physical_order_and_last_assignment_wins(bool nameLast) { var s = Source(); var pairs = s.Headers.OrderBy(x => x.Key).Select(x => (h: x.Value, v: s.Rows[0].Cells.Single(c => c.Column == x.Key).Value)).ToList(); pairs.Insert(nameLast ? 6 : 5, ("學制名稱", "碩士班")); s = s with { Headers = pairs.Select((x, i) => (x, i)).ToDictionary(x => x.i, x => x.x.h), Rows = [new(2, pairs.Select((x, i) => new ForeignLanguageTeacherAndStudentCell(i, x.v)).ToArray())] }; var q = Query(); var r = Assert.Single(Rules(s, q).Rows); Assert.Equal(nameLast ? "NAME" : "CODE", r.EduSystemId); Received.InOrder(() => { if (nameLast) { q.GetSystemKeyByCode("RD1"); q.GetSystemKeyByName("碩士班"); } else { q.GetSystemKeyByName("碩士班"); q.GetSystemKeyByCode("RD1"); } }); }
    [Theory]
    [InlineData("上")]
    [InlineData("下")]
    [InlineData("invalid")]
    public void Read_semester_never_changes_master_semester_one(string semester) { var s = Source(); var h = s.Headers.ToDictionary(); h[14] = "學期"; s = s with { Headers = h, Rows = [s.Rows[0] with { Cells = [.. s.Rows[0].Cells, new(14, semester)] }] }; var q = Query(); var r = Assert.Single(Rules(s, q).Rows); Assert.Equal(" M113 ", r.ReportMasterKey); q.Received(1).GetReportMasterKey("113", "1"); q.DidNotReceive().GetReportMasterKey(Arg.Any<string>(), "2"); }
    [Fact] public void Raw_year_distinct_and_order_are_not_integer_canonicalized() { var s = Source(); var second = Set(Source(), "學年度", "0113").Rows[0] with { RowNumber = 3 }; s = s with { Rows = [s.Rows[0], second, s.Rows[0] with { RowNumber = 4 }] }; var q = Query(); var r = Rules(s, q); Assert.Equal([" M113 ", " M0113 ", " M113 "], r.Rows.Select(x => x.ReportMasterKey)); q.Received(1).GetReportMasterKey("113", "1"); q.Received(1).GetReportMasterKey("0113", "1"); Received.InOrder(() => { q.GetReportMasterKey("113", "1"); q.GetReportMasterKey("0113", "1"); }); }
    [Fact] public void Missing_references_preserve_empty_legacy_keys() { var q = Query(); q.GetUniversityKey("0001").Returns(""); q.GetSystemKeyByCode("RD1").Returns(""); q.GetReportMasterKey("113", "1").Returns(""); var r = Assert.Single(Rules(Source(), q).Rows); Assert.Equal(("", "", ""), (r.UniversityKey, r.EduSystemId, r.ReportMasterKey)); }
    [Theory]
    [InlineData("本國學生男")]
    [InlineData("本國學生女")]
    [InlineData("境外學生男")]
    [InlineData("境外學生女")]
    [InlineData("專任師資")]
    [InlineData("兼任師資")]
    public void Every_count_is_strict_Int32_and_not_fallback_zero(string header) { var q = Query(); var ex = Assert.Throws<AccountingImportException>(() => Rules(Set(Source(), header, "1.5"), q)); Assert.Contains(ex.Issues, x => x.Code == "InvalidCount" && x.Field == header); q.DidNotReceive().GetReportMasterKey(Arg.Any<string>(), Arg.Any<string>()); }
    [Theory]
    [InlineData("-1", -1)]
    [InlineData("+2", 2)]
    [InlineData("2147483647", 2147483647)]
    [InlineData("-2147483648", -2147483648)]
    public void Signed_count_range_keeps_negative_values(string value, int expected) { Assert.Equal(expected, Assert.Single(Rules(Set(Source(), "本國學生男", value)).Rows).DomesticStudentMaleCount); }
    [Theory]
    [InlineData("")]
    [InlineData("bad")]
    [InlineData("1,000")]
    [InlineData("2147483648")]
    public void Empty_invalid_comma_or_overflow_count_rejected(string value) { var ex = Assert.Throws<AccountingImportException>(() => Rules(Set(Source(), "本國學生男", value))); Assert.Contains(ex.Issues, x => x.Code == "InvalidCount"); }
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Physical_count_lookup_priority_is_not_simplified(bool countFirst) { var s = Set(Source(), "本國學生男", "bad"); if (countFirst) { var pairs = s.Headers.Select(x => (h: x.Value, v: s.Rows[0].Cells.Single(c => c.Column == x.Key).Value)).OrderBy(x => x.h == "本國學生男" ? 0 : 1).ToArray(); s = s with { Headers = pairs.Select((x, i) => (x, i)).ToDictionary(x => x.i, x => x.x.h), Rows = [new(2, pairs.Select((x, i) => new ForeignLanguageTeacherAndStudentCell(i, x.v)).ToArray())] }; } var q = Query(); q.GetUniversityKey("0001").Returns(_ => throw new InvalidOperationException("lookup-first")); if (countFirst) { var ex = Assert.Throws<AccountingImportException>(() => Rules(s, q)); Assert.Contains(ex.Issues, x => x.Code == "InvalidCount"); Assert.Empty(q.ReceivedCalls()); } else { Assert.Equal("lookup-first", Assert.Throws<InvalidOperationException>(() => Rules(s, q)).Message); } }
    [Fact] public void Invalid_raw_year_reaches_SQL_lookup_without_positive_prevalidation() { var q = Query(); q.GetReportMasterKey("下", "1").Returns(_ => throw new InvalidOperationException("SQL coercion")); Assert.Equal("SQL coercion", Assert.Throws<InvalidOperationException>(() => Rules(Source(year: "下"), q)).Message); q.Received(1).GetSystemKeyByCode("RD1"); }
    [Fact] public void Support_teacher_header_is_ignored() { var s = Source(); var h = s.Headers.ToDictionary(); h[14] = "支援專任師資"; s = s with { Headers = h, Rows = [s.Rows[0] with { Cells = [.. s.Rows[0].Cells, new(14, "not-int")] }] }; var r = Assert.Single(Rules(s).Rows); Assert.Equal((5, 6), (r.FullTimeTeacher, r.PartTimeTeacher)); }
    [Theory]
    [InlineData("header")]
    [InlineData("cell")]
    [InlineData("duplicate")]
    [InlineData("teacher_pair")]
    [InlineData("unknown")]
    [InlineData("empty")]
    public void Required_profile_never_guesses_missing_cells(string mode) { var s = Source(); if (mode == "header") s = s with { Headers = s.Headers.Where(x => x.Key != 5).ToDictionary() }; if (mode == "cell") s = s with { Rows = [s.Rows[0] with { Cells = s.Rows[0].Cells.Take(13).ToArray() }] }; if (mode == "duplicate") s = s with { Headers = s.Headers.ToDictionary(x => x.Key, x => x.Key == 13 ? "專任師資" : x.Value) }; if (mode == "teacher_pair") s = s with { Headers = s.Headers.Where(x => x.Key != 13).ToDictionary() }; if (mode == "unknown") s = s with { Headers = s.Headers.ToDictionary(x => x.Key, x => x.Key == 6 ? "別名欄" : x.Value) }; if (mode == "empty") s = s with { Rows = [] }; Assert.Throws<AccountingImportException>(() => new ForeignLanguageTeacherAndStudentValidateStage(Context()).Execute(s)); }
    internal static ForeignLanguageTeacherAndStudentBusinessRow Business(string department = "學系", string language = "英語") => new(139, "113", "HEDB", "M", "U", department, "03143040", "SYS", language, 1, 2, 3, 4, 5, 6);
    [Fact] public void Approved_two_compatibility_chars_preserve_original_and_report_lossy_SQL_projection() { var r = new ForeignLanguageTeacherAndStudentShapeTargetStage(Context()).Execute(new("source", [Business("理工大數據")], [])); Assert.Equal("理工大數據", Assert.Single(r.Rows).TeachingUnitChineseName); var d = Assert.Single(r.Diagnostics); Assert.Equal("LegacyVarcharBestFitProjection", d.Code); Assert.Equal(139, d.SourceRowNumber); Assert.Equal("TEACHING_UNIT_CHINESE_NAME", d.Field); var e = System.Text.CodePagesEncodingProvider.Instance.GetEncoding(950)!; Assert.Equal("理工大數據", e.GetString(e.GetBytes(r.Rows[0].TeachingUnitChineseName))); }
    [Theory]
    [InlineData("𠀀", "英語")]
    [InlineData("學系", "理")]
    public void Other_irreversible_or_wrong_field_bestfit_is_blocking(string department, string language) { var ex = Assert.Throws<AccountingImportException>(() => new ForeignLanguageTeacherAndStudentShapeTargetStage(Context()).Execute(new("source", [Business(department, language)], []))); Assert.Contains(ex.Issues, x => x.Code == "UnrepresentableVarchar"); }
    [Fact] public void Prepare_eighteen_fields_defaults_no_businesskey() { var row = new ForeignLanguageTeacherAndStudentTargetRow("HEDB", "M", "U", "學系", "03143040", "SYS", "英語", 1, 2, 3, 4, 5, 6); var r = new ForeignLanguageTeacherAndStudentPrepareWriteStage(Context()).Execute(new("source", [row, row], [])); Assert.Equal([0, 1], r.Rows.Select(x => x.RptSeq)); Assert.Equal(18, typeof(ForeignLanguageTeacherAndStudentPlanRow).GetProperties().Length); Assert.All(r.Rows, p => { Assert.Equal("Y", p.HaveData); Assert.Equal("N", p.Active); Assert.Equal("Robot", p.TrxUserKey); Assert.Equal(1, p.TrxUserSerialKey); }); }
    [Fact] public void Commit_project_keep_CP950_notice_nonblocking() { var c = Context(); c.SetSourceRowCount(1); var diag = new ForeignLanguageTeacherAndStudentDiagnostic("LegacyVarcharBestFitProjection", 139, "TEACHING_UNIT_CHINESE_NAME"); var plan = new ForeignLanguageTeacherAndStudentWritePlan(true, "source", [], [diag]); var p = Substitute.For<IForeignLanguageTeacherAndStudentPersistence>(); p.Commit(plan, c.Request).Returns(new ForeignLanguageTeacherAndStudentPersistenceResult("json", 1, 0, "a.json", false)); var v = new ForeignLanguageTeacherAndStudentCommitStage(p, c).Execute(plan); p.Received(1).Commit(plan, c.Request); var result = new ForeignLanguageTeacherAndStudentProjectResultStage(c).Execute(v); Assert.True(result.Success); Assert.Equal([diag], result.Diagnostics); Assert.Empty(result.Issues); }
    [Fact] public void DataTable_has_nineteen_typed_columns_real_DateTime_and_raw_Unicode() { using var t = ForeignLanguageTeacherAndStudentDataTable.Create([new(0, "HEDB", "M", "U", "理工大數據", "03143040", "SYS", "英語", 1, 2, 3, 4, 5, 6, "Y", "N", new DateTime(2026, 10, 6), "Robot", 1)]); Assert.Equal(19, t.Columns.Count); Assert.Equal(typeof(DateTime), t.Columns["TRX_DATE"]!.DataType); Assert.Equal(300, t.Columns["TEACHING_UNIT_CHINESE_NAME"]!.MaxLength); Assert.Equal("理工大數據", t.Rows[0]["TEACHING_UNIT_CHINESE_NAME"]); Assert.All(t.Columns.Cast<DataColumn>(), x => Assert.False(x.AllowDBNull)); }
    [Fact] public void Original_full_parent_path_participates_in_classification() { var q = Workbook("plain.xlsx"); var folder = Path.Combine(dir, "高教"); Directory.CreateDirectory(folder); var original = Path.Combine(folder, "plain.xlsx"); File.Move(Path.Combine(dir, "plain.xlsx"), original); using var doc = JsonDocument.Parse(File.ReadAllText(q.SourceManifestPath!)); var data = doc.RootElement.EnumerateObject().ToDictionary(x => x.Name, x => (object)x.Value.Clone()); data["sourcePath"] = original; File.WriteAllText(q.SourceManifestPath!, JsonSerializer.Serialize(data)); Assert.Equal("HEDB", new ForeignLanguageTeacherAndStudentReadSourceStage(new(q)).Execute(q).DataSource); }
    [Fact] public void Teacher_default_manifest_cannot_claim_source_values_as_missing() { var q = Workbook("高教.xlsx"); using var doc = JsonDocument.Parse(File.ReadAllText(q.SourceManifestPath!)); var data = doc.RootElement.EnumerateObject().ToDictionary(x => x.Name, x => (object)x.Value.Clone()); data["legacyDefaultFields"] = new[] { "FULL_TIME_TEACHER", "PART_TIME_TEACHER" }; File.WriteAllText(q.SourceManifestPath!, JsonSerializer.Serialize(data)); Assert.Throws<AccountingImportException>(() => new ForeignLanguageTeacherAndStudentReadSourceStage(new(q)).Execute(q)); }
    [Theory]
    [InlineData("高教-教育部.xlsx", "HEDB")]
    [InlineData("技專-教育部.xlsx", "TVEDB")]
    [InlineData("高教-技專-教育部.xlsx", "TVEDB")]
    [InlineData("統計處-教育部.xlsx", "STAT")]
    [InlineData("會計處-教育部.xlsx", "")]
    [InlineData("教育部.xlsx", "")]
    public void Read_classifies_original_full_path_not_normalized_filename(string original, string expected)
    { var q = Workbook(original); var source = new ForeignLanguageTeacherAndStudentReadSourceStage(new(q)).Execute(q); Assert.Equal(expected, source.DataSource); Assert.Single(source.Rows); Assert.Equal("113", source.Rows[0].Cells[0].Value); }
    [Theory]
    [InlineData("hash")]
    [InlineData("path")]
    [InlineData("symlink")]
    [InlineData("missing")]
    public void Manifest_hash_path_and_symlink_fail_before_source_read(string mode)
    { var q = Workbook("高教.xlsx"); if (mode == "hash") File.AppendAllText(q.FilePath, "bad"); if (mode == "path") q = q with { FilePath = q.SourceManifestPath! }; if (mode == "symlink") { var link = Path.Combine(dir, "linked.xlsx"); File.CreateSymbolicLink(link, q.FilePath); q = q with { FilePath = link }; } if (mode == "missing") q = q with { SourceManifestPath = null }; Assert.Throws<AccountingImportException>(() => new ForeignLanguageTeacherAndStudentReadSourceStage(new(q)).Execute(q)); }
    [Theory]
    [InlineData("formula")]
    [InlineData("merged")]
    [InlineData("numericformat")]
    public void Unsupported_workbook_shape_fails(string mode)
    { var q = Workbook("高教.xlsx", mode); Assert.Throws<AccountingImportException>(() => new ForeignLanguageTeacherAndStudentReadSourceStage(new(q)).Execute(q)); }
    [Fact]
    public void Physical_missing_cell_and_explicit_blank_remain_distinguishable()
    { var q = Workbook("高教.xlsx", "missingblank"); var row = Assert.Single(new ForeignLanguageTeacherAndStudentReadSourceStage(new(q)).Execute(q).Rows); Assert.DoesNotContain(row.Cells, c => c.Column == 4); Assert.True(Assert.Single(row.Cells.Where(c => c.Column == 5)).IsBlank); }
    [Fact]
    public void Numeric_General_exponent_uses_integer_display_value()
    { var q = Workbook("高教.xlsx", "exponent"); var row = Assert.Single(new ForeignLanguageTeacherAndStudentReadSourceStage(new(q)).Execute(q).Rows); Assert.Equal("100", row.Cells.Single(c => c.Column == 3).Value); }
    [Fact]
    public void Empty_physical_row_terminates_source()
    { var q = Workbook("高教.xlsx", "stop"); Assert.Single(new ForeignLanguageTeacherAndStudentReadSourceStage(new(q)).Execute(q).Rows); }
    internal ImportRequest Workbook(string originalName, string mode = "")
    {
        Directory.CreateDirectory(dir); var original = Path.Combine(dir, originalName); var copy = Path.Combine(dir, "技專-normalized.xlsx"); var manifest = Path.Combine(dir, "manifest.json");
        using (var doc = SpreadsheetDocument.Create(original, SpreadsheetDocumentType.Workbook))
        { var b = doc.AddWorkbookPart(); b.Workbook = new Workbook(); var part = b.AddNewPart<WorksheetPart>(); var data = new SheetData(); part.Worksheet = new Worksheet(data); var hs = new Row { RowIndex = 1 }; for (var i = 0; i < Headers.Length; i++) hs.Append(new Cell { CellReference = $"{(char)('A' + i)}1", DataType = CellValues.InlineString, InlineString = new InlineString(new Text(Headers[i])) }); data.Append(hs); var row = new Row { RowIndex = 2 }; var values = new[] { "113", "0001", "大學", "03143040", "學系", "RD1", "博士班", "英語", "1", "2", "3", "4", "5", "6" }; for (var i = 0; i < values.Length; i++) { if (mode == "missingblank" && i == 4) continue; var cell = new Cell { CellReference = $"{(char)('A' + i)}2", DataType = CellValues.InlineString, InlineString = new InlineString(new Text(values[i])) }; if (mode == "missingblank" && i == 5) cell = new Cell { CellReference = "F2" }; if (mode == "formula" && i == 3) cell.CellFormula = new CellFormula("1+1"); if (mode is "exponent" or "numericformat" && i == 3) { cell = new Cell { CellReference = "D2", CellValue = new CellValue(mode == "exponent" ? "1E+2" : "12") }; if (mode == "numericformat") { var styles = b.AddNewPart<WorkbookStylesPart>(); styles.Stylesheet = new Stylesheet(new CellFormats(new CellFormat { NumberFormatId = 4 })); } } row.Append(cell); } data.Append(row); if (mode == "merged") part.Worksheet.Append(new MergeCells(new MergeCell { Reference = "A3:B3" })); if (mode == "stop") { data.Append(new Row { RowIndex = 3 }); var last = (Row)row.CloneNode(true); last.RowIndex = 4; foreach (var c in last.Elements<Cell>()) c.CellReference = c.CellReference!.Value!.Replace("2", "4"); data.Append(last); } b.Workbook.Append(new Sheets(new Sheet { Name = "工作表2", Id = b.GetIdOfPart(part), SheetId = 1 })); b.Workbook.Save(); }
        File.Copy(original, copy); string Hash(string p) => Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(p))); File.WriteAllText(manifest, JsonSerializer.Serialize(new { schema = "ipweb.school.foreign-language-teacher-and-student.source-manifest.v1", sourcePath = original, sourceSha256 = Hash(original), outputPath = copy, outputSha256 = Hash(copy), legacyDefaultFields = Array.Empty<string>() })); return new(copy, null, true, "json", manifest, ReportPersistenceTarget.Json, Path.Combine(dir, "out.json"));
    }
    public void Dispose() { if (Directory.Exists(dir)) Directory.Delete(dir, true); }
}
