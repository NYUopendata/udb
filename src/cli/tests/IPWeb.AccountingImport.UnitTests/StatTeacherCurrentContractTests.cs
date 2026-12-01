using System.Data;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.ReportImport.Cli.Accounting;
using IPWeb.ReportImport.Cli.CommandLine;
using IPWeb.ReportImport.Cli.Infrastructure.Batch;
using IPWeb.ReportImport.Cli.Infrastructure.Database;
using IPWeb.ReportImport.Cli.Infrastructure.Persistence;
using IPWeb.ReportImport.Cli.Teacher;
using NSubstitute;

namespace IPWeb.AccountingImport.UnitTests;

/// <summary>契約 teacher-stat-current：教1（教師系列）、教5、教6 統計處當期路徑（2026-12-01 使用者決定）。</summary>
public sealed class StatTeacherCurrentContractTests
{
    private const string Integration = StatTeacherCurrentContract.Integration;
    private const string Ratio = StatTeacherCurrentContract.Ratio;
    private const string Growth = StatTeacherCurrentContract.Growth;

    private static string? School(string id) => id switch
    {
        "0001" => "000000000001",
        "1085" => "000000001085",
        "1R10" => "00000000IR10",
        "9999" => throw new InvalidOperationException("兩筆現行校"),
        _ => null
    };

    private static string? Ulist(string year) => year == "115" ? "0000221BCEF0" : null;
    private static string? HeipUnified(string year) => year == "115" ? "0000221BCEF0" : null;
    private static string? HeipOld(string year) => year == "115" ? "000013365FA4" : null;

    private static WorksheetRow Row(int number, params string[] cells) => new(number, cells);

    private static StatCurrentPlan PrepareIntegration(Func<string, string?> heip, params WorksheetRow[] rows)
        => StatTeacherCurrentContract.Prepare(Integration, StatTeacherCurrentContract.IntegrationHeaders, rows, School, Ulist, heip);

    private static WorksheetRow Teacher(int number, string regular = "專任", string rank = "教授", string age = "40歲至未滿45歲",
        string count = "3", string department = "01111001", string gender = "F", string year = "115", string school = "0001")
        => Row(number, year, "公立", "一般大學", school, "國立政治大學", department, "教育學系", regular, "000", "中華民國",
            "編制內", age, "博士", "一般教師", rank, gender, count);

    // ---- 教1 ----

    [Fact]
    public void Integration_maps_values_like_114_and_uses_unified_period_key()
    {
        var plan = PrepareIntegration(HeipUnified, Teacher(3), Teacher(4, regular: "兼任", rank: "副教授", age: "65歲以上", gender: "M", department: ""));
        Assert.Empty(plan.Issues);
        Assert.Equal(115, plan.Year);
        Assert.Equal("0000221BCEF0", plan.PeriodKey);
        Assert.Equal("STAT_TEACHER_INTEGATION_STATISTICS", plan.Spec.Table);
        Assert.Equal("STAT_TEACHER_KEY", plan.Spec.KeyColumn);
        Assert.Equal([1, "0000221BCEF0", "STAT", "000000000001", "01111001", "教育學系", "000", "In", 4045, "Full", "D", "Normal", "Prof", "Female", 3, "Y", "N"],
            plan.Rows[0].Values);
        Assert.Equal([1, "0000221BCEF0", "STAT", "000000000001", "N/A", "教育學系", "000", "In", 6500, "Part", "D", "Normal", "AP", "Male", 3, "Y", "N"],
            plan.Rows[1].Values);
    }

    [Fact]
    public void Integration_rejects_period_key_that_differs_between_ulist_and_heip()
    {
        var plan = PrepareIntegration(HeipOld, Teacher(3));
        Assert.Contains(plan.Issues, i => i.Code == "PeriodKeyMismatch" && i.SourceRowNumber == 3);
        Assert.Empty(plan.Rows);
        Assert.Null(plan.PeriodKey);
    }

    [Fact]
    public void Integration_rejects_missing_period()
    {
        var plan = PrepareIntegration(HeipUnified, Teacher(3, year: "116"));
        Assert.Contains(plan.Issues, i => i.Code == "PeriodNotFound");
    }

    [Theory]
    [InlineData("rank", "專任教授")]
    [InlineData("age", "70歲")]
    [InlineData("gender", "X")]
    [InlineData("regular", "約聘")]
    public void Integration_unknown_values_are_issues_instead_of_legacy_defaults(string field, string value)
    {
        var row = field switch
        {
            "rank" => Teacher(3, rank: value),
            "age" => Teacher(3, age: value),
            "gender" => Teacher(3, gender: value),
            _ => Teacher(3, regular: value)
        };
        var plan = PrepareIntegration(HeipUnified, row);
        Assert.Contains(plan.Issues, i => i.Code == "ValueInvalid" && i.RawValue == value);
        Assert.Empty(plan.Rows);
    }

