using System.Data;
using IPWeb.Ulist.Application.ExpertiseReview;
using IPWeb.Ulist.Infrastructure.ExpertiseReview;
using Microsoft.Data.SqlClient;
namespace IPWeb.Ulist.ReviewDatabaseTests;

public sealed class ReviewAttemptStartDatabaseTests : IDisposable
{
    private readonly string root=Path.Combine(Path.GetTempPath(),"ulist-attempt-"+Guid.NewGuid().ToString("N"));
    public ReviewAttemptStartDatabaseTests()=>Directory.CreateDirectory(root);
    public void Dispose()=>Directory.Delete(root,true);
    private ReviewArtifactStore Artifacts=>new(root);
    private static async Task<(string Cs,StoredReviewRun Run)> Setup()
    {
        var cs=await ReviewRunDatabaseTests.ConnectionAsync();
        return(cs,await new SqlReviewRunStore(cs).SaveAsync(ReviewRunDatabaseTests.Snapshot(1),"test"));
    }
    private ReviewRequestReceipt Request(StoredReviewRun run,IReviewRunLease lease,int number=1)
        =>new(1,run.RunId,lease.OwnerId,new(new(run.Results[0].ResultId,ReviewStage.Decision,""),number),run.Snapshot.Cases[0].InputHash,"test",[123,125]);
    private Task<ReviewArtifactRef> Write(ReviewRequestReceipt receipt)=>Artifacts.WriteJsonAsync(Guid.NewGuid().ToString("N")+".json",receipt);
    private static async Task<object?> Sql(string cs,Guid run,string sql)
    {
        await using var c=new SqlConnection(cs);await c.OpenAsync();await using var q=new SqlCommand(sql,c);
        q.Parameters.Add("@run",SqlDbType.UniqueIdentifier).Value=run;return await q.ExecuteScalarAsync();
    }
    private static Task<object?> Count(string cs,Guid run)=>Sql(cs,run,"SELECT COUNT(*) FROM dbo.QC_EXPERTISE_AI_ATTEMPT a JOIN dbo.QC_EXPERTISE_AI_RESULT r ON r.RESULT_ID=a.RESULT_ID WHERE r.RUN_ID=@run");
    private static async Task Error(string code,Func<Task> action)
        =>Assert.Equal("ExpertiseReview."+code,(await Assert.ThrowsAsync<ReviewAttemptConflictException>(action)).Message);

