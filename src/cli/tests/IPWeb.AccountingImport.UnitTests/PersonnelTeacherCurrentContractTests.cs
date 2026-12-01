using System.Data;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.ReportImport.Cli.Accounting;
using IPWeb.ReportImport.Cli.CommandLine;
using IPWeb.ReportImport.Cli.Infrastructure.Batch;
using IPWeb.ReportImport.Cli.Infrastructure.Database;
using IPWeb.ReportImport.Cli.Teacher;
using NSubstitute;

namespace IPWeb.AccountingImport.UnitTests;

/// <summary>契約 teacher-personnel-current-moe：教14～教18 人事處當期路徑（2026-12-01 使用者決定）。</summary>
public sealed class PersonnelTeacherCurrentContractTests
{
    private const string Retire = "teacher-working-after-retirement";
    private const string Recruit = "teacher-part-time-recruitment";
    private const string NotRehire = "teacher-part-time-not-rehire-reasons";
    private const string Academic = "teacher-academic-research-adjustment";
    private const string BackPay = "teacher-private-university-back-pay";

    private static string? School(string id) => id switch
    {
        "1001" => "000000001001",
        "1002" => "000000001002",
        "0001" => "000000000001",
        "9999" => throw new InvalidOperationException("兩筆現行校"),
        _ => null
    };

    private static string? Period(string year, string semester) => (year, semester) switch
    {
        ("114", "2") => "00002090C5F3",
        ("115", "1") => "0000221BCEF0",
        _ => null
    };

    private static WorksheetRow Row(int number, params string[] cells) => new(number, cells);

    private static PersonnelCurrentPlan Prepare(string command, params WorksheetRow[] rows)
        => PersonnelTeacherCurrentContract.Prepare(command, rows, School, Period);

    // ---- 教14 ----

    [Fact]
    public void Retire_writes_three_positions_with_year_from_data_and_staff_as_vocational()
    {
        var plan = Prepare(Retire, Row(4, "115", "私立", "一般大學", "1001", "東海大學", "5", "4", "1", "0"));
        Assert.Empty(plan.Issues);
        Assert.Equal(115, plan.Year);
        Assert.Equal("SIRD_WORKING_AFTER_RETIREMENT", plan.Spec.Table);
        Assert.Equal(["serial_number", "year", "data_source", "university_key", "position", "count", "active"],
            plan.Spec.Columns.Select(c => c.Name));
        Assert.Equal(3, plan.Rows.Count);
        Assert.Equal([1, 115, "MOE", "000000001001", "vocational", 1, "N"], plan.Rows[1].Values);
        Assert.Equal(["regular", "vocational", "research"], plan.Rows.Select(r => (string)r.Values[4]));
    }

    [Fact]
    public void Retire_subtotal_mismatch_is_rejected_with_issue()
    {
        var plan = Prepare(Retire, Row(4, "115", "私立", "一般大學", "1001", "東海大學", "6", "4", "1", "0"));
        Assert.Contains(plan.Issues, i => i.Code == "SubtotalMismatch" && i.SourceRowNumber == 4);
        Assert.Empty(plan.Rows);
    }

    [Fact]
    public void Mixed_years_are_rejected_for_year_tables()
    {
        var plan = Prepare(Retire,
            Row(4, "115", "私立", "一般大學", "1001", "東海大學", "0", "0", "0", "0"),
            Row(5, "114", "私立", "一般大學", "1002", "輔仁大學", "0", "0", "0", "0"));
        Assert.Contains(plan.Issues, i => i.Code == "YearMixed");
    }

    [Theory]
    [InlineData("8888", "SchoolNotFound")]
    [InlineData("9999", "SchoolAmbiguous")]
    [InlineData("10011", "SchoolCodeInvalid")]
    public void School_lookup_failures_are_issues(string school, string code)
    {
        var plan = Prepare(Retire, Row(4, "115", "私立", "一般大學", school, "某校", "0", "0", "0", "0"));
        Assert.Contains(plan.Issues, i => i.Code == code);
        Assert.Empty(plan.Rows);
    }

