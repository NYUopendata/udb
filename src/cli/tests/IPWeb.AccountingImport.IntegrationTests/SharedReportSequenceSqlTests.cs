using System.Data;
using Dapper;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.Research;
using IPWeb.ReportImport.Cli.Infrastructure.Database;
using IPWeb.ReportImport.Cli.Infrastructure.Persistence;
using Microsoft.Data.SqlClient;

namespace IPWeb.AccountingImport.IntegrationTests;

/// <summary>兩個自有本機資料庫分別模擬共享配號庫及匯入目標，從不連正式庫。</summary>
public sealed class SharedReportSequenceSqlTests
{
    [LocalSqlFact]
    public void Two_imports_allocate_only_from_shared_database_and_preserve_target_decoy()
    {
        using var sequenceDb = new LocalSqlDatabase();
        using var target = new LocalSqlDatabase();
        sequenceDb.CreateSequence(100);
        target.CreateSequence(900);
        CreateRows(target);
        var service = Service(target, sequenceDb);

        Assert.Equal(new[] {"000000000065", "000000000066"}, Import(target, service, 2));
        Assert.Equal(new[] {"000000000067"}, Import(target, service, 1));
        Assert.Equal(103, Value(sequenceDb));
        Assert.Equal(900, Value(target));
        Assert.Equal(4, target.Scalar<int>("SELECT COUNT(*) FROM dbo.ImportedRows"));
        Assert.Equal("preserve", target.Scalar<string>("SELECT Value FROM dbo.ImportedRows WHERE BusinessKey='EXISTING'"));
    }

    [LocalSqlFact]
    public void Late_bulk_failure_rolls_back_shared_sequence_and_prior_bulk_then_retry_succeeds()
    {
        using var sequenceDb = new LocalSqlDatabase();
        using var target = new LocalSqlDatabase();
        sequenceDb.CreateSequence(100);
        target.CreateSequence(900);
        CreateRows(target);
        var before = target.Scalar<string>("SELECT * FROM dbo.ImportedRows FOR JSON PATH");
        var service = Service(target, sequenceDb);

        var failure = Assert.Throws<SqlException>(() =>
        {
            using var context = new SqlAccountingDbContext(target.ConnectionString);
            var keys = service.GetsysKey(context, "SEQ_RPT", 2);
            context.BulkInsert(Rows(keys[0], "accepted"));
            context.BulkInsert(Rows(keys[1], "reject"));
            context.Commit();
        });
        Assert.Equal(547, failure.Number);
        Assert.Equal(100, Value(sequenceDb));
        Assert.Equal(900, Value(target));
        Assert.Equal(before, target.Scalar<string>("SELECT * FROM dbo.ImportedRows FOR JSON PATH"));
        Assert.Equal(new[] {"000000000065", "000000000066"}, Import(target, service, 2));
        Assert.Equal(102, Value(sequenceDb));
    }

    [LocalSqlTheory]
    [InlineData(false)]
    [InlineData(true)]
    public void Missing_shared_table_or_sequence_never_falls_back_to_target(bool hasTable)
    {
        using var sequenceDb = new LocalSqlDatabase();
        using var target = new LocalSqlDatabase();
        if (hasTable)
        {
            sequenceDb.CreateSequence(100);
            sequenceDb.Execute("DELETE dbo.SYS_SEQ WHERE ID='SEQ_RPT'");
        }
        target.CreateSequence(900);
        CreateRows(target);
        var error = Record.Exception(() => Import(target, Service(target, sequenceDb), 1));
        if (hasTable) Assert.IsType<InvalidOperationException>(error);
        else Assert.Equal(208, Assert.IsType<SqlException>(error).Number);
        Assert.Equal(900, Value(target));
        Assert.Equal(1, target.Scalar<int>("SELECT COUNT(*) FROM dbo.ImportedRows"));
    }

