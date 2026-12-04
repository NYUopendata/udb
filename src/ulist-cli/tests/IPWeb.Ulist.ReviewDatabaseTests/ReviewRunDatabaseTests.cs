using System.Data;
using System.Text.Json;
using IPWeb.Ulist.Application.ExpertiseReview;
using IPWeb.Ulist.Infrastructure.ExpertiseReview;
using Microsoft.Data.SqlClient;

[assembly: CollectionBehavior(DisableTestParallelization = true)]
namespace IPWeb.Ulist.ReviewDatabaseTests;

public sealed class ReviewRunDatabaseTests
{
    internal static async Task<string> ConnectionAsync()
    {
        var path = Environment.GetEnvironmentVariable("ULIST_AI_CONNECTION_FILE")
            ?? throw new InvalidOperationException("IsolatedAiContainerRequired");
        var value = new SqlConnectionStringBuilder(await File.ReadAllTextAsync(path));
        if (!value.DataSource.StartsWith("127.0.0.1,", StringComparison.Ordinal)
            || value.InitialCatalog != "UlistExpertiseReviewAcceptance")
            throw new InvalidOperationException("IsolatedAiContainerRequired");
        await using var c = new SqlConnection(value.ConnectionString); await c.OpenAsync();
        await using var q = new SqlCommand("SELECT CONVERT(nvarchar(100),value) FROM sys.extended_properties WHERE class=0 AND name=N'UlistAcceptancePurpose'", c);
        if ((string?)await q.ExecuteScalarAsync() != "ai-run-write") throw new InvalidOperationException("IsolatedAiContainerRequired");
        return value.ConnectionString;
    }
    internal static PreparedReview Snapshot(int count = 2, string? context = null, string model = "fixture-decision")
    {
        var rows = Enumerable.Range(1,count).Select(i => new ReviewCase(i,"batch-1",i==1?"HEDB":"TVEDB",
            i==1?"SYS_B_TEACHER":"SYS_B_TEACHER_WRONG",115,"first","p115","u1","same-teacher",
            "合成姓名",null,null," 舊原文 ",string.Concat(Enumerable.Repeat("😀",300))+" 合成姓名 ","Y","N"));
        return ReviewPreparation.Prepare(new(115,"first","all",["batch-1"],count),rows,
            new(1,new("choice",model),new("per-option","fixture-remarks"),new()),
            new(1,context??Guid.NewGuid().ToString(),new Dictionary<string,string>{{"A","無誤"}},
                new Dictionary<string,string>{{"A","無誤規則"},{"REVIEW","人工複核"}}));
    }
    private static async Task<object?> SqlAsync(string cs, string sql, Guid id)
    {
        await using var c=new SqlConnection(cs); await c.OpenAsync(); await using var q=new SqlCommand(sql,c);
        q.Parameters.Add("@id",SqlDbType.UniqueIdentifier).Value=id; return await q.ExecuteScalarAsync();
    }

    [Fact]
    public async Task RoundTripPreservesRawSourcesModelsAndUnicodeWithoutWritingHumanTables()
    {
        var cs=await ConnectionAsync(); var store=new SqlReviewRunStore(cs); var p=Snapshot();
        var before=await SqlAsync(cs,"SELECT CHECKSUM_AGG(BINARY_CHECKSUM(*)) FROM dbo.QC_TEACHER_EXPERTISE",Guid.Empty);
        var human=await SqlAsync(cs,"SELECT CHECKSUM_AGG(BINARY_CHECKSUM(*)) FROM dbo.QCT_EXPERTISE_ERROR",Guid.Empty);
        var saved=await store.SaveAsync(p,"test"); var loaded=await store.FindByKeyAsync(p.RunKey);
        Assert.NotNull(loaded); Assert.Equal(saved.RunId,loaded.RunId); Assert.Equal("Prepared",loaded.Status);
        Assert.Equal(ReviewPreparation.CanonicalJson(p),ReviewPreparation.CanonicalJson(loaded.Snapshot));
        Assert.Equal(2,loaded.Results.Count); Assert.All(loaded.Results,r=>{Assert.Equal("pending",r.DecisionStatus);Assert.Equal(8,r.RowVersion.Length);});
        Assert.Equal(before,await SqlAsync(cs,"SELECT CHECKSUM_AGG(BINARY_CHECKSUM(*)) FROM dbo.QC_TEACHER_EXPERTISE",Guid.Empty));
        Assert.Equal(human,await SqlAsync(cs,"SELECT CHECKSUM_AGG(BINARY_CHECKSUM(*)) FROM dbo.QCT_EXPERTISE_ERROR",Guid.Empty));
    }