    [Fact]
    public void Duplicate_business_key_is_rejected()
    {
        var plan = Prepare(Retire,
            Row(4, "115", "私立", "一般大學", "1001", "東海大學", "0", "0", "0", "0"),
            Row(5, "115", "私立", "一般大學", "1001", "東海大學", "0", "0", "0", "0"));
        Assert.Contains(plan.Issues, i => i.Code == "DuplicateKey" && i.SourceRowNumber == 5);
    }

    [Theory]
    [InlineData("-1")]
    [InlineData("1.5")]
    [InlineData("")]
    public void Negative_decimal_or_blank_counts_are_rejected(string value)
    {
        var plan = Prepare(Retire, Row(4, "115", "私立", "一般大學", "1001", "東海大學", value, "0", "0", "0"));
        Assert.Contains(plan.Issues, i => i.Code == "NumberInvalid");
    }

    [Fact]
    public void Wrong_column_count_is_rejected()
    {
        var plan = Prepare(Retire, Row(4, "115", "私立", "一般大學", "1001", "東海大學", "0", "0", "0"));
        Assert.Contains(plan.Issues, i => i.Code == "SourceShape");
    }

    [Fact]
    public void Empty_source_is_rejected()
    {
        var plan = Prepare(Retire);
        Assert.Contains(plan.Issues, i => i.Code == "NoRows");
    }

    // ---- 教15 ----

    private static readonly string[] RecruitOk =
        ["115", "公立", "一般大學", "0001", "國立政治大學", "187", "158", "29", "324", "216", "108", "155", "128", "27", "479", "344", "135"];

    [Fact]
    public void Recruit_writes_only_six_detail_columns()
    {
        var plan = Prepare(Recruit, Row(5, RecruitOk));
        Assert.Empty(plan.Issues);
        Assert.Equal(6, plan.Rows.Count);
        Assert.Equal(["fired/Y/158", "fired/N/29", "rehired/Y/216", "rehired/N/108", "new/Y/128", "new/N/27"],
            plan.Rows.Select(r => $"{r.Values[4]}/{r.Values[5]}/{r.Values[6]}"));
        Assert.All(plan.Rows, r => Assert.Equal(115, r.Values[1]));
    }

    [Theory]
    [InlineData(5, "188")]   // A 小計
    [InlineData(8, "325")]   // B 小計
    [InlineData(11, "156")]  // C 小計
    [InlineData(14, "480")]  // D 小計 ≠ B+C
    [InlineData(15, "345")]  // D 具本職 ≠ B+C
    [InlineData(16, "136")]  // D 未具本職 ≠ B+C
    public void Recruit_subtotal_or_total_mismatch_is_rejected(int index, string value)
    {
        var cells = RecruitOk.ToArray(); cells[index] = value;
        var plan = Prepare(Recruit, Row(5, cells));
        Assert.Contains(plan.Issues, i => i.Code == "SubtotalMismatch");
        Assert.Empty(plan.Rows);
    }

    [Fact]
    public void Recruit_total_d_consistent_internally_but_not_b_plus_c_is_rejected()
    {
        var cells = RecruitOk.ToArray(); cells[14] = "480"; cells[15] = "345";   // 480＝345＋135，但 ≠ B＋C
        var plan = Prepare(Recruit, Row(5, cells));
        Assert.Contains(plan.Issues, i => i.Code == "SubtotalMismatch" && i.Column == "聘任總人數具本職");
        Assert.DoesNotContain(plan.Issues, i => i.Column == "聘任總人數小計" && i.Reason.Contains("具本職＋未具本職"));
    }

    // ---- 教16 ----