    [Theory]
    [InlineData("")]
    [InlineData("-1")]
    [InlineData("1.5")]
    public void Integration_invalid_count_is_issue(string count)
        => Assert.Contains(PrepareIntegration(HeipUnified, Teacher(3, count: count)).Issues, i => i.Code == "NumberInvalid");

    [Fact]
    public void Integration_duplicate_unique_key_is_issue()
    {
        var plan = PrepareIntegration(HeipUnified, Teacher(3, count: "1"), Teacher(4, count: "2"));
        Assert.Contains(plan.Issues, i => i.Code == "DuplicateKey" && i.SourceRowNumber == 4);
    }

    [Fact]
    public void Integration_header_order_must_match_contract()
    {
        var headers = StatTeacherCurrentContract.IntegrationHeaders.ToArray();
        (headers[1], headers[7]) = (headers[7], headers[1]);
        var plan = StatTeacherCurrentContract.Prepare(Integration, headers, [Teacher(3)], School, Ulist, HeipUnified);
        Assert.Contains(plan.Issues, i => i.Code == "HeaderMismatch");
    }

    // ---- 教5 ----

    [Fact]
    public void Ratio_year_from_data_and_ratio_rounded_to_two_places()
    {
        var plan = StatTeacherCurrentContract.Prepare(Ratio, StatTeacherCurrentContract.RatioHeaders,
            [Row(4, "115", "公立", "一般大學", "0001", "國立政治大學", "15018", "724", "20.743093922650999")], School);
        Assert.Empty(plan.Issues);
        Assert.Equal(115, plan.Year);
        Assert.Null(plan.PeriodKey);
        Assert.Equal([1, 115, "STAT", "000000000001", 15018, 724, 20.74m, "Y", "N"], plan.Rows[0].Values);
    }

    [Theory]
    [InlineData("9.5749999999999993", "9.58")]   // 0144 國立臺灣戲曲學院 383/40：Excel 儲存值 17 位，顯示 9.58
    [InlineData("20.743093922650999", "20.74")]
    [InlineData("12", "12")]
    [InlineData("6.714285714285", "6.71")]
    [InlineData("9.574", "9.57")]
    public void Ratio_is_rounded_from_fifteen_significant_digits_like_excel_display(string source, string expected)
    {
        var plan = StatTeacherCurrentContract.Prepare(Ratio, StatTeacherCurrentContract.RatioHeaders,
            [Row(4, "115", "公立", "一般大學", "0001", "國立政治大學", "383", "40", source)], School);
        Assert.Empty(plan.Issues);
        Assert.Equal(decimal.Parse(expected, System.Globalization.CultureInfo.InvariantCulture), plan.Rows[0].Values[6]);
    }

    [Theory]
    [InlineData("0", "0")]
    [InlineData("1.2345499999999999", "1.2346")]   // 未取 15 位會得 1.2345；15 位為 1.23455 → 1.2346
    [InlineData("-0.96021947873799729", "-0.9602")]
    [InlineData("133.33333333333331", "133.3333")]
    public void Growth_rate_is_rounded_from_fifteen_significant_digits(string source, string expected)
    {
        var plan = StatTeacherCurrentContract.Prepare(Growth, Growth115,
            [Row(5, "公立", "一般大學", "國立政治大學", "1", "1", "1", "1", source, "0", "0", "0001")], School);
        Assert.Empty(plan.Issues);
        Assert.Equal(decimal.Parse(expected, System.Globalization.CultureInfo.InvariantCulture), plan.Rows[0].Values[9]);
    }

    [Fact]
    public void Ratio_mixed_years_and_duplicate_schools_are_rejected()
    {
        var mixed = StatTeacherCurrentContract.Prepare(Ratio, StatTeacherCurrentContract.RatioHeaders,
        [
            Row(4, "115", "公立", "一般大學", "0001", "國立政治大學", "1", "1", "1"),
            Row(5, "114", "私立", "一般大學", "1085", "馬偕醫學大學", "1", "1", "1")
        ], School);
        Assert.Contains(mixed.Issues, i => i.Code == "YearMixed");
        var duplicate = StatTeacherCurrentContract.Prepare(Ratio, StatTeacherCurrentContract.RatioHeaders,
        [
            Row(4, "115", "公立", "一般大學", "0001", "國立政治大學", "1", "1", "1"),
            Row(5, "115", "公立", "一般大學", "0001", "國立政治大學", "2", "1", "2")
        ], School);
        Assert.Contains(duplicate.Issues, i => i.Code == "DuplicateKey");
    }

