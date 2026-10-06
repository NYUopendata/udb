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
public sealed class MoeTuitionFeeStandardTests : IDisposable
{
    private readonly string dir = Path.Combine(Path.GetTempPath(), "school12-tests-" + Guid.NewGuid().ToString("N"));
    private const string Header = "日間學制學士班學雜費收費基準醫學系";
    private static AccountingSeedPipelineContext Context() => new(new("stub.xlsx", null, true, "json", null, ReportPersistenceTarget.Json, "new.json"));
    private static MoeTuitionFeeStandardSource Source(string fee = "12", string year = "114", string path = "高教.xlsx", string key = "UNI-0001") => new(path, new Dictionary<int, string> { { 0, "學年度" }, { 1, "學校代碼" }, { 2, Header } }, [new(2, [new(0, year), new(1, "0001"), new(2, fee)], key)], "2026/10/05 12:34:56");
    private static MoeTuitionFeeStandardRuled Rules(MoeTuitionFeeStandardSource s) => new MoeTuitionFeeStandardApplyBusinessRulesStage(Context()).Execute(new(s));
    [Theory]
    [InlineData("日間學制學士班學雜費收費基準醫學系", "DB1")]
    [InlineData("日間學制學士班學雜費收費基準牙醫學系", "DB2")]
    [InlineData("日間學制學士班學雜費收費基準醫學院", "DB3")]
    [InlineData("日間學制學士班學雜費收費基準工學院", "DB4")]
    [InlineData("日間學制學士班學雜費收費基準理農學院", "DB5")]
    [InlineData("日間學制學士班學雜費收費基準商學院", "DB6")]
    [InlineData("日間學制學士班學雜費收費基準文法學院", "DB7")]
    [InlineData("日間學制學士班學雜費收費基準其他", "DB8")]
    [InlineData("日間學制副學士班學雜費收費基準(五專後2年、二專)工業類", "D21")]
    [InlineData("日間學制副學士班學雜費收費基準(五專後2年、二專)商管類", "D22")]
    [InlineData("日間學制副學士班學雜費收費基準(五專後2年、二專)醫護類", "D23")]
    [InlineData("日間學制副學士班學雜費收費基準(五專後2年、二專)其他", "D24")]
    [InlineData("日間學制副學士班學雜費收費基準(五專後2年、二專)護理類", "D25")]
    [InlineData("日間學制副學士班學雜費收費基準(五專後2年、二專)衛生類", "D26")]
    [InlineData("日間學制副學士班學雜費收費基準(五專後2年、二專)家事類", "D27")]
    [InlineData("日間學制副學士班學雜費收費基準(五專後2年、二專)商業類", "D28")]
    [InlineData("日間學制副學士班學雜費收費基準(五專後2年、二專)農業與食品類", "D29")]
    [InlineData("日間學制副學士班學雜費收費基準(五專後2年、二專)餐旅類", "D30")]
    [InlineData("日間學制副學士班學雜費收費基準(五專後2年、二專)藝術與設計類", "D31")]
    public void Classification_maps_each_header(string header, string code)
    {
        var s = Source()with
        {
            Headers = new Dictionary<int, string>
            {
                {
                    0,
                    "學年度"
                },
                {
                    1,
                    "學校代碼"
                },
                {
                    2,
                    header
                }
            }
        };
        Assert.Equal(code, Assert.Single(Assert.Single(Rules(s).Rows).Fees).Key);
    }

