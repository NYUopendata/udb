using System.Data;
using System.Text.Json;
using IP.Verification.Application.Persistence;
using IP.Verification.Infrastructure;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.DependencyInjection;

namespace IP.Verification.Sql.Tests;

public sealed partial class PreUploadCheckCommandTests
{
    private static BatchOperationPosition ListPosition(BatchOperationSnapshot x)=>new(x.CreateTime,x.Journal.Name);
    private static async Task ListSql(BatchFixture f,string sql,params SqlParameter[] parameters)
    {
        await using var c=await f.F.Db.OpenAsync();using var cmd=new SqlCommand(sql,c);cmd.Parameters.Add("@p",SqlDbType.VarChar,63).Value=f.F.Period;cmd.Parameters.AddRange(parameters);await cmd.ExecuteNonQueryAsync();
    }
    [Fact]
    public async Task BatchListSql_equal_timestamp_ordinal_paging_excludes_newer_admissions_and_other_schools()
    {
        await using var f=await BatchFixture.Create();for(var i=0;i<5;i++)await f.Admit(await f.Request());
        await f.F.Execute("UPDATE verification.BatchRespondOperation SET CreatedAtUtc='2026-01-01T00:00:00' WHERE PeriodId=@p");
        var request=await f.Request();var parent=f.Parent.Replace("/s1","/s2");var w=request.Requests[0];
        Assert.Equal(BatchAdmissionStatus.Created,(await f.Repo.AdmitAsync(f.F.Actor,request with{Parent=parent,Requests=[w with{Command=w.Command with{Name=w.Command.Name.Replace("/s1/","/s2/")}}]})).Status);
        var repo=new SqlBatchOperationListRepository(f.F.Db);var first=await repo.ReadAsync(f.Parent,new(2));Assert.Equal(BatchJournalReadStatus.Found,first.Status);Assert.True(first.Snapshot!.HasMore);Assert.Equal(2,first.Snapshot.Operations.Count);
        var upper=first.Snapshot.Upper;var last=ListPosition(first.Snapshot.Operations[^1]);await f.Admit(await f.Request());var before=await f.Facts();var domain=await f.F.Facts();
        var second=await repo.ReadAsync(f.Parent,new(2,Upper:upper,After:last));Assert.True(second.Snapshot!.HasMore);
        var third=await repo.ReadAsync(f.Parent,new(2,Upper:upper,After:ListPosition(second.Snapshot.Operations[^1])));Assert.False(third.Snapshot!.HasMore);Assert.Single(third.Snapshot.Operations);
        var rows=first.Snapshot.Operations.Concat(second.Snapshot.Operations).Concat(third.Snapshot.Operations).ToArray();Assert.Equal(5,rows.Select(x=>x.Journal.Name).Distinct().Count());Assert.Equal(rows.Select(x=>x.Journal.Name).OrderDescending(StringComparer.Ordinal),rows.Select(x=>x.Journal.Name));Assert.All(rows,x=>Assert.Equal(f.Parent,x.Journal.Request.Parent));
        Assert.Equal(before,await f.Facts());Assert.Equal(domain,await f.F.Facts());
    }
    [Fact]
    public async Task BatchListSql_filters_completed_and_failed_as_done_with_full_journal_projection()
    {
        await using var f=await BatchFixture.Create();var completed=await f.Admit(await f.Request());var executor=Executor(f);var a=await executor.ExecuteAsync(f.F.Actor,Attempt(completed,0,BatchItemFailure.Denied));var b=await executor.ExecuteAsync(f.F.Actor,Attempt(a.Operation!,1,BatchItemFailure.Denied));Assert.Equal(BatchOperationState.Completed,b.Operation!.State);
        var failed=await f.Admit(await f.Request());await ListSql(f,"UPDATE verification.BatchRespondOperation SET State='FAILED',CompletedAtUtc=SYSUTCDATETIME(),ErrorJson='{\"kind\":0}' WHERE PeriodId=@p AND OperationId=@op",new SqlParameter("@op",failed.Journal.Name.Split('/')[^1]));
        var running=await f.Admit(await f.Request());var repo=new SqlBatchOperationListRepository(f.F.Db);var done=await repo.ReadAsync(f.Parent,new(10,true));Assert.Equal(BatchJournalReadStatus.Found,done.Status);Assert.Equal(2,done.Snapshot!.Operations.Count);Assert.All(done.Snapshot.Operations,x=>Assert.NotEqual(BatchOperationState.Running,x.State));
        var pending=await repo.ReadAsync(f.Parent,new(10,false));Assert.Equal(running.Journal.Name,Assert.Single(pending.Snapshot!.Operations).Journal.Name);
    }
    [Theory]
    [InlineData(false)][InlineData(true)]
    public async Task BatchListSql_corrupt_returned_or_lookahead_journal_fails_entire_page(bool lookahead)
    {
        await using var f=await BatchFixture.Create();var first=await f.Admit(await f.Request());var last=await f.Admit(await f.Request());var damaged=lookahead?first:last;
        await ListSql(f,"DELETE verification.BatchRespondItem WHERE PeriodId=@p AND OperationId=@op AND ItemIndex=1",new SqlParameter("@op",damaged.Journal.Name.Split('/')[^1]));var before=await f.Facts();
        var page=await new SqlBatchOperationListRepository(f.F.Db).ReadAsync(f.Parent,new(1));Assert.Equal(BatchJournalReadStatus.DataUnavailable,page.Status);Assert.Null(page.Snapshot);Assert.Equal(before,await f.Facts());
    }
    [Fact]
    public async Task BatchListSql_known_empty_is_distinct_from_missing_parent()
    {
        await using var f=await BatchFixture.Create();var repo=new SqlBatchOperationListRepository(f.F.Db);var empty=await repo.ReadAsync(f.Parent,new(2));Assert.Equal(BatchJournalReadStatus.Found,empty.Status);Assert.Empty(empty.Snapshot!.Operations);Assert.Null(empty.Snapshot.Upper);Assert.False(empty.Snapshot.HasMore);
        Assert.Equal(BatchJournalReadStatus.NotFound,(await repo.ReadAsync(f.Parent.Replace("/s1","/absent"),new(2))).Status);
    }
    [Theory]
    [InlineData("limit")][InlineData("cross-parent")][InlineData("after-only")][InlineData("order")]
    public async Task BatchListSql_invalid_internal_window_is_rejected(string invalid)
    {
        await using var f=await BatchFixture.Create();var pos=new BatchOperationPosition(DateTimeOffset.UtcNow.AddMinutes(-1),f.Parent+"/operations/op1");var window=invalid switch
        {"limit"=>new BatchOperationWindow(0),"cross-parent"=>new(1,Upper:pos with{Name=pos.Name.Replace("/s1/","/s2/")}),"after-only"=>new(1,After:pos),_=>new(1,Upper:pos,After:pos with{CreateTime=pos.CreateTime.AddSeconds(1)})};
        await Assert.ThrowsAsync<ArgumentException>(()=>new SqlBatchOperationListRepository(f.F.Db).ReadAsync(f.Parent,window));
    }
    [Fact]
    public async Task BatchListSql_http_real_di_pagination_and_filter_return_standard_operations_without_writes()
    {
        await using var f=await BatchFixture.Create();for(var i=0;i<4;i++)await f.Admit(await f.Request());await using var host=new OperationHttpHost(new(f.Parent));using var client=host.Client();var before=await f.Facts();var domain=await f.F.Facts();
        var first=await HistoryHttp(client,f.Parent+"/operations?pageSize=2&filter=done%3Dfalse");Assert.Equal(2,first.GetProperty("operations").GetArrayLength());var token=first.GetProperty("nextPageToken").GetString();Assert.NotEmpty(token!);
        using(var scope=host.Services.CreateScope())Assert.IsType<SqlBatchOperationListRepository>(scope.ServiceProvider.GetRequiredService<IBatchOperationListRepository>());
        var second=await HistoryHttp(client,f.Parent+"/operations?pageSize=3&filter=done%3Dfalse&pageToken="+Uri.EscapeDataString(token!));Assert.Equal(2,second.GetProperty("operations").GetArrayLength());Assert.Equal("",second.GetProperty("nextPageToken").GetString());Assert.Empty(second.GetProperty("unreachable").EnumerateArray());
        await HistoryHttp(client,f.Parent+"/operations?filter=done%3Dtrue&pageToken="+Uri.EscapeDataString(token!),400,"REQUEST_INVALID");await HistoryHttp(client,f.Parent+"/operations?returnPartialSuccess=true",501,"METHOD_UNIMPLEMENTED");
        Assert.Equal(before,await f.Facts());Assert.Equal(domain,await f.F.Facts());
    }
    [Theory]
    [InlineData(false)][InlineData(true)]
    public async Task BatchListSql_http_revocation_during_page_read_hides_rows_and_absence(bool absent)
    {
        await using var f=await BatchFixture.Create();if(!absent)await f.Admit(await f.Request());
        var access=new OperationAccess(f.Parent);await using var host=new OperationHttpHost(access);using var client=host.Client();
        await RevokeListDuringWait(f,access,client);
    }
    private static async Task RevokeListDuringWait(BatchFixture f,OperationAccess access,HttpClient client)
    {
        await HistoryHttp(client,f.Parent+"/operations");await using var c=await f.F.Db.OpenAsync();await using var t=(SqlTransaction)await c.BeginTransactionAsync();await HistorySchoolLock(f.F,c,t);
        var pending=HistoryHttp(client,f.Parent+"/operations",403,"ACCESS_DENIED");try{await Task.Delay(200);Assert.False(pending.IsCompleted);access.Active=false;}finally{await t.RollbackAsync();}await pending;
    }
    [Fact]
    public async Task BatchListSql_http_timeout_and_cancellation_release_read_without_writes()
    {
        await using var f=await BatchFixture.Create();await f.Admit(await f.Request());await using var host=new OperationHttpHost(new(f.Parent),true);using var client=host.Client();await HistoryHttp(client,f.Parent+"/operations");var before=await f.Facts();
        await using var c=await f.F.Db.OpenAsync();await using var t=(SqlTransaction)await c.BeginTransactionAsync();await HistorySchoolLock(f.F,c,t);
        try
        {
            await HistoryHttp(client,f.Parent+"/operations",503,"PERSISTENCE_UNAVAILABLE");using var cancel=new CancellationTokenSource();var pending=client.GetAsync("/v1/"+f.Parent+"/operations",cancel.Token);await Task.Delay(150);Assert.False(pending.IsCompleted);cancel.Cancel();await Assert.ThrowsAnyAsync<OperationCanceledException>(()=>pending);
        }
        finally{await t.RollbackAsync();}await HistoryHttp(client,f.Parent+"/operations");Assert.Equal(before,await f.Facts());
    }
}
