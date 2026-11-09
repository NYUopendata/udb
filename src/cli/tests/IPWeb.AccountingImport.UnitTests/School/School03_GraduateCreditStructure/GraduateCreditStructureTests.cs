using System.Security.Cryptography;
using System.Text.Json;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using IPWeb.ReportImport.Cli.Accounting;
using IPWeb.ReportImport.Cli.Queries;
using IPWeb.ReportImport.Cli.School;
using IPWeb.ReportImport.Cli.Infrastructure.Persistence;
using IPWeb.ReportImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.School;
using NSubstitute;
namespace IPWeb.AccountingImport.UnitTests;
public sealed class GraduateCreditStructureTests : IDisposable
{
    private readonly string dir = Path.Combine(Path.GetTempPath(), "school3-" + Guid.NewGuid().ToString("N"));
    private const string Audit = "2026/10/05 12:00:00";
    private static readonly string[] Common = ["學年度", "學校代碼", "學院名稱", "學系代碼(新制統計處代碼)", "學系名稱", "學制名稱", "學制代碼"];
    private static AccountingSeedPipelineContext Context() => new(new("stub", null, true, "json", null, ReportPersistenceTarget.Json, "new.json"));
    private static GraduateCreditStructureSource Source(string header = "畢業總學分數", string value = "128", string department = "系", string path = "高教.xlsx")
    {
        var h = Common.Select((v, i) => (v, i)).ToDictionary(x => x.i, x => x.v); h[7] = header;
        var cells = new List<GraduateCreditStructureCell> { new(0, " 00114 "), new(1, "1"), new(2, " 理 院 "), new(3, "I"), new(4, department), new(5, "學士班"), new(6, "RB1"), new(7, value) };
        if (header != "畢業總學分數") { h[8] = "畢業總學分數"; cells.Add(new(8, "128")); }
        return new(path, h, [new(2, 0, cells, "UK", new Dictionary<int, string> { [5] = "NAME", [6] = "CODE" }, new Dictionary<int, string> { [7] = Audit, [8] = "2026/10/05 12:00:01" })], 5);
    }
    private static GraduateCreditStructureRuled Rules(GraduateCreditStructureSource s) => new GraduateCreditStructureApplyBusinessRulesStage(Context()).Execute(new(s));
    [Theory]
    [InlineData("系", "38", true)]
    [InlineData("系", "127.5", true)]
    [InlineData("系", "128", false)]
    [InlineData("美容系_美容技優領航專班", "90", true)]
    [InlineData("學士後護理系", "90", false)]
    [InlineData("輪機工程系_多元培力專班", "63", false)]
    [InlineData("護理學系二年制", "72", false)]
    [InlineData("土木工程與環境資源管理系_土木營造施工實務專班", "72", false)]
    [InlineData("電機工程學系114春季班半導體專班", "72", false)]
    public void Bachelor_total_below_128_is_nonblocking_diagnostic(string department, string total, bool expected)
    {
        var ruled = Rules(Source(value: total, department: department));
        Assert.Single(ruled.Rows);
        var diagnostics = ruled.Diagnostics ?? [];
        Assert.Equal(expected, diagnostics.Any(d => d.Code == "BachelorTotalCreditsBelowMinimum" && d.SourceRowNumber == 2 && d.Field == "畢業總學分數"));
        if (expected) Assert.Contains(total.TrimEnd('0').TrimEnd('.'), diagnostics.Single().Message);
    }
    [Fact]
    public void Legacy_zero_total_warning_is_nonblocking()
    {
        var kept = Rules(Source(value: "0", department: "系"));
        Assert.Single(kept.Rows);
        Assert.Contains(kept.Diagnostics ?? [], d => d.Code == "TotalCreditsZero" && d.SourceRowNumber == 2);
    }
    [Fact]
    public void Legacy_duplicate_row_warning_keeps_both_rows()
    {
        var s = Source();
        var twice = s with { Rows = [s.Rows[0], s.Rows[0] with { RowNumber = 3 }] };
        var ruled = Rules(twice);
        Assert.Equal(2, ruled.Rows.Count);
        var d = Assert.Single(ruled.Diagnostics ?? [], x => x.Code == "DuplicateSourceRow");
        Assert.Equal(3, d.SourceRowNumber);
        Assert.Contains("第2列", d.Message);
    }
    [Theory]
    [InlineData("四技(日)", "", true)]
    [InlineData("", "RB1", true)]
    [InlineData("學士班", "", true)]
    [InlineData("四技進修部", "", false)]
    [InlineData("碩士班", "", false)]
    [InlineData("", "RM1", false)]
    [InlineData("", "RNB2", false)]
    public void Four_year_day_bachelor_is_identified_by_system_name_or_code(string name, string code, bool expected)
        => Assert.Equal(expected, GraduateCreditStructureApplyBusinessRulesStage.IsFourYearDayBachelor(name, code, "系"));
    [Fact]
    public void Credit_diagnostics_flow_through_shape_and_plan()
    {
        var ruled = Rules(Source(value: "38"));
        var shaped = new GraduateCreditStructureShapeTargetStage(Context()).Execute(ruled);
        var plan = new GraduateCreditStructurePrepareWriteStage(Context()).Execute(shaped);
        Assert.Equal(ruled.Diagnostics, shaped.Diagnostics);
        Assert.Equal(ruled.Diagnostics, plan.Diagnostics);
    }
    [Theory]
    [InlineData("畢業專業學分數必修", "Profession", "Compulsory")]
    [InlineData("畢業專業學分數選修", "Profession", "Elective")]
    [InlineData("畢業通識/共同學分數必修", "Common", "Compulsory")]
    [InlineData("畢業通識/共同學分數選修", "Common", "Elective")]
    [InlineData("畢業實習學分數校內必修", "InPractical", "Compulsory")]
    [InlineData("畢業實習學分數校內選修", "InPractical", "Elective")]
    [InlineData("畢業實習學分數校外必修", "OutSidePractical", "Compulsory")]
    [InlineData("畢業實習學分數校外選修", "OutSidePractical", "Elective")]
    [InlineData("其他畢業學分數", "Other", "N")]
    [InlineData("畢業總學分數", "Total", "N")]
    public void Credit_header_mapping(string header, string group, string kind)
    {
        var r = Assert.Single(Rules(Source(header, "-1.125")).Rows);
        Assert.Equal((group, kind, -1.125m, Audit), (r.Subjects[0].Class, r.Subjects[0].SubjectType, r.Subjects[0].Credits, r.Subjects[0].AuditDate));
    }
    [Theory]
    [InlineData("中心", "128")]
    [InlineData("不分系", "0")]
    public void Filtered_row_preserves_area_gap(string name, string total)
    {
        var s = Source(value: total, department: name); var good = Source().Rows[0] with { AreaOrdinal = 1 };
        var r = Rules(s with { Rows = [s.Rows[0], good] });
        Assert.Equal(1, Assert.Single(r.Rows).AreaOrdinal); Assert.Equal(5, r.AreaAllocationCount);
    }
    [Theory]
    [InlineData("一般系", "0")]
    [InlineData("不分系", "1")]
    public void Ordinary_zero_and_positive_undivided_retained(string name, string total) => Assert.Equal(name, Assert.Single(Rules(Source(value: total, department: name)).Rows).DepartmentName);
    [Fact]
    public void Duplicate_rows_not_deduplicated()
    { var s = Source(); var r = Rules(s with { Rows = [s.Rows[0], s.Rows[0] with { AreaOrdinal = 1 }] }); Assert.Equal(2, r.Rows.Count); }
    [Theory]
    [InlineData("")]
    [InlineData("NULL")]
    [InlineData("1e2")]
    public void Explicit_bad_credit_rejects(string value) => Assert.Throws<AccountingImportException>(() => Rules(Source(value: value)));
    [Theory]
    [InlineData("total")]
    [InlineData("name")]
    [InlineData("all-filtered")]
    public void Undefined_legacy_paths_fail_closed(string mode)
    {
        var s = Source(department: mode == "all-filtered" ? "中心" : "系");
        if (mode != "all-filtered") s = s with { Rows = [s.Rows[0] with { Cells = s.Rows[0].Cells.Where(c => c.Column != (mode == "total" ? 7 : 4)).ToArray() }] };
        Assert.Throws<AccountingImportException>(() => Rules(s));
    }
    [Fact]
    public void Absent_credit_no_subject_default_old_department_only()
    {
        var s = Source("其他畢業學分數"); s = s with { Rows = [s.Rows[0] with { Cells = s.Rows[0].Cells.Where(c => c.Column != 7 && c.Column != 3).ToArray(), UniversityKey = "" }] };
        var r = Assert.Single(Rules(s).Rows); Assert.Equal("-", r.DepartmentId); Assert.Null(r.IscedId); Assert.Equal("", r.UniversityKey); Assert.Equal("Total", Assert.Single(r.Subjects).Class); Assert.Equal("00114", r.Year); Assert.Equal("理 院", r.CollageName);
    }
    [Theory]
    [InlineData(false, "CODE")]
    [InlineData(true, "NAME")]
    public void Last_physical_system_wins(bool reverse, string expected)
    { var s = Source(); if (reverse) s = s with { Rows = [s.Rows[0] with { Cells = s.Rows[0].Cells.Reverse().ToArray() }] }; Assert.Equal(expected, Assert.Single(Rules(s).Rows).SystemId); }
    [Theory]
    [InlineData("高教", "HEDB")]
    [InlineData("高教技專", "TVEDB")]
    [InlineData("高教技專統計處", "STAT")]
    [InlineData("教育部高教", "HEDB")]
    public void Source_last_match_without_MOE(string path, string expected) => Assert.Equal(expected, Assert.Single(Rules(Source(path: path)).Rows).DataSource);
    [Fact]
    public void Invalid_headers_reject_before_rules()
    { var s = Source(); var h = s.Headers.ToDictionary(); h[9] = "學年度"; Assert.Throws<AccountingImportException>(() => new GraduateCreditStructureValidateStage(Context()).Execute(s with { Headers = h })); }
    [Fact]
    public void Shape_keeps_credit_order_and_area_membership()
    {
        var r = new GraduateCreditStructureBusinessRow("114", "HEDB", "K", null, null, "-", "系", "S", 3, [new("Other", "N", 2.5m, Audit), new("Total", "N", 128, Audit)]);
        var batch = new GraduateCreditStructureShapeTargetStage(Context()).Execute(new("source", 7, [r])); Assert.Equal(2, batch.Rows.Count); Assert.All(batch.Rows, x => Assert.Equal(3, x.AreaOrdinal)); Assert.Equal("Other", batch.Rows[0].Class); Assert.Equal(7, batch.AreaAllocationCount);
    }
    private static GraduateCreditStructurePlanRow PlanRow(int ordinal = 1) => new(0, "", 1, "114", "HEDB", "K", null, null, "-", "系", "S", "Total", "N", 128, "Y", "N", Audit, "Robot", 1, "", ordinal);
    [Fact]
    public void Prepare_carries_area_budget_and_defaults()
    { var r = new GraduateCreditStructureTargetRow("114", "HEDB", "K", null, null, "-", "系", "S", "Total", "N", 128, Audit, 3); var p = new GraduateCreditStructurePrepareWriteStage(Context()).Execute(new("source", 7, [r])); var row = Assert.Single(p.Rows); Assert.Equal((7, 3, "", "", 1, "Y", "N", "Robot", Audit), (p.AreaAllocationCount, row.AreaOrdinal, row.AreaId, row.CreditStructureKey, row.CreditStructureSerialKey, row.HaveData, row.Active, row.TrxUserKey, row.TrxDate)); }
    [Fact]
    public void Table_targets_formal_RPT_MST_KEY_column_and_20_columns()
    { using var t = GraduateCreditStructureDataTable.Create([]); Assert.Equal(20, t.Columns.Count); Assert.Equal("RPT_MST_KEY", t.Columns[3].ColumnName); Assert.Equal("AREA_ID", t.Columns[19].ColumnName); Assert.True(t.Columns[6].AllowDBNull); Assert.False(t.Columns[8].AllowDBNull); Assert.Equal(typeof(decimal), t.Columns[13].DataType); }
    private ImportRequest Workbook(string mode = "valid", string? numeric = null, string? display = null)
    {
        Directory.CreateDirectory(dir); var original = Path.Combine(dir, "高教.xlsx");
        using (var doc = SpreadsheetDocument.Create(original, DocumentFormat.OpenXml.SpreadsheetDocumentType.Workbook))
        {
            var book = doc.AddWorkbookPart(); book.Workbook = new Workbook(); var ws = book.AddNewPart<WorksheetPart>(); var data = new SheetData(); ws.Worksheet = new Worksheet(data);
            Cell C(int c, int r, string v) => new() { CellReference = $"{(char)('A' + c)}{r}", DataType = CellValues.InlineString, InlineString = new InlineString(new Text(v)) };
            data.Append(new Row(Common.Concat(["畢業總學分數"]).Select((v, i) => C(i, 1, v))) { RowIndex = 1 });
            var cells = new[] { "114", "1", "院", "I", "系", "學士班", "RB1", "128" }.Select((v, i) => C(i, 2, v)).ToArray();
            if (numeric is not null) cells[7] = new Cell { CellReference = "H2", CellValue = new CellValue(numeric) };
            if (mode == "formula") cells[7].CellFormula = new CellFormula("1+1");
            if (mode == "format") { var styles = book.AddNewPart<WorkbookStylesPart>(); styles.Stylesheet = new Stylesheet(new CellFormats(new CellFormat { NumberFormatId = 14 })); cells[7] = new Cell { CellReference = "H2", CellValue = new CellValue("128"), StyleIndex = 0 }; }
            data.Append(new Row(cells) { RowIndex = 2 }); data.Append(new Row(new Cell { CellReference = "A3" }) { RowIndex = 3 }); data.Append(new Row(C(0, 7, "114")) { RowIndex = 7 });
            if (mode == "merge") ws.Worksheet.Append(new MergeCells(new MergeCell { Reference = "A1:B1" }));
            book.Workbook.Append(new Sheets(new Sheet { Id = book.GetIdOfPart(ws), SheetId = 1, Name = "data" }));
        }
        var copy=Path.Combine(dir,"copy.xlsx");
        string[] fields=["學年度","學校代碼","學院名稱","學系代碼(舊制統計處)","學系代碼(新制統計處代碼)","學系名稱","學制名稱","學制代碼",..GraduateCreditStructureApplyBusinessRulesStage.CreditMapping.Keys];
        string[] fixedHeaders=["原始列號","原始列序",..fields,"存在欄位順序"];
        string[] rawHeaders=[..Common,"畢業總學分數"];string[] raw=["114","1","院","I","系","學士班","RB1",numeric??"128"];
        var values=raw.ToArray();values[7]=display??numeric??"128";
        var flat=fields.Select(h=>Array.IndexOf(rawHeaders,h) is var i&&i>=0?values[i]:"").ToArray();
        using(var doc=SpreadsheetDocument.Create(copy,DocumentFormat.OpenXml.SpreadsheetDocumentType.Workbook))
        {
            var book=doc.AddWorkbookPart();book.Workbook=new Workbook();var ws=book.AddNewPart<WorksheetPart>();var data=new SheetData();ws.Worksheet=new Worksheet(data);
            Cell C(int c,int r,string v)=>new(){CellReference=$"{(char)('A'+c)}{r}",DataType=CellValues.InlineString,InlineString=new InlineString(new Text(v))};
            data.Append(new Row(fixedHeaders.Select((v,i)=>C(i,1,v))){RowIndex=1});
            string[] row=["2","0",..flat,JsonSerializer.Serialize(rawHeaders)];var cells=row.Select((v,i)=>C(i,2,v)).ToArray();
            if(mode=="formula")cells[19].CellFormula=new CellFormula("1+1");
            if(mode is "format" or "numeric-output")cells[19]=new Cell(){CellReference="T2",CellValue=new CellValue(numeric??"128")};
            data.Append(new Row(cells){RowIndex=2});if(mode=="merge")ws.Worksheet.Append(new MergeCells(new MergeCell(){Reference="A1:B1"}));
            book.Workbook.Append(new Sheets(new Sheet(){Id=book.GetIdOfPart(ws),SheetId=1,Name="data"}));
        }
        string Hash(string path)=>Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path)));
        var profile="binary64-g15-finite-abs-lt-1e8-scale-lte-2";
        var policy=new{columns=rawHeaders.Select((h,i)=>new{sourceColumn=i+1,targetHeader=h}),sourceRowHeader="原始列號",sourceRowOrdinalHeader="原始列序",rowInventoryPolicy="physical-rows",presenceHeader="存在欄位順序",formulaPolicy="reject",mergedPolicy="reject",blankRowPolicy="stop-and-report-remainder",blankTailPolicy="stop-when-blank-column-index-exceeds-physical-cell-count",numericFormats=new Dictionary<string,string>{{"0",profile},{"49",profile}}};
        var mapping=new{id="school-graduate-credit-structure-hedb",fileNamePattern=".*",sheetName="data",sourceHeaders=new[]{rawHeaders},headers=fixedHeaders,physicalProjection=policy};
        var config=Path.Combine(dir,"config.json");File.WriteAllText(config,JsonSerializer.Serialize(new{schema="ipweb.school.normalization-config.v1",mappings=new[]{mapping}}));
        var row3cells=new[]{new{coordinate="A3",column=1,value="",rawValue="",physicalBlank=true,numberFormatId=0,type=(string?)null}};
        var row7cells=new[]{new{coordinate="A7",column=1,value="114",rawValue="114",physicalBlank=false,numberFormatId=0,type="inlineStr"}};
        object[] ledger=[new{sourceRow=2,sourceRowOrdinal=0,sourceValues=raw,sourceCells=raw.Select((v,i)=>new{coordinate=$"{(char)('A'+i)}2",column=i+1,value=values[i],rawValue=v,physicalBlank=false,numberFormatId=0,type=i==7&&numeric is not null?null:"inlineStr"}).ToArray(),outputs=rawHeaders.Select((h,i)=>new{outputRow=2,targetHeader=h,sourceCoordinate=$"{(char)('A'+i)}2",value=values[i]}).ToArray(),omittedCells=Array.Empty<object>()},
            new{sourceRow=3,sourceRowOrdinal=1,sourceValues=new[]{""},sourceCells=row3cells,outputs=Array.Empty<object>(),omittedCells=new[]{new{coordinate="A3",reason="after-first-physical-blank-row"}}},
            new{sourceRow=7,sourceRowOrdinal=2,sourceValues=new[]{"114"},sourceCells=row7cells,outputs=Array.Empty<object>(),omittedCells=new[]{new{coordinate="A7",reason="after-first-physical-blank-row"}}}];
        object[] excluded=[new{sourceRow=3,sourceRowOrdinal=1,sourceValues=new[]{""},sourceCells=row3cells,reason="after-first-physical-blank-row"},new{sourceRow=7,sourceRowOrdinal=2,sourceValues=new[]{"114"},sourceCells=row7cells,reason="after-first-physical-blank-row"}];
        var manifest=Path.Combine(dir,"manifest.json");File.WriteAllText(manifest,JsonSerializer.Serialize(new{schema="ipweb.school.normalized-sheet.v1",normalizationMode="physicalProjection",sourcePath=original,sourceSha256=Hash(original),sourceSheet="data",outputPath=mode=="path"?original:copy,outputSha256=Hash(copy),outputSheet="data",configPath=config,configSha256=Hash(config),configId=mapping.id,configMapping=mapping,headers=fixedHeaders,dataRowCount=1,sourceRowCount=3,sourceRowLedger=ledger,excludedRows=excluded,sourcePhysicalRowNumbers=new[]{1,2,3,7},sourceLastRowNumber=7}));
        if(mode=="hash")File.AppendAllText(copy,"bad");if(mode=="symlink"){File.Delete(copy);File.CreateSymbolicLink(copy,original);}
        return new(copy, null, true, "json", manifest, ReportPersistenceTarget.Json, Path.Combine(dir, "out.json"));
    }
    [Fact]
    public void Read_rejects_unresolved_school_instead_of_writing_empty_key()
    {
        var q = Workbook(); var u = Substitute.For<IUniversityQueryService>(); u.GetUniversityKey("0001").Returns((UniversityKeyDto?)null);
        var error = Assert.Throws<AccountingImportException>(() => new GraduateCreditStructureReadSourceStage(u, Substitute.For<ISchoolFeesSystemQueryService>(), () => DateTime.Now, new(q)).Execute(q));
        var issue = Assert.Single(error.Issues);
        Assert.Equal("UniversityLookupNotFound", issue.Code);
        Assert.NotNull(issue.SourceRowNumber);
    }
    [Fact]
    public void Read_preserves_LastRowNum_budget_and_reference_values()
    { var q = Workbook(); var u = KnownUniversities.Create(); u.GetUniversityKey("0001").Returns(new UniversityKeyDto("K", "N")); var s = Substitute.For<ISchoolFeesSystemQueryService>(); s.ByCode("RB1").Returns(new SchoolFeesSystemDto(" CODE ")); var r = new GraduateCreditStructureReadSourceStage(u, s, () => new(2026, 10, 5, 12, 0, 0), new(q)).Execute(q); var row = Assert.Single(r.Rows); Assert.Equal(6, r.AreaAllocationCount); Assert.Equal("K", row.UniversityKey); Assert.Equal("CODE", row.SystemKeys[7]); Assert.Equal(Audit, row.AuditDates[17]); Assert.Equal(0, row.AreaOrdinal); }
    [Theory]
    [InlineData("hash")]
    [InlineData("formula")]
    [InlineData("merge")]
    [InlineData("format")]
    [InlineData("path")]
    [InlineData("symlink")]
    public void Invalid_source_fails_closed(string mode)
    { var q = Workbook(mode); Assert.Throws<AccountingImportException>(() => new GraduateCreditStructureReadSourceStage(KnownUniversities.Create(), Substitute.For<ISchoolFeesSystemQueryService>(), () => DateTime.Now, new(q)).Execute(q)); }
    [Theory]
    [InlineData("154.19999999999999", "154.2")]
    [InlineData("-154.19999999999999", "-154.2")]
    [InlineData("0.10000000000000001", "0.1")]
    public void Read_preserves_Python_materialized_display_text(string raw, string expected)
    {
        var q = Workbook(numeric: raw, display: expected);
        var source = new GraduateCreditStructureReadSourceStage(KnownUniversities.Create(), Substitute.For<ISchoolFeesSystemQueryService>(), () => DateTime.Now, new(q)).Execute(q);
        Assert.Equal(expected, Assert.Single(source.Rows).Cells.Single(c => c.Column == 17).Value);
    }
    [Theory]
    [InlineData("123.45678901234567")]
    [InlineData("1.125")]
    [InlineData("-0.001")]
    [InlineData("100000000")]
    [InlineData("-100000000")]
    public void Read_rejects_numeric_cells_in_fixed_text_format(string raw)
    {
        var q = Workbook(mode: "numeric-output", numeric: raw);
        var exception = Assert.Throws<AccountingImportException>(() => new GraduateCreditStructureReadSourceStage(KnownUniversities.Create(), Substitute.For<ISchoolFeesSystemQueryService>(), () => DateTime.Now, new(q)).Execute(q));
        Assert.Contains(exception.Issues, issue => issue.Code == "InvalidNormalizedInput");
    }
    [Fact]
    public void Lookup_failure_is_structured()
    { var q = Workbook(); var u = KnownUniversities.Create(); u.GetUniversityKey("0001").Returns(_ => throw new InvalidOperationException("unavailable")); Assert.Throws<AccountingImportException>(() => new GraduateCreditStructureReadSourceStage(u, Substitute.For<ISchoolFeesSystemQueryService>(), () => DateTime.Now, new(q)).Execute(q)); }
    [Fact]
    public void Json_emits_area_plan_without_DB_effect()
    { Directory.CreateDirectory(dir); var q = Context().Request with { OutputPath = Path.Combine(dir, "out.json") }; var r = new JsonGraduateCreditStructurePersistence().Commit(new(true, "source", 7, [PlanRow(3)]), q); Assert.True(File.Exists(q.OutputPath)); Assert.Equal(1, r.PreparedRowCount); Assert.False(r.HasDatabaseSideEffects); }
    [Fact]
    public void Json_preserves_existing_file()
    { Directory.CreateDirectory(dir); var path = Path.Combine(dir, "keep.json"); File.WriteAllText(path, "keep"); Assert.Throws<AccountingImportException>(() => new JsonGraduateCreditStructurePersistence().Commit(new(true, "source", 7, [PlanRow()]), Context().Request with { OutputPath = path })); Assert.Equal("keep", File.ReadAllText(path)); }
    [Fact]
    public void Sql_preview_refuses_before_context()
    { var f = Substitute.For<IAccountingDbContextFactory>(); Assert.Throws<AccountingImportException>(() => new SqlGraduateCreditStructurePersistence(f, Substitute.For<ISysSequenceService>()).Commit(new(true, "source", 7, []), Context().Request)); f.DidNotReceive().Create(); }
    [Fact]
    public void Command_unknown_option_refused() => Assert.Equal(64, IPWeb.ReportImport.Cli.CommandLine.GraduateCreditStructureCommand.Run(["graduate-credit-structure", "import", "--bad"], new StringWriter(), new StringWriter()));
    private static (IAccountingDbContextFactory Factory, IAccountingDbContext Context, ISysSequenceService Sequence) SqlFixture(string mismatch = "")
    {
        var metadata = new System.Data.DataTable();
        metadata.Columns.Add("Name", typeof(string)); metadata.Columns.Add("Type", typeof(string)); metadata.Columns.Add("Length", typeof(short)); metadata.Columns.Add("Precision", typeof(byte)); metadata.Columns.Add("Scale", typeof(byte)); metadata.Columns.Add("Nullable", typeof(bool)); metadata.Columns.Add("Identity", typeof(bool)); metadata.Columns.Add("CodePage", typeof(int));
        string[] names = ["RPT_SEQ", "CREDIT_STRUCTURE_KEY", "CREDIT_STRUCTURE_SERIAL_KEY", "RPT_MST_KEY", "DATA_SOURCE", "UNIVERSITY_KEY", "COLLAGE_NAME", "ISCED_ID", "DEPARTMENT_ID", "DEPARTMENT_NAME", "SYSTEM_ID", "CLASS", "SUBJECT_TYPE", "CREDITS", "HAVE_DATA", "ACTIVE", "TRX_DATE", "TRX_USER_KEY", "TRX_USER_SERIAL_KEY", "AREA_ID"];
        int[] sizes = [4,24,4,24,24,24,100,24,24,200,24,40,40,9,2,2,38,24,4,24];
        for (var i = 0; i < names.Length; i++)
        {
            var integer = i is 0 or 2 or 18; var numeric = i == 13;
            metadata.Rows.Add(names[i], integer ? "int" : numeric ? "numeric" : "nvarchar", (short)sizes[i], (byte)(integer || numeric ? 10 : 0), (byte)(numeric ? 2 : 0), i is 6 or 7, i == 0, 0);
        }
        if (mismatch == "rptmstkey") metadata.Rows[3]["Name"] = "YEAR";
        if (mismatch == "identity") metadata.Rows[0]["Identity"] = false;
        if (mismatch == "scale") metadata.Rows[13]["Scale"] = (byte)3;
        if (mismatch == "nullable") metadata.Rows[8]["Nullable"] = true;
        var connection = Substitute.For<System.Data.IDbConnection>(); connection.State.Returns(System.Data.ConnectionState.Open);
        var cmd = Substitute.For<System.Data.IDbCommand>(); connection.CreateCommand().Returns(cmd); cmd.CreateParameter().Returns(_ => new Microsoft.Data.SqlClient.SqlParameter()); cmd.Parameters.Returns(Substitute.For<System.Data.IDataParameterCollection>()); cmd.ExecuteReader(Arg.Any<System.Data.CommandBehavior>()).Returns(_ => metadata.CreateDataReader()); cmd.ExecuteScalar().Returns(100);
        var context = Substitute.For<IAccountingDbContext>(); context.Connection.Returns(connection); var factory = Substitute.For<IAccountingDbContextFactory>(); factory.Create().Returns(context);
        return (factory, context, Substitute.For<ISysSequenceService>());
    }
    [Theory]
    [InlineData("rptmstkey")]
    [InlineData("identity")]
    [InlineData("scale")]
    [InlineData("nullable")]
    public void Sql_schema_contract_guard_precedes_sequence(string mismatch)
    {
        var f = SqlFixture(mismatch);
        var ex = Assert.Throws<AccountingImportException>(() => new SqlGraduateCreditStructurePersistence(f.Factory, f.Sequence).Commit(new(false, "source", 7, [PlanRow()]), Context().Request with { DryRun = false, Target = ReportPersistenceTarget.Mssql }));
        Assert.Contains(ex.Issues, x => x.Code == "TargetSchemaMismatch");
        Assert.Empty(f.Sequence.ReceivedCalls());
    }
    [Fact]
    public void Sql_two_allocations_preserve_area_membership_and_filtered_gaps()
    {
        var f = SqlFixture();
        f.Sequence.GetsysKey(f.Context, "SEQ_RPT", 7).Returns(Enumerable.Range(101, 7).Select(x => x.ToString("X12")).ToArray());
        f.Sequence.GetsysKey(f.Context, "SEQ_RPT", 3).Returns(Enumerable.Range(108, 3).Select(x => x.ToString("X12")).ToArray());
        var values = new List<(string Area, string Key)>();
        f.Context.When(c => c.BulkInsert(Arg.Any<System.Data.DataTable>())).Do(c => { foreach (System.Data.DataRow row in c.Arg<System.Data.DataTable>().Rows) values.Add(((string)row["AREA_ID"], (string)row["CREDIT_STRUCTURE_KEY"])); });
        var result = new SqlGraduateCreditStructurePersistence(f.Factory, f.Sequence).Commit(new(false, "source", 7, [PlanRow(1), PlanRow(1), PlanRow(4)]), Context().Request with { DryRun = false, Target = ReportPersistenceTarget.Mssql });
        Assert.Equal(3, result.CommittedRowCount);
        Assert.Equal(new[] { ("000000000066", "00000000006C"), ("000000000066", "00000000006D"), ("000000000069", "00000000006E") }, values);
        Assert.Equal(new[] { 7, 3 }, f.Sequence.ReceivedCalls().Select(x => (int)x.GetArguments()[2]!));
    }

    public void Dispose() { if (Directory.Exists(dir)) Directory.Delete(dir, true); }
}
