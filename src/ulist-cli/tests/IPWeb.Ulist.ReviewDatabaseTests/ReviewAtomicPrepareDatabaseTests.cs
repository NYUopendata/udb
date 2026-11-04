using System.Data;
using System.Diagnostics;
using IPWeb.Ulist.Application.ExpertiseReview;
using IPWeb.Ulist.Infrastructure.ExpertiseReview;
using Microsoft.Data.SqlClient;

namespace IPWeb.Ulist.ReviewDatabaseTests;

public sealed class ReviewAtomicPrepareDatabaseTests : IAsyncLifetime
{
    private string connection="";
    private string application="";
    public async Task InitializeAsync()
    {
        await new ReviewCaseDatabaseTests().InitializeAsync();
        application="ulist-ai-prepare-test-"+Guid.NewGuid().ToString("N");
        connection=new SqlConnectionStringBuilder(await ReviewRunDatabaseTests.ConnectionAsync()){ApplicationName=application}.ConnectionString;
    }
    public async Task DisposeAsync()
    {
        await using var c=await OpenAsync();
        await using var q=new SqlCommand("""
            DROP TRIGGER IF EXISTS dbo.SyntheticPrepareFailure;
            DECLARE @runs TABLE(id uniqueidentifier);
            INSERT @runs SELECT DISTINCT RUN_ID FROM dbo.QC_EXPERTISE_AI_RESULT WHERE QC_RPT_SEQ>=100;
            DELETE dbo.QC_EXPERTISE_AI_RESULT WHERE RUN_ID IN(SELECT id FROM @runs);
            DELETE dbo.QC_EXPERTISE_AI_RUN WHERE RUN_ID IN(SELECT id FROM @runs);
            """,c);await q.ExecuteNonQueryAsync();
    }
    private async Task<SqlConnection> OpenAsync()
    {
        var c=new SqlConnection(connection);await c.OpenAsync();return c;
    }
    private Task<StoredReviewRun> Prepare(CancellationToken ct=default,ReviewRules? rules=null,ReviewScope? scope=null)
        => new SqlReviewPreparationService(connection).PrepareAsync(scope??ReviewCaseDatabaseTests.Scope,
            ReviewCaseDatabaseTests.Settings,rules??ReviewCaseDatabaseTests.Rules,"test",ct);
    private async Task<int> Number(string sql)
    {
        await using var c=await OpenAsync();await using var q=new SqlCommand(sql,c);return (int)(await q.ExecuteScalarAsync())!;
    }
    private async Task WaitBlockedAsync(int blocker)
    {
        var watch=Stopwatch.StartNew();
        while(watch.Elapsed<TimeSpan.FromSeconds(5))
        {
            await using var c=await OpenAsync();
            await using var q=new SqlCommand("""
                SELECT COUNT(*) FROM sys.dm_exec_requests r JOIN sys.dm_exec_sessions s ON s.session_id=r.session_id
                WHERE r.blocking_session_id=@blocker AND s.program_name=@application AND r.wait_type LIKE 'LCK%'
                """,c);
            q.Parameters.Add("@blocker",SqlDbType.Int).Value=blocker;q.Parameters.Add("@application",SqlDbType.NVarChar,128).Value=application;
            if((int)(await q.ExecuteScalarAsync())!>0)return;
            await Task.Delay(20);
        }
        throw new TimeoutException("PrepareDidNotReachBlockedPersistenceBoundary");
    }
    [Theory]
    [InlineData("teacher")]
    [InlineData("human-status")]
    [InlineData("new-case")]
    [InlineData("mapping")]
    [InlineData("period")]
    [InlineData("university")]
    public async Task SourceLocksSurviveUntilRunIsSaved(string variant)
    {
        await using var gate=await OpenAsync();await using var t=(SqlTransaction)await gate.BeginTransactionAsync();
        await using var hold=new SqlCommand("SELECT COUNT(*) FROM dbo.QC_EXPERTISE_AI_RUN WITH(TABLOCKX,HOLDLOCK); SELECT @@SPID",gate,t);
        await using(var r=await hold.ExecuteReaderAsync()) { await r.NextResultAsync();await r.ReadAsync();blockerId=r.GetInt16(0); }
        var pending=Prepare();
        try
        {
            await WaitBlockedAsync(blockerId);
            await using var writer=await OpenAsync();
            var sql=variant switch
            {
                "new-case"=>"INSERT dbo.QC_TEACHER_EXPERTISE(RPT_SEQ,QC_TEACHER_KEY,QC_TEACHER_SERIAL_KEY,PERIOD_KEY,UNIVERSITY_KEY,UNIT_NAME,TEACHER_KEY,HIS_EXPERTISE,CHECK_STATUS,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY,DATA_SOURCE) SELECT 103,'qc103',QC_TEACHER_SERIAL_KEY,PERIOD_KEY,UNIVERSITY_KEY,UNIT_NAME,TEACHER_KEY,HIS_EXPERTISE,CHECK_STATUS,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY,DATA_SOURCE FROM dbo.QC_TEACHER_EXPERTISE WHERE RPT_SEQ=102",
                "teacher"=>"UPDATE dbo.SYS_B_TEACHER SET EXPERTISE=N'並行新原文' WHERE TEACHER_KEY='shared'",
                "human-status"=>"UPDATE dbo.QC_TEACHER_EXPERTISE SET CHECK_STATUS='Y' WHERE RPT_SEQ=100",
                "mapping"=>"UPDATE dbo.ULIST_IMPORT_ROW_MAP SET SOURCE_ROW_ID='changed' WHERE BATCH_ID='case-batch' AND TARGET_TABLE='SYS_B_TEACHER'",
                "period"=>"UPDATE dbo.SYS_B_PERIOD SET YEAR=114 WHERE PERIOD_KEY='p115'",
                _=>"UPDATE dbo.SYS_B_UNIVERSITY SET UNIVERSITY_NAME=N'新校名' WHERE UNIVERSITY_KEY='uh'"
            };
            await using var update=new SqlCommand("SET LOCK_TIMEOUT 250; "+sql,writer);
            var error=await Assert.ThrowsAsync<SqlException>(()=>update.ExecuteNonQueryAsync());Assert.Equal(1222,error.Number);
        }
        finally { await t.RollbackAsync();await pending; }
        var saved=await pending;
        Assert.Equal(3,saved.Results.Count);Assert.Equal("N",saved.Snapshot.Cases[0].Source.CheckStatus);
        Assert.Contains("量子",saved.Snapshot.Cases[0].Source.CurrentText);
        Assert.Equal(0,await Number("SELECT COUNT(*) FROM dbo.QC_TEACHER_EXPERTISE WHERE RPT_SEQ>=100 AND CHECK_STATUS<>'N'"));
    }
    private int blockerId;

