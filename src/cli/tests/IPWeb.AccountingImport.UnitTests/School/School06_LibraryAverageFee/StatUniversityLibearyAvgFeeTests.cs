using System.Data;
using System.Security.Cryptography;
using System.Text.Json;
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
public sealed class StatUniversityLibearyAvgFeeTests : IDisposable
{
    private readonly string dir = Path.Combine(Path.GetTempPath(), "school6-" + Guid.NewGuid().ToString("N"));
    private const string Audit = "2026/10/05 12:00:00";
    private static readonly string[] Headers = ["學年度", "設立別", "學校類別", "學校代碼", "學校名稱", "110學年度購買圖書經費", "110學年度學生數", "110學年度每生平均圖書經費", "111學年度購買圖書經費", "111學年度學生數", "111學年度每生平均圖書經費", "112學年度購買圖書經費", "112學年度學生數", "112學年度每生平均圖書經費", "近3學年度圖書經費之平均"];
    private static readonly string[] Fields = ["學年度", "學校代碼", "CURRENT_BOOK_FEE", "CURRENT_STUDENT_COUNT", "CURRENT_STUDENT_AVG_FEE", "NEARLY_1_BOOK_FEE", "NEARLY_1_STUDENT_COUNT", "NEARLY_1_STUDENT_AVG_FEE", "NEARLY_2_BOOK_FEE", "NEARLY_2_STUDENT_COUNT", "NEARLY_2_STUDENT_AVG_FEE", "NEARLY_3_BOOK_FEE"];
    private static readonly string[] NumericNames = ["CurrentBookFee", "CurrentStudentCount", "CurrentStudentAvgFee", "Nearly1BookFee", "Nearly1StudentCount", "Nearly1StudentAvgFee", "Nearly2BookFee", "Nearly2StudentCount", "Nearly2StudentAvgFee", "Nearly3BookFee"];
    private static AccountingSeedPipelineContext Context() => new(new("stub", null, true, "json", null, ReportPersistenceTarget.Json, "new.json"));
    private static StatUniversityLibearyAvgFeeSource Source(string year = "114", string path = "高教.xlsx") => new(path, Fields.Select((v, i) => (v, i)).ToDictionary(x => x.i, x => x.v), [new(2, new[] { year, "1" }.Concat(Enumerable.Repeat("12", 10)).Select((v, i) => new StatUniversityLibearyAvgFeeCell(i, v)).ToArray(), "UK", Audit)]);
    private static StatUniversityLibearyAvgFeeSource Change(int column, string value)
    {
        var s = Source();
        return s with
        {
            Rows = [s.Rows[0] with
            {
                Cells = s.Rows[0].Cells.Select(c => c.Column == column ? c with { Value = value } : c).ToArray()
            }

            ]
        };
    }