    [Fact]
    public async Task ConcurrentPrepareAndLostReceiptResolveOneRun()
    {
        var cs=await ConnectionAsync();var p=Snapshot();
        var saved=await Task.WhenAll(Enumerable.Range(0,8).Select(_=>new SqlReviewRunStore(cs).SaveAsync(p,"test")));
        Assert.Single(saved.Select(x=>x.RunId).Distinct()); Assert.All(saved,x=>Assert.Equal(2,x.Results.Count));
        // The caller loses the returned receipt; a new process can resolve by semantic key.
        var reconciled=await new SqlReviewRunStore(cs).FindByKeyAsync(p.RunKey);
        Assert.Equal(saved[0].RunId,reconciled!.RunId);
    }

    [Fact]
    public async Task RepeatedPrepareDoesNotResetSuccessfulJobsOrAttempts()
    {
        var cs=await ConnectionAsync();var p=Snapshot();var store=new SqlReviewRunStore(cs);var saved=await store.SaveAsync(p,"test");
        await SqlAsync(cs,"""
            UPDATE dbo.QC_EXPERTISE_AI_RUN SET STATUS='Completed' WHERE RUN_ID=@id;
            UPDATE dbo.QC_EXPERTISE_AI_RESULT SET DECISION_STATUS='ok',REMARK_STATUS='ok',FINAL_CODES_JSON=N'["A"]' WHERE RUN_ID=@id;
            INSERT dbo.QC_EXPERTISE_AI_ATTEMPT(RESULT_ID,STAGE,OPTION_CODE,ATTEMPT_NO,REQUEST_HASH,STATUS,STARTED_AT)
            SELECT RESULT_ID,'Decision',N'',1,REPLICATE('b',64),'Succeeded',SYSDATETIMEOFFSET() FROM dbo.QC_EXPERTISE_AI_RESULT WHERE RUN_ID=@id;
            """,saved.RunId);
        var again=await store.SaveAsync(p,"other"); Assert.Equal(saved.RunId,again.RunId);Assert.Equal("Completed",again.Status);
        Assert.All(again.Results,r=>Assert.Equal("ok",r.DecisionStatus));
        Assert.Equal(2,await SqlAsync(cs,"SELECT COUNT(*) FROM dbo.QC_EXPERTISE_AI_ATTEMPT a JOIN dbo.QC_EXPERTISE_AI_RESULT r ON a.RESULT_ID=r.RESULT_ID WHERE r.RUN_ID=@id",saved.RunId));
    }

    [Fact]
    public async Task MissingCaseRollsBackEntireRun()
    {
        var cs=await ConnectionAsync(); var store=new SqlReviewRunStore(cs);var p=Snapshot(3);
        var ex=await Assert.ThrowsAsync<SqlException>(()=>store.SaveAsync(p,"test"));Assert.Equal(547,ex.Number);
        Assert.Null(await store.FindByKeyAsync(p.RunKey));
    }

    [Fact]
    public async Task EmptyRunAndChangedModelHaveDistinctDurableIdentity()
    {
        var cs=await ConnectionAsync(); var store=new SqlReviewRunStore(cs);var context=Guid.NewGuid().ToString();
        var a=await store.SaveAsync(Snapshot(0,context),"test");var b=await store.SaveAsync(Snapshot(0,context,"other-model"),"test");
        Assert.NotEqual(a.RunId,b.RunId);Assert.Empty(a.Results);
        Assert.Contains("fixture-decision",(await store.FindByKeyAsync(a.Snapshot.RunKey))!.Snapshot.SettingsJson);
    }

    [Theory]
    [InlineData("text")]
    [InlineData("settings")]
    [InlineData("version")]
    [InlineData("missing-case")]
    [InlineData("local-check")]
    public async Task CorruptSavedSnapshotIsRejectedInsteadOfRepaired(string variant)
    {
        var cs=await ConnectionAsync();var store=new SqlReviewRunStore(cs);var p=Snapshot();var saved=await store.SaveAsync(p,"test");
        var sql=variant switch
        {
            "text"=>"UPDATE dbo.QC_EXPERTISE_AI_RESULT SET CURRENT_TEXT=N'corrupt' WHERE RUN_ID=@id",
            "settings"=>"UPDATE dbo.QC_EXPERTISE_AI_RUN SET SETTINGS_JSON=JSON_MODIFY(SETTINGS_JSON,'$.decision.model','different') WHERE RUN_ID=@id",
            "version"=>"UPDATE dbo.QC_EXPERTISE_AI_RUN SET SCHEMA_VERSION=2 WHERE RUN_ID=@id",
            "missing-case"=>"DELETE dbo.QC_EXPERTISE_AI_RESULT WHERE RUN_ID=@id AND QC_RPT_SEQ=2",
            _=>"UPDATE dbo.QC_EXPERTISE_AI_RESULT SET LOCAL_CHECK_JSON=N'{}' WHERE RUN_ID=@id"
        };
        await SqlAsync(cs,sql,saved.RunId);
        var error=await Assert.ThrowsAsync<InvalidDataException>(()=>store.FindByKeyAsync(p.RunKey));
        Assert.Equal("ExpertiseReview.SnapshotCorrupt",error.Message);
        await Assert.ThrowsAsync<InvalidDataException>(()=>store.SaveAsync(p,"test"));
    }

