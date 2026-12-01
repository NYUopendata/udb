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

/// <summary>契約 teacher-personnel-current-moe：教9 teacher-private-inside-salary 當期路徑（2026-12-01 使用者「都是同樣，要建立批次」）。</summary>
public sealed class PersonnelTeacherCurrentT09Tests
{
    private const string Cmd = "teacher-private-inside-salary";

    private static string? School(string id) => id switch { "1001" => "000000001001", "1R10" => "00000000AR10", _ => null };

    private static WorksheetRow Row(int n, params string[] c) => new(n, c);

    private static readonly string[] Ok =
        ["115", "私立", "一般大學", "1001", "東海大學", "118770", "100", "95420", "100", "71247", "85.10", "64850", "100"];

    private static PersonnelCurrentPlan Prepare(params WorksheetRow[] rows)
        => PersonnelTeacherCurrentContract.Prepare(Cmd, rows, School, (_, _) => null);

    [Fact]
    public void Expands_four_ranks_with_fixed_in_normal_and_thousands_separator()
    {
        var plan = Prepare(Row(5, Ok));
        Assert.Empty(plan.Issues);
        Assert.Equal(115, plan.Year);
        Assert.Equal("MOE_TEACHER_AVG_SALARY", plan.Spec.Table);
        Assert.Equal(["NON_REGULAR_AVG_SALARY_KEY", "NON_REGULAR_AVG_SALARY_SERIAL_KEY", "YEAR", "DATA_SOURCE", "UNIVERSITY_KEY",
            "OFFICIAL_POST", "TEACHER_KIND", "CONTRACT_RANK", "AVG_SALARY", "AVG_RATIO", "HAVE_DATA", "ACTIVE"], plan.Spec.Columns.Select(c => c.Name));
        Assert.Equal(["PROF", "AP", "Asst Prof", "INSTRUCTOR"], plan.Rows.Select(r => (string)r.Values[7]));
        Assert.Equal(["", 1, 115, "MOE", "000000001001", "In", "Normal", "PROF", "118,770", "100", "Y", "N"], plan.Rows[0].Values);
        Assert.Equal(["71,247", "85.10"], new[] { plan.Rows[2].Values[8], plan.Rows[2].Values[9] });
        Assert.Equal("OFFICIAL_POST", plan.Spec.RowScopeColumn);
        Assert.Equal("NON_REGULAR_AVG_SALARY_KEY", plan.Spec.SequenceKeyColumn);
        Assert.Equal(["TRX_DATE", "TRX_USER_KEY", "TRX_USER_SERIAL_KEY"], plan.Spec.TrxColumns);
    }

    [Theory]
    [InlineData(5, "")]
    [InlineData(5, "-1")]
    [InlineData(5, "1.5")]
    [InlineData(5, "12345678901")]   // #,0 後超過 varchar(10)
    [InlineData(6, "")]
    [InlineData(6, "85.1")]          // 標準化後必須整數或恰兩位小數
    [InlineData(6, "-5.00")]
    [InlineData(6, "無")]
    public void Invalid_salary_or_ratio_rejects_the_whole_source_row(int index, string value)
    {
        var cells = Ok.ToArray(); cells[index] = value;
        var plan = Prepare(Row(5, cells), Row(6, [.. Ok[..3], "1R10", .. Ok[4..]]));
        Assert.Contains(plan.Issues, i => i.Code == "ValueInvalid" && i.SourceRowNumber == 5);
        Assert.Empty(plan.Rows);
    }

    [Fact]
    public void Wrong_column_count_and_unknown_school_are_rejected()
    {
        Assert.Contains(Prepare(Row(5, Ok[..12])).Issues, i => i.Code == "SourceShape");
        Assert.Contains(Prepare(Row(5, [.. Ok[..3], "9999", .. Ok[4..]])).Issues, i => i.Code == "SchoolNotFound");
    }

    [Fact]
    public void Duplicate_school_is_rejected()
        => Assert.Contains(Prepare(Row(5, Ok), Row(6, Ok)).Issues, i => i.Code == "DuplicateKey" && i.SourceRowNumber == 6);