    [Fact]
    public async Task CancellationBeforePersistenceReleasesSourceLocksAndCreatesNothing()
    {
        var before=await Number("SELECT COUNT(*) FROM dbo.QC_EXPERTISE_AI_RUN");
        await using var gate=await OpenAsync();await using var t=(SqlTransaction)await gate.BeginTransactionAsync();
        await using var hold=new SqlCommand("SELECT COUNT(*) FROM dbo.QC_EXPERTISE_AI_RUN WITH(TABLOCKX,HOLDLOCK); SELECT @@SPID",gate,t);
        await using(var r=await hold.ExecuteReaderAsync()){await r.NextResultAsync();await r.ReadAsync();blockerId=r.GetInt16(0);}
        using var cancel=new CancellationTokenSource();var pending=Prepare(cancel.Token);
        try { await WaitBlockedAsync(blockerId);cancel.Cancel();await Assert.ThrowsAnyAsync<OperationCanceledException>(()=>pending); }
        finally { cancel.Cancel();await t.RollbackAsync();try {await pending;}catch(OperationCanceledException){}catch(SqlException){} }
        Assert.Equal(before,await Number("SELECT COUNT(*) FROM dbo.QC_EXPERTISE_AI_RUN"));
        await using var c=await OpenAsync();await using var update=new SqlCommand("SET LOCK_TIMEOUT 250; UPDATE dbo.QC_TEACHER_EXPERTISE SET CHECK_STATUS='Y' WHERE RPT_SEQ=100",c);
        Assert.Equal(1,await update.ExecuteNonQueryAsync());
    }
    [Fact]
    public async Task ResultInsertionFailureRollsBackRunAndReleasesSourceLocks()
    {
        var before=await Number("SELECT COUNT(*) FROM dbo.QC_EXPERTISE_AI_RUN");
        await using var c=await OpenAsync();
        await using(var trigger=new SqlCommand("CREATE TRIGGER dbo.SyntheticPrepareFailure ON dbo.QC_EXPERTISE_AI_RESULT AFTER INSERT AS THROW 51091, 'SyntheticPrepareFailure', 1;",c))await trigger.ExecuteNonQueryAsync();
        var error=await Assert.ThrowsAsync<SqlException>(()=>Prepare());Assert.Equal(51091,error.Number);
        Assert.Equal(before,await Number("SELECT COUNT(*) FROM dbo.QC_EXPERTISE_AI_RUN"));
        Assert.Equal(0,await Number("SELECT COUNT(*) FROM dbo.QC_EXPERTISE_AI_RESULT WHERE QC_RPT_SEQ>=100"));
        await using var update=new SqlCommand("SET LOCK_TIMEOUT 250; UPDATE dbo.SYS_B_TEACHER SET EXPERTISE=N'可修改' WHERE TEACHER_KEY='shared'",c);
        Assert.Equal(1,await update.ExecuteNonQueryAsync());
    }
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task ConcurrentIdenticalAndDifferentPreparationsCompleteWithoutDeadlocks(bool different)
    {
        var results=await Task.WhenAll(Enumerable.Range(0,6).Select(i=>Prepare(rules:ReviewCaseDatabaseTests.Rules with {Context=different?"規則"+i:"相同規則"})));
        Assert.Equal(different?6:1,results.Select(r=>r.RunId).Distinct().Count());Assert.All(results,r=>Assert.Equal(3,r.Results.Count));
    }
    [Fact]
    public async Task SavedKeyRestoresOriginalSnapshotAfterSourceAndHumanStateChange()
    {
        var first=await Prepare();
        await using var c=await OpenAsync();await using var q=new SqlCommand("UPDATE dbo.SYS_B_TEACHER SET EXPERTISE=N'新原文'; UPDATE dbo.QC_TEACHER_EXPERTISE SET CHECK_STATUS='Y' WHERE RPT_SEQ=100",c);await q.ExecuteNonQueryAsync();
        var restored=await new SqlReviewRunStore(connection).FindByKeyAsync(first.Snapshot.RunKey);
        Assert.Equal(ReviewPreparation.CanonicalJson(first.Snapshot),ReviewPreparation.CanonicalJson(restored!.Snapshot));
        await Assert.ThrowsAsync<ArgumentException>(()=>Prepare());
        var next=await Prepare(scope:ReviewCaseDatabaseTests.Scope with {ExpectedCount=2});
        Assert.NotEqual(first.RunId,next.RunId);Assert.Equal(new[]{101,102},next.Snapshot.Cases.Select(x=>x.Source.QcRptSeq));
    }
    [Fact]
    public async Task PersistenceGateTimeoutDoesNotCreateRunAndCanBeRetriedExplicitly()
    {
        var before=await Number("SELECT COUNT(*) FROM dbo.QC_EXPERTISE_AI_RUN");
        await using var gate=await OpenAsync();await using var t=(SqlTransaction)await gate.BeginTransactionAsync();
        await using var hold=new SqlCommand("DECLARE @r int; EXEC @r=sys.sp_getapplock @Resource=N'ulist:ai:prepare:persist',@LockMode='Exclusive',@LockOwner='Transaction'; SELECT @r",gate,t);
        Assert.True((int)(await hold.ExecuteScalarAsync())!>=0);
        var error=await Assert.ThrowsAsync<SqlException>(()=>Prepare());Assert.Equal(51092,error.Number);
        Assert.Equal(before,await Number("SELECT COUNT(*) FROM dbo.QC_EXPERTISE_AI_RUN"));
        await t.RollbackAsync();Assert.Equal(3,(await Prepare()).Results.Count);
    }

}