    [Theory]
    [InlineData("8888", "SchoolNotFound")]
    [InlineData("9999", "SchoolAmbiguous")]
    [InlineData("10011", "SchoolCodeInvalid")]
    public void School_lookup_failures_are_issues(string school, string code)
    {
        var plan = StatTeacherCurrentContract.Prepare(Ratio, StatTeacherCurrentContract.RatioHeaders,
            [Row(4, "115", "公立", "一般大學", school, "某校", "1", "1", "1")], School);
        Assert.Contains(plan.Issues, i => i.Code == code && i.SchoolId == school);
    }

    // ---- 教6 ----

    private static readonly string[] Growth115 = StatTeacherCurrentContract.GrowthHeaders(115);

    [Fact]
    public void Growth_year_comes_from_headers_and_blank_or_dash_become_zero()
    {
        var plan = StatTeacherCurrentContract.Prepare(Growth, Growth115,
        [
            Row(5, "私立", "一般大學", "馬偕醫學大學", "137", "136", "", "", "0.73529411764705876", "-", "-", "1085"),
            Row(6, "私立", "宗教研修", "福智佛教學院", "7", "7", "3", "", "0", "133.33333333333331", "-", "1R10")
        ], School);
        Assert.Empty(plan.Issues);
        Assert.Equal(115, plan.Year);
        Assert.Equal([1, 115, "STAT", "000000001085", "Full", 137, 136, 0, 0, 0.7353m, 0m, 0m, "Y", "N"], plan.Rows[0].Values);
        Assert.Equal([1, 115, "STAT", "00000000IR10", "Full", 7, 7, 3, 0, 0m, 133.3333m, 0m, "Y", "N"], plan.Rows[1].Values);
        Assert.All(plan.Rows.SelectMany(r => r.Values), v => Assert.NotNull(v));
    }

    [Fact]
    public void Growth_headers_must_be_consecutive_years()
    {
        Assert.Equal(115, StatTeacherCurrentContract.GrowthYear(Growth115));
        var broken = Growth115.ToArray();
        broken[5] = "專任教師數112學年";
        Assert.Null(StatTeacherCurrentContract.GrowthYear(broken));
        var plan = StatTeacherCurrentContract.Prepare(Growth, broken,
            [Row(5, "公立", "一般大學", "國立政治大學", "1", "1", "1", "1", "0", "0", "0", "0001")], School);
        Assert.Contains(plan.Issues, i => i.Code == "HeaderMismatch");
    }

    [Theory]
    [InlineData(3, "x")]
    [InlineData(4, "-3")]
    [InlineData(8, "abc")]
    public void Growth_non_numeric_values_other_than_blank_or_dash_are_rejected(int column, string value)
    {
        var cells = new[] { "公立", "一般大學", "國立政治大學", "1", "1", "1", "1", "0", "0", "0", "0001" };
        cells[column] = value;
        var plan = StatTeacherCurrentContract.Prepare(Growth, Growth115, [Row(5, cells)], School);
        Assert.Contains(plan.Issues, i => i.Code == "NumberInvalid" && i.RawValue == value);
    }

    // ---- 設定檔 ----

    [Fact]
    public void Current_source_configs_declare_contract_headers_and_STAT()
    {
        foreach (var (code, id, headers) in new[]
                 {
                     ("T01", "teacher-stat-teacher-integration-current-stat", StatTeacherCurrentContract.IntegrationHeaders),
                     ("T05", "teacher-student-ratio-current-stat", StatTeacherCurrentContract.RatioHeaders),
                     ("T06", "teacher-growth-rate-current-stat", Growth115)
                 })
        {
            var config = Path.Combine(RepoCli(), "config", "current-source", "1151130", $"STAT-{code}.json");
            using var doc = System.Text.Json.JsonDocument.Parse(File.ReadAllText(config));
            var mapping = doc.RootElement.GetProperty("mappings")[0];
            Assert.Equal(headers, mapping.GetProperty("headers").EnumerateArray().Select(x => x.GetString()));
            Assert.Equal("STAT", mapping.GetProperty("target").GetProperty("dataSource").GetString());
            Assert.Equal(id, mapping.GetProperty("id").GetString());
        }
    }