    [Theory]
    [InlineData("", "")]
    [InlineData("NULL", "NULL")]
    [InlineData("0", "0")]
    [InlineData("12~34", "12~34")]
    [InlineData(" 理數 字 ", "理數 字")]
    public void Fee_text_preserved(string raw, string expected) => Assert.Equal(expected, Assert.Single(Assert.Single(Rules(Source(raw)).Rows).Fees).Value);
    [Theory]
    [InlineData("高教.xlsx", "HEDB")]
    [InlineData("高教技專.xlsx", "TVEDB")]
    [InlineData("高教技專統計處.xlsx", "STAT")]
    [InlineData("/教育部/高教技專統計處.xlsx", "MOE")]
    [InlineData("none", "")]
    public void Source_full_path_last_match(string path, string expected) => Assert.Equal(expected, Rules(Source(path: path)).DataSource);
    [Theory]
    [InlineData("-1", -1)]
    [InlineData(" +114 ", 114)]
    [InlineData("2147483647", 2147483647)]
    public void Year_is_Int32(string raw, int expected) => Assert.Equal(expected, Assert.Single(Rules(Source(year: raw)).Rows).Year);
    [Theory]
    [InlineData("1.5")]
    [InlineData("2147483648")]
    [InlineData("")]
    public void Invalid_year_rejected(string raw) => Assert.Throws<AccountingImportException>(() => Rules(Source(year: raw)));
    [Fact]
    public void Missing_lookup_empty_key_preserved() => Assert.Equal("", Assert.Single(Rules(Source(key: "")).Rows).UniversityKey);
    [Fact]
    public void Present_empty_and_absent_are_distinct()
    {
        var source = Source()with
        {
            Headers = new Dictionary<int, string>
            {
                {
                    0,
                    "學年度"
                },
                {
                    1,
                    "學校代碼"
                },
                {
                    2,
                    Header
                },
                {
                    3,
                    "日間學制學士班學雜費收費基準牙醫學系"
                }
            },
            Rows = [new(2, [new(0, "114"), new(1, "0001"), new(2, "", true)], "")]
        };
        Assert.Equal("", Assert.Single(Assert.Single(Rules(source).Rows).Fees).Value);
    }

    [Fact]
    public void Semantic_indices_do_not_apply_original_Excel_blank_tail_rule()
    {
        var s = Source()with
        {
            Headers = new Dictionary<int, string>
            {
                {
                    0,
                    "學年度"
                },
                {
                    1,
                    "學校代碼"
                },
                {
                    2,
                    Header
                },
                {
                    7,
                    "日間學制學士班學雜費收費基準牙醫學系"
                },
                {
                    8,
                    "日間學制學士班學雜費收費基準其他"
                }
            },
            Rows = [new(2, [new(0, "114"), new(1, "0001"), new(2, "1"), new(7, "", true), new(8, "2")], "")]
        };
        Assert.Equal(3, Assert.Single(Rules(s).Rows).Fees.Count);
    }

    [Theory]
    [InlineData("duplicate")]
    [InlineData("missing-year")]
    [InlineData("no-classification")]
    public void Invalid_headers_fail(string kind)
    {
        var h = new Dictionary<int, string>
        {
            {
                0,
                "學年度"
            },
            {
                1,
                "學校代碼"
            },
            {
                2,
                Header
            }
        };
        if (kind == "duplicate")
            h[3] = Header;
        if (kind == "missing-year")
            h.Remove(0);
        if (kind == "no-classification")
            h.Remove(2);
        Assert.Throws<AccountingImportException>(() => new MoeTuitionFeeStandardValidateStage(Context()).Execute(Source()with { Headers = h }));
    }

    [Fact]
    public void Shape_preserves_duplicate_order()
    {
        var input = new MoeTuitionFeeStandardRuled("source", "MOE", "2026/10/05 12:34:56", [new(114, "K", [new("DB2", "0"), new("DB1", "2")]), new(114, "K", [new("DB2", "0")])]);
        var rows = new MoeTuitionFeeStandardShapeTargetStage(Context()).Execute(input).Rows;
        Assert.Equal(new[] { "DB2", "DB1", "DB2" }, rows.Select(r => r.Classification));
    }

    [Fact]
    public void Prepare_audit_uses_materialized_timestamp()
    {
        var plan = new MoeTuitionFeeStandardPrepareWriteStage(Context()).Execute(new("source", "2026/10/05 12:34:56", [new(114, "MOE", "K", "DB1", "12")]));
        var row = Assert.Single(plan.Rows);
        Assert.Equal("2026/10/05 12:34:56", row.TrxDate);
        Assert.Equal((1, "Y", "N", "Robot", 1), (row.TuitionFeeStandardSerialKey, row.HaveData, row.Active, row.TrxUserKey, row.TrxUserSerialKey));
    }

