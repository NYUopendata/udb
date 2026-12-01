using System.Data;
using IPWeb.AccountingImport.Contracts.Student;
using IPWeb.ReportImport.Cli.Accounting;
using IPWeb.ReportImport.Cli.Infrastructure.Batch;
using IPWeb.ReportImport.Cli.Infrastructure.Database;
using IPWeb.ReportImport.Cli.Infrastructure.Persistence;
using NSubstitute;

namespace IPWeb.AccountingImport.UnitTests;

/// <summary>學16 契約 report_batch（2026-12-01）：接上 REPORT_DATA_BATCH，不寫入 BATCH_ID NULL 的新列；DATA_SOURCE 維持 STUDB。</summary>
public sealed class StatRetentionRateBatchTests
{
    private const string Key = "0000221BCEF0";
    private const string Table = "STAT_STUDENT_RETENTION_RATE_STATISTICS";

    private sealed class Fixture : IDisposable
    {
        public readonly string Manifest = Path.Combine(Path.GetTempPath(), $"ret-{Guid.NewGuid():N}.manifest.json");
        public readonly IAccountingDbContext Context = Substitute.For<IAccountingDbContext>();
        public readonly IAccountingDbContextFactory Factory = Substitute.For<IAccountingDbContextFactory>();
        public readonly IReportBatchService Batch = Substitute.For<IReportBatchService>();
        public readonly ISysSequenceService Sequence = Substitute.For<ISysSequenceService>();
        public DataTable? Inserted;

        public Fixture(bool migrated = true, bool columnWithoutCatalog = false)
        {
            File.WriteAllText(Manifest, """{"sourcePath":"/x/【學基庫】學生類_學16_1151201.xlsx","sourceSha256":"b0f703b63d3db3057670e4020bbaa7d460bb462b4b08fda2a3af165d2004ae8d"}""");
            Factory.Create().Returns(Context);
            Batch.HasBatchColumn(Context, Arg.Any<string>()).Returns(migrated);
            Batch.HasChildBatchColumn(Context, Arg.Any<string>()).Returns(columnWithoutCatalog);
            Batch.Begin(Context, Arg.Any<ReportBatchStart>()).Returns(c => new ReportBatchHandle(1180, c.Arg<ReportBatchStart>().RawTable, ["K"]));
            Batch.ResolveReportPeriod(Context, Key).Returns((115, (int?)1));
            Sequence.GetsysKey(Context, "SEQ_RPT", Arg.Any<int>()).Returns(c => Enumerable.Range(0, c.ArgAt<int>(2)).Select(i => (0x200 + i).ToString("X12")).ToArray());
            Context.When(c => c.BulkInsert(Arg.Any<DataTable>())).Do(c => Inserted = c.Arg<DataTable>());
        }

        public void Run(string? manifest)
            => new SqlStatStudentRetentionRateStatisticsPersistence(Factory, Sequence, () => new DateTime(2026, 12, 1), Batch)
                .Commit(new(Table, false, "Legacy",
                    [new(0, "T1", 1, Key, "STUDB", "000000000001", "D", "B", "4R", 100, 90, 90.00m, "Y", "N", "Robot", 1),
                     new(0, "T2", 1, Key, "STUDB", "000000000001", "N", "B", "4T", 10, 9, 90.00m, "Y", "N", "Robot", 1)]),
                    new("in.xlsx", null, false, "json", StatStudentRetentionRateStatisticsPersistenceTarget.Mssql, null, manifest));

        public void Dispose() => File.Delete(Manifest);
    }

    [Fact]
    public void Migrated_table_writes_one_draft_batch_with_studb_source_and_report_period()
    {
        using var f = new Fixture();
        f.Run(f.Manifest);
        f.Batch.Received(1).Begin(f.Context, Arg.Is<ReportBatchStart>(s => s.RawTable == Table && s.Year == 115 && s.Semester == 1
            && s.DataSource == "STUDB" && s.SourceFileName == "【學基庫】學生類_學16_1151201.xlsx"
            && s.SourceFileSha256 == "b0f703b63d3db3057670e4020bbaa7d460bb462b4b08fda2a3af165d2004ae8d"));
        f.Batch.Received(1).Complete(f.Context, Arg.Is<ReportBatchHandle>(h => h.BatchId == 1180), 2);
        Assert.All(f.Inserted!.Rows.Cast<DataRow>(), r => Assert.Equal(1180L, r["BATCH_ID"]));
        f.Context.Received(1).Commit();
    }

    [Fact]
    public void Migrated_table_without_manifest_is_rejected_before_allocation()
    {
        using var f = new Fixture();
        var ex = Assert.Throws<AccountingImportException>(() => f.Run(null));
        Assert.Contains(ex.Issues, i => i.Code == "BatchSourceManifestInvalid");
        f.Sequence.DidNotReceive().GetsysKey(Arg.Any<IAccountingDbContext>(), Arg.Any<string>(), Arg.Any<int>());
        f.Context.DidNotReceive().BulkInsert(Arg.Any<DataTable>());
    }

    [Fact]
    public void Manifest_on_unmigrated_table_is_rejected_instead_of_unbatched_write()
    {
        using var f = new Fixture(migrated: false);
        var ex = Assert.Throws<AccountingImportException>(() => f.Run(f.Manifest));
        Assert.Contains(ex.Issues, i => i.Code == "BatchNotMigrated");
        f.Context.DidNotReceive().BulkInsert(Arg.Any<DataTable>());
        f.Context.DidNotReceive().Commit();
    }

    [Fact]
    public void Batch_column_without_catalog_entry_is_rejected()
    {
        using var f = new Fixture(migrated: false, columnWithoutCatalog: true);
        var ex = Assert.Throws<AccountingImportException>(() => f.Run(f.Manifest));
        Assert.Contains(ex.Issues, i => i.Code == "BatchCatalogMissing");
    }

    [Fact]
    public void Unmigrated_table_without_manifest_keeps_legacy_write()
    {
        using var f = new Fixture(migrated: false);
        f.Run(null);
        f.Batch.DidNotReceive().Begin(Arg.Any<IAccountingDbContext>(), Arg.Any<ReportBatchStart>());
        Assert.False(f.Inserted!.Columns.Contains("BATCH_ID"));
    }

    [Fact]
    public void Catalog_registers_student16_report()
    {
        var catalog = ReportBatchCatalog.Load(Path.Combine(AppContext.BaseDirectory, ReportBatchCatalog.FileName));
        var entry = catalog.Tables[Table];
        Assert.Equal("00001542EC99", Assert.Single(entry.Reports).ReportDisplayKey);
        Assert.Equal("StudbUniversityStudentSchoolAttendanceRate", entry.Reports[0].ReportId);
        Assert.Equal(["HEIP_114_PRODUCTION.dbo.OPENDATA_S_STUDB_UNIVERSITY_STUDENT_SCHOOL_ATTENDANCE_RATE_REPORT_VIEW"], entry.OutputReferences);
    }

    [Fact]
    public void Current_source_1201_config_differs_from_1116_only_in_file_name_pattern()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "IPWeb.ReportImport.slnx"))) dir = dir.Parent;
        var root = dir!.FullName;
        var a = File.ReadAllText(Path.Combine(root, "config", "current-source", "1151116", "STAT-S16.json"));
        var b = File.ReadAllText(Path.Combine(root, "config", "current-source", "1151201", "STAT-S16.json"));
        Assert.Contains("【學基庫】學生類_學16_1151201", b);
        Assert.Equal(a.Replace("穩定率-初版1151116", "【學基庫】學生類_學16_1151201"), b);
    }
}