    [Fact]
    public async Task ForgedSnapshotAndOversizedActorNeverCreateRun()
    {
        var cs=await ConnectionAsync();var store=new SqlReviewRunStore(cs);var p=Snapshot();
        await Assert.ThrowsAsync<ArgumentException>(()=>store.SaveAsync(p with { InputHash=new string('a',64) },"test"));
        await Assert.ThrowsAsync<ArgumentException>(()=>store.SaveAsync(p,new string('文',13)));
        Assert.Null(await store.FindByKeyAsync(p.RunKey));
    }
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task ContendedPrepareStopsOnTimeoutOrCancellationWithoutPartialRun(bool cancel)
    {
        var cs=await ConnectionAsync(); var store=new SqlReviewRunStore(cs); var p=Snapshot();
        await using var blocker=new SqlConnection(cs); await blocker.OpenAsync();
        await using var transaction=(SqlTransaction)await blocker.BeginTransactionAsync();
        await using var gate=new SqlCommand("DECLARE @r int; EXEC @r=sys.sp_getapplock @Resource=@resource,@LockMode='Exclusive',@LockOwner='Transaction'; SELECT @r",blocker,transaction);
        gate.Parameters.Add("@resource",SqlDbType.NVarChar,255).Value="ulist:ai:prepare:"+p.RunKey;
        Assert.True((int)(await gate.ExecuteScalarAsync())! >= 0);
        using var cancellation=new CancellationTokenSource();
        if(cancel) cancellation.CancelAfter(TimeSpan.FromMilliseconds(250));
        if(cancel) await Assert.ThrowsAnyAsync<OperationCanceledException>(()=>store.SaveAsync(p,"test",cancellation.Token));
        else Assert.Equal(51090,(await Assert.ThrowsAsync<SqlException>(()=>store.SaveAsync(p,"test"))).Number);
        Assert.Null(await store.FindByKeyAsync(p.RunKey));
        await transaction.RollbackAsync();
        Assert.Equal(2,(await store.SaveAsync(p,"test")).Results.Count);
    }

    [Fact]
    public async Task LegacyProtocolSnapshotStillReadsAndNewProtocolHasSeparateRun()
    {
        var initial=Snapshot(1);var settings=ReviewPreparation.ParseSettings(initial.SettingsJson);
        var rules=JsonSerializer.Deserialize<ReviewRules>(initial.RulesJson,new JsonSerializerOptions{PropertyNamingPolicy=JsonNamingPolicy.CamelCase})!;
        var rows=initial.Cases.Select(x=>x.Source with{CurrentText="same-teacher 研究"}).ToArray();
        var scope=new ReviewScope(115,"first","all",["batch-1"],1);
        var legacy=ReviewPreparation.Prepare(scope,rows,settings with{ProtocolVersion=1},rules);
        var current=ReviewPreparation.Prepare(scope,rows,settings,rules);
        var store=new SqlReviewRunStore(await ConnectionAsync());
        var oldRun=await store.SaveAsync(legacy,"test");var newRun=await store.SaveAsync(current,"test");
        Assert.NotEqual(oldRun.RunId,newRun.RunId);
        var read=(await store.FindByKeyAsync(legacy.RunKey))!;
        Assert.Equal(ReviewPreparation.CanonicalJson(legacy),ReviewPreparation.CanonicalJson(read.Snapshot));
        Assert.Equal("same-teacher 研究",read.Snapshot.Cases[0].ApiInput.CurrentExpertise);
        Assert.Equal("[已隱去] 研究",(await store.FindByKeyAsync(current.RunKey))!.Snapshot.Cases[0].ApiInput.CurrentExpertise);
        Assert.Throws<ArgumentException>(()=>ReviewRequestBuilder.Decision(read.Snapshot,read.Snapshot.Cases[0].CaseId));
    }
}