    private static StatUniversityLibearyAvgFeeRuled Rules(StatUniversityLibearyAvgFeeSource s) => new StatUniversityLibearyAvgFeeApplyBusinessRulesStage(Context()).Execute(new(s));
    private static decimal Value(StatUniversityLibearyAvgFeeBusinessRow r, string name) => Convert.ToDecimal(r.GetType().GetProperty(name)!.GetValue(r));
    [Theory]
    [InlineData(8, "Nearly2BookFee")]
    [InlineData(9, "Nearly2StudentCount")]
    [InlineData(10, "Nearly2StudentAvgFee")]
    [InlineData(5, "Nearly1BookFee")]
    [InlineData(6, "Nearly1StudentCount")]
    [InlineData(7, "Nearly1StudentAvgFee")]
    [InlineData(2, "CurrentBookFee")]
    [InlineData(3, "CurrentStudentCount")]
    [InlineData(4, "CurrentStudentAvgFee")]
    [InlineData(11, "Nearly3BookFee")]
    public void Fixed_semantic_mapping_all_ten(int column, string field) => Assert.Equal(57m, Value(Assert.Single(Rules(Change(column, "57")).Rows), field));
    [Theory]
    [InlineData(8, "Nearly2BookFee", "12.5", "13")]
    [InlineData(8, "Nearly2BookFee", "-12.5", "-13")]
    [InlineData(8, "Nearly2BookFee", "(1,234.5)", "-1235")]
    [InlineData(8, "Nearly2BookFee", "999999999999999999", "999999999999999999")]
    [InlineData(10, "Nearly2StudentAvgFee", "12.5", "13")]
    [InlineData(10, "Nearly2StudentAvgFee", "-12.5", "-13")]
    [InlineData(10, "Nearly2StudentAvgFee", "(1,234.5)", "-1235")]
    [InlineData(10, "Nearly2StudentAvgFee", "999999999999999999", "999999999999999999")]
    [InlineData(5, "Nearly1BookFee", "12.5", "13")]
    [InlineData(5, "Nearly1BookFee", "-12.5", "-13")]
    [InlineData(5, "Nearly1BookFee", "(1,234.5)", "-1235")]
    [InlineData(5, "Nearly1BookFee", "999999999999999999", "999999999999999999")]
    [InlineData(7, "Nearly1StudentAvgFee", "12.5", "13")]
    [InlineData(7, "Nearly1StudentAvgFee", "-12.5", "-13")]
    [InlineData(7, "Nearly1StudentAvgFee", "(1,234.5)", "-1235")]
    [InlineData(7, "Nearly1StudentAvgFee", "999999999999999999", "999999999999999999")]
    [InlineData(2, "CurrentBookFee", "12.5", "13")]
    [InlineData(2, "CurrentBookFee", "-12.5", "-13")]
    [InlineData(2, "CurrentBookFee", "(1,234.5)", "-1235")]
    [InlineData(2, "CurrentBookFee", "999999999999999999", "999999999999999999")]
    [InlineData(4, "CurrentStudentAvgFee", "12.5", "13")]
    [InlineData(4, "CurrentStudentAvgFee", "-12.5", "-13")]
    [InlineData(4, "CurrentStudentAvgFee", "(1,234.5)", "-1235")]
    [InlineData(4, "CurrentStudentAvgFee", "999999999999999999", "999999999999999999")]
    [InlineData(11, "Nearly3BookFee", "12.5", "13")]
    [InlineData(11, "Nearly3BookFee", "-12.5", "-13")]
    [InlineData(11, "Nearly3BookFee", "(1,234.5)", "-1235")]
    [InlineData(11, "Nearly3BookFee", "999999999999999999", "999999999999999999")]
    public void Decimal_styles_round_and_numeric18_bound(int column, string field, string raw, string expected) => Assert.Equal(decimal.Parse(expected), Value(Assert.Single(Rules(Change(column, raw)).Rows), field));
    [Theory]
    [InlineData(8, "999999999999999999.5")]
    [InlineData(8, "-999999999999999999.5")]
    [InlineData(8, "1e2")]
    [InlineData(8, "12-")]
    [InlineData(8, "")]
    [InlineData(8, "$12")]
    [InlineData(10, "999999999999999999.5")]
    [InlineData(10, "-999999999999999999.5")]
    [InlineData(10, "1e2")]
    [InlineData(10, "12-")]
    [InlineData(10, "")]
    [InlineData(10, "$12")]
    [InlineData(5, "999999999999999999.5")]
    [InlineData(5, "-999999999999999999.5")]
    [InlineData(5, "1e2")]
    [InlineData(5, "12-")]
    [InlineData(5, "")]
    [InlineData(5, "$12")]
    [InlineData(7, "999999999999999999.5")]
    [InlineData(7, "-999999999999999999.5")]
    [InlineData(7, "1e2")]
    [InlineData(7, "12-")]
    [InlineData(7, "")]
    [InlineData(7, "$12")]
    [InlineData(2, "999999999999999999.5")]
    [InlineData(2, "-999999999999999999.5")]
    [InlineData(2, "1e2")]
    [InlineData(2, "12-")]
    [InlineData(2, "")]
    [InlineData(2, "$12")]
    [InlineData(4, "999999999999999999.5")]
    [InlineData(4, "-999999999999999999.5")]
    [InlineData(4, "1e2")]
    [InlineData(4, "12-")]
    [InlineData(4, "")]
    [InlineData(4, "$12")]
    [InlineData(11, "999999999999999999.5")]
    [InlineData(11, "-999999999999999999.5")]
    [InlineData(11, "1e2")]
    [InlineData(11, "12-")]
    [InlineData(11, "")]
    [InlineData(11, "$12")]
    public void Decimal_invalid_or_numeric18_overflow_rejects(int col, string value) => Assert.Throws<AccountingImportException>(() => Rules(Change(col, value)));
    [Theory]
    [InlineData(9, "Nearly2StudentCount", "1.0", 1)]
    [InlineData(9, "Nearly2StudentCount", "(1,234)", -1234)]
    [InlineData(9, "Nearly2StudentCount", "2147483647", 2147483647)]
    [InlineData(6, "Nearly1StudentCount", "1.0", 1)]
    [InlineData(6, "Nearly1StudentCount", "(1,234)", -1234)]
    [InlineData(6, "Nearly1StudentCount", "2147483647", 2147483647)]
    [InlineData(3, "CurrentStudentCount", "1.0", 1)]
    [InlineData(3, "CurrentStudentCount", "(1,234)", -1234)]
    [InlineData(3, "CurrentStudentCount", "2147483647", 2147483647)]
    public void Integer_fixed_styles_fraction_zero(int col, string field, string raw, int expected) => Assert.Equal(expected, Value(Assert.Single(Rules(Change(col, raw)).Rows), field));
    [Theory]
    [InlineData(9, "1.5")]
    [InlineData(9, "2147483648")]
    [InlineData(9, "1e2")]
    [InlineData(9, "")]
    [InlineData(6, "1.5")]
    [InlineData(6, "2147483648")]
    [InlineData(6, "1e2")]
    [InlineData(6, "")]
    [InlineData(3, "1.5")]
    [InlineData(3, "2147483648")]
    [InlineData(3, "1e2")]
    [InlineData(3, "")]
    public void Integer_fraction_overflow_blank_rejects(int col, string raw) => Assert.Throws<AccountingImportException>(() => Rules(Change(col, raw)));
    [Theory]
    [InlineData(8, "Nearly2BookFee")]
    [InlineData(9, "Nearly2StudentCount")]
    [InlineData(10, "Nearly2StudentAvgFee")]
    [InlineData(5, "Nearly1BookFee")]
    [InlineData(6, "Nearly1StudentCount")]
    [InlineData(7, "Nearly1StudentAvgFee")]
    [InlineData(2, "CurrentBookFee")]
    [InlineData(3, "CurrentStudentCount")]
    [InlineData(4, "CurrentStudentAvgFee")]
    [InlineData(11, "Nearly3BookFee")]
    public void Absent_numeric_defaults_zero(int col, string field)
    {
        var s = Source();
        s = s with
        {
            Rows = [s.Rows[0] with
            {
                Cells = s.Rows[0].Cells.Where(c => c.Column != col).ToArray()
            }

            ]
        };
        Assert.Equal(0, Value(Assert.Single(Rules(s).Rows), field));
    }