    [Fact]
    public async Task StartedIsDurableAndConcurrentReplayAuthorizesOnlyOneDispatch()
    {
        var f=await Setup();await using var lease=await new SqlReviewRunLeaseProvider(f.Cs).AcquireAsync(f.Run.RunId);
        var reference=await Write(Request(f.Run,lease));var store=new SqlReviewAttemptStore(lease,Artifacts);
        var results=await Task.WhenAll(Enumerable.Range(0,6).Select(_=>store.StartAsync(reference,f.Run.Results[0].RowVersion)));
        Assert.Single(results,x=>x.Disposition==ReviewAttemptStartDisposition.Created);
        Assert.Equal(5,results.Count(x=>x.Disposition==ReviewAttemptStartDisposition.AlreadyRecorded));
        Assert.Single(results.Select(x=>x.Attempt!.AttemptId).Distinct());Assert.Equal(1,await Count(f.Cs,f.Run.RunId));
        Assert.All(results,x=>{Assert.Equal("Started",x.Attempt!.Status);Assert.Equal(reference,x.Attempt.RequestArtifact);Assert.Equal(ReviewPreparation.Hash("{}"),x.Attempt.RequestHash);});
        Assert.Equal(1,await Sql(f.Cs,f.Run.RunId,"SELECT COUNT(*) FROM dbo.QC_EXPERTISE_AI_ATTEMPT a JOIN dbo.QC_EXPERTISE_AI_RESULT r ON r.RESULT_ID=a.RESULT_ID WHERE r.RUN_ID=@run AND a.USAGE_JSON IS NULL AND a.ESTIMATED_COST IS NULL AND a.FINISHED_AT IS NULL"));
    }
    [Theory]
    [InlineData("input","AttemptInputMismatch")]
    [InlineData("owner","AttemptOwnerMismatch")]
    [InlineData("run","AttemptRunMismatch")]
    [InlineData("version","AttemptReceiptInvalid")]
    [InlineData("option","AttemptReceiptInvalid")]
    [InlineData("sequence","AttemptSequenceInvalid")]
    [InlineData("rowversion","ResultVersionConflict")]
    public async Task InvalidStartDoesNotWriteOrLoseHealthyLease(string variant,string code)
    {
        var f=await Setup();await using var lease=await new SqlReviewRunLeaseProvider(f.Cs).AcquireAsync(f.Run.RunId);
        var request=Request(f.Run,lease);var version=f.Run.Results[0].RowVersion;
        request=variant switch
        {
            "input"=>request with{InputHash=new string('f',64)},"owner"=>request with{OwnerId=Guid.NewGuid()},
            "run"=>request with{RunId=Guid.NewGuid()},"version"=>request with{SchemaVersion=2},
            "option"=>request with{Attempt=request.Attempt with{Job=request.Attempt.Job with{OptionCode="K"}}},
            "sequence"=>request with{Attempt=request.Attempt with{Number=2}},_=>request
        };
        if(variant=="rowversion")version=new byte[8];
        var reference=await Write(request);
        await Error(code,()=>new SqlReviewAttemptStore(lease,Artifacts).StartAsync(reference,version));
        Assert.Equal(0,await Count(f.Cs,f.Run.RunId));await lease.CheckAsync();
    }
    [Fact]
    public async Task ExistingNaturalKeyCannotChangeRequestAndIgnoresLaterResultVersion()
    {
        var f=await Setup();await using var lease=await new SqlReviewRunLeaseProvider(f.Cs).AcquireAsync(f.Run.RunId);
        var request=Request(f.Run,lease);var reference=await Write(request);var store=new SqlReviewAttemptStore(lease,Artifacts);
        await store.StartAsync(reference,f.Run.Results[0].RowVersion);
        await Sql(f.Cs,f.Run.RunId,"UPDATE dbo.QC_EXPERTISE_AI_RESULT SET NEEDS_REVIEW=0 WHERE RUN_ID=@run");
        Assert.Equal(ReviewAttemptStartDisposition.AlreadyRecorded,(await store.StartAsync(reference,new byte[8])).Disposition);
        var conflict=await Write(request with{Body=[1]});
        await Error("AttemptRequestConflict",()=>store.StartAsync(conflict,f.Run.Results[0].RowVersion));
        Assert.Equal(1,await Count(f.Cs,f.Run.RunId));
    }
    [Fact]
    public async Task SuccessfulResultReturnsCompleteWithoutNewAttempt()
    {
        var f=await Setup();await using var lease=await new SqlReviewRunLeaseProvider(f.Cs).AcquireAsync(f.Run.RunId);
        await Sql(f.Cs,f.Run.RunId,"UPDATE dbo.QC_EXPERTISE_AI_RESULT SET DECISION_STATUS='ok' WHERE RUN_ID=@run");
        var reference=await Write(Request(f.Run,lease));
        Assert.Equal(ReviewAttemptStartDisposition.JobComplete,(await new SqlReviewAttemptStore(lease,Artifacts).StartAsync(reference,new byte[8])).Disposition);
        Assert.Equal(0,await Count(f.Cs,f.Run.RunId));
    }
    [Fact]
    public async Task DisposedOwnerCannotWriteAndNewOwnerCannotSilentlyRetryUnknown()
    {
        var f=await Setup();var provider=new SqlReviewRunLeaseProvider(f.Cs);var first=await provider.AcquireAsync(f.Run.RunId);
        var reference=await Write(Request(f.Run,first));var store=new SqlReviewAttemptStore(first,Artifacts);
        await store.StartAsync(reference,f.Run.Results[0].RowVersion);await first.DisposeAsync();
        await Assert.ThrowsAsync<ReviewRunLeaseLostException>(()=>store.StartAsync(reference,f.Run.Results[0].RowVersion));
        await using var next=await provider.AcquireAsync(f.Run.RunId);Assert.NotEqual(first.OwnerId,next.OwnerId);
        var retry=await Write(Request(f.Run,next,2));var nextStore=new SqlReviewAttemptStore(next,Artifacts);
        await Error("UnknownRetryConfirmationRequired",()=>nextStore.StartAsync(retry,f.Run.Results[0].RowVersion));
        Assert.Equal(ReviewAttemptStartDisposition.AlreadyRecorded,(await nextStore.StartAsync(reference,f.Run.Results[0].RowVersion)).Disposition);
        var confirmed=await Write(Request(f.Run,next,2) with{UnknownRetryReason="已查收據仍未知",AcknowledgePossibleDuplicateCost=true});
        Assert.Equal(ReviewAttemptStartDisposition.Created,(await nextStore.StartAsync(confirmed,f.Run.Results[0].RowVersion)).Disposition);
        Assert.Equal(2,await Count(f.Cs,f.Run.RunId));
        Assert.Equal("Unknown",await Sql(f.Cs,f.Run.RunId,"SELECT a.STATUS FROM dbo.QC_EXPERTISE_AI_ATTEMPT a JOIN dbo.QC_EXPERTISE_AI_RESULT r ON r.RESULT_ID=a.RESULT_ID WHERE r.RUN_ID=@run AND ATTEMPT_NO=1"));
    }
    [Theory]
    [InlineData("Started","AttemptInFlight")]
    [InlineData("ArtifactPending","AttemptReconciliationRequired")]
    [InlineData("Refused","AttemptTerminal")]
    [InlineData("FatalFailure","AttemptTerminal")]
    [InlineData("InvalidResponse","AttemptTerminal")]
    public async Task NonRetryableJobsCannotCreateAnotherAttempt(string status,string error)
    {
        var f=await Setup();await using var lease=await new SqlReviewRunLeaseProvider(f.Cs).AcquireAsync(f.Run.RunId);
        var store=new SqlReviewAttemptStore(lease,Artifacts);await store.StartAsync(await Write(Request(f.Run,lease)),f.Run.Results[0].RowVersion);
        await using(var c=new SqlConnection(f.Cs))
        {
            await c.OpenAsync();await using var q=new SqlCommand("UPDATE a SET STATUS=@status FROM dbo.QC_EXPERTISE_AI_ATTEMPT a JOIN dbo.QC_EXPERTISE_AI_RESULT r ON r.RESULT_ID=a.RESULT_ID WHERE r.RUN_ID=@run",c);
            q.Parameters.Add("@run",SqlDbType.UniqueIdentifier).Value=f.Run.RunId;q.Parameters.Add("@status",SqlDbType.VarChar,24).Value=status;await q.ExecuteNonQueryAsync();
        }
        var retry=await Write(Request(f.Run,lease,2) with{UnknownRetryReason="retry",AcknowledgePossibleDuplicateCost=true});
        await Error(error,()=>store.StartAsync(retry,f.Run.Results[0].RowVersion));Assert.Equal(1,await Count(f.Cs,f.Run.RunId));
    }
    [Fact]
    public async Task RetryableFailureCreatesSeparateAttemptsUpToFrozenLimit()
    {
        var f=await Setup();await using var lease=await new SqlReviewRunLeaseProvider(f.Cs).AcquireAsync(f.Run.RunId);
        var store=new SqlReviewAttemptStore(lease,Artifacts);
        for(var number=1;number<=3;number++)
        {
            Assert.Equal(ReviewAttemptStartDisposition.Created,(await store.StartAsync(await Write(Request(f.Run,lease,number)),f.Run.Results[0].RowVersion)).Disposition);
            await Sql(f.Cs,f.Run.RunId,"UPDATE a SET STATUS='RetryableFailure' FROM dbo.QC_EXPERTISE_AI_ATTEMPT a JOIN dbo.QC_EXPERTISE_AI_RESULT r ON r.RESULT_ID=a.RESULT_ID WHERE r.RUN_ID=@run");
        }
        var reference=await Write(Request(f.Run,lease,4));
        await Error("AttemptLimitReached",()=>store.StartAsync(reference,f.Run.Results[0].RowVersion));Assert.Equal(3,await Count(f.Cs,f.Run.RunId));
    }
    [Theory]
    [InlineData("pending", "[]", false)]
    [InlineData("ok", "[\"A\"]", true)]
    [InlineData("ok", "[\"K\"]", false)]
    public async Task RemarksRequireCompletedDecisionAndSelectedOption(string decision,string codes,bool allowed)
    {
        var f=await Setup();await using var lease=await new SqlReviewRunLeaseProvider(f.Cs).AcquireAsync(f.Run.RunId);
        await using(var c=new SqlConnection(f.Cs))
        {
            await c.OpenAsync();await using var q=new SqlCommand("UPDATE dbo.QC_EXPERTISE_AI_RESULT SET DECISION_STATUS=@status,FINAL_CODES_JSON=@codes WHERE RUN_ID=@run",c);
            q.Parameters.Add("@run",SqlDbType.UniqueIdentifier).Value=f.Run.RunId;
            q.Parameters.Add("@status",SqlDbType.VarChar,24).Value=decision;q.Parameters.Add("@codes",SqlDbType.NVarChar,-1).Value=codes;await q.ExecuteNonQueryAsync();
        }
        var updated=(await new SqlReviewRunStore(f.Cs).FindByKeyAsync(f.Run.Snapshot.RunKey))!;
        var request=Request(f.Run,lease) with{Attempt=new(new(f.Run.Results[0].ResultId,ReviewStage.Remarks,"A"),1)};
        var reference=await Write(request);var store=new SqlReviewAttemptStore(lease,Artifacts);
        if(allowed)Assert.Equal(ReviewAttemptStartDisposition.Created,(await store.StartAsync(reference,updated.Results[0].RowVersion)).Disposition);
        else await Error("AttemptRemarkJobInvalid",()=>store.StartAsync(reference,updated.Results[0].RowVersion));
        Assert.Equal(allowed?1:0,await Count(f.Cs,f.Run.RunId));
    }
    [Fact]
    public async Task SuccessfulOptionReceiptSkipsEvenIfWholeCaseHasOtherPendingRemarks()
    {
        var f=await Setup();await using var lease=await new SqlReviewRunLeaseProvider(f.Cs).AcquireAsync(f.Run.RunId);
        await Sql(f.Cs,f.Run.RunId,"""
            UPDATE dbo.QC_EXPERTISE_AI_RESULT SET DECISION_STATUS='ok',FINAL_CODES_JSON=N'["A"]',
            OPTION_REMARKS_JSON=N'[{"code":"A","result":{"status":"ok"}}]' WHERE RUN_ID=@run
            """);
        var request=Request(f.Run,lease) with{Attempt=new(new(f.Run.Results[0].ResultId,ReviewStage.Remarks,"A"),1)};
        var result=await new SqlReviewAttemptStore(lease,Artifacts).StartAsync(await Write(request),new byte[8]);
        Assert.Equal(ReviewAttemptStartDisposition.JobComplete,result.Disposition);Assert.Equal(0,await Count(f.Cs,f.Run.RunId));
    }
    [Fact]
    public async Task SuccessInAttemptStopsRepeatBeforeResultAggregation()
    {
        var f=await Setup();await using var lease=await new SqlReviewRunLeaseProvider(f.Cs).AcquireAsync(f.Run.RunId);
        var store=new SqlReviewAttemptStore(lease,Artifacts);await store.StartAsync(await Write(Request(f.Run,lease)),f.Run.Results[0].RowVersion);
        await Sql(f.Cs,f.Run.RunId,"UPDATE a SET STATUS='Succeeded' FROM dbo.QC_EXPERTISE_AI_ATTEMPT a JOIN dbo.QC_EXPERTISE_AI_RESULT r ON r.RESULT_ID=a.RESULT_ID WHERE r.RUN_ID=@run");
        Assert.Equal(ReviewAttemptStartDisposition.JobComplete,(await store.StartAsync(await Write(Request(f.Run,lease,2)),f.Run.Results[0].RowVersion)).Disposition);
        Assert.Equal(1,await Count(f.Cs,f.Run.RunId));
    }
    [Fact]
    public async Task TamperedRequestNeverCreatesStarted()
    {
        var f=await Setup();await using var lease=await new SqlReviewRunLeaseProvider(f.Cs).AcquireAsync(f.Run.RunId);
        var reference=await Write(Request(f.Run,lease));await File.WriteAllTextAsync(Path.Combine(root,reference.Path),"{}");
        await Assert.ThrowsAsync<InvalidDataException>(()=>new SqlReviewAttemptStore(lease,Artifacts).StartAsync(reference,f.Run.Results[0].RowVersion));
        Assert.Equal(0,await Count(f.Cs,f.Run.RunId));await lease.CheckAsync();
    }
    [Fact]
    public async Task KilledOwnerCannotOpenAnotherConnectionToWrite()
    {
        var f=await Setup();var app="ulist-attempt-"+Guid.NewGuid().ToString("N");
        var cs=new SqlConnectionStringBuilder(f.Cs){ApplicationName=app}.ConnectionString;
        await using var lease=await new SqlReviewRunLeaseProvider(cs).AcquireAsync(f.Run.RunId);
        var reference=await Write(Request(f.Run,lease));
        await using(var c=new SqlConnection(f.Cs))
        {
            await c.OpenAsync();await using var query=new SqlCommand("SELECT session_id FROM sys.dm_exec_sessions WHERE program_name=@app",c);
            query.Parameters.Add("@app",SqlDbType.NVarChar,128).Value=app;
            var id=Convert.ToInt32(await query.ExecuteScalarAsync(),System.Globalization.CultureInfo.InvariantCulture);Assert.True(id>0);
            await using var kill=new SqlCommand("KILL "+id.ToString(System.Globalization.CultureInfo.InvariantCulture),c);await kill.ExecuteNonQueryAsync();
        }
        await Assert.ThrowsAsync<ReviewRunLeaseLostException>(()=>new SqlReviewAttemptStore(lease,Artifacts).StartAsync(reference,f.Run.Results[0].RowVersion));
        Assert.Equal(0,await Count(f.Cs,f.Run.RunId));Assert.True(lease.LostToken.IsCancellationRequested);
    }

