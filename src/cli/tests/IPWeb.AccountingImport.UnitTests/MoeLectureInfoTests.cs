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
public sealed class MoeLectureInfoTests : IDisposable
{
    private readonly string dir = Path.Combine(Path.GetTempPath(), "school4-" + Guid.NewGuid().ToString("N"));
    private const string Audit = "2026/10/05 12:00:00";
    private static readonly string[] Headers = ["學年度", "學期", "設立別", "學校類別", "學校統計處代碼", "學校名稱", "學制班別", "科目類別", "必選修", "每學期課程開課數", "上課人數達100至199人", "上課人數達200人以上"];
    private static AccountingSeedPipelineContext Context() => new(new("stub", null, true, "json", null, ReportPersistenceTarget.Json, "new.json"));
    private static MoeLectureInfoSource Source(string system = "學士班(日間)", string subject = "專業科目", string course = "必修", string count = "12", string path = "高教.xlsx") => new(path, Headers.Select((v, i) => (v, i)).ToDictionary(x => x.i, x => x.v), [new(2, new[] { "114", "1", "公立", "一般大學", "0001", "校", system, subject, course, count, "2", "1" }.Select((v, i) => new MoeLectureInfoCell(i, v)).ToArray(), "UK", true, "P1141", Audit)]);
    private static MoeLectureInfoRuled Rules(MoeLectureInfoSource s) => new MoeLectureInfoApplyBusinessRulesStage(Context()).Execute(new(s));
    [Theory]
    [InlineData("二專(日間)", "2R")]
    [InlineData("五專", "5")]
    [InlineData("學士班(日間)", "4R")]
    [InlineData("不分學制", "Other")]
    [InlineData("五專(日間)", "五專(日間)")]
    [InlineData("五專(日間部)", "五專(日間部)")]
    [InlineData(" 理 學 ", "理 學")]
    public void System_mapping_and_literal_passthrough(string value, string expected) => Assert.Equal(expected, Assert.Single(Rules(Source(system: value)).Rows).SystemId);
    [Theory]
    [InlineData("專業科目", "Professional")]
    [InlineData("共同科目", "Common")]
    [InlineData("通識科目", "GeneralEducation")]
    [InlineData(" 未知 ", "未知")]
    public void Subject_mapping(string value, string expected) => Assert.Equal(expected, Assert.Single(Rules(Source(subject: value)).Rows).SubjectType);
    [Theory]
    [InlineData("必修", "Required")]
    [InlineData("必選修", "Optional")]
    [InlineData("選修", "Elective")]
    [InlineData(" 未知 ", "未知")]
    public void Course_mapping(string value, string expected) => Assert.Equal(expected, Assert.Single(Rules(Source(course: value)).Rows).CourseType);
    [Theory]
    [InlineData("高教", "HEDB")]
    [InlineData("高教技專", "TVEDB")]
    [InlineData("高教技專統計處", "STAT")]
    [InlineData("高教會計處", "ACCOUNTING")]
    [InlineData("教育部高教", "MOE")]
    public void Source_path_last_match(string path, string expected) => Assert.Equal(expected, Assert.Single(Rules(Source(path: path)).Rows).DataSource);
    [Theory]
    [InlineData("-2147483648", int.MinValue)]
    [InlineData("2147483647", int.MaxValue)]
    [InlineData(" +12 ", 12)]
    public void Int32_signed_exact_bounds(string value, int expected) => Assert.Equal(expected, Assert.Single(Rules(Source(count: value)).Rows).EachSemesterCount);
    [Theory]
    [InlineData("")]
    [InlineData("1.0")]
    [InlineData("1,000")]
    [InlineData("2147483648")]
    [InlineData("1e2")]
    public void Invalid_count_rejects(string value) => Assert.Throws<AccountingImportException>(() => Rules(Source(count: value)));
    [Fact]
    public void Absent_count_defaults_zero()
    {
        var s = Source();
        s = s with
        {
            Rows = [s.Rows[0] with
            {
                Cells = s.Rows[0].Cells.Where(c => c.Column != 9).ToArray()
            }

            ]
        };
        Assert.Equal(0, Assert.Single(Rules(s).Rows).EachSemesterCount);
    }