    [Fact]
    public void Unknown_fixed_header_rejected()
    {
        var s = Source();
        var h = s.Headers.ToDictionary();
        h[2] = "unknown";
        Assert.Throws<AccountingImportException>(() => new StatUniversityLibearyAvgFeeValidateStage(Context()).Execute(s with { Headers = h }));
    }

    [Fact]
    public void Source_averages_not_recomputed()
    {
        var s = Change(11, "987");
        var r = Assert.Single(Rules(s).Rows);
        Assert.Equal(987, r.Nearly3BookFee);
        Assert.Equal(12, r.CurrentStudentAvgFee);
    }

    [Theory]
    [InlineData(2)]
    [InlineData(5)]
    [InlineData(4)]
    public void Semantic_numeric_before_YEAR_rejects(int col)
    {
        var s = Source();
        s = s with
        {
            Rows = [s.Rows[0] with
            {
                Cells = s.Rows[0].Cells.OrderBy(c => c.Column == col ? 0 : 1).ToArray()
            }

            ]
        };
        Assert.Throws<AccountingImportException>(() => Rules(s));
    }

    [Fact]
    public void Missing_YEAR_cell_rejects()
    {
        var s = Source();
        s = s with
        {
            Rows = [s.Rows[0] with
            {
                Cells = s.Rows[0].Cells.Where(c => c.Column != 0).ToArray()
            }

            ]
        };
        Assert.Throws<AccountingImportException>(() => Rules(s));
    }

    [Fact]
    public void Zero_YEAR_outside_profile_rejected() => Assert.Throws<AccountingImportException>(() => Rules(Source(year: "0")));
    [Fact]
    public void Duplicate_rows_and_each_YEAR_retained()
    {
        var s = Source();
        s = s with
        {
            Rows = [s.Rows[0], Source().Rows[0], s.Rows[0]]
        };
        Assert.Equal(new[] { 114, 114, 114 }, Rules(s).Rows.Select(r => r.Year));
    }