    [LocalSqlFact]
    public async Task Concurrent_targets_share_one_nonoverlapping_committed_sequence()
    {
        using var sequenceDb = new LocalSqlDatabase();
        using var first = new LocalSqlDatabase();
        using var second = new LocalSqlDatabase();
        sequenceDb.CreateSequence(100);
        CreateRows(first);
        CreateRows(second);
        using var start = new Barrier(2);
        Task<string[]> Run(LocalSqlDatabase target) => Task.Run(() =>
        {
            Assert.True(start.SignalAndWait(TimeSpan.FromSeconds(15)));
            return Import(target, Service(target, sequenceDb), 10);
        });
        var allocations = await Task.WhenAll(Run(first), Run(second));
        Assert.Equal(Enumerable.Range(101, 20).Select(x => x.ToString("X12")), allocations.SelectMany(x => x).Order(StringComparer.Ordinal));
        Assert.Equal(120, Value(sequenceDb));
        Assert.Equal(11, first.Scalar<int>("SELECT COUNT(*) FROM dbo.ImportedRows"));
        Assert.Equal(11, second.Scalar<int>("SELECT COUNT(*) FROM dbo.ImportedRows"));
    }

    [LocalSqlFact]
    public void Research_preflight_and_allocation_both_ignore_invalid_target_sequence()
    {
        using var sequenceDb = new LocalSqlDatabase();
        using var target = new LocalSqlDatabase();
        sequenceDb.CreateSequence(100);
        target.CreateSequence(-1);
        // Explicit schema fixture, independent of the production DataTable builder.
        target.Execute("""
            CREATE TABLE dbo.SIRD_RESEARCH_AUTHORIZATION_STATISTICS (
              RPT_SEQ int IDENTITY(1,1) NOT NULL,
              RESEARCH_AUTH_KEY varchar(12) NOT NULL, RESEARCH_AUTH_SERIAL_KEY int NOT NULL,
              DATA_SOURCE varchar(12) NOT NULL, YEAR int NOT NULL, UNIVERSITY_KEY varchar(12) NOT NULL,
              INVESTIGATE varchar(12) NOT NULL, TYPE varchar(12) NOT NULL, COUNT int NOT NULL,
              HAVE_DATA varchar(1) NOT NULL, ACTIVE varchar(1) NOT NULL, TRX_DATE varchar(19) NOT NULL,
              TRX_USER_KEY varchar(12) NOT NULL, TRX_USER_SERIAL_KEY int NOT NULL, REPRESENTATIVE_UNIT varchar(100) NULL);
            """);
        var row = new ResearchAuthorizationDataModel(0, "temporary", 1, "TVEDB", 114, "UNI", "A", "B", 3, "Y", "N", "2026/11/04 00:00:00", "Robot", 1, null);
        var result = new SqlResearchAuthorizationPersistence(new SqlAccountingDbContextFactory(target.ConnectionString), Service(target, sequenceDb))
            .Commit(new(false, "fixture", [row]), new("fixture.xlsx", null, false, "json", null, ReportPersistenceTarget.Mssql));
        Assert.Equal(1, result.CommittedRowCount);
        Assert.Equal("000000000065", target.Scalar<string>("SELECT RESEARCH_AUTH_KEY FROM dbo.SIRD_RESEARCH_AUTHORIZATION_STATISTICS"));
        Assert.Equal(101, Value(sequenceDb));
        Assert.Equal(-1, Value(target));
    }

    private static DapperSysSequenceService Service(LocalSqlDatabase target, LocalSqlDatabase source)
        => DapperSysSequenceService.FromSameServerConnections(target.ConnectionString, source.ConnectionString);

    private static long Value(LocalSqlDatabase database)
        => database.Scalar<long>("SELECT NOW_VALUE FROM dbo.SYS_SEQ WHERE ID='SEQ_RPT'");

    private static void CreateRows(LocalSqlDatabase database) => database.Execute("""
        CREATE TABLE dbo.ImportedRows (
          BusinessKey varchar(12) NOT NULL PRIMARY KEY,
          Value varchar(20) NOT NULL CHECK (Value <> 'reject'));
        INSERT dbo.ImportedRows VALUES ('EXISTING','preserve');
        """);

    private static DataTable Rows(string key, string value)
    {
        var rows = new DataTable("dbo.ImportedRows");
        rows.Columns.Add("BusinessKey", typeof(string));
        rows.Columns.Add("Value", typeof(string));
        rows.Rows.Add(key, value);
        return rows;
    }

    private static string[] Import(LocalSqlDatabase database, DapperSysSequenceService service, int count)
    {
        using var context = new SqlAccountingDbContext(database.ConnectionString);
        var keys = service.GetsysKey(context, "SEQ_RPT", count);
        foreach (var key in keys)
        {
            using var rows = Rows(key, "accepted");
            context.BulkInsert(rows);
        }
        context.Commit();
        return keys;
    }
}