    [Fact]
    public void Dedup_ignores_period_and_uses_only_accepted_rows()
    {
        var s = Source();
        var row = s.Rows[0];
        var later = row with
        {
            RowNumber = 3,
            Cells = row.Cells.Select(c => c.Column == 0 ? c with { Value = "113" } : c).ToArray(),
            PeriodKey = "P1132"
        };
        var r = Rules(s with { Rows = [row with { IsCurrent = false }, later, later] });
        Assert.Equal("113", Assert.Single(r.Rows).Year);
    }

    [Fact]
    public void First_retained_period_applies_to_all()
    {
        var s = Source();
        var row = s.Rows[0];
        var second = row with
        {
            UniversityKey = "U2",
            PeriodKey = "P1132",
            Cells = row.Cells.Select(c => c.Column == 0 ? c with { Value = "113" } : c).ToArray()
        };
        var r = Rules(s with { Rows = [row with { IsCurrent = false }, second, row] });
        Assert.Equal(2, r.Rows.Count);
        Assert.All(r.Rows, x => Assert.Equal("P1132", x.PeriodKey));
    }

    [Fact]
    public void All_noncurrent_rejects()
    {
        var s = Source();
        Assert.Throws<AccountingImportException>(() => Rules(s with { Rows = [s.Rows[0] with { IsCurrent = false }] }));
    }

    [Fact]
    public void Header_duplicate_rejected()
    {
        var s = Source();
        var h = s.Headers.ToDictionary();
        h[12] = "學年度";
        Assert.Throws<AccountingImportException>(() => new MoeLectureInfoValidateStage(Context()).Execute(s with { Headers = h }));
    }

    [Fact]
    public void Shape_one_row_all_values()
    {
        var r = new MoeLectureInfoBusinessRow("114", "1", "P", "HEDB", "U", "4R", "Common", "Required", 12, 2, 1, Audit);
        var s = new MoeLectureInfoShapeTargetStage(Context()).Execute(new("source", [r]));
        Assert.Equal(new MoeLectureInfoTargetRow("P", "HEDB", "U", "4R", "Common", "Required", 12, 2, 1, Audit), Assert.Single(s.Rows));
    }

    private static MoeLectureInfoPlanRow Plan() => new(0, "", 1, "P", "HEDB", "U", "4R", "Common", "Required", 12, 2, 1, "Y", "N", Audit, "Robot", 1);
    [Fact]
    public void Prepare_defaults_and_audit()
    {
        var row = new MoeLectureInfoTargetRow("P", "HEDB", "U", "4R", "Common", "Required", 12, 2, 1, Audit);
        Assert.Equal(Plan(), Assert.Single(new MoeLectureInfoPrepareWriteStage(Context()).Execute(new("source", [row])).Rows));
    }

    [Fact]
    public void Table_exact_17_columns()
    {
        using var t = MoeLectureInfoDataTable.Create([]);
        Assert.Equal(17, t.Columns.Count);
        Assert.Equal("LECTURE_INFO_KEY", t.Columns[1].ColumnName);
        Assert.Equal(typeof(int), t.Columns[9].DataType);
        Assert.All(t.Columns.Cast<DataColumn>(), c => Assert.False(c.AllowDBNull));
    }

