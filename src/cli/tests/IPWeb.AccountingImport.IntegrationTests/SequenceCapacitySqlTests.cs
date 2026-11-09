using Dapper;
using IPWeb.ReportImport.Cli.Infrastructure.Database;
using IPWeb.ReportImport.Cli.Infrastructure.Persistence;
using NSubstitute;

namespace IPWeb.AccountingImport.IntegrationTests;

public sealed class SequenceCapacitySqlTests
{
    [Fact]
    public void Negative_count_is_rejected_before_accessing_connection()
    {
        var context = Substitute.For<IAccountingDbContext>();
        Assert.Throws<ArgumentOutOfRangeException>(() => new DapperSysSequenceService(database: null).GetsysKey(context,"SEQ_RPT",-1));
        _ = context.DidNotReceive().Connection;
    }

    [LocalSqlFact]
    public void Last_legal_key_is_committed_without_wrapping()
    {
        using var db = new LocalSqlDatabase();
        db.CreateSequence(int.MaxValue - 1);
        using (var context = new SqlAccountingDbContext(db.ConnectionString))
        {
            Assert.Equal(["00007FFFFFFF"],new DapperSysSequenceService(database: null).GetsysKey(context,"SEQ_RPT",1));
            context.Commit();
        }
        Assert.Equal(int.MaxValue,db.Scalar<long>("SELECT NOW_VALUE FROM dbo.SYS_SEQ"));
    }

    [LocalSqlFact]
    public void Overflow_is_rejected_before_any_update()
    {
        using var db = new LocalSqlDatabase();
        db.CreateSequence(0);
        foreach (var (start,count) in new[] {(int.MaxValue,1),(int.MaxValue-1,2)})
        {
            db.Execute("UPDATE dbo.SYS_SEQ SET NOW_VALUE=@start",new { start });
            db.Execute("CREATE TRIGGER dbo.RejectSequenceUpdate ON dbo.SYS_SEQ AFTER UPDATE AS THROW 51000, 'Unexpected sequence update', 1;");
            using (var context = new SqlAccountingDbContext(db.ConnectionString))
            {
                Assert.Throws<OverflowException>(() => new DapperSysSequenceService(database: null).GetsysKey(context,"SEQ_RPT",count));
                Assert.Equal(start,context.Connection.ExecuteScalar<long>("SELECT NOW_VALUE FROM dbo.SYS_SEQ",transaction:context.Transaction));
                context.Commit();
            }
            Assert.Equal(start,db.Scalar<long>("SELECT NOW_VALUE FROM dbo.SYS_SEQ"));
            db.Execute("DROP TRIGGER dbo.RejectSequenceUpdate");
        }
    }

    [LocalSqlFact]
    public void Zero_count_validates_sequence_but_never_updates_it()
    {
        using var db = new LocalSqlDatabase();
        db.CreateSequence(int.MaxValue);
        db.Execute("CREATE TRIGGER dbo.RejectSequenceUpdate ON dbo.SYS_SEQ AFTER UPDATE AS THROW 51000, 'Unexpected sequence update', 1;");
        using (var context = new SqlAccountingDbContext(db.ConnectionString))
        {
            Assert.Empty(new DapperSysSequenceService(database: null).GetsysKey(context,"SEQ_RPT",0));
            Assert.Throws<InvalidOperationException>(() => new DapperSysSequenceService(database: null).GetsysKey(context,"MISSING",0));
            context.Commit();
        }
        Assert.Equal(int.MaxValue,db.Scalar<long>("SELECT NOW_VALUE FROM dbo.SYS_SEQ"));
    }

    [LocalSqlFact]
    public void Negative_current_value_is_rejected_even_for_zero_count()
    {
        using var db = new LocalSqlDatabase();
        db.CreateSequence(-1);
        using (var context = new SqlAccountingDbContext(db.ConnectionString))
        {
            foreach(var count in new[] {0,1})
                Assert.Throws<InvalidOperationException>(() => new DapperSysSequenceService(database: null).GetsysKey(context,"SEQ_RPT",count));
            context.Commit();
        }
        Assert.Equal(-1,db.Scalar<long>("SELECT NOW_VALUE FROM dbo.SYS_SEQ"));
    }
}
