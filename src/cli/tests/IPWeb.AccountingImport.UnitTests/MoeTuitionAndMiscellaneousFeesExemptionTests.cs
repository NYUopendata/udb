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

public sealed class MoeTuitionAndMiscellaneousFeesExemptionTests : IDisposable
{
    private readonly string dir = Path.Combine(Path.GetTempPath(), "school12-" + Guid.NewGuid().ToString("N"));
    internal static readonly string[] Headers = ["學年度", "學期", "學校代碼", "低收入戶學生人數", "中低收入戶學生人數", "身心障礙學生及身心障礙人士子女人數", "特殊境遇家庭之子女人數", "原住民學生人數"];
    internal static readonly string[] Kinds = ["Low-Income", "Middle-low-Income", "Disability", "SpecialSituation", "Native"];
    internal static AccountingSeedPipelineContext Context() => new(new("in.xlsx", null, true, "json", null, ReportPersistenceTarget.Json, "new.json"));
    internal static MoeTuitionAndMiscellaneousFeesExemptionSource Source(string count = "12", string year = "113", string semester = "1", string id = "0001") => new("高教.xlsx", "HEDB", Headers.Select((h, i) => (h, i)).ToDictionary(x => x.i, x => x.h), [new(2, new[] { year, semester, id }.Concat(Enumerable.Repeat(count, 5)).Select((v, i) => new MoeTuitionAndMiscellaneousFeesExemptionCell(i, v)).ToArray())]);
    internal static IMoeTuitionAndMiscellaneousFeesExemptionQueryService Query()
    {
        var q = Substitute.For<IMoeTuitionAndMiscellaneousFeesExemptionQueryService>(); q.GetUniversityKey(Arg.Any<string>()).Returns(c => "UK-" + c.Arg<string>()); q.GetReportMasterKey(Arg.Any<string>(), Arg.Any<string>()).Returns(c => "MK" + c.ArgAt<string>(0) + c.ArgAt<string>(1)); return q;
    }
    private static MoeTuitionAndMiscellaneousFeesExemptionRuled Rules(MoeTuitionAndMiscellaneousFeesExemptionSource s, IMoeTuitionAndMiscellaneousFeesExemptionQueryService? q = null) => new MoeTuitionAndMiscellaneousFeesExemptionApplyBusinessRulesStage(q ?? Query(), Context()).Execute(new(s));
    [Theory]
    [InlineData(0, "Low-Income")]
    [InlineData(1, "Middle-low-Income")]
    [InlineData(2, "Disability")]
    [InlineData(3, "SpecialSituation")]
    [InlineData(4, "Native")]
    public void Five_kind_mapping_retains_count(int index, string kind)
    { var r = Assert.Single(Rules(Source()).Rows); Assert.Equal(kind, r.Items[index].Kind); Assert.Equal(12, r.Items[index].Count); }
    [Fact]
    public void Kind_order_follows_physical_cells_not_dictionary()
    { var s = Source(); s = s with { Rows = [s.Rows[0] with { Cells = s.Rows[0].Cells.Reverse().ToArray() }] }; Assert.Equal(Kinds.Reverse(), Assert.Single(Rules(s).Rows).Items.Select(i => i.Kind)); }
    [Theory]
    [InlineData("-3", -3)]
    [InlineData(" +4 ", 4)]
    [InlineData("2147483647", 2147483647)]
    [InlineData("-2147483648", -2147483648)]
    public void Strict_signed_Int32_preserves_valid_values(string value, int expected)
    { Assert.All(Assert.Single(Rules(Source(value)).Rows).Items, i => Assert.Equal(expected, i.Count)); }
    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("1.5")]
    [InlineData("1,000")]
    [InlineData("1e3")]
    [InlineData("2147483648")]
    [InlineData("-2147483649")]
    [InlineData("bad")]
    public void Invalid_count_fails_before_all_queries(string value)
    { var q = Query(); var e = Assert.Throws<AccountingImportException>(() => Rules(Source(value), q)); Assert.Contains(e.Issues, i => i.Code == "InvalidInteger" && i.SourceRowNumber == 2); Assert.Empty(q.ReceivedCalls()); }
    [Theory]
    [InlineData("header")]
    [InlineData("cell")]
    [InlineData("duplicate")]
    [InlineData("empty")]
    public void Structural_incomplete_profile_never_fills_missing_kind(string mode)
    {
        var s = Source("bad"); if (mode == "header") s = s with { Headers = s.Headers.Where(x => x.Key != 7).ToDictionary() }; if (mode == "cell") s = s with { Rows = [s.Rows[0] with { Cells = s.Rows[0].Cells.Take(7).ToArray() }] }; if (mode == "duplicate") s = s with { Headers = s.Headers.ToDictionary(x => x.Key, x => x.Key == 7 ? Headers[6] : x.Value) }; if (mode == "empty") s = s with { Rows = [] }; Assert.Throws<AccountingImportException>(() => new MoeTuitionAndMiscellaneousFeesExemptionValidateStage(Context()).Execute(s));
    }
    [Fact]
    public void All_counts_are_checked_before_earlier_row_reference_lookup()
    { var a = Source(); var b = Source("bad"); a = a with { Rows = [a.Rows[0], b.Rows[0] with { RowNumber = 3 }] }; var q = Query(); Assert.Throws<AccountingImportException>(() => Rules(a, q)); Assert.Empty(q.ReceivedCalls()); }
    [Fact]
    public void Multi_period_and_duplicate_raw_pair_lookup_preserve_source_grain()
    {
        var s = Source(); s = s with { Rows = [s.Rows[0], Source(semester: "2").Rows[0] with { RowNumber = 3 }, s.Rows[0] with { RowNumber = 4 }, Source(year: "0113", semester: "01").Rows[0] with { RowNumber = 5 }] }; var q = Query(); var r = Rules(s, q); Assert.Equal(4, r.Rows.Count); Assert.Equal(["MK1131", "MK1132", "MK1131", "MK011301"], r.Rows.Select(x => x.ReportMasterKey)); q.Received(1).GetReportMasterKey("113", "1"); q.Received(1).GetReportMasterKey("113", "2"); q.Received(1).GetReportMasterKey("0113", "01");
    }
    [Theory]
    [InlineData("0")]
    [InlineData("-1")]
    public void Raw_year_has_no_positive_only_rule(string year)
    { var q = Query(); var r = Assert.Single(Rules(Source(year: year), q).Rows); Assert.Equal(year, r.Year); q.Received(1).GetReportMasterKey(year, "1"); }
    [Theory]
    [InlineData("上")]
    [InlineData("下")]
    public void Up_down_is_not_aliased_before_SQL_coercion_failure(string semester)
    {
        var q = Query(); q.GetReportMasterKey("113", semester).Returns(_ => throw new FormatException("SQL integer conversion failed")); var e = Assert.Throws<AccountingImportException>(() => Rules(Source(semester: semester), q)); Assert.Contains(e.Issues, i => i.Code == "ReferenceLookupUnavailable"); q.Received(1).GetReportMasterKey("113", semester); q.DidNotReceive().GetReportMasterKey("113", "1"); q.DidNotReceive().GetReportMasterKey("113", "2");
    }
    [Fact]
    public void Raw_university_code_is_not_padded_and_missing_keys_stay_empty()
    { var q = Query(); q.GetUniversityKey("1").Returns(""); q.GetReportMasterKey("113", "1").Returns(""); var r = Assert.Single(Rules(Source(id: " 1 "), q).Rows); Assert.Equal("", r.UniversityKey); Assert.Equal("", r.ReportMasterKey); q.Received(1).GetUniversityKey("1"); }
    [Fact]
    public void Shape_is_source_major_and_does_not_reorder_items()
    {
        var ruled = new MoeTuitionAndMiscellaneousFeesExemptionRuled("in.xlsx", [new(2, "113", "1", "M1", "HEDB", "U1", [new("Native", 3), new("Low-Income", 4)]), new(3, "113", "2", "M2", "HEDB", "U2", [new("Disability", 5)])]); var r = new MoeTuitionAndMiscellaneousFeesExemptionShapeTargetStage(Context()).Execute(ruled); Assert.Equal([("M1", "Native", 3), ("M1", "Low-Income", 4), ("M2", "Disability", 5)], r.Rows.Select(x => (x.ReportMasterKey, x.Kind, x.Count)));
    }
    [Fact]
    public void Prepare_keeps_batch_zero_sequence_and_twelve_technical_fields()
    {
        var s = new MoeTuitionAndMiscellaneousFeesExemptionShaped("source.xlsx", [new("M1", "HEDB", "U", "Native", -3), new("M2", "HEDB", "U", "Disability", 4)]); var stage = new MoeTuitionAndMiscellaneousFeesExemptionPrepareWriteStage(Context()); var a = stage.Execute(s); var b = stage.Execute(s); Assert.Equal([0, 1], a.Rows.Select(r => r.RptSeq)); Assert.Equal([0, 1], b.Rows.Select(r => r.RptSeq)); Assert.All(a.Rows, r => { Assert.Equal("", r.FeesExemptionKey); Assert.Equal(1, r.FeesExemptionSerialKey); Assert.Equal("Y", r.HaveData); Assert.Equal("N", r.Active); Assert.Equal("Robot", r.TrxUserKey); Assert.Equal(1, r.TrxUserSerialKey); }); Assert.Equal(12, typeof(MoeTuitionAndMiscellaneousFeesExemptionPlanRow).GetProperties().Length);
    }
    [Fact]
    public void Commit_delegates_once_and_Project_preserves_counts()
    {
        var ctx = Context(); ctx.SetSourceRowCount(2); var p = Substitute.For<IMoeTuitionAndMiscellaneousFeesExemptionPersistence>(); var plan = new MoeTuitionAndMiscellaneousFeesExemptionWritePlan(true, "source", []); p.Commit(plan, ctx.Request).Returns(new MoeTuitionAndMiscellaneousFeesExemptionPersistenceResult("json", 10, 0, "a.json", false)); var committed = new MoeTuitionAndMiscellaneousFeesExemptionCommitStage(p, ctx).Execute(plan); p.Received(1).Commit(plan, ctx.Request); var result = new MoeTuitionAndMiscellaneousFeesExemptionProjectResultStage(ctx).Execute(committed); Assert.True(result.Success); Assert.Equal(2, result.SourceRowCount); Assert.Equal(10, result.PreparedRowCount); Assert.Equal("ProjectResult", Assert.Single(result.StageTraces).Stage);
    }
    [Fact]
    public void DataTable_matches_exact_thirteen_columns_with_only_Count_nullable()
    {
        using var t = MoeTuitionAndMiscellaneousFeesExemptionDataTable.Create([new(0, "000000000001", 1, "M1", "HEDB", "U", "Native", null, "Y", "N", "2026/10/06 00:00:00", "Robot", 1)]); Assert.Equal(["RPT_SEQ", "FEES_EXEMPTION_KEY", "FEES_EXEMPTION_SERIAL_KEY", "RPT_MST_KEY", "DATA_SOURCE", "UNIVERSITY_KEY", "KIND", "COUNT", "HAVE_DATA", "ACTIVE", "TRX_DATE", "TRX_USER_KEY", "TRX_USER_SERIAL_KEY"], t.Columns.Cast<DataColumn>().Select(c => c.ColumnName)); Assert.Equal("dbo.MOE_TUITION_AND_MISCELLANEOUS_FEES_EXEMPTION", t.TableName); Assert.All(t.Columns.Cast<DataColumn>(), c => Assert.Equal(c.ColumnName == "COUNT", c.AllowDBNull)); Assert.Equal(50, t.Columns["KIND"]!.MaxLength); Assert.Equal(DBNull.Value, Assert.Single(t.Rows.Cast<DataRow>())["COUNT"]);
    }
    [Theory]
    [InlineData("高教-教育部.xlsx", "HEDB")]
    [InlineData("技專-教育部.xlsx", "TVEDB")]
    [InlineData("高教-技專-教育部.xlsx", "TVEDB")]
    [InlineData("統計處-教育部.xlsx", "STAT")]
    [InlineData("會計處-教育部.xlsx", "ACCOUNTING")]
    [InlineData("教育部.xlsx", "")]
    public void Read_classifies_original_path_not_normalized_filename(string original, string expected)
    { var q = Workbook(original); var source = new MoeTuitionAndMiscellaneousFeesExemptionReadSourceStage(new(q)).Execute(q); Assert.Equal(expected, source.DataSource); Assert.Single(source.Rows); Assert.Equal("113", source.Rows[0].Cells[0].Value); }
    [Theory]
    [InlineData("hash")]
    [InlineData("path")]
    [InlineData("symlink")]
    [InlineData("missing")]
    public void Manifest_hash_path_and_symlink_fail_before_source_read(string mode)
    { var q = Workbook("高教.xlsx"); if (mode == "hash") File.AppendAllText(q.FilePath, "bad"); if (mode == "path") q = q with { FilePath = q.SourceManifestPath! }; if (mode == "symlink") { var link = Path.Combine(dir, "linked.xlsx"); File.CreateSymbolicLink(link, q.FilePath); q = q with { FilePath = link }; } if (mode == "missing") q = q with { SourceManifestPath = null }; Assert.Throws<AccountingImportException>(() => new MoeTuitionAndMiscellaneousFeesExemptionReadSourceStage(new(q)).Execute(q)); }
    [Theory]
    [InlineData("formula")]
    [InlineData("merged")]
    [InlineData("numericformat")]
    public void Unsupported_workbook_shape_fails(string mode)
    { var q = Workbook("高教.xlsx", mode); Assert.Throws<AccountingImportException>(() => new MoeTuitionAndMiscellaneousFeesExemptionReadSourceStage(new(q)).Execute(q)); }
    [Fact]
    public void Physical_missing_cell_and_explicit_blank_remain_distinguishable()
    { var q = Workbook("高教.xlsx", "missingblank"); var row = Assert.Single(new MoeTuitionAndMiscellaneousFeesExemptionReadSourceStage(new(q)).Execute(q).Rows); Assert.DoesNotContain(row.Cells, c => c.Column == 6); Assert.True(Assert.Single(row.Cells.Where(c => c.Column == 7)).IsBlank); }
    [Fact]
    public void Numeric_General_exponent_uses_integer_display_value()
    { var q = Workbook("高教.xlsx", "exponent"); var row = Assert.Single(new MoeTuitionAndMiscellaneousFeesExemptionReadSourceStage(new(q)).Execute(q).Rows); Assert.Equal("100", row.Cells.Single(c => c.Column == 3).Value); }
    [Fact]
    public void Empty_physical_row_terminates_source()
    { var q = Workbook("高教.xlsx", "stop"); Assert.Single(new MoeTuitionAndMiscellaneousFeesExemptionReadSourceStage(new(q)).Execute(q).Rows); }
    internal ImportRequest Workbook(string originalName, string mode = "")
    {
        Directory.CreateDirectory(dir); var original = Path.Combine(dir, originalName); var copy = Path.Combine(dir, "技專-normalized.xlsx"); var manifest = Path.Combine(dir, "manifest.json");
        using (var doc = SpreadsheetDocument.Create(original, SpreadsheetDocumentType.Workbook))
        { var b = doc.AddWorkbookPart(); b.Workbook = new Workbook(); var part = b.AddNewPart<WorksheetPart>(); var data = new SheetData(); part.Worksheet = new Worksheet(data); var hs = new Row { RowIndex = 1 }; for (var i = 0; i < Headers.Length; i++) hs.Append(new Cell { CellReference = $"{(char)('A' + i)}1", DataType = CellValues.InlineString, InlineString = new InlineString(new Text(Headers[i])) }); data.Append(hs); var row = new Row { RowIndex = 2 }; var values = new[] { "113", "1", "0001", "12", "13", "14", "15", "16" }; for (var i = 0; i < values.Length; i++) { if (mode == "missingblank" && i == 6) continue; var cell = new Cell { CellReference = $"{(char)('A' + i)}2", DataType = CellValues.InlineString, InlineString = new InlineString(new Text(values[i])) }; if (mode == "missingblank" && i == 7) cell = new Cell { CellReference = "H2" }; if (mode == "formula" && i == 3) cell.CellFormula = new CellFormula("1+1"); if (mode is "exponent" or "numericformat" && i == 3) { cell = new Cell { CellReference = "D2", CellValue = new CellValue(mode == "exponent" ? "1E+2" : "12") }; if (mode == "numericformat") { var styles = b.AddNewPart<WorkbookStylesPart>(); styles.Stylesheet = new Stylesheet(new CellFormats(new CellFormat { NumberFormatId = 4 })); } } row.Append(cell); } data.Append(row); if (mode == "merged") part.Worksheet.Append(new MergeCells(new MergeCell { Reference = "A3:B3" })); if (mode == "stop") { data.Append(new Row { RowIndex = 3 }); var last = (Row)row.CloneNode(true); last.RowIndex = 4; foreach (var c in last.Elements<Cell>()) c.CellReference = c.CellReference!.Value!.Replace("2", "4"); data.Append(last); } b.Workbook.Append(new Sheets(new Sheet { Name = "工作表2", Id = b.GetIdOfPart(part), SheetId = 1 })); b.Workbook.Save(); }
        File.Copy(original, copy); string Hash(string p) => Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(p))); File.WriteAllText(manifest, JsonSerializer.Serialize(new { schema = "ipweb.school.tuition-and-miscellaneous-fees-exemption.source-manifest.v1", sourcePath = original, sourceSha256 = Hash(original), outputPath = copy, outputSha256 = Hash(copy) })); return new(copy, null, true, "json", manifest, ReportPersistenceTarget.Json, Path.Combine(dir, "out.json"));
    }
    [Theory]
    [InlineData("raw", "  U  ", "U")]
    [InlineData("missing", null, "")]
    public void University_query_is_unfiltered_parameterized_first_key(string _, string? raw, string expected)
    {
        var f = Db(raw); var result = new DapperMoeTuitionAndMiscellaneousFeesExemptionQueryService(f.factory, f.factory).GetUniversityKey("1"); Assert.Equal(expected, result); Assert.Contains("RIGHT('00'+CAST(UNIVERSITY_ID AS VARCHAR),4)", f.command.CommandText); Assert.Contains("@Id", f.command.CommandText); Assert.DoesNotContain("ACTIVE", f.command.CommandText, StringComparison.OrdinalIgnoreCase); Assert.DoesNotContain("IS_OLD", f.command.CommandText, StringComparison.OrdinalIgnoreCase); Assert.DoesNotContain("ORDER BY", f.command.CommandText, StringComparison.OrdinalIgnoreCase); Assert.Contains(f.parameters, p => p.ParameterName == "Id" && (string)p.Value! == "1");
    }
    [Theory]
    [InlineData("  MK  ", "  MK  ")]
    [InlineData(null, "")]
    public void Master_query_keeps_raw_parameters_SQL_coercion_and_untrimmed_key(string? raw, string expected)
    {
        var f = Db(raw); var result = new DapperMoeTuitionAndMiscellaneousFeesExemptionQueryService(f.factory, f.factory).GetReportMasterKey("0113", "01"); Assert.Equal(expected, result); Assert.Contains("ACTIVE", f.command.CommandText); Assert.DoesNotContain("ORDER BY", f.command.CommandText, StringComparison.OrdinalIgnoreCase); Assert.Contains(f.parameters, p => p.ParameterName == "Year" && (string)p.Value! == "0113"); Assert.Contains(f.parameters, p => p.ParameterName == "Semester" && (string)p.Value! == "01");
    }
    private static (IDbConnectionFactory factory, IDbCommand command, List<IDbDataParameter> parameters) Db(string? raw)
    { var factory = Substitute.For<IDbConnectionFactory>(); var connection = Substitute.For<IDbConnection>(); connection.State.Returns(ConnectionState.Open); factory.CreateConnection().Returns(connection); var command = Substitute.For<IDbCommand>(); connection.CreateCommand().Returns(command); command.CreateParameter().Returns(_ => new Microsoft.Data.SqlClient.SqlParameter()); var list = new List<IDbDataParameter>(); var parameters = Substitute.For<IDataParameterCollection>(); parameters.Add(Arg.Any<object>()).Returns(c => { list.Add((IDbDataParameter)c[0]); return list.Count - 1; }); command.Parameters.Returns(parameters); command.ExecuteScalar().Returns(raw); return (factory, command, list); }
    public void Dispose() { if (Directory.Exists(dir)) Directory.Delete(dir, true); }
}