    private static string RepoCli()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "IPWeb.ReportImport.slnx"))) dir = dir.Parent;
        return dir?.FullName ?? throw new DirectoryNotFoundException("IPWeb.ReportImport.slnx");
    }

    // ---- 批次寫入 ----

    private sealed class Fixture : IDisposable
    {
        public readonly string Manifest = Path.Combine(Path.GetTempPath(), $"stat-{Guid.NewGuid():N}.manifest.json");
        public readonly IAccountingDbContext Context = Substitute.For<IAccountingDbContext>();
        public readonly IAccountingDbContextFactory Factory = Substitute.For<IAccountingDbContextFactory>();
        public readonly IReportBatchService Batch = Substitute.For<IReportBatchService>();
        public readonly ISysSequenceService Sequence = Substitute.For<ISysSequenceService>();
        public DataTable? Inserted;

        public Fixture(bool migrated = true)
        {
            File.WriteAllText(Manifest, """{"sourcePath":"/x/TO平台_115學年公開指標資料_(教師類).xlsx","sourceSha256":"ee82d697a0fec208534dce660c2ba219649d28c5325c7465fc35c62a87828b83"}""");
            Factory.Create().Returns(Context);
            Batch.HasBatchColumn(Context, Arg.Any<string>()).Returns(migrated);
            Batch.HasChildBatchColumn(Context, Arg.Any<string>()).Returns(false);
            Batch.Begin(Context, Arg.Any<ReportBatchStart>()).Returns(c => new ReportBatchHandle(1170, c.Arg<ReportBatchStart>().RawTable, ["K"]));
            Batch.ResolveReportPeriod(Context, "0000221BCEF0").Returns((115, (int?)1));
            Sequence.GetsysKey(Context, "SEQ_RPT", Arg.Any<int>()).Returns(c => Enumerable.Range(0, c.ArgAt<int>(2)).Select(i => (0x30 + i).ToString("X12")).ToArray());
            Context.When(c => c.BulkInsert(Arg.Any<DataTable>())).Do(c => Inserted = c.Arg<DataTable>());
        }

        public StatTeacherCurrentPersistence Persistence()
            => new(Factory, Sequence, Batch, Manifest, () => new DateTime(2026, 12, 1, 10, 0, 0));

        public void Dispose() => File.Delete(Manifest);
    }

    [Fact]
    public void Commit_growth_writes_zero_for_blank_keys_and_batch_id_in_one_transaction()
    {
        using var f = new Fixture();
        var plan = StatTeacherCurrentContract.Prepare(Growth, Growth115,
            [Row(5, "私立", "一般大學", "馬偕醫學大學", "137", "136", "", "", "0.7", "-", "-", "1085")], School);
        var result = f.Persistence().Commit(plan);
        Assert.Equal(1170, result.BatchId);
        f.Batch.Received(1).Begin(f.Context, Arg.Is<ReportBatchStart>(s =>
            s.RawTable == "STAT_REGULAR_TEACHER_GROWTH_RATE" && s.Year == 115 && s.Semester == null && s.DataSource == "STAT"
            && s.SourceFileName == "TO平台_115學年公開指標資料_(教師類).xlsx"));
        f.Batch.Received(1).Complete(f.Context, Arg.Is<ReportBatchHandle>(h => h.BatchId == 1170), 1);
        f.Context.Received(1).Commit();
        var row = f.Inserted!.Rows[0];
        Assert.Equal("dbo.STAT_REGULAR_TEACHER_GROWTH_RATE", f.Inserted.TableName);
        Assert.Equal("000000000030", row["TEACHER_GROWTH_RATE_KEY"]);
        Assert.Equal(0, row["NEARLY_2_TEACHER_COUNT"]);
        Assert.Equal(0m, row["NEARLY_1_GROWTH_RATE"]);
        Assert.DoesNotContain(f.Inserted.Columns.Cast<DataColumn>(), c => row[c] is DBNull);
        Assert.Equal(1170L, row["BATCH_ID"]);
        Assert.Equal("N", row["ACTIVE"]);
        Assert.Equal("2026/12/01 10:00:00", row["TRX_DATE"]);
        Assert.False(f.Inserted.Columns.Contains("RPT_SEQ"));
    }

    [Fact]
    public void Commit_integration_batch_period_is_semester_one_of_resolved_key()
    {
        using var f = new Fixture();
        f.Persistence().Commit(PrepareIntegration(HeipUnified, Teacher(3)));
        f.Batch.Received(1).Begin(f.Context, Arg.Is<ReportBatchStart>(s =>
            s.RawTable == "STAT_TEACHER_INTEGATION_STATISTICS" && s.Year == 115 && s.Semester == 1));
        Assert.Equal("0000221BCEF0", f.Inserted!.Rows[0]["RPT_MST_KEY"]);
    }

    [Fact]
    public void Commit_integration_rejects_period_that_resolves_to_other_year()
    {
        using var f = new Fixture();
        f.Batch.ResolveReportPeriod(f.Context, "0000221BCEF0").Returns((114, (int?)1));
        var ex = Assert.Throws<AccountingImportException>(() => f.Persistence().Commit(PrepareIntegration(HeipUnified, Teacher(3))));
        Assert.Contains(ex.Issues, i => i.Code == "BatchPeriodMismatch");
        f.Context.DidNotReceive().BulkInsert(Arg.Any<DataTable>());
    }

    [Fact]
    public void Commit_refuses_unmigrated_table_without_allocating_or_writing()
    {
        using var f = new Fixture(migrated: false);
        var plan = StatTeacherCurrentContract.Prepare(Ratio, StatTeacherCurrentContract.RatioHeaders,
            [Row(4, "115", "公立", "一般大學", "0001", "國立政治大學", "1", "1", "1")], School);
        var ex = Assert.Throws<AccountingImportException>(() => f.Persistence().Commit(plan));
        Assert.Contains(ex.Issues, i => i.Code == "BatchNotMigrated");
        f.Sequence.DidNotReceive().GetsysKey(Arg.Any<IAccountingDbContext>(), Arg.Any<string>(), Arg.Any<int>());
        f.Context.DidNotReceive().BulkInsert(Arg.Any<DataTable>());
        f.Context.DidNotReceive().Commit();
    }

    [Fact]
    public void Commit_refuses_plan_with_issues()
    {
        using var f = new Fixture();
        var plan = PrepareIntegration(HeipOld, Teacher(3));
        Assert.Throws<InvalidOperationException>(() => f.Persistence().Commit(plan));
        f.Factory.DidNotReceive().Create();
    }

    [Fact]
    public void Commit_does_not_commit_when_completion_check_fails()
    {
        using var f = new Fixture();
        f.Batch.When(b => b.Complete(f.Context, Arg.Any<ReportBatchHandle>(), Arg.Any<long>()))
            .Do(_ => throw new AccountingImportException([new("BatchRowCountMismatch", "x", null, null)]));
        var plan = StatTeacherCurrentContract.Prepare(Ratio, StatTeacherCurrentContract.RatioHeaders,
            [Row(4, "115", "公立", "一般大學", "0001", "國立政治大學", "1", "1", "1")], School);
        Assert.Throws<AccountingImportException>(() => f.Persistence().Commit(plan));
        f.Context.DidNotReceive().Commit();
    }

    // ---- 命令 ----

    [Theory]
    [InlineData("--source moe --file a.normalized.xlsx --manifest a.manifest.json --config c.json --target mssql")]
    [InlineData("--source stat --file a.normalized.xlsx --manifest a.manifest.json --config c.json --target json")]
    [InlineData("--source stat --file a.normalized.xlsx --manifest a.manifest.json --config c.json --target mssql --output x.json")]
    [InlineData("--source stat --file a.normalized.xlsx --target mssql")]
    public void Command_usage_errors_return_64(string joined)
    {
        var output = new StringWriter(); var error = new StringWriter();
        Assert.Equal(64, CurrentStatTeacherImportCommand.Run([Ratio, "import", .. joined.Split(' ')], output, error));
        Assert.Equal("", output.ToString());
    }

    [Fact]
    public void Command_failure_output_always_carries_issues_array()
    {
        var output = new StringWriter(); var error = new StringWriter();
        var code = CurrentStatTeacherImportCommand.Run([Growth, "import", "--source", "stat", "--file", "/nonexistent/a.normalized.xlsx",
            "--manifest", "/nonexistent/a.manifest.json", "--config", "/nonexistent/c.json", "--target", "mssql"], output, error);
        Assert.Equal(2, code);
        using var doc = System.Text.Json.JsonDocument.Parse(output.ToString());
        Assert.False(doc.RootElement.GetProperty("success").GetBoolean());
        Assert.Equal(System.Text.Json.JsonValueKind.Array, doc.RootElement.GetProperty("issues").ValueKind);
    }

    [Fact]
    public void Command_supports_exactly_the_three_stat_teacher_commands()
        => Assert.Equal([Integration, Ratio, Growth], CurrentStatTeacherImportCommand.Commands);
}
