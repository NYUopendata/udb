using System.Data;
using IPWeb.AccountingImport.Contracts.Student;
using IPWeb.ReportImport.Cli.Accounting;
using IPWeb.ReportImport.Cli.Infrastructure.Batch;
using IPWeb.ReportImport.Cli.Infrastructure.Database;
using IPWeb.ReportImport.Cli.Infrastructure.Persistence;
using NSubstitute;

namespace IPWeb.AccountingImport.UnitTests;

/// <summary>學12-1／12-2／12-3 契約 report_batch（2026-12-01）：接上 REPORT_DATA_BATCH，不寫入 BATCH_ID NULL 的新列。</summary>
public sealed class StatRegistrationRateBatchTests
{
    private const string Key = "0000221BCEF0";

    private sealed class Fixture : IDisposable
    {
        public readonly string Manifest = Path.Combine(Path.GetTempPath(), $"reg-{Guid.NewGuid():N}.manifest.json");
        public readonly IAccountingDbContext Context = Substitute.For<IAccountingDbContext>();
        public readonly IAccountingDbContextFactory Factory = Substitute.For<IAccountingDbContextFactory>();
        public readonly IReportBatchService Batch = Substitute.For<IReportBatchService>();
        public readonly ISysSequenceService Sequence = Substitute.For<ISysSequenceService>();
        public DataTable? Inserted;

        public Fixture(bool migrated = true, bool columnWithoutCatalog = false)
        {
            File.WriteAllText(Manifest, """{"sourcePath":"/x/TO平台_115學年公開指標資料_(註冊率).xlsx","sourceSha256":"95631f453c2a871a9b41f17fd5331591bcfb1c31fd8d742a6b3fbb61430570da"}""");
            Factory.Create().Returns(Context);
            Batch.HasBatchColumn(Context, Arg.Any<string>()).Returns(migrated);
            Batch.HasChildBatchColumn(Context, Arg.Any<string>()).Returns(columnWithoutCatalog);
            Batch.Begin(Context, Arg.Any<ReportBatchStart>()).Returns(c => new ReportBatchHandle(1171, c.Arg<ReportBatchStart>().RawTable, ["K"]));
            Batch.ResolveReportPeriod(Context, Key).Returns((115, (int?)1));
            Sequence.GetsysKey(Context, "SEQ_RPT", Arg.Any<int>()).Returns(c => Enumerable.Range(0, c.ArgAt<int>(2)).Select(i => (0x100 + i).ToString("X12")).ToArray());
            Context.When(c => c.BulkInsert(Arg.Any<DataTable>())).Do(c => Inserted = c.Arg<DataTable>());
        }

        public void Dispose() => File.Delete(Manifest);
    }

    private static StatDepartmentRegistrationRateStatisticsWritePlan DepartmentPlan() => new("STAT_DEPARTMENT_REGISTRATION_RATE_STATISTICS", false, "Legacy",
        [new(0, "T1", 1, Key, "STAT", "000000000001", "01111001", "教育學系", "B", "D", "f", "w", 49, 0, 46, 94.55m, "Y", "N", "Robot", 1, 6)]);
    private static StatSystemRegistrationRateStatisticsWritePlan SystemPlan() => new("STAT_SYSTEM_REGISTRATION_RATE_STATISTICS", false, "Legacy",
        [new(0, "T1", 1, Key, "STAT", "000000000001", "B", "D", "f", "w", 2062, 1, 2029, 98.59m, "Y", "N", "Robot", 1, 207)]);
    private static StatUniversityRegistrationRateStatisticsWritePlan UniversityPlan() => new("STAT_UNIVERSITY_REGISTRATION_RATE_STATISTICS", false, "Legacy",
        [new(0, "T1", 1, Key, "STAT", "000000000001", "f", 4168, 4, 4071, 97.97m, "Y", "N", "Robot", 1, 420)]);

    private static void Run(string table, Fixture f, string? manifest)
    {
        switch (table)
        {
            case "dept":
                new SqlStatDepartmentRegistrationRateStatisticsPersistence(f.Factory, f.Sequence, () => new DateTime(2026, 12, 1), f.Batch)
                    .Commit(DepartmentPlan(), new("in.xlsx", null, false, "json", StatDepartmentRegistrationRateStatisticsPersistenceTarget.Mssql, null, manifest));
                break;
            case "system":
                new SqlStatSystemRegistrationRateStatisticsPersistence(f.Factory, f.Sequence, () => new DateTime(2026, 12, 1), f.Batch)
                    .Commit(SystemPlan(), new("in.xlsx", null, false, "json", StatSystemRegistrationRateStatisticsPersistenceTarget.Mssql, null, manifest));
                break;
            default:
                new SqlStatUniversityRegistrationRateStatisticsPersistence(f.Factory, f.Sequence, () => new DateTime(2026, 12, 1), f.Batch)
                    .Commit(UniversityPlan(), new("in.xlsx", null, false, "json", StatUniversityRegistrationRateStatisticsPersistenceTarget.Mssql, null, manifest));
                break;
        }
    }