    [Theory]
    [InlineData(null,true)]
    [InlineData(" ",true)]
    [InlineData("已確認",false)]
    public async Task UnknownRequiresBothReasonAndDuplicateCostAcknowledgement(string? reason,bool acknowledged)
    {
        var f=await Setup();await using var lease=await new SqlReviewRunLeaseProvider(f.Cs).AcquireAsync(f.Run.RunId);
        var store=new SqlReviewAttemptStore(lease,Artifacts);await store.StartAsync(await Write(Request(f.Run,lease)),f.Run.Results[0].RowVersion);
        await Sql(f.Cs,f.Run.RunId,"UPDATE a SET STATUS='Unknown' FROM dbo.QC_EXPERTISE_AI_ATTEMPT a JOIN dbo.QC_EXPERTISE_AI_RESULT r ON r.RESULT_ID=a.RESULT_ID WHERE r.RUN_ID=@run");
        var reference=await Write(Request(f.Run,lease,2) with{UnknownRetryReason=reason,AcknowledgePossibleDuplicateCost=acknowledged});
        await Error("UnknownRetryConfirmationRequired",()=>store.StartAsync(reference,f.Run.Results[0].RowVersion));
        Assert.Equal(1,await Count(f.Cs,f.Run.RunId));
    }
    [Fact]
    public async Task InsertFailureRollsBackUnknownTransitionAndInvalidatesOwner()
    {
        var f=await Setup();var provider=new SqlReviewRunLeaseProvider(f.Cs);var first=await provider.AcquireAsync(f.Run.RunId);
        await new SqlReviewAttemptStore(first,Artifacts).StartAsync(await Write(Request(f.Run,first)),f.Run.Results[0].RowVersion);
        await first.DisposeAsync();await using var next=await provider.AcquireAsync(f.Run.RunId);
        await using var c=new SqlConnection(f.Cs);await c.OpenAsync();
        // The harness owns this isolated database; trigger applies only to its unique RESULT_ID.
        var id=f.Run.Results[0].ResultId.ToString(System.Globalization.CultureInfo.InvariantCulture);
        await using(var create=new SqlCommand("CREATE TRIGGER dbo.AiAttemptStartFailure ON dbo.QC_EXPERTISE_AI_ATTEMPT AFTER INSERT AS BEGIN IF EXISTS(SELECT 1 FROM inserted WHERE RESULT_ID="+id+") THROW 51099,'InjectedAttemptFailure',1; END",c))await create.ExecuteNonQueryAsync();
        try
        {
            var reference=await Write(Request(f.Run,next,2) with{UnknownRetryReason="已核對",AcknowledgePossibleDuplicateCost=true});
            await Assert.ThrowsAsync<ReviewRunLeaseLostException>(()=>new SqlReviewAttemptStore(next,Artifacts).StartAsync(reference,f.Run.Results[0].RowVersion));
            Assert.True(next.LostToken.IsCancellationRequested);Assert.Equal(1,await Count(f.Cs,f.Run.RunId));
            Assert.Equal("Started",await Sql(f.Cs,f.Run.RunId,"SELECT a.STATUS FROM dbo.QC_EXPERTISE_AI_ATTEMPT a JOIN dbo.QC_EXPERTISE_AI_RESULT r ON r.RESULT_ID=a.RESULT_ID WHERE r.RUN_ID=@run"));
        }
        finally{await using var drop=new SqlCommand("DROP TRIGGER dbo.AiAttemptStartFailure",c);await drop.ExecuteNonQueryAsync();}
    }