    [Fact]
    public void DataTable_has_13_columns_nullable_fee()
    {
        using var t = MoeTuitionFeeStandardDataTable.Create([]);
        Assert.Equal(13, t.Columns.Count);
        Assert.True(t.Columns["FEE"]!.AllowDBNull);
        Assert.Equal(typeof(int), t.Columns["YEAR"]!.DataType);
    }

    private ImportRequest Workbook(string mode = "valid")
    {
        Directory.CreateDirectory(dir);
        var original = Path.Combine(dir, "高教.xlsx");
        var copy = Path.Combine(dir, "normalized.xlsx");
        var fee = mode == "blank-format" ? "" : mode == "format3-thousands" ? "1,234" : mode == "format3" ? "114" : "12";
        string[] rawHeaders = ["學年度", "學校代碼", Header];
        string[] flatHeaders = ["原始列號", "學年度", "學校代碼", "來源分類欄名", "費用"];
        void WriteBook(string path, string[] headers, string[] values)
        {
            using var document = SpreadsheetDocument.Create(path, DocumentFormat.OpenXml.SpreadsheetDocumentType.Workbook);
            var book = document.AddWorkbookPart(); book.Workbook = new Workbook();
            var worksheet = book.AddNewPart<WorksheetPart>(); var data = new SheetData(); worksheet.Worksheet = new Worksheet(data);
            for (var row = 1; row <= 2; row++)
            {
                var cells = row == 1 ? headers : values;
                data.Append(new Row(cells.Select((value, column) => new Cell { CellReference = $"{(char)('A' + column)}{row}", DataType = CellValues.InlineString, InlineString = new InlineString(new Text(value)) })) { RowIndex = (uint)row });
            }
            if (path == copy)
            {
                var cell = data.Elements<Row>().Last().Elements<Cell>().Last();
                if (mode == "formula") cell.CellFormula = new CellFormula("1+1");
                if (mode is "numeric-format" or "format3-fraction")
                { cell.InlineString = null; cell.DataType = CellValues.Number; cell.CellValue = new CellValue("1.5"); }
                if (mode == "merge") worksheet.Worksheet.Append(new MergeCells(new MergeCell { Reference = "A1:B1" }));
            }
            book.Workbook.Append(new Sheets(new Sheet { Id = book.GetIdOfPart(worksheet), SheetId = 1, Name = "data" }));
        }
        WriteBook(original, rawHeaders, ["114", "0001", fee]);
        WriteBook(copy, flatHeaders, ["2", "114", "0001", Header, fee]);
        string Hash(string p) => Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(p)));
        var config = Path.Combine(dir, "mapping.json");
        var mapping = new { id = "school-moe-tuition-fee-standard-hedb", fileNamePattern = ".*", sheetName = "data", sourceHeaders = new[] { rawHeaders }, headers = flatHeaders,
            unpivot = new { idColumns = new[] { 1, 2 }, valueColumns = new[] { 3 }, formulaPolicy = "reject", mergedPolicy = "reject", blankTailPolicy = "stop-when-blank-column-index-exceeds-physical-cell-count", numericFormats = new Dictionary<string, string> { ["0"] = "invariant-general", ["3"] = "integer-grouped", ["49"] = "text" } } };
        File.WriteAllText(config, JsonSerializer.Serialize(new { schema = "ipweb.school.normalization-config.v1", mappings = new[] { mapping } }));
        if (mode == "parent-symlink")
        {
            var link = Path.Combine(dir, "link"); Directory.CreateSymbolicLink(link, dir); original = Path.Combine(link, "高教.xlsx");
        }
        var manifest = Path.Combine(dir, "manifest.json");
        File.WriteAllText(manifest, JsonSerializer.Serialize(new { schema = "ipweb.school.normalized-sheet.v1", normalizationMode = "unpivot", sourcePath = original, sourceSha256 = Hash(original), sourceSheet = "data",
            configPath = config, configSha256 = Hash(config), configId = mapping.id, configMapping = mapping,
            outputPath = copy, outputSha256 = Hash(copy), outputSheet = "data", headers = flatHeaders, dataRowCount = 1, sourceRowCount = 1,
            sourceRowLedger = new[] { new { sourceRow = 2, idValues = new[] { "114", "0001" }, sourceValues = new[] { "114", "0001", fee },
                sourceCells = new[] { new { coordinate = "A2", column = 1, value = "114" }, new { coordinate = "B2", column = 2, value = "0001" }, new { coordinate = "C2", column = 3, value = fee } },
                outputs = new[] { new { outputRow = 2, sourceColumn = 3, sourceHeader = Header, value = fee } },
                omittedCells = new[] { new { coordinate = "A2", reason = "identity-column" }, new { coordinate = "B2", reason = "identity-column" } } } } }));
        if (mode == "hash") File.AppendAllText(copy, "bad");
        if (mode is "schema" or "outputPath" or "sourceSha256" or "outputSha256")
        {
            var metadata = System.Text.Json.Nodes.JsonNode.Parse(File.ReadAllText(manifest))!;
            metadata[mode] = "invalid"; File.WriteAllText(manifest, metadata.ToJsonString());
        }
        if (mode == "symlink") { File.Delete(copy); File.CreateSymbolicLink(copy, original); }
        return new(copy, null, true, "json", manifest, ReportPersistenceTarget.Json, Path.Combine(dir, "out.json"));
    }

    [Fact]
    public void Read_materializes_reference_and_clock_from_verified_inventory()
    {
        var req = Workbook();
        var q = Substitute.For<IUniversityQueryService>();
        q.GetUniversityKey("0001").Returns(new UniversityKeyDto("ORIGINAL", "Name"));
        var calls = 0;
        var actual = new MoeTuitionFeeStandardReadSourceStage(q, () =>
        {
            calls++;
            return new(2026, 10, 5, 12, 34, 56);
        }, new(req)).Execute(req);
        Assert.Equal("ORIGINAL", Assert.Single(actual.Rows).UniversityKey);
        Assert.Equal(1, calls);
        Assert.Equal("2026/10/05 12:34:56", actual.AuditDate);
        q.Received(1).GetUniversityKey("0001");
    }

    [Theory]
    [InlineData("hash")]
    [InlineData("formula")]
    [InlineData("merge")]
    [InlineData("schema")]
    [InlineData("outputPath")]
    [InlineData("sourceSha256")]
    [InlineData("outputSha256")]
    [InlineData("symlink")]
    [InlineData("numeric-format")]
    [InlineData("parent-symlink")]
    public void Invalid_source_fails_closed(string mode)
    {
        var req = Workbook(mode);
        Assert.Throws<AccountingImportException>(() => new MoeTuitionFeeStandardReadSourceStage(Substitute.For<IUniversityQueryService>(), () => DateTime.Now, new(req)).Execute(req));
    }

    [Fact]
    public void Lookup_failure_rejected()
    {
        var req = Workbook();
        var q = Substitute.For<IUniversityQueryService>();
        q.GetUniversityKey("0001").Returns(_ => throw new InvalidOperationException("ambiguous"));
        Assert.Throws<AccountingImportException>(() => new MoeTuitionFeeStandardReadSourceStage(q, () => DateTime.Now, new(req)).Execute(req));
    }

    [Fact]
    public void Json_emits_plan_without_database_effect()
    {
        Directory.CreateDirectory(dir);
        var path = Path.Combine(dir, "out.json");
        var req = new ImportRequest("source", null, true, "json", null, ReportPersistenceTarget.Json, path);
        var result = new JsonMoeTuitionFeeStandardPersistence().Commit(new(true, "source", [new(0, "", 1, 114, "MOE", "K", "DB1", null, "Y", "N", "2026/10/05 12:34:56", "Robot", 1)]), req);
        Assert.True(File.Exists(path));
        Assert.False(result.HasDatabaseSideEffects);
        Assert.Equal(1, result.PreparedRowCount);
    }

    [Fact]
    public void Json_refuses_existing_file()
    {
        Directory.CreateDirectory(dir);
        var path = Path.Combine(dir, "out.json");
        File.WriteAllText(path, "keep");
        var req = new ImportRequest("source", null, true, "json", null, ReportPersistenceTarget.Json, path);
        Assert.Throws<AccountingImportException>(() => new JsonMoeTuitionFeeStandardPersistence().Commit(new(true, "source", []), req));
        Assert.Equal("keep", File.ReadAllText(path));
    }

    [Fact]
    public void Sql_preview_rejected_before_context()
    {
        var factory = Substitute.For<IPWeb.AccountingImport.Cli.Infrastructure.Database.IAccountingDbContextFactory>();
        var seq = Substitute.For<ISysSequenceService>();
        Assert.Throws<AccountingImportException>(() => new SqlMoeTuitionFeeStandardPersistence(factory, seq).Commit(new(true, "source", []), Context().Request));
        factory.DidNotReceive().Create();
    }

    [Fact]
    public void Command_unknown_option_is_error()
    {
        Assert.Equal(64, IPWeb.AccountingImport.Cli.CommandLine.MoeTuitionFeeStandardCommand.Run(["moe-tuition-fee-standard", "import", "--bogus"], new StringWriter(), new StringWriter()));
    }

    [Theory]
    [InlineData("identity")]
    [InlineData("length")]
    [InlineData("nullable")]
    [InlineData("codepage")]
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
        using var expected = MoeTuitionFeeStandardDataTable.Create([]);
        for (var i = 0; i < expected.Columns.Count; i++)
        {
            var c = expected.Columns[i];
            var integer = c.DataType == typeof(int);
            actual.Rows.Add(c.ColumnName, integer ? "int" : "varchar", (short)(integer ? 4 : c.MaxLength), (byte)(integer ? 10 : 0), (byte)0, c.AllowDBNull, i == 0, integer ? 0 : 950);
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
            case "codepage":
                actual.Rows[1]["CodePage"] = 1252;
                break;
            case "order":
                actual.Rows[1]["Name"] = "OTHER";
                break;
            case "count":
                actual.Rows.RemoveAt(0);
                break;
            case "type":
                actual.Rows[7]["Type"] = "nvarchar";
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
        var error = Assert.Throws<AccountingImportException>(() => new SqlMoeTuitionFeeStandardPersistence(factory, sequence).Commit(new(false, "source", []), Context().Request with { Target = ReportPersistenceTarget.Mssql, DryRun = false }));
        Assert.Contains(error.Issues, i => i.Code == "TargetSchemaMismatch");
        sequence.DidNotReceive().GetsysKey(Arg.Any<IPWeb.AccountingImport.Cli.Infrastructure.Database.IAccountingDbContext>(), Arg.Any<string>(), Arg.Any<int>());
        context.DidNotReceive().BulkInsert(Arg.Any<System.Data.DataTable>());
    }

    [Fact]
    public void Normalized_explicit_blank_fee_preserves_empty_text()
    {
        var req = Workbook("blank-format");
        var actual = new MoeTuitionFeeStandardReadSourceStage(Substitute.For<IUniversityQueryService>(), () => DateTime.Now, new(req)).Execute(req);
        Assert.Equal("", Assert.Single(actual.Rows).Cells.Single(c => c.Column == 2).Value);
    }

    [Theory]
    [InlineData("format3", "114")]
    [InlineData("format3-thousands", "1,234")]
    public void Python_materialized_integer_display_is_not_reinterpreted(string mode, string expected)
    {
        var req = Workbook(mode);
        var source = new MoeTuitionFeeStandardReadSourceStage(Substitute.For<IUniversityQueryService>(), () => DateTime.Now, new(req)).Execute(req);
        Assert.Equal(expected, Assert.Single(source.Rows).Cells.Single(c => c.Column == 2).Value);
    }

    [Fact]
    public void Raw_numeric_cells_are_rejected_by_normalized_entry()
    {
        var req = Workbook("format3-fraction");
        Assert.Throws<AccountingImportException>(() => new MoeTuitionFeeStandardReadSourceStage(Substitute.For<IUniversityQueryService>(), () => DateTime.Now, new(req)).Execute(req));
    }

    public void Dispose()
    {
        if (Directory.Exists(dir))
            Directory.Delete(dir, true);
    }
}