    private static string[] NotRehireCells(string semester = "1", string total = "187")
        => ["115", semester, "公立", "一般大學", "0001", "國立政治大學", total,
            "134", "4", "0", "0", "0", "1", "1", "0", "0", "0", "0", "3", "0", "2", "40", "0", "0", "2"];

    [Fact]
    public void NotRehire_writes_eighteen_reasons_and_drops_semester()
    {
        var plan = Prepare(NotRehire, Row(4, NotRehireCells()));
        Assert.Empty(plan.Issues);
        Assert.Equal(18, plan.Rows.Count);
        Assert.Equal(Enumerable.Range(1, 18).Select(i => i.ToString()), plan.Rows.Select(r => (string)r.Values[4]));
        Assert.Equal(134, plan.Rows[0].Values[5]);
        Assert.Equal(2, plan.Rows[17].Values[5]);
        Assert.DoesNotContain(plan.Spec.Columns, c => c.Name.Contains("semester", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void NotRehire_semester_other_than_one_is_rejected()
    {
        var plan = Prepare(NotRehire, Row(4, NotRehireCells(semester: "2")));
        Assert.Contains(plan.Issues, i => i.Code == "SemesterInvalid");
    }

    [Fact]
    public void NotRehire_total_mismatch_is_rejected()
    {
        var plan = Prepare(NotRehire, Row(4, NotRehireCells(total: "186")));
        Assert.Contains(plan.Issues, i => i.Code == "SubtotalMismatch");
    }

    // ---- 教17 ----

    [Fact]
    public void Academic_down_up_pair_maps_values_and_period_keys()
    {
        var plan = Prepare(Academic,
            Row(4, "114", "下", "私立", "一般大學", "1001", "東海大學", "否", "", ""),
            Row(5, "115", "上", "私立", "一般大學", "1001", "東海大學", "是(包括配合軍公教員工待遇調整者)", "調高", "全部完成"));
        Assert.Empty(plan.Issues);
        Assert.True(plan.Spec.CrossYear);
        Assert.Null(plan.Year);
        Assert.Equal(["00002090C5F3", "0000221BCEF0"], plan.PeriodKeys);
        Assert.Equal([1, "00002090C5F3", "MOE", "000000001001", "N", "-", "-", "N"], plan.Rows[0].Values);
        Assert.Equal([1, "0000221BCEF0", "MOE", "000000001001", "Y", "h", "finished", "N"], plan.Rows[1].Values);
    }

    [Theory]
    [InlineData("是", "-", "全部完成")]
    [InlineData("是", "調高", "")]
    [InlineData("否", "調高", "")]
    [InlineData("否", "", "部分完成")]
    [InlineData("也許", "", "")]
    [InlineData("是", "調高", "全部同意")]
    public void Academic_inconsistent_or_unknown_values_are_rejected(string adjust, string pay, string agree)
    {
        var plan = Prepare(Academic, Row(4, "115", "上", "私立", "一般大學", "1001", "東海大學", adjust, pay, agree));
        Assert.Contains(plan.Issues, i => i.Code == "ValueInvalid");
        Assert.Empty(plan.Rows);
    }

    [Fact]
    public void Academic_missing_period_is_rejected()
    {
        var plan = Prepare(Academic, Row(4, "113", "下", "私立", "一般大學", "1001", "東海大學", "否", "-", "-"));
        Assert.Contains(plan.Issues, i => i.Code == "PeriodNotFound");
    }

    [Fact]
    public void Academic_up_then_down_across_years_is_not_a_down_up_pair()
    {
        var plan = PersonnelTeacherCurrentContract.Prepare(Academic,
            [Row(4, "114", "上", "私立", "一般大學", "1001", "東海大學", "否", "-", "-"),
             Row(5, "115", "下", "私立", "一般大學", "1001", "東海大學", "否", "-", "-")],
            School, (_, _) => "000000000AAA");
        Assert.Contains(plan.Issues, i => i.Code == "PeriodShape");
    }

    // ---- 教18 ----

    [Fact]
    public void BackPay_maps_normalized_no_and_keeps_text_columns()
    {
        var plan = Prepare(BackPay, Row(3, "115", "私立", "一般大學", "1002", "輔仁大學學校財團法人\n輔仁大學", "否", "-", "-", "-", "-"));
        Assert.Empty(plan.Issues);
        Assert.Equal([1, 115, "MOE", "000000001002", "N", "-", "-", "-", "-", "N"], plan.Rows.Single().Values);
    }

    [Theory]
    [InlineData("■否")]
    [InlineData("■是")]
    [InlineData("有")]
    public void BackPay_flag_values_not_normalized_to_yes_no_are_rejected(string flag)
    {
        var plan = Prepare(BackPay, Row(3, "115", "私立", "一般大學", "1001", "東海大學", flag, "-", "-", "-", "-"));
        Assert.Contains(plan.Issues, i => i.Code == "ValueInvalid");
    }

    [Fact]
    public void BackPay_blank_or_overlong_text_is_rejected()
    {
        var blank = Prepare(BackPay, Row(3, "115", "私立", "一般大學", "1001", "東海大學", "否", "", "-", "-", "-"));
        Assert.Contains(blank.Issues, i => i.Code == "ValueInvalid" && i.Column == "開始積欠薪資時間");
        var longText = Prepare(BackPay, Row(3, "115", "私立", "一般大學", "1001", "東海大學", "否", new string('1', 20), "-", "-", "-"));
        Assert.Contains(longText.Issues, i => i.Code == "ValueInvalid");
    }

    [Fact]
    public void BackPay_issue_school_name_has_newline_removed()
    {
        var plan = Prepare(BackPay, Row(3, "115", "私立", "一般大學", "8888", "輔仁大學學校財團法人\n輔仁大學", "否", "-", "-", "-", "-"));
        Assert.Contains(plan.Issues, i => i.Code == "SchoolNotFound" && i.SchoolName == "輔仁大學學校財團法人輔仁大學");
    }

    [Fact]
    public void Unknown_command_is_refused()
        => Assert.Throws<InvalidDataException>(() => PersonnelTeacherCurrentContract.Spec("teacher-part-time-hourly-fare"));

    [Fact]
    public void Headers_follow_contract_and_115_configs()
    {
        foreach (var (command, code) in new[] { (Retire, "T14"), (Recruit, "T15"), (NotRehire, "T16"), (Academic, "T17"), (BackPay, "T18") })
        {
            var config = Path.Combine(RepoCli(), "config", "current-source", "1151130", $"PS-{code}.json");
            using var doc = System.Text.Json.JsonDocument.Parse(File.ReadAllText(config));
            var mapping = doc.RootElement.GetProperty("mappings")[0];
            Assert.Equal(mapping.GetProperty("headers").EnumerateArray().Select(x => x.GetString()), PersonnelTeacherCurrentContract.Spec(command).Headers);
            Assert.Equal("MOE", mapping.GetProperty("target").GetProperty("dataSource").GetString());
            Assert.Equal($"{command}-current-moe", mapping.GetProperty("id").GetString());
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
        public readonly string Manifest = Path.Combine(Path.GetTempPath(), $"personnel-{Guid.NewGuid():N}.manifest.json");
        public readonly IAccountingDbContext Context = Substitute.For<IAccountingDbContext>();
        public readonly IAccountingDbContextFactory Factory = Substitute.For<IAccountingDbContextFactory>();
        public readonly IReportBatchService Batch = Substitute.For<IReportBatchService>();
        public DataTable? Inserted;

        public Fixture(bool migrated = true)
        {
            File.WriteAllText(Manifest, """{"sourcePath":"/x/115年人事處-教14、15、16、17、18.xlsx","sourceSha256":"92572200659d52e8c93963030c0f09619d482a02a9299dfd025a8c43b5110bb1"}""");
            Factory.Create().Returns(Context);
            Batch.HasBatchColumn(Context, Arg.Any<string>()).Returns(migrated);
            Batch.HasChildBatchColumn(Context, Arg.Any<string>()).Returns(false);
            Batch.Begin(Context, Arg.Any<ReportBatchStart>()).Returns(c => new ReportBatchHandle(1162, c.Arg<ReportBatchStart>().RawTable, ["K"]));
            Batch.ResolveReportPeriod(Context, "00002090C5F3").Returns((114, (int?)2));
            Batch.ResolveReportPeriod(Context, "0000221BCEF0").Returns((115, (int?)1));
            Context.When(c => c.BulkInsert(Arg.Any<DataTable>())).Do(c => Inserted = c.Arg<DataTable>());
        }

        public PersonnelTeacherCurrentPersistence Persistence()
            => new(Factory, Batch, Manifest, () => new DateTime(2026, 12, 1, 10, 0, 0));

        public void Dispose() => File.Delete(Manifest);
    }

    [Fact]
    public void Commit_writes_one_batch_with_batch_id_column_and_completes_row_count()
    {
        using var f = new Fixture();
        var plan = Prepare(Retire, Row(4, "115", "私立", "一般大學", "1001", "東海大學", "5", "4", "1", "0"));
        var result = f.Persistence().Commit(plan);
        Assert.Equal(1162, result.BatchId);
        Assert.Equal(3, result.Written);
        f.Batch.Received(1).Begin(f.Context, Arg.Is<ReportBatchStart>(s =>
            s.RawTable == "SIRD_WORKING_AFTER_RETIREMENT" && s.Year == 115 && s.Semester == null && s.DataSource == "MOE"
            && s.SourceFileName == "115年人事處-教14、15、16、17、18.xlsx"));
        f.Batch.Received(1).Complete(f.Context, Arg.Is<ReportBatchHandle>(h => h.BatchId == 1162), 3);
        f.Context.Received(1).Commit();
        Assert.NotNull(f.Inserted);
        Assert.Equal("dbo.SIRD_WORKING_AFTER_RETIREMENT", f.Inserted!.TableName);
        Assert.Equal(["serial_number", "year", "data_source", "university_key", "position", "count", "active",
            "trx_date", "trx_user", "trx_user_serial_key", "BATCH_ID"], f.Inserted.Columns.Cast<DataColumn>().Select(c => c.ColumnName));
        Assert.All(f.Inserted.Rows.Cast<DataRow>(), r =>
        {
            Assert.Equal(1162L, r["BATCH_ID"]); Assert.Equal("N", r["active"]); Assert.Equal("2026/12/01 10:00:00", r["trx_date"]);
        });
    }

    [Fact]
    public void Commit_refuses_unmigrated_table_without_writing()
    {
        using var f = new Fixture(migrated: false);
        var plan = Prepare(Retire, Row(4, "115", "私立", "一般大學", "1001", "東海大學", "0", "0", "0", "0"));
        var ex = Assert.Throws<AccountingImportException>(() => f.Persistence().Commit(plan));
        Assert.Contains(ex.Issues, i => i.Code == "BatchNotMigrated");
        f.Context.DidNotReceive().BulkInsert(Arg.Any<DataTable>());
        f.Context.DidNotReceive().Commit();
    }

    [Fact]
    public void Commit_refuses_plan_with_issues()
    {
        using var f = new Fixture();
        var plan = Prepare(Retire, Row(4, "115", "私立", "一般大學", "1001", "東海大學", "9", "0", "0", "0"));
        Assert.Throws<InvalidOperationException>(() => f.Persistence().Commit(plan));
        f.Factory.DidNotReceive().Create();
    }

    [Fact]
    public void Commit_academic_down_up_is_one_cross_year_batch()
    {
        using var f = new Fixture();
        var plan = Prepare(Academic,
            Row(4, "114", "下", "私立", "一般大學", "1001", "東海大學", "否", "", ""),
            Row(5, "115", "上", "私立", "一般大學", "1001", "東海大學", "否", "", ""));
        f.Persistence().Commit(plan);
        f.Batch.Received(1).Begin(f.Context, Arg.Is<ReportBatchStart>(s =>
            s.RawTable == "sird_payment_of_academic_research" && s.Year == 115 && s.Semester == null));
        Assert.Equal("period_key", f.Inserted!.Columns[1].ColumnName);
    }

    [Fact]
    public void Commit_does_not_commit_when_completion_check_fails()
    {
        using var f = new Fixture();
        f.Batch.When(b => b.Complete(f.Context, Arg.Any<ReportBatchHandle>(), Arg.Any<long>()))
            .Do(_ => throw new AccountingImportException([new("BatchRowCountMismatch", "x", null, null)]));
        var plan = Prepare(Retire, Row(4, "115", "私立", "一般大學", "1001", "東海大學", "0", "0", "0", "0"));
        Assert.Throws<AccountingImportException>(() => f.Persistence().Commit(plan));
        f.Context.DidNotReceive().Commit();
        f.Context.Received(1).Dispose();
    }

    // ---- 命令 ----

    [Theory]
    [InlineData("--source tvedb --file a.normalized.xlsx --manifest a.manifest.json --config c.json --target mssql")]
    [InlineData("--source moe --file a.normalized.xlsx --manifest a.manifest.json --config c.json --target json")]
    [InlineData("--source moe --file a.normalized.xlsx --manifest a.manifest.json --config c.json --target mssql --output x.json")]
    [InlineData("--source moe --file a.normalized.xlsx --target mssql")]
    public void Command_usage_errors_return_64(string joined)
    {
        var options = joined.Split(' ');
        var output = new StringWriter(); var error = new StringWriter();
        Assert.Equal(64, CurrentPersonnelTeacherImportCommand.Run([Retire, "import", .. options], output, error));
        Assert.Equal("", output.ToString());
    }

    [Fact]
    public void Command_failure_output_always_carries_issues_array()
    {
        var output = new StringWriter(); var error = new StringWriter();
        var code = CurrentPersonnelTeacherImportCommand.Run([Retire, "import", "--source", "moe", "--file", "/nonexistent/a.normalized.xlsx",
            "--manifest", "/nonexistent/a.manifest.json", "--config", "/nonexistent/c.json", "--target", "mssql"], output, error);
        Assert.Equal(2, code);
        using var doc = System.Text.Json.JsonDocument.Parse(output.ToString());
        Assert.False(doc.RootElement.GetProperty("success").GetBoolean());
        Assert.Equal(System.Text.Json.JsonValueKind.Array, doc.RootElement.GetProperty("issues").ValueKind);
    }

    [Fact]
    public void Failure_issue_keys_are_camel_case_as_contracted()
    {
        var json = CurrentPersonnelTeacherImportCommand.FailureJson("PersonnelTeacherValidationFailed", "m",
            [new("SubtotalMismatch", 5, "0001", "國立政治大學", "不予再聘小計", "188", "小計不等於具本職＋未具本職")], 147);
        using var doc = System.Text.Json.JsonDocument.Parse(json);
        var issue = doc.RootElement.GetProperty("issues")[0];
        Assert.Equal(["code", "sourceRowNumber", "schoolId", "schoolName", "column", "rawValue", "reason"],
            issue.EnumerateObject().Select(p => p.Name));
        Assert.Equal("SubtotalMismatch", issue.GetProperty("code").GetString());
        Assert.Equal(147, doc.RootElement.GetProperty("sourceRowCount").GetInt32());
        Assert.Contains("國立政治大學", json);
    }

    [Fact]
    public void Command_supports_exactly_the_six_personnel_commands()
        => Assert.Equal([Retire, Recruit, NotRehire, Academic, BackPay, "teacher-private-inside-salary"], CurrentPersonnelTeacherImportCommand.Commands);
}