    [Fact]
    public void Headers_follow_contract_and_config()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "IPWeb.ReportImport.slnx"))) dir = dir.Parent;
        using var doc = System.Text.Json.JsonDocument.Parse(File.ReadAllText(Path.Combine(dir!.FullName, "config", "current-source", "1151201", "PS-T09.json")));
        var m = doc.RootElement.GetProperty("mappings")[0];
        Assert.Equal(m.GetProperty("headers").EnumerateArray().Select(x => x.GetString()), PersonnelTeacherCurrentContract.Spec(Cmd).Headers);
        Assert.Equal("MOE", m.GetProperty("target").GetProperty("dataSource").GetString());
        Assert.Equal($"{Cmd}-current-moe", m.GetProperty("id").GetString());
        Assert.Contains(Cmd, CurrentPersonnelTeacherImportCommand.Commands);
    }

    // ---- 寫入 ----

    private sealed class Fixture : IDisposable
    {
        public readonly string Manifest = Path.Combine(Path.GetTempPath(), $"t09-{Guid.NewGuid():N}.manifest.json");
        public readonly IAccountingDbContext Context = Substitute.For<IAccountingDbContext>();
        public readonly IAccountingDbContextFactory Factory = Substitute.For<IAccountingDbContextFactory>();
        public readonly IReportBatchService Batch = Substitute.For<IReportBatchService>();
        public readonly ISysSequenceService Sequence = Substitute.For<ISysSequenceService>();
        public DataTable? Inserted;

        public Fixture(string[]? scope = null)
        {
            File.WriteAllText(Manifest, """{"sourcePath":"/x/115年人事處-教9.xlsx","sourceSha256":"024b1d8e303657b284ec7346e2202484052832860daf90ae6e61e3ef32f560cb"}""");
            Factory.Create().Returns(Context);
            Batch.HasBatchColumn(Context, "MOE_TEACHER_AVG_SALARY").Returns(true);
            Batch.RowScope("MOE_TEACHER_AVG_SALARY").Returns(scope ?? ["In"]);
            Batch.Begin(Context, Arg.Any<ReportBatchStart>()).Returns(c => new ReportBatchHandle(1180, c.Arg<ReportBatchStart>().RawTable, ["00001454F31F"]));
            Sequence.GetsysKey(Context, "SEQ_RPT", Arg.Any<int>()).Returns(c => Enumerable.Range(1, c.ArgAt<int>(2)).Select(i => $"00002300{i:X4}").ToArray());
            Context.When(c => c.BulkInsert(Arg.Any<DataTable>())).Do(c => Inserted = c.Arg<DataTable>());
        }

        public PersonnelTeacherCurrentPersistence Persistence(bool withSequence = true)
            => new(Factory, Batch, Manifest, () => new DateTime(2026, 12, 1, 18, 0, 0), withSequence ? Sequence : null);

        public void Dispose() => File.Delete(Manifest);
    }

    [Fact]
    public void Commit_assigns_seq_rpt_keys_uppercase_trx_columns_and_batch_id()
    {
        using var f = new Fixture();
        var result = f.Persistence().Commit(Prepare(Row(5, Ok)));
        Assert.Equal((1180L, 4), (result.BatchId, result.Written));
        f.Sequence.Received(1).GetsysKey(f.Context, "SEQ_RPT", 4);
        f.Batch.Received(1).Begin(f.Context, Arg.Is<ReportBatchStart>(s => s.Year == 115 && s.Semester == null && s.DataSource == "MOE"));
        f.Batch.Received(1).Complete(f.Context, Arg.Any<ReportBatchHandle>(), 4);
        f.Context.Received(1).Commit();
        var t = f.Inserted!;
        Assert.Equal("dbo.MOE_TEACHER_AVG_SALARY", t.TableName);
        Assert.Equal(["NON_REGULAR_AVG_SALARY_KEY", "NON_REGULAR_AVG_SALARY_SERIAL_KEY", "YEAR", "DATA_SOURCE", "UNIVERSITY_KEY",
            "OFFICIAL_POST", "TEACHER_KIND", "CONTRACT_RANK", "AVG_SALARY", "AVG_RATIO", "HAVE_DATA", "ACTIVE",
            "TRX_DATE", "TRX_USER_KEY", "TRX_USER_SERIAL_KEY", "BATCH_ID"], t.Columns.Cast<DataColumn>().Select(c => c.ColumnName));
        Assert.Equal(["000023000001", "000023000002", "000023000003", "000023000004"], t.Rows.Cast<DataRow>().Select(r => (string)r[0]));
        Assert.All(t.Rows.Cast<DataRow>(), r => { Assert.Equal(1180L, r["BATCH_ID"]); Assert.Equal("N", r["ACTIVE"]); Assert.Equal("Robot", r["TRX_USER_KEY"]); });
    }

    [Fact]
    public void Commit_refuses_rows_outside_catalog_row_scope()
    {
        using var f = new Fixture(scope: ["Out"]);
        var ex = Assert.Throws<AccountingImportException>(() => f.Persistence().Commit(Prepare(Row(5, Ok))));
        Assert.Contains(ex.Issues, i => i.Code == "BatchNotMigrated");
        f.Context.DidNotReceive().BulkInsert(Arg.Any<DataTable>());
        f.Sequence.DidNotReceive().GetsysKey(Arg.Any<IAccountingDbContext>(), Arg.Any<string>(), Arg.Any<int>());
    }

    [Fact]
    public void Commit_requires_sequence_service_and_exact_key_count()
    {
        using var f = new Fixture();
        Assert.Throws<InvalidOperationException>(() => f.Persistence(withSequence: false).Commit(Prepare(Row(5, Ok))));
        f.Sequence.GetsysKey(f.Context, "SEQ_RPT", 4).Returns(["000023000001"]);
        Assert.Throws<InvalidOperationException>(() => f.Persistence().Commit(Prepare(Row(5, Ok))));
        f.Context.DidNotReceive().BulkInsert(Arg.Any<DataTable>());
        f.Context.DidNotReceive().Commit();
    }
}