    private ImportRequest Workbook(string mode = "valid", string numeric = "12", string school = "1", string? display = null)
    {
        Directory.CreateDirectory(dir);
        string[] fields = Headers.Where(h=>h is not ("設立別" or "學校類別")).ToArray();
        string[] flatHeaders = ["原始列號","原始列序",..fields,"存在欄位順序"];
        string[] raw = ["114","1","公立","一般大學",school,"校","五專(日間部)","共同科目","必修",numeric,"2","1"];
        var selected = Enumerable.Range(0,Headers.Length).Where(i=>i is not (2 or 3)).ToArray();
        var values = raw.ToArray(); values[9]=display??numeric;
        string[] flat = ["2","0",..selected.Select(i=>values[i]),JsonSerializer.Serialize(fields)];
        void Write(string path,string[] headers,string[] values,bool normalized)
        {
            using var doc=SpreadsheetDocument.Create(path,DocumentFormat.OpenXml.SpreadsheetDocumentType.Workbook);
            var book=doc.AddWorkbookPart();book.Workbook=new Workbook();var sheet=book.AddNewPart<WorksheetPart>();var data=new SheetData();sheet.Worksheet=new Worksheet(data);
            Cell C(int c,int r,string v)=>new(){CellReference=$"{(char)('A'+c)}{r}",DataType=CellValues.InlineString,InlineString=new InlineString(new Text(v))};
            data.Append(new Row(headers.Select((v,i)=>C(i,1,v))){RowIndex=1});
            var cells=values.Select((v,i)=>C(i,2,v)).ToArray();
            if(normalized && mode is "numeric-output" or "format")cells[9]=new Cell{CellReference="J2",CellValue=new CellValue(numeric)};
            if(normalized && mode=="formula")cells[9].CellFormula=new CellFormula("1+1");
            data.Append(new Row(cells){RowIndex=2});
            if(normalized && mode=="merge")sheet.Worksheet.Append(new MergeCells(new MergeCell{Reference="A1:B1"}));
            book.Workbook.Append(new Sheets(new Sheet{Id=book.GetIdOfPart(sheet),SheetId=1,Name="data"}));
        }
        var original=Path.Combine(dir,"高教.xlsx");var copy=Path.Combine(dir,"normalized.xlsx");Write(original,Headers,raw,false);Write(copy,flatHeaders,flat,true);
        string Hash(string path)=>Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path)));
        var policy=new{columns=selected.Select(i=>new{sourceColumn=i+1,targetHeader=Headers[i]}),sourceRowHeader="原始列號",sourceRowOrdinalHeader="原始列序",rowInventoryPolicy="physical-rows",presenceHeader="存在欄位順序",formulaPolicy="reject",mergedPolicy="reject",blankRowPolicy="stop-and-report-remainder",blankTailPolicy="stop-when-blank-column-index-exceeds-physical-cell-count",numericFormats=new Dictionary<string,string>{{"0","finite-int32-integer"}}};
        var mapping=new{id="school-moe-lecture-info-hedb-11401",sheetName="data",sourceHeaders=new[]{Headers},headers=flatHeaders,physicalProjection=policy};
        var config=Path.Combine(dir,"config.json");File.WriteAllText(config,JsonSerializer.Serialize(new{schema="ipweb.school.normalization-config.v1",mappings=new[]{mapping}}));
        var ledger=new{sourceRow=2,sourceRowOrdinal=0,sourceValues=raw,sourceCells=Headers.Select((h,i)=>new{coordinate=$"{(char)('A'+i)}2",column=i+1,rawValue=raw[i],value=values[i],physicalBlank=false,numberFormatId=0,type="inlineStr"}).ToArray(),outputs=selected.Select(i=>new{outputRow=2,targetHeader=Headers[i],sourceCoordinate=$"{(char)('A'+i)}2",value=values[i]}).ToArray(),omittedCells=new[]{new{coordinate="C2",reason="not-selected-column"},new{coordinate="D2",reason="not-selected-column"}}};
        var manifest=Path.Combine(dir,"manifest.json");File.WriteAllText(manifest,JsonSerializer.Serialize(new{schema="ipweb.school.normalized-sheet.v1",normalizationMode="physicalProjection",sourcePath=original,sourceSha256=Hash(original),sourceSheet="data",configPath=config,configSha256=Hash(config),configId=mapping.id,configMapping=mapping,outputPath=mode=="path"?original:copy,outputSha256=Hash(copy),outputSheet="data",headers=flatHeaders,dataRowCount=1,sourceRowCount=1,sourceLastRowNumber=2,sourcePhysicalRowNumbers=new[]{1,2},sourceRowLedger=new[]{ledger},excludedRows=Array.Empty<object>()}));
        if(mode=="hash")File.AppendAllText(copy,"bad");
        if(mode=="symlink"){File.Delete(copy);File.CreateSymbolicLink(copy,original);}
        return new(copy,null,true,"json",manifest,ReportPersistenceTarget.Json,Path.Combine(dir,"out.json"));
    }

    private MoeLectureInfoReadSourceStage Reader(ImportRequest q, IUniversityQueryService? u = null, IMoeLectureInfoCurrentSchoolQueryService? c = null, ISirdAssistancesForStudentReportMasterQueryService? p = null) => new(u ?? Substitute.For<IUniversityQueryService>(), c ?? Substitute.For<IMoeLectureInfoCurrentSchoolQueryService>(), p ?? Substitute.For<ISirdAssistancesForStudentReportMasterQueryService>(), () => new(2026, 10, 5, 12, 0, 0), new(q));
    [Fact]
    public void Read_original_ID_exact_current_and_period_refs()
    {
        var q = Workbook();
        var u = Substitute.For<IUniversityQueryService>();
        u.GetUniversityKey("1").Returns(new UniversityKeyDto(" K ", "校"));
        var c = Substitute.For<IMoeLectureInfoCurrentSchoolQueryService>();
        c.IsCurrent("1").Returns(true);
        var p = Substitute.For<ISirdAssistancesForStudentReportMasterQueryService>();
        p.GetKey("114", "1").Returns(new SirdAssistancesForStudentReportMasterKeyDto(" P "));
        var r = Assert.Single(Reader(q, u, c, p).Execute(q).Rows);
        Assert.Equal(("K", true, " P ", Audit), (r.UniversityKey, r.IsCurrent, r.PeriodKey, r.AuditDate));
        u.Received(1).GetUniversityKey("1");
        u.DidNotReceive().GetUniversityKey("0001");
        c.Received(1).IsCurrent("1");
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
        Assert.Equal(expected, Assert.Single(Reader(q).Execute(q).Rows).Cells.Single(c => c.Column == 7).Value);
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
        var r = new JsonMoeLectureInfoPersistence().Commit(new(true, "source", [Plan()]), q);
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
        Assert.Throws<AccountingImportException>(() => new JsonMoeLectureInfoPersistence().Commit(new(true, "source", [Plan()]), Context().Request with { OutputPath = path }));
        Assert.Equal("keep", File.ReadAllText(path));
    }

    [Fact]
    public void Sql_preview_rejected_before_connection()
    {
        var f = Substitute.For<IAccountingDbContextFactory>();
        Assert.Throws<AccountingImportException>(() => new SqlMoeLectureInfoPersistence(f, Substitute.For<ISysSequenceService>()).Commit(new(true, "source", [Plan()]), Context().Request));
        f.DidNotReceive().Create();
    }

    [Fact]
    public void Command_unknown_rejects() => Assert.Equal(64, IPWeb.AccountingImport.Cli.CommandLine.MoeLectureInfoCommand.Run(["moe-lecture-info", "import", "--bad"], new StringWriter(), new StringWriter()));
    [Theory]
    [InlineData("1", 1, true)]
    [InlineData("0001", 0, false)]
    [InlineData("missing", 0, false)]
    public void Current_query_executes_join_filters_and_exact_parameter(string id, int result, bool expected)
    {
        var factory = Substitute.For<IDbConnectionFactory>();
        var connection = Substitute.For<IDbConnection>();
        connection.State.Returns(ConnectionState.Open);
        factory.CreateConnection().Returns(connection);
        var cmd = Substitute.For<IDbCommand>();
        connection.CreateCommand().Returns(cmd);
        cmd.CreateParameter().Returns(_ => new Microsoft.Data.SqlClient.SqlParameter());
        var parameters = new List<IDataParameter>();
        var bag = Substitute.For<IDataParameterCollection>();
        bag.When(x => x.Add(Arg.Any<object>())).Do(x => parameters.Add((IDataParameter)x.Arg<object>()));
        cmd.Parameters.Returns(bag);
        cmd.ExecuteScalar().Returns(result);
        var actual = new DapperMoeLectureInfoCurrentSchoolQueryService(factory).IsCurrent(id);
        Assert.Contains("OPENDATA_B_SBRD_UNIVERSITY_MTL", cmd.CommandText);
        Assert.Contains("u.UNIVERSITY_ID COLLATE Latin1_General_100_BIN2=@Id", cmd.CommandText);
        Assert.Contains("u.ACTIVE='Y'", cmd.CommandText);
        Assert.Contains("CURRENT", cmd.CommandText);
        Assert.Contains("IS_OLD", cmd.CommandText);
        Assert.Equal(id, Assert.Single(parameters).Value);
        Assert.Equal(expected, actual);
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
        string[] names = ["RPT_SEQ", "LECTURE_INFO_KEY", "LECTURE_INFO_SERIAL_KEY", "RPT_MST_KEY", "DATA_SOURCE", "UNIVERSITY_KEY", "SYSTEM_ID", "SUBJECT_TYPE", "COURSE_TYPE", "EACH_SEMESTER_COUNT", "BETWEEN_100_AND_199_COUNT", "OVER_200_COUNT", "HAVE_DATA", "ACTIVE", "TRX_DATE", "TRX_USER_KEY", "TRX_USER_SERIAL_KEY"];
        int[] sizes = [4, 12, 4, 12, 12, 12, 12, 50, 12, 4, 4, 4, 1, 1, 19, 12, 4];
        for (var i = 0; i < names.Length; i++)
        {
            var integer = i is 0 or 2 or 9 or 10 or 11 or 16;
            metadata.Rows.Add(names[i], integer ? "int" : "varchar", (short)sizes[i], (byte)(integer ? 10 : 0), (byte)0, false, i == 0, integer ? 0 : 950, i < 2 ? i + 1 : 0);
        }

        if (mismatch == "identity")
            metadata.Rows[0]["Identity"] = false;
        if (mismatch == "type")
            metadata.Rows[6]["Type"] = "nvarchar";
        if (mismatch == "length")
            metadata.Rows[6]["Length"] = (short)13;
        if (mismatch == "nullable")
            metadata.Rows[6]["Nullable"] = true;
        if (mismatch == "collation")
            metadata.Rows[6]["CodePage"] = 1252;
        if (mismatch == "PK")
            metadata.Rows[1]["PrimaryKeyOrdinal"] = 0;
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
    [InlineData("collation")]
    [InlineData("PK")]
    public void Schema_guard_before_sequence(string mismatch)
    {
        var f = SqlFixture(mismatch);
        var e = Assert.Throws<AccountingImportException>(() => new SqlMoeLectureInfoPersistence(f.Factory, f.Sequence).Commit(new(false, "source", [Plan()]), Context().Request with { DryRun = false, Target = ReportPersistenceTarget.Mssql }));
        Assert.Contains(e.Issues, x => x.Code == "TargetSchemaMismatch");
        Assert.Empty(f.Sequence.ReceivedCalls());
    }

    [Theory]
    [InlineData("五專(日間)")]
    [InlineData("五專(日間部)")]
    public void CP950_passthrough_and_actual_count_sequence(string system)
    {
        var f = SqlFixture();
        f.Sequence.GetsysKey(f.Context, "SEQ_RPT", 1).Returns(["000000000065"]);
        DataTable? sent = null;
        f.Context.When(x => x.BulkInsert(Arg.Any<DataTable>())).Do(x => sent = x.Arg<DataTable>().Copy());
        var r = new SqlMoeLectureInfoPersistence(f.Factory, f.Sequence).Commit(new(false, "source", [Plan()with { SystemId = system }]), Context().Request with { DryRun = false, Target = ReportPersistenceTarget.Mssql });
        Assert.Equal(1, r.CommittedRowCount);
        Assert.NotNull(sent);
        Assert.Equal(system, sent.Rows[0]["SYSTEM_ID"]);
        Assert.Equal("000000000065", sent.Rows[0]["LECTURE_INFO_KEY"]);
        f.Context.Received(1).Commit();
    }

    [Theory]
    [InlineData("五專(日間部甲)")]
    [InlineData("😀")]
    public void CP950_overflow_or_unrepresentable_reject_before_sequence(string system)
    {
        var f = SqlFixture();
        var e = Assert.Throws<AccountingImportException>(() => new SqlMoeLectureInfoPersistence(f.Factory, f.Sequence).Commit(new(false, "source", [Plan()with { SystemId = system }]), Context().Request with { DryRun = false, Target = ReportPersistenceTarget.Mssql }));
        Assert.Contains(e.Issues, x => x.Code == "TargetTextEncodingMismatch");
        Assert.Empty(f.Sequence.ReceivedCalls());
    }

    [Fact]
    public void Warning_name_mismatch_keeps_row_and_success()
    {
        var source = Source();
        source = source with
        {
            Rows = [source.Rows[0] with
            {
                CurrentName = "別校"
            }

            ]
        };
        var ruled = Rules(source);
        Assert.Contains(ruled.Issues ?? [], x => x.Code == "WarningSchoolNameMismatch");
        Assert.Single(ruled.Rows);
        var shaped = new MoeLectureInfoShapeTargetStage(Context()).Execute(ruled);
        var plan = new MoeLectureInfoPrepareWriteStage(Context()).Execute(shaped);
        var persistence = Substitute.For<IMoeLectureInfoPersistence>();
        persistence.Commit(Arg.Any<MoeLectureInfoWritePlan>(), Arg.Any<ImportRequest>()).Returns(new MoeLectureInfoPersistenceResult("json", 1, 0, null, false));
        var committed = new MoeLectureInfoCommitStage(persistence, Context()).Execute(plan);
        var result = new MoeLectureInfoProjectResultStage(Context()).Execute(committed);
        Assert.True(result.Success);
        Assert.Contains(result.Issues, x => x.Code == "WarningSchoolNameMismatch");
    }

    [Fact]
    public void Warning_mixed_period_keeps_first_retained_period()
    {
        var s = Source();
        var first = s.Rows[0];
        var other = first with
        {
            UniversityKey = "U2",
            PeriodKey = "OLD",
            Cells = first.Cells.Select(c => c.Column == 0 ? c with { Value = "113" } : c).ToArray()
        };
        var r = Rules(s with { Rows = [first, other] });
        Assert.Contains(r.Issues ?? [], x => x.Code == "WarningMixedPeriod");
        Assert.All(r.Rows, x => Assert.Equal("P1141", x.PeriodKey));
    }

    [Fact]
    public void Name_query_uses_legacy_mtl_authority_without_trim()
    {
        var f = Substitute.For<IDbConnectionFactory>();
        var c = Substitute.For<IDbConnection>();
        c.State.Returns(ConnectionState.Open);
        f.CreateConnection().Returns(c);
        var cmd = Substitute.For<IDbCommand>();
        c.CreateCommand().Returns(cmd);
        cmd.CreateParameter().Returns(_ => new Microsoft.Data.SqlClient.SqlParameter());
        cmd.Parameters.Returns(Substitute.For<IDataParameterCollection>());
        cmd.ExecuteScalar().Returns("正確校名");
        var actual = new DapperMoeLectureInfoCurrentSchoolQueryService(f).GetCurrentName("0001");
        Assert.Equal("正確校名", actual);
        Assert.Contains("dbo.SBRD_UNIVERSITY_MTL", cmd.CommandText);
        Assert.Contains("'Reg','Rel','Tech'", cmd.CommandText);
        Assert.DoesNotContain("TRIM", cmd.CommandText);
    }

    [Fact]
    public void Read_materializes_name_separate_from_key()
    {
        var q = Workbook();
        var c = Substitute.For<IMoeLectureInfoCurrentSchoolQueryService>();
        c.GetCurrentName("1").Returns("名稱來源");
        var row = Assert.Single(Reader(q, c: c).Execute(q).Rows);
        Assert.Equal("名稱來源", row.CurrentName);
    }

    [Theory]
    [InlineData(false, "u.UNIVERSITY_ID COLLATE Latin1_General_100_BIN2=@Id")]
    [InlineData(true, "STAT_UNIVERSITY_ID COLLATE Latin1_General_100_BIN2=@Id")]
    public void Exact_ID_query_requires_ordinal_comparison(bool name, string expected)
    {
        var f = Substitute.For<IDbConnectionFactory>();
        var c = Substitute.For<IDbConnection>();
        c.State.Returns(ConnectionState.Open);
        f.CreateConnection().Returns(c);
        var cmd = Substitute.For<IDbCommand>();
        c.CreateCommand().Returns(cmd);
        cmd.CreateParameter().Returns(_ => new Microsoft.Data.SqlClient.SqlParameter());
        cmd.Parameters.Returns(Substitute.For<IDataParameterCollection>());
        cmd.ExecuteScalar().Returns(name ? (object)"校" : 0);
        var query = new DapperMoeLectureInfoCurrentSchoolQueryService(f);
        if (name)
            query.GetCurrentName("aBC1");
        else
            query.IsCurrent("aBC1");
        Assert.Contains(expected, cmd.CommandText);
    }

    [Fact]
    public void Current_query_supports_unicode_whitespace_Trim()
    {
        var f = Substitute.For<IDbConnectionFactory>();
        var c = Substitute.For<IDbConnection>();
        c.State.Returns(ConnectionState.Open);
        f.CreateConnection().Returns(c);
        var cmd = Substitute.For<IDbCommand>();
        c.CreateCommand().Returns(cmd);
        cmd.CreateParameter().Returns(_ => new Microsoft.Data.SqlClient.SqlParameter());
        cmd.Parameters.Returns(Substitute.For<IDataParameterCollection>());
        cmd.ExecuteScalar().Returns(0);
        new DapperMoeLectureInfoCurrentSchoolQueryService(f).IsCurrent("0001");
        Assert.Contains("NCHAR(12288)", cmd.CommandText);
        Assert.Contains("NCHAR(160)", cmd.CommandText);
        Assert.Contains("NCHAR(9)", cmd.CommandText);
        Assert.Contains(" FROM m.UNIVERSITY_STATE COLLATE Latin1_General_100_BIN2)", cmd.CommandText);
    }

    public void Dispose()
    {
        if (Directory.Exists(dir))
            Directory.Delete(dir, true);
    }
}
