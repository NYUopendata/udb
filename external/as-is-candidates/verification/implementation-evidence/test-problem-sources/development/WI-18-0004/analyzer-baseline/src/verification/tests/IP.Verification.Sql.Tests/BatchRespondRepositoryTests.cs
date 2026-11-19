using System.Data;
using System.Text;
using System.Text.Json;
using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Infrastructure;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Sql.Tests;

public sealed partial class PreUploadCheckCommandTests
{
    private static readonly JsonSerializerOptions BatchJson = new(JsonSerializerDefaults.Web);
    private sealed class BatchFixture(Fixture f) : IAsyncDisposable
    {
        public Fixture F { get; } = f;
        public string Parent => F.Name[..F.Name.LastIndexOf("/reportChecks/", StringComparison.Ordinal)];
        public SqlBatchRespondRepository Repo => new(F.Db, new(10, TimeSpan.FromMinutes(5)));
        public static async Task<BatchFixture> Create() => new(await Fixture.Create());
        public async Task<BatchRespondRequest> Request() => new(Parent, Guid.NewGuid(), [await F.Write(), await F.Write(check:"c2")]);
        public async Task<BatchOperationSnapshot> Admit(BatchRespondRequest request)
        { var result=await Repo.AdmitAsync(F.Actor,request);Assert.Equal(BatchAdmissionStatus.Created,result.Status);return Assert.IsType<BatchOperationSnapshot>(result.Operation); }
        public async Task<string> Facts()
        {
            var b=new StringBuilder();await using var c=await F.Db.OpenAsync();
            foreach(var table in new[]{"BatchRespondOperation","BatchRespondItem"})
            {using var cmd=new SqlCommand($"SELECT * FROM verification.[{table}] WHERE PeriodId=@p ORDER BY 1,2,3,4 FOR JSON PATH,INCLUDE_NULL_VALUES",c);cmd.Parameters.AddWithValue("@p",F.Period);await using var r=await cmd.ExecuteReaderAsync();while(await r.ReadAsync())b.Append(r.GetString(0));b.AppendLine();}return b.ToString();
        }
        public async ValueTask DisposeAsync()
        {await F.Execute("DELETE verification.BatchRespondItem WHERE PeriodId=@p; DELETE verification.BatchRespondOperation WHERE PeriodId=@p;");await F.DisposeAsync();}
    }
    [Fact]
    public async Task BatchAdmission_atomically_preserves_selected_order_and_invalid_item_fields_without_executing_checks()
    {
        await using var b=await BatchFixture.Create();var request=await b.Request();var before=await b.F.Facts();
        var invalid=request.Requests[1] with {Command=request.Requests[1].Command with {Name=b.Parent+"/reportChecks/missing",ETag="invalid",DataRevision=null,Comment=new string('學',6000)},RequestId=Guid.Empty};
        request=request with {Requests=[invalid,request.Requests[0] with {Command=request.Requests[0].Command with {Comment=null}}]};
        var op=await b.Admit(request);Assert.Equal(BatchOperationState.Running,op.State);Assert.Equal(1,op.Journal.Revision);Assert.Equal(b.F.Actor,op.Journal.Actor);
        Assert.StartsWith(b.Parent+"/operations/",op.Journal.Name);Assert.Null(op.CompleteTime);Assert.Null(op.RetainUntil);Assert.Null(op.Error);
        Assert.Equal(TimeSpan.FromMinutes(5),op.RequestIdExpiresAt-op.CreateTime);
        Assert.Equal(invalid,op.Journal.Request.Requests[0]);Assert.Equal("",op.Journal.Request.Requests[1].Command.Comment);
        Assert.Equal(new[]{0,1},op.Journal.Items.Select(x=>x.Index));Assert.All(op.Journal.Items,x=>Assert.Equal(BatchItemState.Pending,x.State));
        var read=await b.Repo.ReadAsync(op.Journal.Name);Assert.Equal(BatchJournalReadStatus.Found,read.Status);
        Assert.Equal(JsonSerializer.Serialize(op,BatchJson),JsonSerializer.Serialize(read.Operation,BatchJson));
        Assert.Equal(before,await b.F.Facts());Assert.Equal(1,await b.F.Count("BatchRespondOperation"));Assert.Equal(2,await b.F.Count("BatchRespondItem"));
    }
    [Fact]
    public async Task BatchAdmission_concurrent_same_request_has_one_operation_and_no_duplicate_items()
    {
        await using var b=await BatchFixture.Create();var request=await b.Request();var before=await b.F.Facts();
        var results=await Task.WhenAll(Enumerable.Range(0,12).Select(_=>b.Repo.AdmitAsync(b.F.Actor,request)));
        Assert.Single(results,x=>x.Status==BatchAdmissionStatus.Created);Assert.Equal(11,results.Count(x=>x.Status==BatchAdmissionStatus.Replayed));
        Assert.Single(results.Select(x=>x.Operation!.Journal.Name).Distinct());Assert.Equal(1,await b.F.Count("BatchRespondOperation"));Assert.Equal(2,await b.F.Count("BatchRespondItem"));Assert.Equal(before,await b.F.Facts());
    }
    [Theory]
    [InlineData("order")][InlineData("etag")][InlineData("data")][InlineData("comment")][InlineData("item-id")][InlineData("selection")]
    public async Task BatchAdmission_same_id_changed_semantics_is_rejected_without_touching_original(string change)
    {
        await using var b=await BatchFixture.Create();var request=await b.Request();await b.Admit(request);var before=await b.Facts();var first=request.Requests[0];
        var changed=change switch
        {
            "order"=>request with{Requests=request.Requests.Reverse().ToArray()},
            "etag"=>request with{Requests=[first with{Command=first.Command with{ETag="changed"}},request.Requests[1]]},
            "data"=>request with{Requests=[first with{Command=first.Command with{DataRevision="changed"}},request.Requests[1]]},
            "comment"=>request with{Requests=[first with{Command=first.Command with{Comment="changed"}},request.Requests[1]]},
            "item-id"=>request with{Requests=[first with{RequestId=Guid.NewGuid()},request.Requests[1]]},
            _=>request with{Requests=[first]}
        };
        Assert.Equal(BatchAdmissionStatus.RequestIdReused,(await b.Repo.AdmitAsync(b.F.Actor,changed)).Status);Assert.Equal(before,await b.Facts());
    }
    [Fact]
    public async Task BatchAdmission_retained_operation_replays_after_guarantee_expiry_and_lower_new_limit_without_renewal()
    {
        await using var b=await BatchFixture.Create();var request=await b.Request();var op=await b.Admit(request);
        await b.F.Execute("UPDATE verification.BatchRespondOperation SET RequestIdExpiresAtUtc=DATEADD(nanosecond,100,CreatedAtUtc) WHERE PeriodId=@p");
        var before=await b.Facts();var repo=new SqlBatchRespondRepository(b.F.Db,new(1,TimeSpan.FromHours(2)));
        var result=await repo.AdmitAsync(b.F.Actor,request);Assert.Equal(BatchAdmissionStatus.Replayed,result.Status);Assert.Equal(op.Journal.Name,result.Operation!.Journal.Name);
        Assert.Equal(before,await b.Facts());Assert.Equal(BatchAdmissionStatus.InvalidRequest,(await repo.AdmitAsync(b.F.Actor,request with{RequestId=Guid.NewGuid()})).Status);
        Assert.Equal(before,await b.Facts());
    }
    [Theory]
    [InlineData("issuer")][InlineData("subject")][InlineData("school")][InlineData("legacy-key")][InlineData("no-id")]
    public async Task BatchAdmission_identity_and_parent_scope_are_exact_and_old_legacy_key_remains_historical(string scope)
    {
        await using var b=await BatchFixture.Create();var request=await b.Request();if(scope=="no-id")request=request with{RequestId=null};var first=await b.Admit(request);var actor=b.F.Actor;
        if(scope=="issuer")actor=actor with{Issuer=actor.Issuer.ToUpperInvariant()};if(scope=="subject")actor=actor with{Subject=Guid.NewGuid()};if(scope=="legacy-key")actor=actor with{LegacyUserKey="updated-key"};
        if(scope=="school")request=request with{Parent=b.Parent.Replace("/s1","/s2"),Requests=request.Requests.Select(x=>x with{Command=x.Command with{Name=x.Command.Name.Replace("/s1/","/s2/")}}).ToArray()};
        var next=await b.Repo.AdmitAsync(actor,request);
        Assert.Equal(scope=="legacy-key"?BatchAdmissionStatus.Replayed:BatchAdmissionStatus.Created,next.Status);
        if(scope=="legacy-key"){Assert.Equal(first.Journal.Name,next.Operation!.Journal.Name);Assert.Equal(b.F.Actor,next.Operation.Journal.Actor);}
        else Assert.NotEqual(first.Journal.Name,next.Operation!.Journal.Name);
    }
    [Theory]
    [InlineData("header")][InlineData("second-item")][InlineData("missing-item")]
    public async Task BatchAdmission_late_write_fault_or_missing_item_rolls_back_whole_admission_then_same_request_recovers(string fault)
    {
        await using var b=await BatchFixture.Create();var request=await b.Request();var before=await b.F.Facts();
        var table=fault=="header"?"BatchRespondOperation":"BatchRespondItem";
        var action=fault=="header"?"THROW 51040,'Synthetic batch admission fault',1;":fault=="second-item"?"IF EXISTS(SELECT 1 FROM inserted WHERE ItemIndex=1) THROW 51040,'Synthetic item admission fault',1;":"IF EXISTS(SELECT 1 FROM inserted WHERE ItemIndex=1) DELETE x FROM verification.BatchRespondItem x JOIN inserted i ON i.PeriodId=x.PeriodId AND i.SchoolId=x.SchoolId AND i.OperationId=x.OperationId WHERE x.ItemIndex=0;";
        await b.F.Execute($"CREATE TRIGGER verification.wi09_admission_fault ON verification.{table} AFTER INSERT AS BEGIN {action} END");
        try
        {
            if(fault=="missing-item")Assert.Equal(BatchAdmissionStatus.DataUnavailable,(await b.Repo.AdmitAsync(b.F.Actor,request)).Status);
            else Assert.Equal(51040,(await Assert.ThrowsAsync<SqlException>(()=>b.Repo.AdmitAsync(b.F.Actor,request))).Number);
        }
        finally{await b.F.Execute("DROP TRIGGER verification.wi09_admission_fault");}
        Assert.Equal(0,await b.F.Count("BatchRespondOperation"));Assert.Equal(0,await b.F.Count("BatchRespondItem"));Assert.Equal(before,await b.F.Facts());await b.Admit(request);
    }
    [Fact]
    public async Task BatchAdmission_original_success_receipt_survives_real_withdrawal_and_replay_does_not_complete_it_again()
    {
        await using var b=await BatchFixture.Create();var request=(await b.Request()) with{Requests=[await b.F.Write()]};var op=await b.Admit(request);
        var done=await b.F.Repo.ExecuteAsync(b.F.Actor,request.Requests[0]);Assert.Equal(PreUploadCheckWriteStatus.Committed,done.Status);
        await b.F.Scalar("UPDATE verification.BatchRespondItem SET State='SUCCEEDED',SuccessJson=@json,CompletedAtUtc=SYSUTCDATETIME() WHERE PeriodId=@p; UPDATE verification.BatchRespondOperation SET State='COMPLETED',CompletedAtUtc=SYSUTCDATETIME(),Revision=2 WHERE PeriodId=@p",new SqlParameter("@json",JsonSerializer.Serialize(done.Receipt,BatchJson)));
        Assert.Equal(PreUploadCheckWriteStatus.Committed,(await b.F.Repo.ExecuteAsync(b.F.Actor,await b.F.Write(PreUploadCheckOperation.Withdraw))).Status);
        var before=await b.F.Facts();var journalBefore=await b.Facts();
        var read=await b.Repo.ReadAsync(op.Journal.Name);Assert.Equal(BatchJournalReadStatus.Found,read.Status);Assert.Equal(done.Receipt,read.Operation!.Journal.Items[0].Success);
        Assert.Equal(BatchOperationState.Completed,read.Operation.State);Assert.Equal("PENDING",(await b.F.Read())!.Check.State);
        var replay=await b.Repo.AdmitAsync(b.F.Actor,request);Assert.Equal(BatchAdmissionStatus.Replayed,replay.Status);Assert.Equal(done.Receipt,replay.Operation!.Journal.Items[0].Success);
        Assert.Equal(before,await b.F.Facts());Assert.Equal(journalBefore,await b.Facts());
    }
    [Theory]
    [InlineData("json")][InlineData("unknown-field")][InlineData("duplicate-field")][InlineData("payload-hash")][InlineData("request-key")]
    [InlineData("count")][InlineData("missing-item")][InlineData("index-gap")][InlineData("check-mismatch")][InlineData("invalid-receipt")][InlineData("premature-complete")][InlineData("bad-error")]
    public async Task BatchAdmission_corrupt_journal_is_unavailable_for_read_and_replay_and_never_overwritten(string fault)
    {
        await using var b=await BatchFixture.Create();var request=await b.Request();var op=await b.Admit(request);
        var sql=fault switch
        {
            "json"=>"UPDATE verification.BatchRespondOperation SET RequestJson=N'{}' WHERE PeriodId=@p",
            "unknown-field"=>"UPDATE verification.BatchRespondOperation SET RequestJson=JSON_MODIFY(RequestJson,'$.extra',1) WHERE PeriodId=@p",
            "duplicate-field"=>"UPDATE verification.BatchRespondOperation SET RequestJson=STUFF(RequestJson,1,1,N'{\"parent\":\"duplicate\",') WHERE PeriodId=@p",
            "payload-hash"=>"UPDATE verification.BatchRespondOperation SET PayloadHash=0xFF WHERE PeriodId=@p",
            "request-key"=>"UPDATE verification.BatchRespondOperation SET RequestKeyHash=0xFF WHERE PeriodId=@p",
            "count"=>"UPDATE verification.BatchRespondOperation SET TotalCount=TotalCount+1 WHERE PeriodId=@p",
            "missing-item"=>"DELETE verification.BatchRespondItem WHERE PeriodId=@p AND ItemIndex=0",
            "index-gap"=>"UPDATE verification.BatchRespondItem SET ItemIndex=7 WHERE PeriodId=@p AND ItemIndex=1",
            "check-mismatch"=>"UPDATE verification.BatchRespondItem SET CheckId='changed' WHERE PeriodId=@p AND ItemIndex=1",
            "invalid-receipt"=>"UPDATE verification.BatchRespondItem SET State='SUCCEEDED',SuccessJson=N'{}',CompletedAtUtc=SYSUTCDATETIME() WHERE PeriodId=@p AND ItemIndex=0",
            "premature-complete"=>"UPDATE verification.BatchRespondOperation SET State='COMPLETED',CompletedAtUtc=SYSUTCDATETIME() WHERE PeriodId=@p",
            _=>"UPDATE verification.BatchRespondOperation SET State='FAILED',ErrorJson=N'{\"kind\":99}',CompletedAtUtc=SYSUTCDATETIME() WHERE PeriodId=@p"
        };
        await b.F.Execute(sql);var before=await b.Facts();
        Assert.Equal(BatchJournalReadStatus.DataUnavailable,(await b.Repo.ReadAsync(op.Journal.Name)).Status);
        Assert.Equal(BatchAdmissionStatus.DataUnavailable,(await b.Repo.AdmitAsync(b.F.Actor,request)).Status);Assert.Equal(before,await b.Facts());
    }
    [Fact]
    public async Task BatchAdmission_running_unknown_and_failed_items_and_operation_error_remain_distinct()
    {
        await using var b=await BatchFixture.Create();var op=await b.Admit(await b.Request());
        await b.F.Execute("UPDATE verification.BatchRespondItem SET State='RUNNING',AttemptId=NEWID() WHERE PeriodId=@p AND ItemIndex=0; UPDATE verification.BatchRespondItem SET State='FAILED',FailureCode='DENIED',CompletedAtUtc=SYSUTCDATETIME() WHERE PeriodId=@p AND ItemIndex=1;");
        var read=await b.Repo.ReadAsync(op.Journal.Name);Assert.Equal(BatchJournalReadStatus.Found,read.Status);Assert.Equal(BatchItemState.Running,read.Operation!.Journal.Items[0].State);Assert.Equal(BatchItemFailure.Denied,read.Operation.Journal.Items[1].Failure);
        await b.F.Execute("UPDATE verification.BatchRespondOperation SET State='FAILED',ErrorJson=N'{\"kind\":1}',CompletedAtUtc=SYSUTCDATETIME() WHERE PeriodId=@p");
        read=await b.Repo.ReadAsync(op.Journal.Name);Assert.Equal(BatchJournalReadStatus.Found,read.Status);Assert.Equal(BatchOperationFailureKind.Unavailable,read.Operation!.Error!.Kind);Assert.Equal(BatchItemState.Running,read.Operation.Journal.Items[0].State);
    }
    [Theory]
    [InlineData(false)][InlineData(true)]
    public async Task BatchAdmission_cancelled_sql_wait_releases_connection_and_no_partial_rows_survive(bool read)
    {
        await using var b=await BatchFixture.Create();var request=await b.Request();var op=await b.Admit(request);var before=await b.Facts();
        await using var c=await b.F.Db.OpenAsync();await using var t=(SqlTransaction)await c.BeginTransactionAsync();await HistorySchoolLock(b.F,c,t);
        using var cancel=new CancellationTokenSource();var pending=read?(Task)b.Repo.ReadAsync(op.Journal.Name,cancel.Token):b.Repo.AdmitAsync(b.F.Actor,request with{RequestId=Guid.NewGuid()},cancel.Token);
        await Task.Delay(150);Assert.False(pending.IsCompleted);cancel.Cancel();await Assert.ThrowsAnyAsync<OperationCanceledException>(async()=>await pending);await t.RollbackAsync();
        Assert.Equal(before,await b.Facts());Assert.Equal(BatchJournalReadStatus.Found,(await b.Repo.ReadAsync(op.Journal.Name)).Status);
    }
    [Theory]
    [InlineData(false)][InlineData(true)]
    public async Task BatchAdmission_real_timeouts_are_not_reported_as_rollback_and_pool_can_recover(bool read)
    {
        await using var b=await BatchFixture.Create();var request=await b.Request();var op=await b.Admit(request);var before=await b.Facts();
        var settings=new SqlConnectionStringBuilder(Environment.GetEnvironmentVariable("VERIFICATION_SQL_CONNECTION")){CommandTimeout=1,MaxPoolSize=1};var repo=new SqlBatchRespondRepository(new(settings.ConnectionString,Environment.GetEnvironmentVariable("VERIFICATION_SQL_MACHINE")!),new(10,TimeSpan.FromMinutes(5)));
        await using var c=await b.F.Db.OpenAsync();await using var t=(SqlTransaction)await c.BeginTransactionAsync();await HistorySchoolLock(b.F,c,t);
        for(var i=0;i<2;i++)await Assert.ThrowsAsync<VerificationPersistenceUnavailableException>(async()=>{if(read)await repo.ReadAsync(op.Journal.Name);else await repo.AdmitAsync(b.F.Actor,request with{RequestId=Guid.NewGuid()});});
        await t.RollbackAsync();Assert.Equal(before,await b.Facts());Assert.Equal(BatchJournalReadStatus.Found,(await repo.ReadAsync(op.Journal.Name)).Status);
    }
    [Fact]
    public async Task BatchAdmission_missing_parent_and_operation_are_known_absence_without_journal_side_effects()
    {
        await using var b=await BatchFixture.Create();var request=await b.Request();request=request with{Parent=b.Parent.Replace("/s1","/missing"),Requests=request.Requests.Select(x=>x with{Command=x.Command with{Name=x.Command.Name.Replace("/s1/","/missing/")}}).ToArray()};
        Assert.Equal(BatchAdmissionStatus.ParentNotFound,(await b.Repo.AdmitAsync(b.F.Actor,request)).Status);
        Assert.Equal(BatchJournalReadStatus.NotFound,(await b.Repo.ReadAsync(request.Parent+"/operations/absent")).Status);Assert.Equal(0,await b.F.Count("BatchRespondOperation"));
    }
    [Theory]
    [InlineData("parent")][InlineData("empty")][InlineData("duplicate")][InlineData("cross-school")][InlineData("withdraw")][InlineData("batch-id")][InlineData("null-item")][InlineData("unicode")]
    public async Task BatchAdmission_invalid_structure_is_rejected_before_guarded_connection(string fault)
    {
        var parent="verificationPeriods/p1/schoolVerifications/s1";var item=new PreUploadCheckWrite(new(PreUploadCheckOperation.Respond,parent+"/reportChecks/c1","bad",null,""),null);var request=new BatchRespondRequest(parent,Guid.NewGuid(),[item]);
        request=fault switch{"parent"=>request with{Parent=parent+"/reportChecks/c1"},"empty"=>request with{Requests=[]},"duplicate"=>request with{Requests=[item,item]},"cross-school"=>request with{Requests=[item with{Command=item.Command with{Name=item.Command.Name.Replace("/s1/","/s2/")}}]},"withdraw"=>request with{Requests=[item with{Command=item.Command with{Operation=PreUploadCheckOperation.Withdraw}}]},"batch-id"=>request with{RequestId=Guid.Empty},"null-item"=>request with{Requests=[null!]},_=>request with{Requests=[item with{Command=item.Command with{Comment="\ud800"}}]}};
        var repo=new SqlBatchRespondRepository(new(Environment.GetEnvironmentVariable("VERIFICATION_SQL_CONNECTION")!,"wrong-machine"),new(10,TimeSpan.FromMinutes(5)));
        Assert.Equal(BatchAdmissionStatus.InvalidRequest,(await repo.AdmitAsync(new("issuer",Guid.NewGuid(),"user"),request)).Status);
    }
    [Fact]
    public async Task BatchAdmission_policy_and_guard_and_pre_cancel_are_not_bypassed()
    {
        Assert.Throws<ArgumentOutOfRangeException>(()=>new BatchAdmissionPolicy(0,TimeSpan.FromMinutes(1)));Assert.Throws<ArgumentOutOfRangeException>(()=>new BatchAdmissionPolicy(1,TimeSpan.Zero));
        var repo=new SqlBatchRespondRepository(new(Environment.GetEnvironmentVariable("VERIFICATION_SQL_CONNECTION")!,"wrong-machine"),new(10,TimeSpan.FromMinutes(5)));
        await Assert.ThrowsAsync<ArgumentException>(()=>repo.ReadAsync("bad"));
        await Assert.ThrowsAsync<InvalidOperationException>(()=>repo.ReadAsync("verificationPeriods/p1/schoolVerifications/s1/operations/absent"));
        using var stop=new CancellationTokenSource();stop.Cancel();await Assert.ThrowsAnyAsync<OperationCanceledException>(()=>repo.ReadAsync("bad",stop.Token));await Assert.ThrowsAnyAsync<OperationCanceledException>(()=>repo.AdmitAsync(null!,null!,stop.Token));
    }
}