    private static string Table(string table) => table switch
    {
        "dept" => "STAT_DEPARTMENT_REGISTRATION_RATE_STATISTICS",
        "system" => "STAT_SYSTEM_REGISTRATION_RATE_STATISTICS",
        _ => "STAT_UNIVERSITY_REGISTRATION_RATE_STATISTICS"
    };

    [Theory]
    [InlineData("dept")] [InlineData("system")] [InlineData("university")]
    public void Migrated_table_writes_one_draft_batch_with_period_from_report_master(string table)
    {
        using var f = new Fixture();
        Run(table, f, f.Manifest);
        f.Batch.Received(1).Begin(f.Context, Arg.Is<ReportBatchStart>(s => s.RawTable == Table(table) && s.Year == 115 && s.Semester == 1
            && s.DataSource == "STAT" && s.SourceFileName == "TO平台_115學年公開指標資料_(註冊率).xlsx"));
        f.Batch.Received(1).Complete(f.Context, Arg.Is<ReportBatchHandle>(h => h.BatchId == 1171), 1);
        Assert.Equal(1171L, f.Inserted!.Rows[0]["BATCH_ID"]);
        f.Context.Received(1).Commit();
    }

    [Theory]
    [InlineData("dept")] [InlineData("system")] [InlineData("university")]
    public void Migrated_table_without_manifest_is_rejected_before_allocation(string table)
    {
        using var f = new Fixture();
        var ex = Assert.Throws<AccountingImportException>(() => Run(table, f, null));
        Assert.Contains(ex.Issues, i => i.Code == "BatchSourceManifestInvalid");
        f.Sequence.DidNotReceive().GetsysKey(Arg.Any<IAccountingDbContext>(), Arg.Any<string>(), Arg.Any<int>());
        f.Context.DidNotReceive().BulkInsert(Arg.Any<DataTable>());
    }

    [Theory]
    [InlineData("dept")] [InlineData("system")] [InlineData("university")]
    public void Manifest_on_unmigrated_table_is_rejected_instead_of_unbatched_write(string table)
    {
        using var f = new Fixture(migrated: false);
        var ex = Assert.Throws<AccountingImportException>(() => Run(table, f, f.Manifest));
        Assert.Contains(ex.Issues, i => i.Code == "BatchNotMigrated");
        f.Context.DidNotReceive().BulkInsert(Arg.Any<DataTable>());
        f.Context.DidNotReceive().Commit();
    }

    [Fact]
    public void Batch_column_without_catalog_entry_is_rejected()
    {
        using var f = new Fixture(migrated: false, columnWithoutCatalog: true);
        var ex = Assert.Throws<AccountingImportException>(() => Run("dept", f, f.Manifest));
        Assert.Contains(ex.Issues, i => i.Code == "BatchCatalogMissing");
        f.Context.DidNotReceive().BulkInsert(Arg.Any<DataTable>());
    }

    [Fact]
    public void Unmigrated_table_without_manifest_keeps_legacy_write()
    {
        using var f = new Fixture(migrated: false);
        Run("system", f, null);
        f.Batch.DidNotReceive().Begin(Arg.Any<IAccountingDbContext>(), Arg.Any<ReportBatchStart>());
        Assert.False(f.Inserted!.Columns.Contains("BATCH_ID"));
        f.Context.Received(1).Commit();
    }

    [Fact]
    public void Catalog_registers_the_three_registration_tables_and_teacher_stat_tables()
    {
        var catalog = ReportBatchCatalog.Load(Path.Combine(AppContext.BaseDirectory, ReportBatchCatalog.FileName));
        Assert.Equal("00001454D3EE", Assert.Single(catalog.Tables["STAT_DEPARTMENT_REGISTRATION_RATE_STATISTICS"].Reports).ReportDisplayKey);
        Assert.Equal("00001454D3EF", Assert.Single(catalog.Tables["STAT_SYSTEM_REGISTRATION_RATE_STATISTICS"].Reports).ReportDisplayKey);
        Assert.Equal("00001454D3F0", Assert.Single(catalog.Tables["STAT_UNIVERSITY_REGISTRATION_RATE_STATISTICS"].Reports).ReportDisplayKey);
        Assert.Equal("00001454D410", Assert.Single(catalog.Tables["STAT_UNIVERSITY_TEACHER_STUDENT_RATIO"].Reports).ReportDisplayKey);
        Assert.Equal("00001454D411", Assert.Single(catalog.Tables["STAT_REGULAR_TEACHER_GROWTH_RATE"].Reports).ReportDisplayKey);
        var teacher = catalog.Tables["STAT_TEACHER_INTEGATION_STATISTICS"];
        Assert.Equal(["00001454D407", "00001454D409", "0000176256BF", "0000176256C0", "0000176256C1", "00001454D40A", "00001454D40B", "00001454D40C", "00001454D40E"],
            teacher.Reports.Select(r => r.ReportDisplayKey));
        Assert.Equal(9, teacher.OutputReferences.Count);
    }
}
