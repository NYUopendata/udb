using System.Globalization;
using System.Security.Cryptography;
using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Infrastructure;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Sql.Tests;

public sealed partial class PreUploadCheckCommandTests
{
    [Fact]
    public async Task History_reader_preserves_actual_authors_problem_text_versions_and_time_after_withdrawal()
    {
        await using var f = await Fixture.Create(); var first = await HistoryRespond(f, " 問題\r\n𠮷 ' ; -- ");
        var colleague = f.Actor with { Subject = Guid.NewGuid(), LegacyUserKey = "different-school-user" };
        var second = await HistoryRespond(f, "", colleague);
        Assert.Equal(PreUploadCheckWriteStatus.Committed, (await f.Repo.ExecuteAsync(colleague, await f.Write(PreUploadCheckOperation.Withdraw))).Status);
        var access = new HistoryAccess(f.Name); var service = HistoryService(f, access); var before = await f.Facts();
        var result = await service.GetAsync(access.Reader, HistoryName(f, 1));
        Assert.Equal(CheckResponseReadOutcome.Success, result.Outcome);
        Assert.Equal(new CheckResponseView(HistoryName(f,1), " 問題\r\n𠮷 ' ; -- ", "資料:1", 1, f.Actor, first.UpdateTime), result.Resource);
        var page = await service.ListAsync(access.Reader, new(f.Name, 10)); Assert.Equal(CheckResponseReadOutcome.Success, page.Outcome);
        Assert.Equal(new long[] {2,1}, page.Responses.Select(x=>x.ResponseRevision)); Assert.Empty(page.NextPageToken);
        Assert.Equal(colleague, page.Responses[0].Actor); Assert.Equal(second.UpdateTime, page.Responses[0].CreateTime);
        Assert.Equal("", page.Responses[0].Comment); Assert.Equal(result.Resource, page.Responses[1]);
        Assert.Equal(access.Reader, access.LastActor); Assert.NotEqual(f.Actor, access.Reader); Assert.Equal(4, access.Calls);
        Assert.Equal(before, await f.Facts());
    }
    [Theory]
    [InlineData("withdrawn")][InlineData("removed")][InlineData("unknown-membership")]
    [InlineData("source-changed")][InlineData("closed")][InlineData("ended")][InlineData("submitted")]
    public async Task History_is_not_filtered_by_current_work_completion_applicability_or_signature(string situation)
    {
        await using var f = await Fixture.Create(); await HistoryRespond(f, "original");
        switch(situation)
        {
            case "withdrawn": await f.Repo.ExecuteAsync(f.Actor,await f.Write(PreUploadCheckOperation.Withdraw));break;
            case "removed":await f.Execute("DELETE verification.SchoolApplicabilityMember WHERE PeriodId=@p AND CheckId='c1'; UPDATE verification.SchoolApplicabilityRevision SET ExpectedReportCount=1 WHERE PeriodId=@p");break;
            case "unknown-membership":await f.Execute("UPDATE verification.SchoolVerification SET CurrentApplicabilityRevision=NULL WHERE PeriodId=@p");break;
            case "source-changed":await f.Execute("UPDATE verification.ReportCheck SET DataRevision=N'new-source' WHERE PeriodId=@p AND CheckId='c1'");break;
            case "closed":await f.Execute("UPDATE verification.ReportConfig SET State='CLOSED',ClosedAtUtc=SYSUTCDATETIME() WHERE PeriodId=@p");break;
            case "ended":await f.Execute("UPDATE verification.VerificationStage SET OpenTimeUtc=DATEADD(day,-2,SYSUTCDATETIME()),CloseTimeUtc=DATEADD(day,-1,SYSUTCDATETIME()) WHERE PeriodId=@p");break;
            default:await f.Execute("UPDATE verification.SchoolVerification SET HasSubmittedSignature=1 WHERE PeriodId=@p");break;
        }
        var access=new HistoryAccess(f.Name);var service=HistoryService(f,access);var before=await f.Facts();
        var get=await service.GetAsync(access.Reader,HistoryName(f,1));Assert.Equal(CheckResponseReadOutcome.Success,get.Outcome);
        Assert.Equal("資料:1",get.Resource!.DataRevision);Assert.Equal("original",get.Resource.Comment);
        var list=await service.ListAsync(access.Reader,new(f.Name));Assert.Equal(CheckResponseReadOutcome.Success,list.Outcome);Assert.Equal(get.Resource,Assert.Single(list.Responses));
        Assert.Equal(before,await f.Facts());
    }
    [Theory]
    [InlineData(false)][InlineData(true)]
    public async Task History_pages_are_bounded_numeric_and_keep_first_page_upper_revision_across_real_appends(bool descending)
    {
        await using var f=await Fixture.Create();for(var i=1;i<=12;i++)await HistoryRespond(f,"response "+i);
        var access=new HistoryAccess(f.Name);var service=HistoryService(f,access);var order=descending?"responseRevision desc":"responseRevision";
        var page=await service.ListAsync(access.Reader,new(f.Name,2,OrderBy:order));Assert.Equal(CheckResponseReadOutcome.Success,page.Outcome);Assert.Equal(2,page.Responses.Count);
        var seen=page.Responses.ToList();await HistoryRespond(f,"new response after first page");var before=await f.Facts();var token=page.NextPageToken;var count=0;
        while(token.Length>0)
        {
            page=await service.ListAsync(access.Reader,new(f.Name,3,token,OrderBy:order));Assert.Equal(CheckResponseReadOutcome.Success,page.Outcome);Assert.InRange(page.Responses.Count,1,3);
            seen.AddRange(page.Responses);token=page.NextPageToken;Assert.True(++count<10);
        }
        Assert.Equal(descending?Enumerable.Range(1,12).Reverse().Select(x=>(long)x):Enumerable.Range(1,12).Select(x=>(long)x),seen.Select(x=>x.ResponseRevision));
        Assert.Equal(13,(await service.GetAsync(access.Reader,HistoryName(f,13))).Resource!.ResponseRevision);
        Assert.Equal(before,await f.Facts());
    }
    [Fact]
    public async Task History_sql_filters_exact_period_school_and_check_and_gets_only_requested_revision()
    {
        await using var f=await Fixture.Create();await using var other=await Fixture.Create();await HistoryRespond(f,"ours");await HistoryRespond(other,"other period");
        await f.Repo.ExecuteAsync(f.Actor,await f.Write(check:"c2"));
        await f.Execute("INSERT verification.CheckResponseHistory(PeriodId,SchoolId,CheckId,ResponseRevision,DataRevision,Comment,ActorIssuer,ActorSubject,LegacyUserKey) VALUES(@p,'s2','c1',1,N'other-school',N'secret',N'other',NEWID(),N'other'); UPDATE verification.ReportCheck SET ResponseRevision=1 WHERE PeriodId=@p AND SchoolId='s2'");
        var before=await f.Facts();var repo=new SqlCheckResponseReadRepository(f.Db);
        var get=await repo.ReadAsync(f.Name,new(1,null,null,false,1),default);Assert.NotNull(get);var row=Assert.Single(get.Responses!);
        Assert.Equal("ours",row.Comment);Assert.Equal(HistoryName(f,1),row.Name);Assert.Equal(f.Actor,row.Actor);
        var list=await repo.ReadAsync(f.Name,new(null,null,null,true,2),default);Assert.Equal(row,Assert.Single(list!.Responses!));
        Assert.Equal(before,await f.Facts());
    }
    [Fact]
    public async Task History_known_empty_missing_parent_and_future_response_are_distinct()
    {
        await using var f=await Fixture.Create();var access=new HistoryAccess(f.Name);var service=HistoryService(f,access);
        var page=await service.ListAsync(access.Reader,new(f.Name));Assert.Equal(CheckResponseReadOutcome.Success,page.Outcome);Assert.Empty(page.Responses);Assert.Empty(page.NextPageToken);
        Assert.Equal(CheckResponseReadOutcome.NotFound,(await service.GetAsync(access.Reader,HistoryName(f,1))).Outcome);
        var repo=new SqlCheckResponseReadRepository(f.Db);
        Assert.Null(await repo.ReadAsync(f.Name.Replace("/c1","/missing"),new(null,null,null,true,1),default));
        Assert.Null(await repo.ReadAsync(f.Name.Replace("/s1/","/missing/"),new(null,null,null,true,1),default));
        await HistoryRespond(f,"");Assert.Equal(CheckResponseReadOutcome.NotFound,(await service.GetAsync(access.Reader,HistoryName(f,2))).Outcome);
        Assert.Equal(1,(await service.GetAsync(access.Reader,HistoryName(f,1))).Resource!.ResponseRevision);
    }
    [Theory]
    [InlineData("missing-first-config")][InlineData("second-only")][InlineData("missing-history")][InlineData("future-history")]
    public async Task History_unknown_ownership_or_corrupt_retained_rows_are_unavailable_not_successful_empty(string fault)
    {
        await using var f=await Fixture.Create();await HistoryRespond(f,"one");await HistoryRespond(f,"two");
        await f.Execute(fault switch
        {
            "missing-first-config"=>"DELETE verification.ReportConfig WHERE PeriodId=@p AND ConfigId='r1'",
            "second-only"=>"INSERT verification.VerificationStage(PeriodId,Stage,OpenTimeUtc,CloseTimeUtc) VALUES(@p,'second',DATEADD(day,-1,SYSUTCDATETIME()),DATEADD(day,1,SYSUTCDATETIME())); UPDATE verification.ReportConfig SET Stage='second' WHERE PeriodId=@p AND ConfigId='r1'",
            "missing-history"=>"DELETE verification.CheckResponseHistory WHERE PeriodId=@p AND SchoolId='s1' AND CheckId='c1' AND ResponseRevision=1",
            _=>"UPDATE verification.CheckResponseHistory SET RecordedAtUtc=DATEADD(day,1,SYSUTCDATETIME()) WHERE PeriodId=@p AND ResponseRevision=1"
        });
        var access=new HistoryAccess(f.Name);var service=HistoryService(f,access);var before=await f.Facts();
        Assert.Equal(CheckResponseReadOutcome.DataUnavailable,(await service.GetAsync(access.Reader,HistoryName(f,1))).Outcome);
        Assert.Equal(CheckResponseReadOutcome.DataUnavailable,(await service.ListAsync(access.Reader,new(f.Name))).Outcome);Assert.Equal(before,await f.Facts());
    }
    [Fact]
    public async Task History_sequence_rollback_does_not_turn_continuation_into_false_end()
    {
        await using var f=await Fixture.Create();await HistoryRespond(f,"");await HistoryRespond(f,"");
        var access=new HistoryAccess(f.Name);var service=HistoryService(f,access);var first=await service.ListAsync(access.Reader,new(f.Name,1));Assert.NotEmpty(first.NextPageToken);
        await f.Execute("UPDATE verification.ReportCheck SET State='PENDING',CurrentResponseRevision=NULL,ResponseRevision=1 WHERE PeriodId=@p AND CheckId='c1'");
        Assert.Equal(CheckResponseReadOutcome.DataUnavailable,(await service.ListAsync(access.Reader,new(f.Name,1,first.NextPageToken))).Outcome);
    }
    [Fact]
    public async Task History_get_preserves_bigint_max_and_original_long_unicode_content()
    {
        await using var f=await Fixture.Create();await HistoryRespond(f,"seed");
        await f.Execute("UPDATE verification.ReportCheck SET State='PENDING',CurrentResponseRevision=NULL WHERE PeriodId=@p AND CheckId='c1'; UPDATE verification.CheckResponseHistory SET ResponseRevision=9223372036854775807,Comment=REPLICATE(N'字',250) WHERE PeriodId=@p; UPDATE verification.ReportCheck SET ResponseRevision=9223372036854775807 WHERE PeriodId=@p AND CheckId='c1'");
        var access=new HistoryAccess(f.Name);var service=HistoryService(f,access);var result=await service.GetAsync(access.Reader,HistoryName(f,long.MaxValue));
        Assert.Equal(CheckResponseReadOutcome.Success,result.Outcome);Assert.Equal(long.MaxValue,result.Resource!.ResponseRevision);Assert.Equal(new string('字',250),result.Resource.Comment);
    }
    [Theory]
    [InlineData(false)][InlineData(true)]
    public async Task History_reader_waits_for_real_response_transaction_commit_or_rollback(bool rollback)
    {
        await using var f=await Fixture.Create();await HistoryRespond(f,"one");var request=await f.Write();
        await using var c=await f.Db.OpenAsync();await using var t=(SqlTransaction)await c.BeginTransactionAsync();
        using(var cmd=new SqlCommand("SELECT COUNT(*) FROM verification.AuditEvent WITH(TABLOCKX,HOLDLOCK)",c,t))await cmd.ExecuteScalarAsync();
        using var cancel=new CancellationTokenSource();var writer=f.Repo.ExecuteAsync(f.Actor,request,cancel.Token);
        Task<CheckResponseReadSnapshot?>? reader=null;
        try
        {
            var deadline=DateTime.UtcNow.AddSeconds(5);var observed=false;
            while(DateTime.UtcNow<deadline&&!writer.IsCompleted)
            {
                // Test-only dirty read observes the command before its audit/commit boundary.
                if((long)(await f.Scalar("SELECT ResponseRevision FROM verification.ReportCheck WITH(READUNCOMMITTED) WHERE PeriodId=@p AND SchoolId='s1' AND CheckId='c1'"))! ==2){observed=true;break;}
                await Task.Delay(20);
            }
            Assert.True(observed);reader=new SqlCheckResponseReadRepository(f.Db).ReadAsync(f.Name,new(null,null,null,true,10),default);
            await Task.Delay(200);Assert.False(reader.IsCompleted);
            if(rollback){cancel.Cancel();await Assert.ThrowsAnyAsync<OperationCanceledException>(()=>writer);}
            await t.RollbackAsync();
            if(!rollback)Assert.Equal(PreUploadCheckWriteStatus.Committed,(await writer).Status);
            var result=await reader;Assert.Equal(rollback?1:2,result!.LastRevision);Assert.Equal(rollback?1:2,result.Responses!.Count);
            Assert.Equal(rollback?new long[]{1}:[2,1],result.Responses.Select(x=>x.ResponseRevision));
        }
        finally
        {
            cancel.Cancel();if(t.Connection is not null)await t.RollbackAsync();
            try{await writer;}catch(OperationCanceledException){}
            if(reader is not null)await reader;
        }
    }
    [Theory]
    [InlineData(false)][InlineData(true)]
    public async Task History_revocation_during_blocked_sql_read_hides_rows_or_absence(bool absent)
    {
        await using var f=await Fixture.Create();await HistoryRespond(f,"");var name=absent?f.Name.Replace("/c1","/missing"):f.Name;
        var access=new HistoryAccess(name);var service=HistoryService(f,access);
        await using var c=await f.Db.OpenAsync();await using var t=(SqlTransaction)await c.BeginTransactionAsync();await HistorySchoolLock(f,c,t);
        var pending=service.GetAsync(access.Reader,name+"/responses/1");
        try{await Task.Delay(200);Assert.False(pending.IsCompleted);access.Active=false;}
        finally{await t.RollbackAsync();}
        Assert.Equal(CheckResponseReadOutcome.Denied,(await pending).Outcome);Assert.Equal(2,access.Calls);
    }
    [Fact]
    public async Task History_sql_timeouts_release_single_connection_pool_and_recover_without_implicit_retry()
    {
        await using var f=await Fixture.Create();await HistoryRespond(f,"");var before=await f.Facts();
        var options=new SqlConnectionStringBuilder(Environment.GetEnvironmentVariable("VERIFICATION_SQL_CONNECTION")!){CommandTimeout=1,MaxPoolSize=1,ApplicationName="history-timeout"};
        var repo=new SqlCheckResponseReadRepository(new(options.ConnectionString,Environment.GetEnvironmentVariable("VERIFICATION_SQL_MACHINE")!));
        await using var c=await f.Db.OpenAsync();await using var t=(SqlTransaction)await c.BeginTransactionAsync();await HistorySchoolLock(f,c,t);
        try{for(var i=0;i<2;i++)await Assert.ThrowsAsync<VerificationPersistenceUnavailableException>(()=>repo.ReadAsync(f.Name,new(1,null,null,false,1),default));}
        finally{await t.RollbackAsync();}
        Assert.Equal(1,Assert.Single((await repo.ReadAsync(f.Name,new(1,null,null,false,1),default))!.Responses!).ResponseRevision);Assert.Equal(before,await f.Facts());
    }
    [Fact]
    public async Task History_cancellation_while_waiting_for_school_lock_releases_transaction_and_can_retry()
    {
        await using var f=await Fixture.Create();await HistoryRespond(f,"");var before=await f.Facts();var repo=new SqlCheckResponseReadRepository(f.Db);
        await using var c=await f.Db.OpenAsync();await using var t=(SqlTransaction)await c.BeginTransactionAsync();await HistorySchoolLock(f,c,t);
        using var stop=new CancellationTokenSource();var pending=repo.ReadAsync(f.Name,new(1,null,null,false,1),stop.Token);
        try{await Task.Delay(200);Assert.False(pending.IsCompleted);stop.Cancel();await Assert.ThrowsAnyAsync<OperationCanceledException>(()=>pending);}
        finally{stop.Cancel();await t.RollbackAsync();}
        Assert.Single((await repo.ReadAsync(f.Name,new(1,null,null,false,1),default))!.Responses!);Assert.Equal(before,await f.Facts());
    }
    [Theory]
    [InlineData("parent")][InlineData("null-window")][InlineData("zero-limit")][InlineData("negative-limit")]
    [InlineData("zero-exact")][InlineData("exact-with-upper")][InlineData("exact-with-after")][InlineData("exact-with-sort")][InlineData("exact-many")]
    [InlineData("negative-upper")][InlineData("after-without-upper")][InlineData("zero-after")][InlineData("after-exceeds-upper")][InlineData("descending-end")][InlineData("ascending-end")]
    public async Task History_malformed_internal_window_is_rejected_before_opening_database(string fault)
    {
        var parent="verificationPeriods/p1/schoolVerifications/s1/reportChecks/c1";CheckResponseWindow window=new(null,null,null,true,10);
        if(fault=="parent")parent+="/responses/1";
        window=fault switch
        {
            "null-window"=>null!,"zero-limit"=>window with{Limit=0},"negative-limit"=>window with{Limit=-1},
            "zero-exact"=>new(0,null,null,false,1),"exact-with-upper"=>new(1,2,null,false,1),"exact-with-after"=>new(1,null,1,false,1),"exact-with-sort"=>new(1,null,null,true,1),"exact-many"=>new(1,null,null,false,2),
            "negative-upper"=>window with{UpperRevision=-1},"after-without-upper"=>window with{AfterRevision=2},"zero-after"=>window with{UpperRevision=3,AfterRevision=0},"after-exceeds-upper"=>window with{UpperRevision=3,AfterRevision=4},"descending-end"=>window with{UpperRevision=3,AfterRevision=1},"ascending-end"=>new(null,3,3,false,10),_=>window
        };
        var repo=new SqlCheckResponseReadRepository(new(Environment.GetEnvironmentVariable("VERIFICATION_SQL_CONNECTION")!,"intentionally-wrong-machine"));
        await Assert.ThrowsAsync<ArgumentException>(()=>repo.ReadAsync(parent,window,default));
    }
    [Fact]
    public async Task History_valid_query_does_not_swallow_guard_mismatch_as_known_absence()
    {
        var repo=new SqlCheckResponseReadRepository(new(Environment.GetEnvironmentVariable("VERIFICATION_SQL_CONNECTION")!,"intentionally-wrong-machine"));
        await Assert.ThrowsAsync<InvalidOperationException>(()=>repo.ReadAsync("verificationPeriods/p1/schoolVerifications/s1/reportChecks/c1",new(null,null,null,true,1),default));
    }
    [Fact]
    public async Task History_cancelled_input_stops_before_guarded_connection()
    {
        var repo=new SqlCheckResponseReadRepository(new(Environment.GetEnvironmentVariable("VERIFICATION_SQL_CONNECTION")!,"intentionally-wrong-machine"));using var stop=new CancellationTokenSource();stop.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(()=>repo.ReadAsync("bad",null!,stop.Token));
    }
    private static string HistoryName(Fixture f,long revision)=>f.Name+"/responses/"+revision.ToString(CultureInfo.InvariantCulture);
    private static async Task<PersistedCheckMutation> HistoryRespond(Fixture f,string comment,VerificationActor? actor=null)
    {
        var write=await f.Write();var result=await f.Repo.ExecuteAsync(actor??f.Actor,write with{Command=write.Command with{Comment=comment}});
        Assert.Equal(PreUploadCheckWriteStatus.Committed,result.Status);return result.Receipt!;
    }
    private static CheckResponseReadService HistoryService(Fixture f,HistoryAccess access)=>new(new(access),new SqlCheckResponseReadRepository(f.Db),new AesPageTokenCodec(RandomNumberGenerator.GetBytes(32)),new(2,10,TimeSpan.FromMinutes(5)),new(TimeSpan.FromMinutes(1)),TimeProvider.System);
    private static async Task HistorySchoolLock(Fixture f,SqlConnection c,SqlTransaction t)
    {using var cmd=new SqlCommand("SELECT Version FROM verification.SchoolVerification WITH(XLOCK,HOLDLOCK) WHERE PeriodId=@p AND SchoolId='s1'",c,t);cmd.Parameters.AddWithValue("@p",f.Period);await cmd.ExecuteScalarAsync();}
    private sealed class HistoryAccess(string parent):IAccessGrantSource
    {
        public VerificationActor Reader {get;}=new("reader-issuer",Guid.NewGuid(),"history-reader");public bool Active=true;public int Calls;public VerificationActor? LastActor;
        public Task<AccessSnapshot?> ReadAsync(VerificationActor actor,CancellationToken cancellationToken)
        {Calls++;LastActor=actor;return Task.FromResult<AccessSnapshot?>(new(actor,actor==Reader,["s1"],[new(BusinessRole.School,VerificationOperation.ReadCheckResponseHistory,parent,Active)]));}
    }
}