    [Fact]
    public async Task SingleMethodRejectsMultipleSelectedCodesBeforeAttempt()
    {
        var cs=await ReviewRunDatabaseTests.ConnectionAsync();var original=ReviewRunDatabaseTests.Snapshot(1);
        var settings=ReviewPreparation.ParseSettings(original.SettingsJson);
        var rules=new ReviewRules(1,Guid.NewGuid().ToString(),new Dictionary<string,string>{{"A","無誤"},{"D","錯誤"},{"K","長度"}},
            new Dictionary<string,string>{{"A","無誤"},{"D","錯誤"},{"K","長度"},{"REVIEW","複核"}});
        var snapshot=ReviewPreparation.Prepare(new(115,"first","all",["batch-1"],1),original.Cases.Select(x=>x.Source),settings with{Remarks=settings.Remarks with{Method="single"}},rules);
        var run=await new SqlReviewRunStore(cs).SaveAsync(snapshot,"test");
        await using var lease=await new SqlReviewRunLeaseProvider(cs).AcquireAsync(run.RunId);
        await Sql(cs,run.RunId,"UPDATE dbo.QC_EXPERTISE_AI_RESULT SET DECISION_STATUS='ok',FINAL_CODES_JSON=N'[\"D\",\"K\"]' WHERE RUN_ID=@run");
        var updated=(await new SqlReviewRunStore(cs).FindByKeyAsync(snapshot.RunKey))!;
        var request=Request(run,lease) with{Attempt=new(new(run.Results[0].ResultId,ReviewStage.Remarks,"D"),1)};
        var reference=await Write(request);
        await Error("AttemptRemarkJobInvalid",()=>new SqlReviewAttemptStore(lease,Artifacts).StartAsync(reference,updated.Results[0].RowVersion));
        Assert.Equal(0,await Count(cs,run.RunId));
    }
    [Fact]
    public async Task CaseFromOtherRunCannotBeUsedDespiteMatchingInputHash()
    {
        var f=await Setup();var other=await new SqlReviewRunStore(f.Cs).SaveAsync(ReviewRunDatabaseTests.Snapshot(1),"test");
        await using var lease=await new SqlReviewRunLeaseProvider(f.Cs).AcquireAsync(f.Run.RunId);
        var request=Request(f.Run,lease) with{Attempt=new(new(other.Results[0].ResultId,ReviewStage.Decision,""),1)};
        var reference=await Write(request);
        await Error("AttemptResultUnavailable",()=>new SqlReviewAttemptStore(lease,Artifacts).StartAsync(reference,other.Results[0].RowVersion));
        Assert.Equal(0,await Count(f.Cs,f.Run.RunId));Assert.Equal(0,await Count(f.Cs,other.RunId));
    }

}
