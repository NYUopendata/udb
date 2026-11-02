using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using System.Security.Cryptography;
using System.Text.Json;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Cli.School;
using IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.School;
using NSubstitute;
namespace IPWeb.AccountingImport.UnitTests;

public sealed class CompulsoryCourseCreditsTests : IDisposable
{
    private readonly string dir = Path.Combine(Path.GetTempPath(), "school2-test-" + Guid.NewGuid().ToString("N"));
    private static readonly string[] Headers = ["學年度", "學期", "學校代碼", "學院名稱", "學系代碼", "學系名稱", "學制名稱", "專業必修學分數", "專業選修學分數", "學制代碼"];
    private static AccountingSeedPipelineContext Context() => new(new("stub", null, true, "json", null, ReportPersistenceTarget.Json, "new.json"));
    private static CompulsoryCourseCreditsSource Source(string compulsory = "12.5", string elective = "18.25", string key = "UK", string path = "高教.xlsx") => new(path, Headers.Select((h, i) => (h, i)).ToDictionary(x => x.i, x => x.h), [new(2, [new(0, "113"), new(1, "上"), new(2, "1"), new(3, " 理 院 "), new(4, "101"), new(5, " 系 "), new(6, "學士班"), new(7, compulsory), new(8, elective), new(9, "RB1")], key, new Dictionary<int, string> { { 6, "NAME" }, { 9, "CODE" } }, "M1131", "2026/10/05 12:34:56")]);
    private static CompulsoryCourseCreditsBusinessRow Rules(CompulsoryCourseCreditsSource s) => Assert.Single(new CompulsoryCourseCreditsApplyBusinessRulesStage(Context()).Execute(new(s)).Rows);
    [Theory]
    [InlineData("高教.xlsx", "HEDB")]
    [InlineData("高教技專.xlsx", "TVEDB")]
    [InlineData("高教技專統計處.xlsx", "STAT")]
    [InlineData("/教育部/高教.xlsx", "HEDB")]
    [InlineData("none", "")]
    public void Source_order_without_MOE(string path, string expected) => Assert.Equal(expected, Rules(Source(path: path)).DataSource);
    [Theory]
    [InlineData("12.50", "18.25", 12.50, 18.25)]
    [InlineData("1,234.5", "-2.125", 1234.5, -2.125)]
    [InlineData("0", "0", 0, 0)]
    public void Decimal_preserves_values_without_rounding(string c, string e, double ec, double ee)
    {
        var r = Rules(Source(c, e)); Assert.Equal((decimal)ec, r.CompulsoryCredits); Assert.Equal((decimal)ee, r.ElectiveCredits);
    }
    [Theory]
    [InlineData("")]
    [InlineData("NULL")]
    [InlineData("1e3")]
    public void Explicit_bad_credit_fails(string value) => Assert.Throws<AccountingImportException>(() => new CompulsoryCourseCreditsApplyBusinessRulesStage(Context()).Execute(new(Source(value))));
    [Fact]
    public void Absent_credit_default_zero_old_department_null()
    {
        var s = Source(); s = s with { Rows = [s.Rows[0] with { Cells = s.Rows[0].Cells.Where(c => c.Column != 7).ToArray() }] };
        var r = Rules(s); Assert.Equal(0, r.CompulsoryCredits); Assert.Null(r.DepartmentId); Assert.Equal("101", r.IscedId);
    }
    [Fact]
    public void Missing_university_forces_isced_dash()
    { var r = Rules(Source(key: "")); Assert.Equal("-", r.IscedId); Assert.Equal("", r.UniversityKey); }
    [Fact]
    public void Text_trim_preserves_internal_NBSP_and_compatibility_unicode()
    { var r = Rules(Source()); Assert.Equal("理 院", r.CollageName); Assert.Equal("系", r.DepartmentName); Assert.Equal("M1131", r.ReportMasterKey); }
    [Theory]
    [InlineData(false, "CODE")]
    [InlineData(true, "NAME")]
    public void System_semantic_presence_order_last_wins(bool reverse, string expected)
    { var s = Source(); if (reverse) s = s with { Rows = [s.Rows[0] with { Cells = s.Rows[0].Cells.Reverse().ToArray() }] }; Assert.Equal(expected, Rules(s).SystemId); }
    [Fact]
    public void Missing_department_name_defaults_dash()
    { var s = Source(); s = s with { Rows = [s.Rows[0] with { Cells = s.Rows[0].Cells.Where(c => c.Column != 5).ToArray() }] }; Assert.Equal("-", Rules(s).DepartmentName); }
    [Fact]
    public void Fixed_semantic_cells_do_not_apply_original_geometry_blank_tail()
    { var s = Source(); var h = s.Headers.ToDictionary(); h[10] = "學系代碼(舊制統計處)"; h[20] = "學院名稱"; h[21] = "學系名稱"; s = s with { Headers = h, Rows = [s.Rows[0] with { Cells = [.. s.Rows[0].Cells, new(10, "OLD"), new(20, "", true), new(21, "ignored")] }] }; var r = Rules(s); Assert.Equal("OLD", r.DepartmentId); Assert.Equal("ignored", r.DepartmentName); Assert.Equal("", r.CollageName); }
    [Theory]
    [InlineData("duplicate")]
    [InlineData("missing")]
    public void Invalid_headers_fail(string mode)
    { var s = Source(); var h = s.Headers.ToDictionary(); if (mode == "duplicate") h[10] = "學年度"; else h.Remove(1); Assert.Throws<AccountingImportException>(() => new CompulsoryCourseCreditsValidateStage(Context()).Execute(s with { Headers = h })); }
    [Fact]
    public void Shape_preserves_duplicates_and_nullable_fields()
    { var r = new CompulsoryCourseCreditsBusinessRow("M", "HEDB", "K", "院", "I", null, "系", "S", 1.25m, 2.5m, "2026/10/05 12:00:00"); var rows = new CompulsoryCourseCreditsShapeTargetStage(Context()).Execute(new("source", [r, r])).Rows; Assert.Equal(2, rows.Count); Assert.Null(rows[0].DepartmentId); Assert.Equal(1.25m, rows[1].CompulsoryCredits); }
    [Fact]
    public void Prepare_preserves_per_row_clock_defaults()
    { var r = new CompulsoryCourseCreditsTargetRow("M", "TVEDB", "K", "院", "I", null, "系", "S", 1, 2, "2026/10/05 12:34:56"); var p = new CompulsoryCourseCreditsPrepareWriteStage(Context()).Execute(new("source", [r, r with { AuditDate = "2026/10/05 12:34:57" }])); Assert.Equal(2, p.Rows.Count); Assert.Equal("2026/10/05 12:34:57", p.Rows[1].TrxDate); Assert.Equal((1, "Y", "N", "Robot", 1), (p.Rows[0].CourseCreditsSerialKey, p.Rows[0].HaveData, p.Rows[0].Active, p.Rows[0].TrxUserKey, p.Rows[0].TrxUserSerialKey)); Assert.True(p.DryRun); }
    [Fact]
    public void DataTable_has_order_types_nullability()
    { using var t = CompulsoryCourseCreditsDataTable.Create([]); Assert.Equal(18, t.Columns.Count); Assert.Equal("ISCED_ID", t.Columns[7].ColumnName); Assert.Equal("DEPARTMENT_ID", t.Columns[8].ColumnName); Assert.True(t.Columns[8].AllowDBNull); Assert.Equal(typeof(decimal), t.Columns[11].DataType); Assert.Equal(50, t.Columns[6].MaxLength); }
    private ImportRequest Workbook(string mode = "valid", string semester = "上")
    {
        Directory.CreateDirectory(dir); var original = Path.Combine(dir, "高教.xlsx");
        using (var doc = SpreadsheetDocument.Create(original, DocumentFormat.OpenXml.SpreadsheetDocumentType.Workbook))
        {
            var book = doc.AddWorkbookPart(); book.Workbook = new Workbook(); var ws = book.AddNewPart<WorksheetPart>(); var data = new SheetData(); ws.Worksheet = new Worksheet(data);
            Cell C(int col, int row, string value) => new() { CellReference = $"{(char)('A' + col)}{row}", DataType = CellValues.InlineString, InlineString = new InlineString(new Text(value)) };
            data.Append(new Row(Headers.Select((h, i) => C(i, 1, h))) { RowIndex = 1 });
            var cells = new[] { "113", semester, "1", "院", "I", "系", "學士班", "12.5", "18.25", "RB1" }.Select((v, i) => C(i, 2, v)).ToArray(); if (mode == "formula") cells[7].CellFormula = new CellFormula("1+1"); if (mode == "format")
            {
                var style = book.AddNewPart<WorkbookStylesPart>();
                style.Stylesheet = new Stylesheet(new CellFormats(new CellFormat() { NumberFormatId = 14 }));
                cells[7] = new Cell() { CellReference = "H2", StyleIndex = 0, CellValue = new CellValue("1") };
            }
            data.Append(new Row(cells) { RowIndex = 2 });
            if (mode == "merge") ws.Worksheet.Append(new MergeCells(new MergeCell() { Reference = "A1:B1" })); book.Workbook.Append(new Sheets(new Sheet() { Id = book.GetIdOfPart(ws), SheetId = 1, Name = "data" }));
        }
        var copy = Path.Combine(dir, "copy.xlsx");
        string[] fields = ["學年度", "學期", "學校代碼", "學院名稱", "學系代碼(舊制統計處)", "學系代碼", "學系名稱", "學制名稱", "學制代碼", "專業必修學分數", "專業選修學分數"];
        string[] fixedHeaders = ["原始列號", .. fields, "存在欄位順序"];
        string[] raw = ["113", semester, "1", "院", "I", "系", "學士班", "12.5", "18.25", "RB1"];
        var flat = fields.Select(f => Array.IndexOf(Headers,f) is var i && i>=0 ? raw[i] : "").ToArray();
        using (var doc = SpreadsheetDocument.Create(copy, DocumentFormat.OpenXml.SpreadsheetDocumentType.Workbook))
        {
            var book=doc.AddWorkbookPart();book.Workbook=new Workbook();var sheet=book.AddNewPart<WorksheetPart>();var data=new SheetData();sheet.Worksheet=new Worksheet(data);
            Cell C(int col,int row,string value)=>new(){CellReference=$"{(char)('A'+col)}{row}",DataType=CellValues.InlineString,InlineString=new InlineString(new Text(value))};
            data.Append(new Row(fixedHeaders.Select((h,i)=>C(i,1,h))){RowIndex=1});
            string[] values=["2",..flat,JsonSerializer.Serialize(Headers)];var cells=values.Select((v,i)=>C(i,2,v)).ToArray();
            if(mode=="formula")cells[10].CellFormula=new CellFormula("1+1");
            if(mode=="format")cells[10]=new Cell(){CellReference="K2",CellValue=new CellValue("1")};
            data.Append(new Row(cells){RowIndex=2});
            if(mode=="merge")sheet.Worksheet.Append(new MergeCells(new MergeCell(){Reference="A1:B1"}));
            book.Workbook.Append(new Sheets(new Sheet(){Id=book.GetIdOfPart(sheet),SheetId=1,Name="data"}));
        }
        string Hash(string path)=>Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path)));
        var policy=new{columns=Headers.Select((h,i)=>new{sourceColumn=i+1,targetHeader=h}),sourceRowHeader="原始列號",presenceHeader="存在欄位順序",formulaPolicy="reject",mergedPolicy="reject",blankRowPolicy="stop-and-report-remainder",blankTailPolicy="stop-when-blank-column-index-exceeds-physical-cell-count",numericFormats=new Dictionary<string,string>{{"0","invariant-general"},{"49","text"}}};
        var mapping=new{id="school-compulsory-course-credits-hedb",fileNamePattern=".*",sheetName="data",sourceHeaders=new[]{Headers},headers=fixedHeaders,physicalProjection=policy};
        var config=Path.Combine(dir,"config.json");File.WriteAllText(config,JsonSerializer.Serialize(new{schema="ipweb.school.normalization-config.v1",mappings=new[]{mapping}}));
        var ledger=new[]{new{sourceRow=2,sourceValues=raw,sourceCells=raw.Select((v,i)=>new{coordinate=((char)('A'+i))+"2",column=i+1,value=v,rawValue=v,physicalBlank=false,numberFormatId=0,type="inlineStr"}),outputs=Headers.Select((h,i)=>new{outputRow=2,targetHeader=h,sourceCoordinate=((char)('A'+i))+"2",value=raw[i]}),omittedCells=Array.Empty<object>()}};
        var manifest=Path.Combine(dir,"manifest.json");File.WriteAllText(manifest,JsonSerializer.Serialize(new{schema="ipweb.school.normalized-sheet.v1",normalizationMode="physicalProjection",sourcePath=original,sourceSha256=Hash(original),sourceSheet="data",outputPath=mode=="manifest-path"?original:copy,outputSha256=Hash(copy),outputSheet="data",configPath=config,configSha256=Hash(config),configId=mapping.id,configMapping=mapping,headers=fixedHeaders,dataRowCount=1,sourceRowCount=1,sourceRowLedger=ledger,excludedRows=Array.Empty<object>()}));
        if(mode=="hash")File.AppendAllText(copy,"bad");
        if(mode=="symlink"){File.Delete(copy);File.CreateSymbolicLink(copy,original);}
        return new(copy, null, true, "json", manifest, ReportPersistenceTarget.Json, Path.Combine(dir, "out.json"));
    }
    [Theory]
    [InlineData("上", "1")]
    [InlineData("下", "2")]
    [InlineData("3", "3")]
    public void Read_resolves_padded_university_system_and_semester_period(string raw, string expected)
    { var req = Workbook(semester: raw); var u = Substitute.For<IUniversityQueryService>(); u.GetUniversityKey("0001").Returns(new UniversityKeyDto("UK", "N")); var s = Substitute.For<ISchoolFeesSystemQueryService>(); s.ByCode("RB1").Returns(new SchoolFeesSystemDto(" CODE ")); s.ByName("學士班").Returns(new SchoolFeesSystemDto(" NAME ")); var m = Substitute.For<ISirdAssistancesForStudentReportMasterQueryService>(); m.GetKey("113", expected).Returns(new SirdAssistancesForStudentReportMasterKeyDto(" M ")); var r = Assert.Single(new CompulsoryCourseCreditsReadSourceStage(u, s, m, () => new(2026, 10, 5, 12, 34, 56), new(req)).Execute(req).Rows); Assert.Equal("UK", r.UniversityKey); Assert.Equal("CODE", r.SystemKeys[8]); Assert.Equal("NAME", r.SystemKeys[7]); Assert.Equal(" M ", r.ReportMasterKey); Assert.Equal("2026/10/05 12:34:56", r.AuditDate); }
    [Theory]
    [InlineData("hash")]
    [InlineData("formula")]
    [InlineData("merge")]
    [InlineData("format")]
    [InlineData("symlink")]
    [InlineData("manifest-path")]
    public void Invalid_source_fails_closed(string mode)
    { var req = Workbook(mode); Assert.Throws<AccountingImportException>(() => new CompulsoryCourseCreditsReadSourceStage(Substitute.For<IUniversityQueryService>(), Substitute.For<ISchoolFeesSystemQueryService>(), Substitute.For<ISirdAssistancesForStudentReportMasterQueryService>(), () => DateTime.Now, new(req)).Execute(req)); }
    [Fact]
    public void Json_has_no_database_side_effect_and_preserves_null()
    { Directory.CreateDirectory(dir); var req = Context().Request with { OutputPath = Path.Combine(dir, "new.json") }; var result = new JsonCompulsoryCourseCreditsPersistence().Commit(new(true, "source", [new(0, "", 1, "M", "HEDB", "K", "院", "I", null, "系", "S", 1.25m, 2, "Y", "N", "2026/10/05 12:00:00", "Robot", 1)]), req); Assert.True(File.Exists(req.OutputPath)); Assert.False(result.HasDatabaseSideEffects); Assert.Equal(1, result.PreparedRowCount); }
    [Fact]
    public void Sql_preview_rejected_before_connection()
    { var f = Substitute.For<IPWeb.AccountingImport.Cli.Infrastructure.Database.IAccountingDbContextFactory>(); Assert.Throws<AccountingImportException>(() => new SqlCompulsoryCourseCreditsPersistence(f, Substitute.For<ISysSequenceService>()).Commit(new(true, "source", []), Context().Request)); f.DidNotReceive().Create(); }
    [Fact]
    public void Command_rejects_unknown_option() => Assert.Equal(64, IPWeb.AccountingImport.Cli.CommandLine.CompulsoryCourseCreditsCommand.Run(["compulsory-course-credits", "import", "--bad"], new StringWriter(), new StringWriter()));
    [Theory]
    [InlineData("identity")]
    [InlineData("length")]
    [InlineData("nullable")]
    [InlineData("scale")]
    [InlineData("order")]
    [InlineData("count")]
    [InlineData("type")]
    public void Sql_schema_guard_precedes_sequence(string mismatch)
    {
        using var actual = new System.Data.DataTable();
        actual.Columns.Add("Name", typeof(string));
        actual.Columns.Add("Type", typeof(string));
        actual.Columns.Add("Length", typeof(short));
        actual.Columns.Add("Precision", typeof(byte));
        actual.Columns.Add("Scale", typeof(byte));
        actual.Columns.Add("Nullable", typeof(bool));
        actual.Columns.Add("Identity", typeof(bool));
        actual.Columns.Add("CodePage", typeof(int));
        using var expected = CompulsoryCourseCreditsDataTable.Create([]);
        for (var i = 0; i < expected.Columns.Count; i++)
        {
            var c = expected.Columns[i];
            var integer = c.DataType == typeof(int);
            var numeric = c.DataType == typeof(decimal);
            actual.Rows.Add(c.ColumnName, integer ? "int" : numeric ? "numeric" : "nvarchar", (short)(integer ? 4 : numeric ? 9 : c.MaxLength * 2), (byte)(integer || numeric ? 10 : 0), (byte)(numeric ? 2 : 0), c.AllowDBNull, i == 0, integer ? 0 : 950);
        }

        switch (mismatch)
        {
            case "identity":
                actual.Rows[0]["Identity"] = false;
                break;
            case "length":
                actual.Rows[1]["Length"] = (short)11;
                break;
            case "nullable":
                actual.Rows[7]["Nullable"] = false;
                break;
            case "scale":
                actual.Rows[11]["Scale"] = (byte)3;
                break;
            case "order":
                actual.Rows[1]["Name"] = "OTHER";
                break;
            case "count":
                actual.Rows.RemoveAt(0);
                break;
            case "type":
                actual.Rows[7]["Type"] = "varchar";
                break;
        }

        var connection = Substitute.For<System.Data.IDbConnection>();
        connection.State.Returns(System.Data.ConnectionState.Open);
        var command = Substitute.For<System.Data.IDbCommand>();
        connection.CreateCommand().Returns(command);
        command.CreateParameter().Returns(_ => new Microsoft.Data.SqlClient.SqlParameter());
        command.Parameters.Returns(Substitute.For<System.Data.IDataParameterCollection>());
        command.ExecuteReader(Arg.Any<System.Data.CommandBehavior>()).Returns(_ => actual.CreateDataReader());
        var context = Substitute.For<IPWeb.AccountingImport.Cli.Infrastructure.Database.IAccountingDbContext>();
        context.Connection.Returns(connection);
        var factory = Substitute.For<IPWeb.AccountingImport.Cli.Infrastructure.Database.IAccountingDbContextFactory>();
        factory.Create().Returns(context);
        var sequence = Substitute.For<ISysSequenceService>();
        var error = Assert.Throws<AccountingImportException>(() => new SqlCompulsoryCourseCreditsPersistence(factory, sequence).Commit(new(false, "source", []), Context().Request with { Target = ReportPersistenceTarget.Mssql, DryRun = false }));
        Assert.Contains(error.Issues, i => i.Code == "TargetSchemaMismatch");
        sequence.DidNotReceive().GetsysKey(Arg.Any<IPWeb.AccountingImport.Cli.Infrastructure.Database.IAccountingDbContext>(), Arg.Any<string>(), Arg.Any<int>());
        context.DidNotReceive().BulkInsert(Arg.Any<System.Data.DataTable>());
    }


    [Fact]
    public void Lookup_failure_is_structured_before_commit()
    {
        var req = Workbook();
        var u = Substitute.For<IUniversityQueryService>();
        u.GetUniversityKey("0001").Returns(_ => throw new InvalidOperationException("fixture unavailable"));
        var e = Assert.Throws<AccountingImportException>(() => new CompulsoryCourseCreditsReadSourceStage(u, Substitute.For<ISchoolFeesSystemQueryService>(), Substitute.For<ISirdAssistancesForStudentReportMasterQueryService>(), () => DateTime.Now, new(req)).Execute(req));
        Assert.Contains(e.Issues, i => i.Code == "ReferenceLookupUnavailable");
    }
    [Fact]
    public void Json_refuses_existing_output()
    {
        Directory.CreateDirectory(dir);
        var p = Path.Combine(dir, "keep.json"); File.WriteAllText(p, "keep");
        Assert.Throws<AccountingImportException>(() => new JsonCompulsoryCourseCreditsPersistence().Commit(new(true, "source", []), Context().Request with { OutputPath = p }));
        Assert.Equal("keep", File.ReadAllText(p));
    }

    public void Dispose() { if (Directory.Exists(dir)) Directory.Delete(dir, true); }
}