    [Theory]
    [InlineData("高教", "HEDB")]
    [InlineData("高教技專", "TVEDB")]
    [InlineData("教育部高教技專統計處", "STAT")]
    [InlineData("教育部", "")]
    public void Source_path_last_match(string path, string expected) => Assert.Equal(expected, Assert.Single(Rules(Source(path: path)).Rows).DataSource);
    [Fact]
    public void Empty_batch_rejected() => Assert.Throws<AccountingImportException>(() => new StatUniversityLibearyAvgFeeValidateStage(Context()).Execute(Source()with { Rows = [] }));
    [Fact]
    public void Duplicate_header_rejected()
    {
        var s = Source();
        var h = s.Headers.ToDictionary();
        h[15] = "學年度";
        Assert.Throws<AccountingImportException>(() => new StatUniversityLibearyAvgFeeValidateStage(Context()).Execute(s with { Headers = h }));
    }

    [Fact]
    public void Missing_base_header_rejected()
    {
        var s = Source();
        var h = s.Headers.ToDictionary();
        h.Remove(0);
        Assert.Throws<AccountingImportException>(() => new StatUniversityLibearyAvgFeeValidateStage(Context()).Execute(s with { Headers = h }));
    }

    [Fact]
    public void Python_omitted_tail_preserves_missing_defaults()
    {
        var s = Source();
        s = s with
        {
            Rows = [s.Rows[0] with
            {
                Cells = [new(0, "114"), new(1, "1")]
            }

            ]
        };
        Assert.Equal(0, Assert.Single(Rules(s).Rows).CurrentBookFee);
    }

    private static StatUniversityLibearyAvgFeePlanRow Plan() => new(0, "", 1, 114, "STAT", "U", 12, 12, 12, 12, 12, 12, 12, 12, 12, 12, "Y", "N", Audit, "Robot", 1);
    [Fact]
    public void Shape_preserves_all_values()
    {
        var r = new StatUniversityLibearyAvgFeeBusinessRow(114, "STAT", "U", 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, Audit);
        var actual = Assert.Single(new StatUniversityLibearyAvgFeeShapeTargetStage(Context()).Execute(new("source", [r])).Rows);
        Assert.Equal(new StatUniversityLibearyAvgFeeTargetRow(114, "STAT", "U", 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, Audit), actual);
    }

    [Fact]
    public void Prepare_defaults_and_order()
    {
        var r = new StatUniversityLibearyAvgFeeTargetRow(114, "STAT", "U", 12, 12, 12, 12, 12, 12, 12, 12, 12, 12, Audit);
        var plan = new StatUniversityLibearyAvgFeePrepareWriteStage(Context()).Execute(new("source", [r, r]));
        Assert.Equal(2, plan.Rows.Count);
        Assert.Equal(Plan(), plan.Rows[0]);
        Assert.Equal(1, plan.Rows[1].RptSeq);
        Assert.True(plan.DryRun);
    }

    [Fact]
    public void Table_exact21_columns_precision_nullability()
    {
        using var t = StatUniversityLibearyAvgFeeDataTable.Create([]);
        Assert.Equal(21, t.Columns.Count);
        Assert.Equal("LIBEARY_AVG_FEE_KEY", t.Columns[1].ColumnName);
        Assert.Equal(typeof(decimal), t.Columns[6].DataType);
        Assert.Equal(typeof(int), t.Columns[7].DataType);
        Assert.All(t.Columns.Cast<DataColumn>(), c => Assert.Equal(c.DataType == typeof(decimal), c.AllowDBNull));
    }

