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
public sealed class StatUniversityLibearyTests : IDisposable
{
    private readonly string dir = Path.Combine(Path.GetTempPath(), "school5-" + Guid.NewGuid().ToString("N"));
    private const string Audit = "2026/10/05 12:00:00";
    private static readonly string[] Headers = ["學年度", "設立別", "學校類別", "學校代碼", "學校名稱", "總類", "哲學類", "宗教類", "自然科學類", "應用科學類", "社會科學類", "史地類(含世界史地類)", "語言文學類", "藝術類", "外文圖書", "期刊合訂本(含未以圖書編目/冊數)", "線上資料庫(種)", "光碟及其他類型資料庫(種)", "電子期刊(種)", "電子書(種)", "視聽資料(件)", "報紙(種)", "期刊中日文(種)", "期刊西文(種)", "圖書閱覽座位數", "借書(含視聽資料及其他館藏)人次", "圖書(含視聽資料及其他館藏)借閱冊數", "線上及光碟資料庫(含電子書及電子期刊)人次"];
    private static readonly string[] Fields = ["學年度","學校代碼",..Headers.Skip(5)];
    private static readonly string[] Mideas = ["C1", "C2", "C3", "C4", "C5", "C6", "C7", "C8", "C9", "F1", "P1", "E1", "E2", "E3", "E4", "M3", "P2", "P3", "P4", "S1", "S2", "S3", "S4"];
    private static AccountingSeedPipelineContext Context() => new(new("stub", null, true, "json", null, ReportPersistenceTarget.Json, "new.json"));
    private static StatUniversityLibearySource Source(string count = "12", string path = "高教.xlsx") => new(path, Fields.Select((v,i)=>(v,i)).ToDictionary(x=>x.i,x=>x.v), [new(2,new[]{"114","1"}.Concat(Enumerable.Repeat(count,23)).Select((v,i)=>new StatUniversityLibearyCell(i,v)).ToArray(),"UK",Enumerable.Range(2,23).ToDictionary(i=>i,i=>Audit))]);
    private static StatUniversityLibearyRuled Rules(StatUniversityLibearySource s) => new StatUniversityLibearyApplyBusinessRulesStage(Context()).Execute(new(s));
    [Theory]
    [InlineData(0, "C1")]
    [InlineData(1, "C2")]
    [InlineData(2, "C3")]
    [InlineData(3, "C4")]
    [InlineData(4, "C5")]
    [InlineData(5, "C6")]
    [InlineData(6, "C7")]
    [InlineData(7, "C8")]
    [InlineData(8, "C9")]
    [InlineData(9, "F1")]
    [InlineData(10, "P1")]
    [InlineData(11, "E1")]
    [InlineData(12, "E2")]
    [InlineData(13, "E3")]
    [InlineData(14, "E4")]
    [InlineData(15, "M3")]
    [InlineData(16, "P2")]
    [InlineData(17, "P3")]
    [InlineData(18, "P4")]
    [InlineData(19, "S1")]
    [InlineData(20, "S2")]
    [InlineData(21, "S3")]
    [InlineData(22, "S4")]
    public void Every_item_mapping(int index, string expected)
    {
        var r = Assert.Single(Rules(Source()).Rows);
        Assert.Equal(expected, r.Items[index].Midea);
        Assert.Equal(12, r.Items[index].Count);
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
        Assert.Equal(Mideas.Reverse(), Assert.Single(Rules(s).Rows).Items.Select(i => i.Midea));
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
    [InlineData("-2147483648", int.MinValue)]
    [InlineData("2147483647", int.MaxValue)]
    [InlineData(" +12 ", 12)]
    public void Int32_bounds(string value, int expected) => Assert.All(Assert.Single(Rules(Source(count: value)).Rows).Items, i => Assert.Equal(expected, i.Count));
    [Theory]
    [InlineData("")]
    [InlineData("1.0")]
    [InlineData("1,000")]
    [InlineData("2147483648")]
    [InlineData("1e2")]
    public void Invalid_count_rejects(string value) => Assert.Throws<AccountingImportException>(() => Rules(Source(count: value)));
    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(24)]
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
        Assert.Throws<AccountingImportException>(() => new StatUniversityLibearyValidateStage(Context()).Execute(s));
    }

    [Fact]
    public void Heterogeneous_item_counts_rejected()
    {
        var s = Source();
        s = s with
        {
            Rows = [s.Rows[0], s.Rows[0] with
            {
                Cells = s.Rows[0].Cells.Take(24).ToArray()
            }

            ]
        };
        Assert.Throws<AccountingImportException>(() => new StatUniversityLibearyValidateStage(Context()).Execute(s));
    }

    [Fact]
    public void Empty_batch_rejected() => Assert.Throws<AccountingImportException>(() => new StatUniversityLibearyValidateStage(Context()).Execute(Source()with { Rows = [] }));
    [Fact]
    public void Duplicate_header_rejected()
    {
        var s = Source();
        var h = s.Headers.ToDictionary();
        h[25] = "學年度";
        Assert.Throws<AccountingImportException>(() => new StatUniversityLibearyValidateStage(Context()).Execute(s with { Headers = h }));
    }

    [Fact]
    public void Missing_header_rejected()
    {
        var s = Source();
        var h = s.Headers.ToDictionary();
        h.Remove(2);
        Assert.Throws<AccountingImportException>(() => new StatUniversityLibearyValidateStage(Context()).Execute(s with { Headers = h }));
    }

    [Fact]
    public void Incomplete_fixed_presence_rejects()
    {
        var s = Source();
        s = s with
        {
            Rows = [s.Rows[0] with
            {
                Cells = [new(0, "114"), new(1, "1"), new(4, ""), new(2, "12")]
            }

            ]
        };
        Assert.Throws<AccountingImportException>(() => new StatUniversityLibearyValidateStage(Context()).Execute(s));
    }

    [Fact]
    public void Shape_flattens_school_item_order()
    {
        var r = new StatUniversityLibearyBusinessRow(114, "STAT", "U", [new("C1", -2, Audit), new("S4", 12, Audit)]);
        var shaped = new StatUniversityLibearyShapeTargetStage(Context()).Execute(new("source", [r, r]));
        Assert.Equal(4, shaped.Rows.Count);
        Assert.Equal(new StatUniversityLibearyTargetRow(114, "STAT", "U", "S4", 12, Audit), shaped.Rows[3]);
    }

    private static StatUniversityLibearyPlanRow Plan() => new(0, "", 1, 114, "STAT", "U", "C1", 12, "Y", "N", Audit, "Robot", 1);
    [Fact]
    public void Prepare_defaults_and_order()
    {
        var r = new StatUniversityLibearyTargetRow(114, "STAT", "U", "C1", 12, Audit);
        var plan = new StatUniversityLibearyPrepareWriteStage(Context()).Execute(new("source", [r, r]));
        Assert.Equal(2, plan.Rows.Count);
        Assert.Equal(Plan(), plan.Rows[0]);
        Assert.Equal(1, plan.Rows[1].RptSeq);
        Assert.True(plan.DryRun);
    }

    [Fact]
    public void Table_exact_13_columns_types_nullability()
    {
        using var t = StatUniversityLibearyDataTable.Create([]);
        Assert.Equal(13, t.Columns.Count);
        Assert.Equal("UNIVERSITY_LIBEARY_KEY", t.Columns[1].ColumnName);
        Assert.Equal(typeof(int), t.Columns[3].DataType);
        Assert.Equal(100, t.Columns[6].MaxLength);
        Assert.All(t.Columns.Cast<DataColumn>(), c => Assert.Equal(c.ColumnName is "MIDEA" or "COUNT", c.AllowDBNull));
    }

    private static string Column(int zero)
    {var value="";for(var n=zero+1;n>0;n/=26){n--;value=(char)('A'+n%26)+value;}return value;}
    private ImportRequest Workbook(string mode = "valid", string numeric = "12", string school = "1", string? display = null)
    {
        Directory.CreateDirectory(dir);
        string[] fields = Fields;
        string[] flatHeaders = ["原始列號","原始列序",..fields,"存在欄位順序"];
        string[] raw = ["114","公立","大學",school,"校",numeric,..Enumerable.Repeat("12",22)];
        var selected = Enumerable.Range(0,Headers.Length).Where(i=>i==0 || i==3 || i>=5).ToArray();
        var values = raw.ToArray(); values[5]=display??numeric;
        string[] flat = ["2","0",..selected.Select(i=>values[i]),JsonSerializer.Serialize(fields)];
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
        var policy=new{columns=selected.Select(i=>new{sourceColumn=i+1,targetHeader=Headers[i]}),sourceRowHeader="原始列號",sourceRowOrdinalHeader="原始列序",rowInventoryPolicy="physical-rows",presenceHeader="存在欄位順序",formulaPolicy="reject",mergedPolicy="reject",blankRowPolicy="stop-and-report-remainder",blankTailPolicy="stop-when-blank-column-index-exceeds-physical-cell-count",numericFormats=new Dictionary<string,string>{{"0","finite-int32-integer"}}};
        var mapping=new{id="school-stat-university-libeary-stat-114",sheetName="data",sourceHeaders=new[]{Headers},headers=flatHeaders,physicalProjection=policy};
        var config=Path.Combine(dir,"config.json");File.WriteAllText(config,JsonSerializer.Serialize(new{schema="ipweb.school.normalization-config.v1",mappings=new[]{mapping}}));
        var ledger=new{sourceRow=2,sourceRowOrdinal=0,sourceValues=raw,sourceCells=Headers.Select((h,i)=>new{coordinate=$"{Column(i)}2",column=i+1,rawValue=raw[i],value=values[i],physicalBlank=false,numberFormatId=0,type="inlineStr"}).ToArray(),outputs=selected.Select(i=>new{outputRow=2,targetHeader=Headers[i],sourceCoordinate=$"{Column(i)}2",value=values[i]}).ToArray(),omittedCells=new[]{new{coordinate="B2",reason="not-selected-column"},new{coordinate="C2",reason="not-selected-column"},new{coordinate="E2",reason="not-selected-column"}}};
        var manifest=Path.Combine(dir,"manifest.json");File.WriteAllText(manifest,JsonSerializer.Serialize(new{schema="ipweb.school.normalized-sheet.v1",normalizationMode="physicalProjection",sourcePath=original,sourceSha256=Hash(original),sourceSheet="data",configPath=config,configSha256=Hash(config),configId=mapping.id,configMapping=mapping,outputPath=mode=="path"?original:copy,outputSha256=Hash(copy),outputSheet="data",headers=flatHeaders,dataRowCount=1,sourceRowCount=1,sourceLastRowNumber=2,sourcePhysicalRowNumbers=new[]{1,2},sourceRowLedger=new[]{ledger},excludedRows=Array.Empty<object>()}));
        if(mode=="hash")File.AppendAllText(copy,"bad");
        if(mode=="symlink"){File.Delete(copy);File.CreateSymbolicLink(copy,original);}
        return new(copy,null,true,"json",manifest,ReportPersistenceTarget.Json,Path.Combine(dir,"out.json"));
    }

    private StatUniversityLibearyReadSourceStage Reader(ImportRequest q, IStatUniversityLibearyQueryService? u = null, Func<DateTime>? clock = null) => new(u ?? Substitute.For<IStatUniversityLibearyQueryService>(), clock ?? (() => new(2026, 10, 5, 12, 0, 0)), new(q));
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
    public void Read_bound_normalized_sheet()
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
        Assert.Equal(23, ticks);
        Assert.Equal("2026/10/05 12:00:22", r.AuditDates[24]);
    }

    [Fact]
    public void Unbound_named_sheet_rejected()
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
    public void Read_preserves_Python_Int32_display_text(string raw, string expected)
    {
        var q = Workbook(numeric: raw, display: expected);
        Assert.Equal(expected, Assert.Single(Reader(q).Execute(q).Rows).Cells.Single(c => c.Column == 2).Value);
    }

    [Theory]
    [InlineData("12.1")]
    [InlineData("2147483648")]
    [InlineData("-2147483649")]
    public void Read_rejects_numeric_cells_in_fixed_text_input(string raw)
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
        var r = new JsonStatUniversityLibearyPersistence().Commit(new(true, "source", [Plan()]), q);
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
        Assert.Throws<AccountingImportException>(() => new JsonStatUniversityLibearyPersistence().Commit(new(true, "source", [Plan()]), Context().Request with { OutputPath = path }));
        Assert.Equal("keep", File.ReadAllText(path));
    }

    [Fact]
    public void Sql_preview_rejected_before_connection()
    {
        var f = Substitute.For<IAccountingDbContextFactory>();
        Assert.Throws<AccountingImportException>(() => new SqlStatUniversityLibearyPersistence(f, Substitute.For<ISysSequenceService>()).Commit(new(true, "source", [Plan()]), Context().Request));
        f.DidNotReceive().Create();
    }

    [Fact]
    public void Command_unknown_rejects() => Assert.Equal(64, IPWeb.AccountingImport.Cli.CommandLine.StatUniversityLibearyCommand.Run(["stat-university-libeary", "import", "--bad"], new StringWriter(), new StringWriter()));
    [Theory]
    [InlineData(" K ", "K")]
    [InlineData(null, "")]
    public void Legacy_query_parameterized_unfiltered_first_trim(string? raw, string expected)
    {
        var factory = Substitute.For<IDbConnectionFactory>();
        var conn = Substitute.For<IDbConnection>();
        conn.State.Returns(ConnectionState.Open);
        factory.CreateConnection().Returns(conn);
        var cmd = Substitute.For<IDbCommand>();
        conn.CreateCommand().Returns(cmd);
        cmd.CreateParameter().Returns(_ => new Microsoft.Data.SqlClient.SqlParameter());
        var parameters = new List<IDataParameter>();
        var bag = Substitute.For<IDataParameterCollection>();
        bag.When(x => x.Add(Arg.Any<object>())).Do(x => parameters.Add((IDataParameter)x.Arg<object>()));
        cmd.Parameters.Returns(bag);
        cmd.ExecuteScalar().Returns(raw);
        var key = new DapperStatUniversityLibearyQueryService(factory).GetUniversityKey("0001");
        Assert.Contains("RIGHT('00'+CAST(UNIVERSITY_ID AS VARCHAR),4)=@Id", cmd.CommandText);
        Assert.DoesNotContain("ACTIVE", cmd.CommandText);
        Assert.DoesNotContain("IS_OLD", cmd.CommandText);
        Assert.DoesNotContain("ORDER BY", cmd.CommandText);
        Assert.Equal("0001", Assert.Single(parameters).Value);
        Assert.Equal(expected, key);
    }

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
        string[] names = ["RPT_SEQ", "UNIVERSITY_LIBEARY_KEY", "UNIVERSITY_LIBEARY_SERIAL_KEY", "YEAR", "DATA_SOURCE", "UNIVERSITY_KEY", "MIDEA", "COUNT", "HAVE_DATA", "ACTIVE", "TRX_DATE", "TRX_USER_KEY", "TRX_USER_SERIAL_KEY"];
        int[] sizes = [4, 12, 4, 4, 12, 12, 100, 4, 1, 1, 19, 12, 4];
        for (var i = 0; i < names.Length; i++)
        {
            var integer = i is 0 or 2 or 3 or 7 or 12;
            metadata.Rows.Add(names[i], integer ? "int" : "varchar", (short)sizes[i], (byte)(integer ? 10 : 0), (byte)0, i is 6 or 7, i == 0, integer ? 0 : 1252, i == 0 ? 1 : 0);
        }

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
    [InlineData("identity")]
    [InlineData("type")]
    [InlineData("length")]
    [InlineData("nullable")]
    [InlineData("PK")]
    public void Schema_guard_before_sequence(string mismatch)
    {
        var f = SqlFixture(mismatch);
        var e = Assert.Throws<AccountingImportException>(() => new SqlStatUniversityLibearyPersistence(f.Factory, f.Sequence).Commit(new(false, "source", [Plan()]), Context().Request with { DryRun = false, Target = ReportPersistenceTarget.Mssql }));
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
        var r = new SqlStatUniversityLibearyPersistence(f.Factory, f.Sequence).Commit(new(false, "source", [Plan()]), Context().Request with { DryRun = false, Target = ReportPersistenceTarget.Mssql });
        Assert.Equal(1, r.CommittedRowCount);
        Assert.NotNull(sent);
        Assert.Equal("000000000065", sent.Rows[0]["UNIVERSITY_LIBEARY_KEY"]);
        Assert.Equal(114, sent.Rows[0]["YEAR"]);
        f.Context.Received(1).Commit();
    }

    [Fact]
    public void Sql_bulk_failure_does_not_commit()
    {
        var f = SqlFixture();
        f.Sequence.GetsysKey(f.Context, "SEQ_RPT", 1).Returns(["000000000065"]);
        f.Context.When(x => x.BulkInsert(Arg.Any<DataTable>())).Do(_ => throw new InvalidOperationException("check"));
        Assert.Throws<InvalidOperationException>(() => new SqlStatUniversityLibearyPersistence(f.Factory, f.Sequence).Commit(new(false, "source", [Plan()]), Context().Request with { DryRun = false, Target = ReportPersistenceTarget.Mssql }));
        f.Context.DidNotReceive().Commit();
    }

    [Fact]
    public void Commit_calls_port_and_result_counts()
    {
        var p = Substitute.For<IStatUniversityLibearyPersistence>();
        p.Commit(Arg.Any<StatUniversityLibearyWritePlan>(), Arg.Any<ImportRequest>()).Returns(new StatUniversityLibearyPersistenceResult("json", 23, 0, "out", false));
        var c = Context();
        c.SetSourceRowCount(1);
        var result = new StatUniversityLibearyCommitStage(p, c).Execute(new(true, "source", [Plan()]));
        Assert.Equal(23, result.Persistence.PreparedRowCount);
        var outcome = new StatUniversityLibearyProjectResultStage(c).Execute(result);
        Assert.True(outcome.Success);
        Assert.Equal(1, outcome.SourceRowCount);
        Assert.Equal(23, outcome.PreparedRowCount);
    }

    [Fact]
    public void Importer_runs_all_seven_stages()
    {
        var q = Workbook();
        var u = Substitute.For<IStatUniversityLibearyQueryService>();
        u.GetUniversityKey("0001").Returns("U");
        var p = Substitute.For<IStatUniversityLibearyPersistence>();
        p.Commit(Arg.Any<StatUniversityLibearyWritePlan>(), q).Returns(new StatUniversityLibearyPersistenceResult("json", 23, 0, "out", false));
        var result = new StatUniversityLibearyImporter(u, p, () => new(2026, 10, 5)).Import(q);
        Assert.True(result.Success);
        Assert.Equal(1, result.SourceRowCount);
        Assert.Equal(23, result.PreparedRowCount);
        Assert.Equal(7, result.StageTraces.Count);
    }

    public void Dispose()
    {
        if (Directory.Exists(dir))
            Directory.Delete(dir, true);
    }
}
