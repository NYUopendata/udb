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
public sealed class StatUniversityAreaOfLandTests : IDisposable
{
    private readonly string dir = Path.Combine(Path.GetTempPath(), "school7-" + Guid.NewGuid().ToString("N"));
    private const string Audit = "2026/10/05 12:00:00";
    private static readonly string[] Headers = ["學年度", "設立別", "學校類別", "學校代碼", "學校名稱", "縣市別", "校舍總樓地板面積", "校地面積總計", "小計", "校舍基地", "露天運動場地", "其他校地", "無法使用校地"];
    private static readonly string[] Fields = ["學年度", "學校代碼", "縣市別", "校舍總樓地板面積", "校地面積總計", "校舍基地", "露天運動場地", "其他校地", "無法使用校地"];
    private static readonly string[] Mideas = ["A", "E", "F", "G", "H", "I"];
    private static AccountingSeedPipelineContext Context() => new(new("stub", null, true, "json", null, ReportPersistenceTarget.Json, "new.json"));
    private static StatUniversityAreaOfLandSource Source(string count = "12", string path = "高教.xlsx") => new(path, Fields.Select((v, i) => (v, i)).ToDictionary(x => x.i, x => x.v), [new(2, new[] { "114", "1", "臺北市", count, count, count, count, count, count }.Select((v, i) => new StatUniversityAreaOfLandCell(i, v)).ToArray(), "UK", "C01", Enumerable.Range(3, 6).ToDictionary(i => i, i => Audit))]);
    private static StatUniversityAreaOfLandRuled Rules(StatUniversityAreaOfLandSource s) => new StatUniversityAreaOfLandApplyBusinessRulesStage(Context()).Execute(new(s));
    [Theory]
    [InlineData(0, "A")]
    [InlineData(1, "E")]
    [InlineData(2, "F")]
    [InlineData(3, "G")]
    [InlineData(4, "H")]
    [InlineData(5, "I")]
    public void Every_item_mapping(int index, string expected)
    {
        var r = Assert.Single(Rules(Source()).Rows);
        Assert.Equal(expected, r.Items[index].ArchitectureType);
        Assert.Equal(12, r.Items[index].Area);
    }

    [Fact]
    public void Physical_item_order_not_dictionary_order()
    {
        var s = Source();
        s = s with
        {
            Rows = [s.Rows[0] with
            {
                Cells = s.Rows[0].Cells.Reverse().ToArray()
            }

            ]
        };
        Assert.Equal(Mideas.Reverse(), Assert.Single(Rules(s).Rows).Items.Select(i => i.ArchitectureType));
    }

    [Fact]
    public void Duplicate_school_rows_and_each_year_retained()
    {
        var s = Source();
        var r = s.Rows[0];
        s = s with
        {
            Rows = [r, r with
            {
                Cells = r.Cells.Select(c => c.Column == 0 ? c with { Value = "113" } : c).ToArray()
            }, r]
        };
        Assert.Equal(new[] { 114, 113, 114 }, Rules(s).Rows.Select(r => r.Year));
    }