    private static string Column(int zero)
    {var value="";for(var n=zero+1;n>0;n/=26){n--;value=(char)('A'+n%26)+value;}return value;}
    private ImportRequest Workbook(string mode = "valid", string numeric = "12", string school = "1", string? display = null)
    {
        Directory.CreateDirectory(dir);
        string[] fields = Fields;
        string[] flatHeaders = ["原始列號","原始列序",..fields,"存在欄位順序"];
        string[] raw = ["114","公立","大學",school,"校",numeric,..Enumerable.Repeat("12",9)];
        var selected = Enumerable.Range(0,Headers.Length).Where(i=>i==0 || i==3 || i>=5).ToArray();
        var values = raw.ToArray(); values[5]=display??numeric;
        string Target(int i)=>i==0?Fields[0]:i==3?Fields[1]:Fields[new[]{8,9,10,5,6,7,2,3,4,11}[i-5]];
        string[] flat = ["2","0",..fields.Select(h=>values[selected.Single(i=>Target(i)==h)]),JsonSerializer.Serialize(selected.Select(Target))];
        void Write(string path,string[] headers,string[] values,bool normalized)
        {
            using var doc=SpreadsheetDocument.Create(path,DocumentFormat.OpenXml.SpreadsheetDocumentType.Workbook);
            var book=doc.AddWorkbookPart();book.Workbook=new Workbook();var sheet=book.AddNewPart<WorksheetPart>();var data=new SheetData();sheet.Worksheet=new Worksheet(data);
            Cell C(int c,int r,string v)=>new(){CellReference=$"{Column(c)}{r}",DataType=CellValues.InlineString,InlineString=new InlineString(new Text(v))};
            data.Append(new Row(headers.Select((v,i)=>C(i,1,v))){RowIndex=1});
            var cells=values.Select((v,i)=>C(i,2,v)).ToArray();
            if(normalized && mode is "numeric-output" or "format")cells[4]=new Cell{CellReference="E2",CellValue=new CellValue(numeric)};
            if(normalized && mode=="formula")cells[4].CellFormula=new CellFormula("1+1");
            data.Append(new Row(cells){RowIndex=2});
            if(normalized && mode=="merge")sheet.Worksheet.Append(new MergeCells(new MergeCell{Reference="A1:B1"}));
            book.Workbook.Append(new Sheets(new Sheet{Id=book.GetIdOfPart(sheet),SheetId=1,Name="data"}));
        }
        var original=Path.Combine(dir,"統計處.xlsx");var copy=Path.Combine(dir,"normalized.xlsx");Write(original,Headers,raw,false);Write(copy,flatHeaders,flat,true);
        string Hash(string path)=>Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path)));
        var policy=new{columns=selected.Select(i=>new{sourceColumn=i+1,targetHeader=Target(i)}),sourceRowHeader="原始列號",sourceRowOrdinalHeader="原始列序",rowInventoryPolicy="physical-rows",presenceHeader="存在欄位順序",formulaPolicy="reject",mergedPolicy="reject",blankRowPolicy="stop-and-report-remainder",blankTailPolicy="stop-when-blank-column-index-exceeds-physical-cell-count",numericFormats=new Dictionary<string,string>{{"0","finite-int32-integer"}}};
        var mapping=new{id="school-stat-university-libeary-avg-fee-stat-114",sheetName="data",sourceHeaders=new[]{Headers},headers=flatHeaders,physicalProjection=policy};
        var config=Path.Combine(dir,"config.json");File.WriteAllText(config,JsonSerializer.Serialize(new{schema="ipweb.school.normalization-config.v1",mappings=new[]{mapping}}));
        var ledger=new{sourceRow=2,sourceRowOrdinal=0,sourceValues=raw,sourceCells=Headers.Select((h,i)=>new{coordinate=$"{Column(i)}2",column=i+1,rawValue=raw[i],value=values[i],physicalBlank=false,numberFormatId=0,type="inlineStr"}).ToArray(),outputs=selected.Select(i=>new{outputRow=2,targetHeader=Target(i),sourceCoordinate=$"{Column(i)}2",value=values[i]}).ToArray(),omittedCells=new[]{new{coordinate="B2",reason="not-selected-column"},new{coordinate="C2",reason="not-selected-column"},new{coordinate="E2",reason="not-selected-column"}}};
        var manifest=Path.Combine(dir,"manifest.json");File.WriteAllText(manifest,JsonSerializer.Serialize(new{schema="ipweb.school.normalized-sheet.v1",normalizationMode="physicalProjection",sourcePath=original,sourceSha256=Hash(original),sourceSheet="data",configPath=config,configSha256=Hash(config),configId=mapping.id,configMapping=mapping,outputPath=mode=="path"?original:copy,outputSha256=Hash(copy),outputSheet="data",headers=flatHeaders,dataRowCount=1,sourceRowCount=1,sourceLastRowNumber=2,sourcePhysicalRowNumbers=new[]{1,2},sourceRowLedger=new[]{ledger},excludedRows=Array.Empty<object>()}));
        if(mode=="hash")File.AppendAllText(copy,"bad");
        if(mode=="symlink"){File.Delete(copy);File.CreateSymbolicLink(copy,original);}
        return new(copy,null,true,"json",manifest,ReportPersistenceTarget.Json,Path.Combine(dir,"out.json"));
    }

    private StatUniversityLibearyAvgFeeReadSourceStage Reader(ImportRequest q, IStatUniversityLibearyQueryService? u = null, Func<DateTime>? clock = null) => new(u ?? Substitute.For<IStatUniversityLibearyQueryService>(), clock ?? (() => new(2026, 10, 5, 12, 0, 0)), new(q));
    [Theory]
    [InlineData(" 1 ", "0001")]
    [InlineData("0012", "0012")]
    [InlineData("12345", "12345")]
    public void Read_PadLeft_lookup_no_truncation(string id, string expected)
    {
        var q = Workbook(school: id);
        var u = Substitute.For<IStatUniversityLibearyQueryService>();
        u.GetUniversityKey(expected).Returns("K");
        var r = Assert.Single(Reader(q, u).Execute(q).Rows);
        Assert.Equal("K", r.UniversityKey);
        u.Received(1).GetUniversityKey(expected);
    }

    [Fact]
    public void Bound_fixed_sheet_with_preprocessed_rows()
    {
        var q = Workbook();
        var s = Reader(q).Execute(q);
        Assert.Single(s.Rows);
        Assert.Equal("學年度", s.Headers[0]);
        Assert.Equal(2, s.Rows[0].RowNumber);
    }

    [Fact]
    public void Per_item_clock_capture()
    {
        var q = Workbook();
        int ticks = 0;
        var r = Assert.Single(Reader(q, clock: () => new DateTime(2026, 10, 5, 12, 0, 0).AddSeconds(ticks++)).Execute(q).Rows);
        Assert.Equal(1, ticks);
        Assert.Equal(Audit, r.AuditDate);
    }

    [Fact]
    public void Named_sheet_rejected()
    {
        var q = Workbook()with
        {
            SheetName = "ignored"
        };
        Assert.Throws<AccountingImportException>(() => Reader(q).Execute(q));
    }

    [Theory]
    [InlineData("hash")]
    [InlineData("formula")]
    [InlineData("merge")]
    [InlineData("format")]
    [InlineData("path")]
    [InlineData("symlink")]
    public void Invalid_source_rejected(string mode)
    {
        var q = Workbook(mode);
        Assert.Throws<AccountingImportException>(() => Reader(q).Execute(q));
    }

    [Theory]
    [InlineData("12.000", "12")]
    [InlineData("2147483647", "2147483647")]
    [InlineData("-2147483648", "-2147483648")]
    public void Read_Python_Int32_display_text(string raw, string expected)
    {
        var q = Workbook(numeric: raw, display: expected);
        Assert.Equal(expected, Assert.Single(Reader(q).Execute(q).Rows).Cells.Single(c => c.Column == 8).Value);
    }

    [Theory]
    [InlineData("12.1")]
    [InlineData("2147483648")]
    [InlineData("-2147483649")]
    public void Numeric_cells_in_fixed_text_rejected(string raw)
    {
        var q = Workbook(mode: "numeric-output", numeric: raw);
        Assert.Throws<AccountingImportException>(() => Reader(q).Execute(q));
    }

    [Fact]
    public void Json_creates_data_without_database_effect()
    {
        Directory.CreateDirectory(dir);
        var q = Context().Request with
        {
            OutputPath = Path.Combine(dir, "out.json")
        };
        var r = new JsonStatUniversityLibearyAvgFeePersistence().Commit(new(true, "source", [Plan()]), q);
        Assert.True(File.Exists(q.OutputPath));
        Assert.Equal(1, r.PreparedRowCount);
        Assert.False(r.HasDatabaseSideEffects);
    }

    [Fact]
    public void Json_no_overwrite()
    {
        Directory.CreateDirectory(dir);
        var path = Path.Combine(dir, "keep.json");
        File.WriteAllText(path, "keep");
        Assert.Throws<AccountingImportException>(() => new JsonStatUniversityLibearyAvgFeePersistence().Commit(new(true, "source", [Plan()]), Context().Request with { OutputPath = path }));
        Assert.Equal("keep", File.ReadAllText(path));
    }

    [Fact]
    public void Sql_preview_rejected_before_connection()
    {
        var f = Substitute.For<IAccountingDbContextFactory>();
        Assert.Throws<AccountingImportException>(() => new SqlStatUniversityLibearyAvgFeePersistence(f, Substitute.For<ISysSequenceService>()).Commit(new(true, "source", [Plan()]), Context().Request));
        f.DidNotReceive().Create();
    }

    [Fact]
    public void Command_unknown_rejects() => Assert.Equal(64, IPWeb.AccountingImport.Cli.CommandLine.StatUniversityLibearyAvgFeeCommand.Run(["stat-university-libeary-avg-fee", "import", "--bad"], new StringWriter(), new StringWriter()));
    private static (IAccountingDbContextFactory Factory, IAccountingDbContext Context, ISysSequenceService Sequence) SqlFixture(string mismatch = "")
    {
        var metadata = new DataTable();
        foreach (var c in new[]
        {
            ("Name", typeof(string)),
            ("Type", typeof(string)),
            ("Length", typeof(short)),
            ("Precision", typeof(byte)),
            ("Scale", typeof(byte)),
            ("Nullable", typeof(bool)),
            ("Identity", typeof(bool)),
            ("CodePage", typeof(int)),
            ("PrimaryKeyOrdinal", typeof(int))
        }

        )
            metadata.Columns.Add(c.Item1, c.Item2);
        string[] names = ["RPT_SEQ", "LIBEARY_AVG_FEE_KEY", "LIBEARY_AVG_FEE_SERIAL_KEY", "YEAR", "DATA_SOURCE", "UNIVERSITY_KEY", "CURRENT_BOOK_FEE", "CURRENT_STUDENT_COUNT", "CURRENT_STUDENT_AVG_FEE", "NEARLY_1_BOOK_FEE", "NEARLY_1_STUDENT_COUNT", "NEARLY_1_STUDENT_AVG_FEE", "NEARLY_2_BOOK_FEE", "NEARLY_2_STUDENT_COUNT", "NEARLY_2_STUDENT_AVG_FEE", "NEARLY_3_BOOK_FEE", "HAVE_DATA", "ACTIVE", "TRX_DATE", "TRX_USER_KEY", "TRX_USER_SERIAL_KEY"];
        int[] sizes = [4, 12, 4, 4, 12, 12, 9, 4, 9, 9, 4, 9, 9, 4, 9, 9, 1, 1, 19, 12, 4];
        for (var i = 0; i < names.Length; i++)
        {
            var integer = i is 0 or 2 or 3 or 7 or 10 or 13 or 20;
            var dec = i is 6 or 8 or 9 or 11 or 12 or 14 or 15;
            metadata.Rows.Add(names[i], dec ? "numeric" : integer ? "int" : "varchar", (short)sizes[i], (byte)(dec ? 18 : integer ? 10 : 0), (byte)0, dec, i == 0, dec || integer ? 0 : 1252, i == 0 ? 1 : 0);
        }

        if (mismatch == "precision")
            metadata.Rows[6]["Precision"] = (byte)17;
        if (mismatch == "scale")
            metadata.Rows[6]["Scale"] = (byte)1;
        if (mismatch == "identity")
            metadata.Rows[0]["Identity"] = false;
        if (mismatch == "type")
            metadata.Rows[6]["Type"] = "nvarchar";
        if (mismatch == "length")
            metadata.Rows[6]["Length"] = (short)13;
        if (mismatch == "nullable")
            metadata.Rows[6]["Nullable"] = false;
        if (mismatch == "PK")
            metadata.Rows[0]["PrimaryKeyOrdinal"] = 0;
        var connection = Substitute.For<IDbConnection>();
        connection.State.Returns(ConnectionState.Open);
        var cmd = Substitute.For<IDbCommand>();
        connection.CreateCommand().Returns(cmd);
        cmd.CreateParameter().Returns(_ => new Microsoft.Data.SqlClient.SqlParameter());
        cmd.Parameters.Returns(Substitute.For<IDataParameterCollection>());
        cmd.ExecuteReader(Arg.Any<CommandBehavior>()).Returns(_ => metadata.CreateDataReader());
        cmd.ExecuteScalar().Returns(100);
        var context = Substitute.For<IAccountingDbContext>();
        context.Connection.Returns(connection);
        var f = Substitute.For<IAccountingDbContextFactory>();
        f.Create().Returns(context);
        return (f, context, Substitute.For<ISysSequenceService>());
    }

    [Theory]
    [InlineData("precision")]
    [InlineData("scale")]
    [InlineData("identity")]
    [InlineData("type")]
    [InlineData("length")]
    [InlineData("nullable")]
    [InlineData("PK")]
    public void Schema_guard_before_sequence(string mismatch)
    {
        var f = SqlFixture(mismatch);
        var e = Assert.Throws<AccountingImportException>(() => new SqlStatUniversityLibearyAvgFeePersistence(f.Factory, f.Sequence).Commit(new(false, "source", [Plan()]), Context().Request with { DryRun = false, Target = ReportPersistenceTarget.Mssql }));
        Assert.Contains(e.Issues, x => x.Code == "TargetSchemaMismatch");
        Assert.Empty(f.Sequence.ReceivedCalls());
    }

    [Fact]
    public void Sql_atomic_sequence_bulk_same_context_and_key()
    {
        var f = SqlFixture();
        f.Sequence.GetsysKey(f.Context, "SEQ_RPT", 1).Returns(["000000000065"]);
        DataTable? sent = null;
        f.Context.When(x => x.BulkInsert(Arg.Any<DataTable>())).Do(x => sent = x.Arg<DataTable>().Copy());
        var r = new SqlStatUniversityLibearyAvgFeePersistence(f.Factory, f.Sequence).Commit(new(false, "source", [Plan()]), Context().Request with { DryRun = false, Target = ReportPersistenceTarget.Mssql });
        Assert.Equal(1, r.CommittedRowCount);
        Assert.NotNull(sent);
        Assert.Equal("000000000065", sent.Rows[0]["LIBEARY_AVG_FEE_KEY"]);
        Assert.Equal(114, sent.Rows[0]["YEAR"]);
        f.Context.Received(1).Commit();
    }

    [Fact]
    public void Sql_bulk_failure_does_not_commit()
    {
        var f = SqlFixture();
        f.Sequence.GetsysKey(f.Context, "SEQ_RPT", 1).Returns(["000000000065"]);
        f.Context.When(x => x.BulkInsert(Arg.Any<DataTable>())).Do(_ => throw new InvalidOperationException("check"));
        Assert.Throws<InvalidOperationException>(() => new SqlStatUniversityLibearyAvgFeePersistence(f.Factory, f.Sequence).Commit(new(false, "source", [Plan()]), Context().Request with { DryRun = false, Target = ReportPersistenceTarget.Mssql }));
        f.Context.DidNotReceive().Commit();
    }

    [Fact]
    public void Commit_calls_port_and_result_counts()
    {
        var p = Substitute.For<IStatUniversityLibearyAvgFeePersistence>();
        p.Commit(Arg.Any<StatUniversityLibearyAvgFeeWritePlan>(), Arg.Any<ImportRequest>()).Returns(new StatUniversityLibearyAvgFeePersistenceResult("json", 1, 0, "out", false));
        var c = Context();
        c.SetSourceRowCount(1);
        var result = new StatUniversityLibearyAvgFeeCommitStage(p, c).Execute(new(true, "source", [Plan()]));
        Assert.Equal(1, result.Persistence.PreparedRowCount);
        var outcome = new StatUniversityLibearyAvgFeeProjectResultStage(c).Execute(result);
        Assert.True(outcome.Success);
        Assert.Equal(1, outcome.SourceRowCount);
        Assert.Equal(1, outcome.PreparedRowCount);
    }

    [Fact]
    public void Importer_runs_all_seven_stages()
    {
        var q = Workbook();
        var u = Substitute.For<IStatUniversityLibearyQueryService>();
        u.GetUniversityKey("0001").Returns("U");
        var p = Substitute.For<IStatUniversityLibearyAvgFeePersistence>();
        p.Commit(Arg.Any<StatUniversityLibearyAvgFeeWritePlan>(), q).Returns(new StatUniversityLibearyAvgFeePersistenceResult("json", 1, 0, "out", false));
        var result = new StatUniversityLibearyAvgFeeImporter(u, p, () => new(2026, 10, 5)).Import(q);
        Assert.True(result.Success);
        Assert.Equal(1, result.SourceRowCount);
        Assert.Equal(1, result.PreparedRowCount);
        Assert.Equal(7, result.StageTraces.Count);
    }

    public void Dispose()
    {
        if (Directory.Exists(dir))
            Directory.Delete(dir, true);
    }
}