    [Theory]
    [InlineData("高教", "HEDB")]
    [InlineData("高教技專", "TVEDB")]
    [InlineData("教育部高教技專統計處", "STAT")]
    [InlineData("教育部", "")]
    public void Source_path_last_match(string path, string expected) => Assert.Equal(expected, Assert.Single(Rules(Source(path: path)).Rows).DataSource);
    [Theory]
    [InlineData("-99999999", -99999999)]
    [InlineData("(1,234.0)", -1234)]
    [InlineData("1,000.00", 1000)]
    [InlineData("99999999", 99999999)]
    [InlineData(" +12 ", 12)]
    public void Int32_bounds(string value, int expected) => Assert.All(Assert.Single(Rules(Source(count: value)).Rows).Items, i => Assert.Equal(expected, i.Area));
    [Theory]
    [InlineData("")]
    [InlineData("1.5")]
    [InlineData("100000000")]
    [InlineData("-100000000")]
    [InlineData("2147483648")]
    [InlineData("1e2")]
    public void Invalid_count_rejects(string value) => Assert.Throws<AccountingImportException>(() => Rules(Source(count: value)));
    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(8)]
    public void Missing_required_cell_fails_before_sequence(int column)
    {
        var s = Source();
        s = s with
        {
            Rows = [s.Rows[0] with
            {
                Cells = s.Rows[0].Cells.Where(c => c.Column != column).ToArray()
            }

            ]
        };
        Assert.Throws<AccountingImportException>(() => new StatUniversityAreaOfLandValidateStage(Context()).Execute(s));
    }

    [Fact]
    public void Heterogeneous_item_counts_rejected()
    {
        var s = Source();
        s = s with
        {
            Rows = [s.Rows[0], s.Rows[0] with
            {
                Cells = s.Rows[0].Cells.Take(8).ToArray()
            }

            ]
        };
        Assert.Throws<AccountingImportException>(() => new StatUniversityAreaOfLandValidateStage(Context()).Execute(s));
    }

    [Fact]
    public void Empty_batch_rejected() => Assert.Throws<AccountingImportException>(() => new StatUniversityAreaOfLandValidateStage(Context()).Execute(Source()with { Rows = [] }));
    [Fact]
    public void Duplicate_header_rejected()
    {
        var s = Source();
        var h = s.Headers.ToDictionary();
        h[13] = "學年度";
        Assert.Throws<AccountingImportException>(() => new StatUniversityAreaOfLandValidateStage(Context()).Execute(s with { Headers = h }));
    }

    [Fact]
    public void Missing_header_rejected()
    {
        var s = Source();
        var h = s.Headers.ToDictionary();
        h.Remove(3);
        Assert.Throws<AccountingImportException>(() => new StatUniversityAreaOfLandValidateStage(Context()).Execute(s with { Headers = h }));
    }

    [Fact]
    public void Python_omitted_tail_still_requires_complete_profile()
    {
        var s = Source();
        s = s with
        {
            Rows = [s.Rows[0] with
            {
                Cells = [new(0, "114"), new(1, "1"), new(2, "臺北市"), new(3, "12")]
            }

            ]
        };
        Assert.Throws<AccountingImportException>(() => new StatUniversityAreaOfLandValidateStage(Context()).Execute(s));
    }

    [Fact]
    public void Shape_flattens_school_item_order()
    {
        var r = new StatUniversityAreaOfLandBusinessRow(114, "STAT", "U", "C01", [new("A", -2, Audit), new("I", 12, Audit)]);
        var shaped = new StatUniversityAreaOfLandShapeTargetStage(Context()).Execute(new("source", [r, r]));
        Assert.Equal(4, shaped.Rows.Count);
        Assert.Equal(new StatUniversityAreaOfLandTargetRow(114, "STAT", "U", "C01", "I", 12, Audit), shaped.Rows[3]);
    }

    private static StatUniversityAreaOfLandPlanRow Plan() => new(0, "", 1, 114, "STAT", "U", "C01", "A", 12, "Y", "N", Audit, "Robot", 1);
    [Fact]
    public void Prepare_defaults_and_order()
    {
        var r = new StatUniversityAreaOfLandTargetRow(114, "STAT", "U", "C01", "A", 12, Audit);
        var plan = new StatUniversityAreaOfLandPrepareWriteStage(Context()).Execute(new("source", [r, r]));
        Assert.Equal(2, plan.Rows.Count);
        Assert.Equal(Plan(), plan.Rows[0]);
        Assert.Equal(1, plan.Rows[1].RptSeq);
        Assert.True(plan.DryRun);
    }

    [Fact]
    public void Table_exact_14_columns_types_nullability()
    {
        using var t = StatUniversityAreaOfLandDataTable.Create([]);
        Assert.Equal(14, t.Columns.Count);
        Assert.Equal("LAND_KEY", t.Columns[1].ColumnName);
        Assert.Equal(typeof(int), t.Columns[3].DataType);
        Assert.Equal(100, t.Columns[7].MaxLength);
        Assert.All(t.Columns.Cast<DataColumn>(), c => Assert.Equal(c.ColumnName is "AREA", c.AllowDBNull));
    }

    private static string Column(int zero)
    {var value="";for(var n=zero+1;n>0;n/=26){n--;value=(char)('A'+n%26)+value;}return value;}
    private ImportRequest Workbook(string mode = "valid", string numeric = "12", string school = "1", string? display = null, string county = "臺北市")
    {
        Directory.CreateDirectory(dir);
        string[] fields = Fields;
        string[] flatHeaders = ["原始列號","原始列序",..fields,"存在欄位順序"];
        string[] raw = ["114","公立","大學",school,"校",county,numeric,"12","ignored","12","12","12","12"];
        var selected = Enumerable.Range(0,Headers.Length).Where(i=>i==0 || i==3 || i>=5 && i!=8).ToArray();
        var values = raw.ToArray(); values[6]=display??numeric;
        string[] flat = ["2","0",..selected.Select(i=>values[i]),JsonSerializer.Serialize(fields)];
        void Write(string path,string[] headers,string[] values,bool normalized)
        {
            using var doc=SpreadsheetDocument.Create(path,DocumentFormat.OpenXml.SpreadsheetDocumentType.Workbook);
            var book=doc.AddWorkbookPart();book.Workbook=new Workbook();var sheet=book.AddNewPart<WorksheetPart>();var data=new SheetData();sheet.Worksheet=new Worksheet(data);
            Cell C(int c,int r,string v)=>new(){CellReference=$"{Column(c)}{r}",DataType=CellValues.InlineString,InlineString=new InlineString(new Text(v))};
            data.Append(new Row(headers.Select((v,i)=>C(i,1,v))){RowIndex=1});
            var cells=values.Select((v,i)=>C(i,2,v)).ToArray();
            if(normalized && mode is "numeric-output" or "format")cells[5]=new Cell{CellReference="F2",CellValue=new CellValue(numeric)};
            if(normalized && mode=="formula")cells[5].CellFormula=new CellFormula("1+1");
            data.Append(new Row(cells){RowIndex=2});
            if(normalized && mode=="merge")sheet.Worksheet.Append(new MergeCells(new MergeCell{Reference="A1:B1"}));
            book.Workbook.Append(new Sheets(new Sheet{Id=book.GetIdOfPart(sheet),SheetId=1,Name="data"}));
        }
        var original=Path.Combine(dir,"統計處.xlsx");var copy=Path.Combine(dir,"normalized.xlsx");Write(original,Headers,raw,false);Write(copy,flatHeaders,flat,true);
        string Hash(string path)=>Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path)));
        var policy=new{columns=selected.Select(i=>new{sourceColumn=i+1,targetHeader=Headers[i]}),sourceRowHeader="原始列號",sourceRowOrdinalHeader="原始列序",rowInventoryPolicy="physical-rows",presenceHeader="存在欄位順序",formulaPolicy="reject",mergedPolicy="reject",blankRowPolicy="stop-and-report-remainder",blankTailPolicy="stop-when-blank-column-index-exceeds-physical-cell-count",numericFormats=new Dictionary<string,string>{{"0","finite-int32-integer"}}};
        var mapping=new{id="school-stat-university-area-of-land-stat-114",sheetName="data",sourceHeaders=new[]{Headers},headers=flatHeaders,physicalProjection=policy};
        var config=Path.Combine(dir,"config.json");File.WriteAllText(config,JsonSerializer.Serialize(new{schema="ipweb.school.normalization-config.v1",mappings=new[]{mapping}}));
        var ledger=new{sourceRow=2,sourceRowOrdinal=0,sourceValues=raw,sourceCells=Headers.Select((h,i)=>new{coordinate=$"{Column(i)}2",column=i+1,rawValue=raw[i],value=values[i],physicalBlank=false,numberFormatId=0,type="inlineStr"}).ToArray(),outputs=selected.Select(i=>new{outputRow=2,targetHeader=Headers[i],sourceCoordinate=$"{Column(i)}2",value=values[i]}).ToArray(),omittedCells=new[]{new{coordinate="B2",reason="not-selected-column"},new{coordinate="C2",reason="not-selected-column"},new{coordinate="E2",reason="not-selected-column"},new{coordinate="I2",reason="not-selected-column"}}};
        var manifest=Path.Combine(dir,"manifest.json");File.WriteAllText(manifest,JsonSerializer.Serialize(new{schema="ipweb.school.normalized-sheet.v1",normalizationMode="physicalProjection",sourcePath=original,sourceSha256=Hash(original),sourceSheet="data",configPath=config,configSha256=Hash(config),configId=mapping.id,configMapping=mapping,outputPath=mode=="path"?original:copy,outputSha256=Hash(copy),outputSheet="data",headers=flatHeaders,dataRowCount=1,sourceRowCount=1,sourceLastRowNumber=2,sourcePhysicalRowNumbers=new[]{1,2},sourceRowLedger=new[]{ledger},excludedRows=Array.Empty<object>()}));
        if(mode=="hash")File.AppendAllText(copy,"bad");
        if(mode=="symlink"){File.Delete(copy);File.CreateSymbolicLink(copy,original);}
        return new(copy,null,true,"json",manifest,ReportPersistenceTarget.Json,Path.Combine(dir,"out.json"));
    }

    private StatUniversityAreaOfLandReadSourceStage Reader(ImportRequest q, IStatUniversityLibearyQueryService? u = null, Func<DateTime>? clock = null, IStatAccommodationStatusReferenceQueryService? counties = null) => new(u ?? Substitute.For<IStatUniversityLibearyQueryService>(), counties ?? Substitute.For<IStatAccommodationStatusReferenceQueryService>(), clock ?? (() => new(2026, 10, 5, 12, 0, 0)), new(q));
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
    public void Bound_normalized_fixed_sheet()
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
        Assert.Equal(6, ticks);
        Assert.Equal("2026/10/05 12:00:05", r.AuditDates[8]);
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
        Assert.Equal(expected, Assert.Single(Reader(q).Execute(q).Rows).Cells.Single(c => c.Column == 3).Value);
    }

    [Theory]
    [InlineData("12.1")]
    [InlineData("2147483648")]
    [InlineData("-2147483649")]
    public void Read_rejects_numeric_cells_in_fixed_text(string raw)
    {
        var q = Workbook(mode:"numeric-output",numeric:raw);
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
        var r = new JsonStatUniversityAreaOfLandPersistence().Commit(new(true, "source", [Plan()]), q);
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
        Assert.Throws<AccountingImportException>(() => new JsonStatUniversityAreaOfLandPersistence().Commit(new(true, "source", [Plan()]), Context().Request with { OutputPath = path }));
        Assert.Equal("keep", File.ReadAllText(path));
    }

    [Fact]
    public void Sql_preview_rejected_before_connection()
    {
        var f = Substitute.For<IAccountingDbContextFactory>();
        Assert.Throws<AccountingImportException>(() => new SqlStatUniversityAreaOfLandPersistence(f, Substitute.For<ISysSequenceService>()).Commit(new(true, "source", [Plan()]), Context().Request));
        f.DidNotReceive().Create();
    }

    [Fact]
    public void Command_unknown_rejects() => Assert.Equal(64, IPWeb.AccountingImport.Cli.CommandLine.StatUniversityAreaOfLandCommand.Run(["stat-university-area-of-land", "import", "--bad"], new StringWriter(), new StringWriter()));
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
        string[] names = ["RPT_SEQ", "LAND_KEY", "LAND_SERIAL_KEY", "YEAR", "DATA_SOURCE", "UNIVERSITY_KEY", "COUNTY_ID", "ARCHITECTRUE_TYPE", "AREA", "HAVE_DATA", "ACTIVE", "TRX_DATE", "TRX_USER_KEY", "TRX_USER_SERIAL_KEY"];
        int[] sizes = [4, 12, 4, 4, 12, 12, 12, 100, 9, 1, 1, 19, 12, 4];
        for (var i = 0; i < names.Length; i++)
        {
            var integer = i is 0 or 2 or 3 or 13;
            metadata.Rows.Add(names[i], integer ? "int" : i == 8 ? "decimal" : "varchar", (short)sizes[i], (byte)(integer || i == 8 ? 10 : 0), (byte)(i == 8 ? 2 : 0), i == 8, i == 0, integer ? 0 : 1252, i == 0 ? 1 : 0);
        }

        if (mismatch == "identity")
            metadata.Rows[0]["Identity"] = false;
        if (mismatch == "type")
            metadata.Rows[6]["Type"] = "nvarchar";
        if (mismatch == "length")
            metadata.Rows[6]["Length"] = (short)13;
        if (mismatch == "nullable")
            metadata.Rows[8]["Nullable"] = false;
        if (mismatch == "precision")
            metadata.Rows[8]["Precision"] = (byte)18;
        if (mismatch == "scale")
            metadata.Rows[8]["Scale"] = (byte)0;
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
    [InlineData("identity")]
    [InlineData("type")]
    [InlineData("length")]
    [InlineData("nullable")]
    [InlineData("PK")]
    [InlineData("precision")]
    [InlineData("scale")]
    public void Schema_guard_before_sequence(string mismatch)
    {
        var f = SqlFixture(mismatch);
        var e = Assert.Throws<AccountingImportException>(() => new SqlStatUniversityAreaOfLandPersistence(f.Factory, f.Sequence).Commit(new(false, "source", [Plan()]), Context().Request with { DryRun = false, Target = ReportPersistenceTarget.Mssql }));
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
        var r = new SqlStatUniversityAreaOfLandPersistence(f.Factory, f.Sequence).Commit(new(false, "source", [Plan()]), Context().Request with { DryRun = false, Target = ReportPersistenceTarget.Mssql });
        Assert.Equal(1, r.CommittedRowCount);
        Assert.NotNull(sent);
        Assert.Equal("000000000065", sent.Rows[0]["LAND_KEY"]);
        Assert.Equal(114, sent.Rows[0]["YEAR"]);
        f.Context.Received(1).Commit();
    }

    [Fact]
    public void Sql_bulk_failure_does_not_commit()
    {
        var f = SqlFixture();
        f.Sequence.GetsysKey(f.Context, "SEQ_RPT", 1).Returns(["000000000065"]);
        f.Context.When(x => x.BulkInsert(Arg.Any<DataTable>())).Do(_ => throw new InvalidOperationException("check"));
        Assert.Throws<InvalidOperationException>(() => new SqlStatUniversityAreaOfLandPersistence(f.Factory, f.Sequence).Commit(new(false, "source", [Plan()]), Context().Request with { DryRun = false, Target = ReportPersistenceTarget.Mssql }));
        f.Context.DidNotReceive().Commit();
    }

    [Fact]
    public void Commit_calls_port_and_result_counts()
    {
        var p = Substitute.For<IStatUniversityAreaOfLandPersistence>();
        p.Commit(Arg.Any<StatUniversityAreaOfLandWritePlan>(), Arg.Any<ImportRequest>()).Returns(new StatUniversityAreaOfLandPersistenceResult("json", 6, 0, "out", false));
        var c = Context();
        c.SetSourceRowCount(1);
        var result = new StatUniversityAreaOfLandCommitStage(p, c).Execute(new(true, "source", [Plan()]));
        Assert.Equal(6, result.Persistence.PreparedRowCount);
        var outcome = new StatUniversityAreaOfLandProjectResultStage(c).Execute(result);
        Assert.True(outcome.Success);
        Assert.Equal(1, outcome.SourceRowCount);
        Assert.Equal(6, outcome.PreparedRowCount);
    }

    [Fact]
    public void Importer_runs_all_seven_stages()
    {
        var q = Workbook();
        var u = Substitute.For<IStatUniversityLibearyQueryService>();
        u.GetUniversityKey("0001").Returns("U");
        var p = Substitute.For<IStatUniversityAreaOfLandPersistence>();
        p.Commit(Arg.Any<StatUniversityAreaOfLandWritePlan>(), q).Returns(new StatUniversityAreaOfLandPersistenceResult("json", 6, 0, "out", false));
        var result = new StatUniversityAreaOfLandImporter(u, Substitute.For<IStatAccommodationStatusReferenceQueryService>(), p, () => new(2026, 10, 5)).Import(q);
        Assert.True(result.Success);
        Assert.Equal(1, result.SourceRowCount);
        Assert.Equal(6, result.PreparedRowCount);
        Assert.Equal(7, result.StageTraces.Count);
    }

    [Theory]
    [InlineData(" １２-臺北市٣ ", "臺北市", " C01 ", " C01 ")]
    [InlineData("01-臺北市", "臺北市", null, "")]
    public void County_unicode_digits_hyphen_lookup_no_trim(string raw, string expected, string? id, string output)
    {
        var q = Workbook(county: raw);
        var c = Substitute.For<IStatAccommodationStatusReferenceQueryService>();
        c.GetCountyId(expected).Returns(id is null ? null : new StatAccommodationStatusCountyIdDto(id));
        var r = Assert.Single(Reader(q, counties: c).Execute(q).Rows);
        Assert.Equal(output, r.CountyId);
        c.Received(1).GetCountyId(expected);
        c.DidNotReceive().GetReportMasterKey(Arg.Any<string>(), Arg.Any<string>());
    }

    [Theory]
    [InlineData("114.0")]
    [InlineData("1,114")]
    public void Year_uses_integer_not_area_styles(string raw)
    {
        var s = Source();
        var r = s.Rows[0];
        s = s with
        {
            Rows = [r with
            {
                Cells = r.Cells.Select(c => c.Column == 0 ? c with { Value = raw } : c).ToArray()
            }

            ]
        };
        Assert.Throws<AccountingImportException>(() => Rules(s));
    }

    [Fact]
    public void Same_school_different_county_preserved()
    {
        var s = Source();
        s = s with
        {
            Rows = [s.Rows[0], s.Rows[0] with
            {
                CountyId = " C02 "
            }

            ]
        };
        Assert.Equal(new[] { "C01", " C02 " }, Rules(s).Rows.Select(x => x.CountyId));
    }

    [Fact]
    public void Subtotal_not_part_of_fixed_business_DTO()
    {
        var s = Source();
        s = s with
        {
            Rows = [s.Rows[0] with
            {
                Cells = s.Rows[0].Cells.ToArray()
            }

            ]
        };
        var v = new StatUniversityAreaOfLandValidateStage(Context()).Execute(s);
        Assert.Equal(6, Assert.Single(Rules(v.Source).Rows).Items.Count);
    }

    public void Dispose()
    {
        if (Directory.Exists(dir))
            Directory.Delete(dir, true);
    }
}
