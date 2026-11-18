using System.Data;
using System.Security.Cryptography;
using System.Text.Json;
using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Catalog;
using IP.Verification.Application.Persistence;
using IP.Verification.Application.Progress;
using IP.Verification.Infrastructure;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Sql.Tests;

public sealed partial class ReportCheckReadSqlTests
{
    [Fact]
    public async Task List_sql_uses_complete_membership_and_target_display_order_with_versioned_catalog_groups()
    {
        await using var h = await ListHarness.Create(); var before = await h.F.Facts();
        var raw = (await h.Raw())!;
        Assert.Equal(3, raw.Membership!.ExpectedCount); Assert.Equal(3, raw.Membership.Names!.Count);
        Assert.Equal(11, raw.RequirementRevision); Assert.Equal(3, raw.Checks!.Count);
        Assert.NotNull(raw.OrderingRevision); Assert.Equal(h.F.Parent, h.RequestedPeriod);
        Assert.Equal(new[] { "reports/r1", "reports/r2", "reports/r3" }, h.RequestedReports);
        Assert.All(raw.Checks, x => Assert.Equal(x.Config!.DisplayOrder, x.ReportOrder));
        var page = await h.List(); Assert.Equal(ReportCheckListOutcome.Success, page.Outcome);
        Assert.Equal(new[] { h.Name(3),h.Name(1),h.Name(2) }, page.Checks.Select(x => x.Name));
        foreach (var view in page.Checks) Assert.Equal((await h.F.Get(view.Name)).Resource, view);
        Assert.DoesNotContain("private-comment", JsonSerializer.Serialize(raw)); Assert.DoesNotContain("private-actor", JsonSerializer.Serialize(raw));
        Assert.Equal(before, await h.F.Facts()); Assert.Equal(0, await h.F.Audits()); Assert.Equal(0, await h.F.Count("SchoolSignatureEvidence"));
    }
    [Fact]
    public async Task List_sql_personal_scope_does_not_shrink_full_membership_or_query_other_school_and_period()
    {
        await using var h = await ListHarness.Create(); await using var other = await ListHarness.Create();
        h.Names=[h.Name(1),h.Name(9)]; var raw=(await h.Raw())!;
        Assert.Equal(3,raw.Membership!.ExpectedCount); Assert.Equal(3,raw.Membership.Names!.Count);
        Assert.Equal(h.Name(1),Assert.Single(raw.Checks!).Check.Name); Assert.Equal(new[]{"reports/r1"},h.RequestedReports);
        Assert.Equal(ReportCheckListOutcome.Success,(await h.List()).Outcome);
        await other.F.Execute("UPDATE verification.ReportConfig SET DisplayOrder=999 WHERE PeriodId=@p AND Stage='first'");
        Assert.Equal(20,Assert.Single((await h.Raw())!.Checks!).ReportOrder);
    }
    [Theory]
    [InlineData("unknown")]
    [InlineData("missing-member")]
    [InlineData("expected-count")]
    [InlineData("blank-source")]
    [InlineData("future-manifest")]
    [InlineData("missing-first")]
    [InlineData("missing-config")]
    [InlineData("unknown-display")]
    [InlineData("bad-history")]
    public async Task List_sql_unknown_or_incomplete_facts_fail_closed_before_filter(string variant)
    {
        await using var h=await ListHarness.Create();
        await h.F.Execute(variant switch {
            "unknown"=>"UPDATE verification.SchoolVerification SET CurrentApplicabilityRevision=NULL WHERE PeriodId=@p AND SchoolId='s01'",
            "missing-member"=>"DELETE verification.SchoolApplicabilityMember WHERE PeriodId=@p AND SchoolId='s01' AND CheckId='c3'",
            "expected-count"=>"UPDATE verification.SchoolApplicabilityRevision SET ExpectedReportCount=4 WHERE PeriodId=@p AND SchoolId='s01'",
            "blank-source"=>"UPDATE verification.SchoolApplicabilityRevision SET SourceRevision=NCHAR(9) WHERE PeriodId=@p AND SchoolId='s01'",
            "future-manifest"=>"UPDATE verification.SchoolApplicabilityRevision SET EstablishedAtUtc=DATEADD(day,1,SYSUTCDATETIME()) WHERE PeriodId=@p AND SchoolId='s01'",
            "missing-first"=>"DELETE verification.ReportConfig WHERE PeriodId=@p AND Stage='first'; DELETE verification.VerificationStage WHERE PeriodId=@p AND Stage='first'",
            "missing-config"=>"DELETE verification.ReportConfig WHERE PeriodId=@p AND ConfigId='cfg1'",
            "unknown-display"=>"UPDATE verification.ReportConfig SET DisplayOrder=NULL,CreatedAtUtc=NULL,CatalogRevision=NULL WHERE PeriodId=@p AND ConfigId='cfg1'",
            _=>"UPDATE verification.CheckResponseHistory SET DataRevision=NCHAR(9) WHERE PeriodId=@p AND SchoolId='s01'"
        });
        var before=await h.F.Facts(); Assert.Equal(ReportCheckListOutcome.DataUnavailable,(await h.List(filter:"state = \"PENDING\"")).Outcome);
        Assert.Equal(before,await h.F.Facts());
    }
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task List_sql_known_zero_or_empty_read_scope_works_without_catalog_but_unknown_does_not(bool zero)
    {
        await using var h=await ListHarness.Create(); h.Source=(_,_)=>Task.FromResult<ReportGroupOrderingSnapshot?>(null);
        if(zero) await h.F.Execute("INSERT verification.SchoolApplicabilityRevision VALUES(@p,'s01',2,0,SYSUTCDATETIME(),N'set-v2'); UPDATE verification.SchoolVerification SET CurrentApplicabilityRevision=2 WHERE PeriodId=@p AND SchoolId='s01'");
        else h.Names=[];
        var page=await h.List(); Assert.Equal(ReportCheckListOutcome.Success,page.Outcome); Assert.Empty(page.Checks); Assert.Equal(0,h.SourceCalls);
        Assert.Equal(6,await h.F.Count("SchoolApplicabilityMember")); Assert.Equal(2,await h.F.Count("CheckResponseHistory"));
        await h.F.Execute("UPDATE verification.SchoolVerification SET CurrentApplicabilityRevision=NULL WHERE PeriodId=@p AND SchoolId='s01'");
        Assert.Equal(ReportCheckListOutcome.DataUnavailable,(await h.List()).Outcome);
    }
    [Theory]
    [InlineData("null")]
    [InlineData("period")]
    [InlineData("revision")]
    [InlineData("missing")]
    [InlineData("duplicate")]
    [InlineData("extra")]
    [InlineData("null-entries")]
    [InlineData("null-entry")]
    [InlineData("null-order")]
    [InlineData("future")]
    [InlineData("old")]
    public async Task List_sql_catalog_evidence_must_be_exact_complete_and_fresh(string variant)
    {
        await using var h=await ListHarness.Create(); h.Source=(reports,_)=> {
            var s=h.DefaultSource(reports);
            return Task.FromResult<ReportGroupOrderingSnapshot?>(variant switch {
                "null"=>null,"period"=>s with{Period="verificationPeriods/other"},"revision"=>s with{Revision=" "},
                "missing"=>s with{Entries=s.Entries!.Skip(1).ToArray()},"duplicate"=>s with{Entries=[s.Entries![0],s.Entries[0],s.Entries[2]]},
                "extra"=>s with{Entries=[..s.Entries!,new("reports/other",1)]},"null-entries"=>s with{Entries=null},
                "null-entry"=>s with{Entries=[null!,..s.Entries!.Skip(1)]},"null-order"=>s with{Entries=[s.Entries![0] with{GroupOrder=null},..s.Entries.Skip(1)]},
                "future"=>s with{ObservedAt=DateTimeOffset.UtcNow.AddDays(1)},_=>s with{ObservedAt=DateTimeOffset.UtcNow.AddDays(-1)} }); };
        Assert.Equal(ReportCheckListOutcome.DataUnavailable,(await h.List()).Outcome); Assert.Equal(1,h.SourceCalls);
    }
    [Fact]
    public async Task List_sql_unconfigured_catalog_cannot_synthesize_order()
    {
        await using var h=await ListHarness.Create(); var repo=new SqlReportCheckListRepository(h.F.Db,new UnconfiguredReportGroupOrderingSource(),new(TimeSpan.FromMinutes(1)),TimeProvider.System);
        var raw=(await repo.ReadAsync(h.F.School,h.Names,default))!; Assert.Null(raw.OrderingRevision); Assert.All(raw.Checks!,x=>Assert.Null(x.GroupOrder));
    }
    [Fact]
    public async Task List_sql_catalog_runs_after_connection_and_locks_release_and_uses_captured_display_order()
    {
        await using var h=await ListHarness.Create(); var db=Database(timeout:true); h.Repo=h.Repository(db);
        h.Source=async (reports,token)=> {
            await using var c=await db.OpenAsync(token); using var cmd=c.CreateCommand();
            cmd.CommandText="UPDATE verification.ReportConfig SET DisplayOrder=21 WHERE PeriodId=@p AND ConfigId='cfg1'"; cmd.Parameters.AddWithValue("@p",h.F.Period);
            await cmd.ExecuteNonQueryAsync(token); return h.DefaultSource(reports); };
        var raw=(await h.Raw())!; Assert.Equal(20,raw.Checks!.Single(x=>x.Check.Name==h.Name(1)).ReportOrder);
        Assert.Equal(21,(await h.Raw())!.Checks!.Single(x=>x.Check.Name==h.Name(1)).ReportOrder);
    }
    [Theory]
    [InlineData("display")]
    [InlineData("group")]
    [InlineData("revision")]
    [InlineData("members")]
    public async Task List_sql_cursor_rejects_changed_order_or_membership(string change)
    {
        await using var h=await ListHarness.Create(); var first=await h.List(size:1); Assert.NotEmpty(first.NextPageToken);
        if(change=="display") await h.F.Execute("UPDATE verification.ReportConfig SET DisplayOrder=-10 WHERE PeriodId=@p AND ConfigId='cfg1'");
        else if(change=="members") await h.F.Execute("INSERT verification.SchoolApplicabilityRevision VALUES(@p,'s01',2,2,SYSUTCDATETIME(),N'set-v2'); INSERT verification.SchoolApplicabilityMember VALUES(@p,'s01',2,'c1'),(@p,'s01',2,'c2'); UPDATE verification.SchoolVerification SET CurrentApplicabilityRevision=2 WHERE PeriodId=@p AND SchoolId='s01'");
        else h.Source=(reports,_)=>Task.FromResult<ReportGroupOrderingSnapshot?>(change=="revision"?h.DefaultSource(reports) with{Revision="g2"}:h.DefaultSource(reports) with{Entries=reports.Select(x=>new ReportGroupOrder(x,-1)).ToArray()});
        Assert.Equal(ReportCheckListOutcome.InvalidRequest,(await h.List(token:first.NextPageToken)).Outcome);
    }
    [Fact]
    public async Task List_sql_continuation_sees_current_response_and_close_without_false_order_change()
    {
        await using var h=await ListHarness.Create(); var first=await h.List(size:1);
        await h.F.Execute("UPDATE verification.ReportCheck SET DataRevision=N'changed' WHERE PeriodId=@p AND SchoolId='s01' AND CheckId='c1'; UPDATE verification.ReportConfig SET State='CLOSED',ClosedAtUtc=SYSUTCDATETIME() WHERE PeriodId=@p AND Stage='first'");
        var page=await h.List(token:first.NextPageToken); Assert.Equal(ReportCheckListOutcome.Success,page.Outcome); Assert.Equal(2,page.Checks.Count);
        Assert.Equal(CheckProgressState.RecheckRequired,page.Checks[0].State); Assert.Null(page.Checks[0].CurrentResponse);
    }
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task List_sql_writer_commit_or_rollback_yields_one_complete_current_revision(bool commit)
    {
        await using var h=await ListHarness.Create(); await using var c=await h.F.Db.OpenAsync(); await using var t=(SqlTransaction)await c.BeginTransactionAsync();
        await Hold(c,t,h.F.Period,stage:false);
        using var cmd=new SqlCommand("""
            INSERT verification.SchoolApplicabilityRevision VALUES(@p,'s01',2,1,SYSUTCDATETIME(),N'set-v2');
            INSERT verification.SchoolApplicabilityMember VALUES(@p,'s01',2,'c1');
            UPDATE verification.SchoolVerification SET RequirementRevision=12,CurrentApplicabilityRevision=2 WHERE PeriodId=@p AND SchoolId='s01';
            UPDATE verification.ReportCheck SET DataRevision=N'new-data' WHERE PeriodId=@p AND SchoolId='s01' AND CheckId='c1';
            """,c,t); cmd.Parameters.AddWithValue("@p",h.F.Period); await cmd.ExecuteNonQueryAsync();
        using var timeout=new CancellationTokenSource(TimeSpan.FromSeconds(10)); var read=h.Repo.ReadAsync(h.F.School,h.Names,timeout.Token);
        try { Assert.NotSame(read,await Task.WhenAny(read,Task.Delay(100,timeout.Token))); }
        finally { if(commit) await t.CommitAsync(); else await t.RollbackAsync(); }
        var raw=(await read)!; Assert.Equal(commit?12:11,raw.RequirementRevision); Assert.Equal(commit?2:1,raw.Membership!.Revision);
        Assert.Equal(commit?1:3,raw.Checks!.Count); Assert.Equal(raw.Membership.ExpectedCount,raw.Membership.Names!.Count);
        Assert.Equal(commit?"new-data":Fixture.Data,raw.Checks.Single(x=>x.Check.Name==h.Name(1)).Check.DataRevision);
    }
    [Fact]
    public async Task List_sql_timeout_and_cancellation_release_pool_and_reader_recovers()
    {
        await using var h=await ListHarness.Create(); h.Repo=h.Repository(Database(timeout:true));
        await using(var c=await h.F.Db.OpenAsync()) await using(var t=(SqlTransaction)await c.BeginTransactionAsync()) {
            await Hold(c,t,h.F.Period,stage:true);
            try {
                for(var i=0;i<2;i++) await Assert.ThrowsAsync<VerificationPersistenceUnavailableException>(()=>h.Raw());
                using var cancel=new CancellationTokenSource(TimeSpan.FromMilliseconds(100));
                await Assert.ThrowsAnyAsync<OperationCanceledException>(()=>h.Repo.ReadAsync(h.F.School,h.Names,cancel.Token));
            } finally { await t.RollbackAsync(); }
        }
        Assert.NotNull(await h.Raw()); Assert.Equal(1,h.SourceCalls);
    }
    [Theory]
    [InlineData("parent")]
    [InlineData("school")]
    [InlineData("period")]
    [InlineData("scope-kind")]
    public async Task List_sql_invalid_names_rejected_before_database_guard(string variant)
    {
        var parent="verificationPeriods/p1/schoolVerifications/s01"; string[] scope=[parent+"/reportChecks/c1"];
        if(variant=="parent") parent+="/reportChecks/c1";
        if(variant=="school") scope=[scope[0].Replace("s01","s02")];
        if(variant=="period") scope=[scope[0].Replace("p1","p2")];
        if(variant=="scope-kind") scope=[parent];
        var repo=new SqlReportCheckListRepository(Database(wrongMachine:true),new UnconfiguredReportGroupOrderingSource(),new(TimeSpan.FromMinutes(1)),TimeProvider.System);
        await Assert.ThrowsAsync<ArgumentException>(()=>repo.ReadAsync(parent,scope,default));
    }
    [Fact]
    public async Task List_sql_guard_absence_and_pre_cancel_remain_distinct()
    {
        await using var h=await ListHarness.Create(); Assert.Null(await h.Repo.ReadAsync(h.F.School.Replace("s01","s99"),[],default)); Assert.Equal(0,h.SourceCalls);
        h.Repo=h.Repository(Database(wrongMachine:true)); await Assert.ThrowsAsync<InvalidOperationException>(()=>h.Raw());
        using var cancel=new CancellationTokenSource(); cancel.Cancel(); await Assert.ThrowsAnyAsync<OperationCanceledException>(()=>h.Repo.ReadAsync(h.F.School,h.Names,cancel.Token));
    }
    [Theory]
    [InlineData("unavailable")]
    [InlineData("cancel")]
    [InlineData("unexpected")]
    public async Task List_sql_external_source_failures_and_cancellation_are_not_absence(string variant)
    {
        await using var h=await ListHarness.Create(); using var cancel=new CancellationTokenSource();
        h.Source=(_,_)=> {
            if(variant=="cancel") {cancel.Cancel(); throw new CatalogUnavailableException();}
            if(variant=="unexpected") throw new InvalidOperationException("source bug");
            throw new CatalogUnavailableException(); };
        if(variant=="cancel") await Assert.ThrowsAnyAsync<OperationCanceledException>(()=>h.Repo.ReadAsync(h.F.School,h.Names,cancel.Token));
        else if(variant=="unexpected") await Assert.ThrowsAsync<InvalidOperationException>(()=>h.Raw());
        else Assert.Equal(ReportCheckListOutcome.DataUnavailable,(await h.List()).Outcome);
        h.Source=null; Assert.Equal(ReportCheckListOutcome.Success,(await h.List()).Outcome);
    }

    private sealed class ListHarness : IAsyncDisposable, IAccessGrantSource, IReportGroupOrderingSource
    {
        public Fixture F {get;} public SqlReportCheckListRepository Repo;
        public string[] Names; public int SourceCalls; public string? RequestedPeriod; public string[]? RequestedReports;
        public Func<IReadOnlyList<string>,CancellationToken,Task<ReportGroupOrderingSnapshot?>>? Source;
        private readonly AesPageTokenCodec tokens=new(RandomNumberGenerator.GetBytes(32));
        private ListHarness(Fixture f) {F=f; Names=[Name(1),Name(2),Name(3)]; Repo=Repository(f.Db);}
        public SqlReportCheckListRepository Repository(IsolatedSqlDatabase db)=>new(db,this,new(TimeSpan.FromMinutes(1)),TimeProvider.System);
        public string Name(int n)=>F.School+"/reportChecks/c"+n;
        public static async Task<ListHarness> Create() {
            var f=await Fixture.Create(3);
            await f.Execute("UPDATE verification.ReportConfig SET DisplayOrder=CASE WHEN ReportId='r1' THEN 20 ELSE 10 END,CreatedAtUtc=SYSUTCDATETIME(),CatalogRevision=N'catalog1' WHERE PeriodId=@p AND Stage='first'");
            return new(f);
        }
        public Task<ReportCheckListSnapshot?> Raw()=>Repo.ReadAsync(F.School,Names,default);
        public Task<ReportCheckListPage> List(int size=0,string token="",string filter="")=>new ReportCheckListService(new(this),Repo,tokens,new(10,100,TimeSpan.FromMinutes(1)),new(TimeSpan.FromMinutes(1)),TimeProvider.System)
            .ListAsync(new("fixture",Guid.Parse("11111111-1111-1111-1111-111111111111"),"fixture"),new(F.School,size,token,filter));
        public Task<AccessSnapshot?> ReadAsync(VerificationActor actor,CancellationToken token)=>Task.FromResult<AccessSnapshot?>(new(actor,true,["s01"],
            [new(BusinessRole.School,VerificationOperation.ListReportChecks,F.School,true),..Names.Select(n=>new ResourceGrant(BusinessRole.School,VerificationOperation.ReadReportCheck,n,true))]));
        public ReportGroupOrderingSnapshot DefaultSource(IReadOnlyList<string> reports)=>new(F.Parent,"groups-v1",DateTimeOffset.UtcNow,reports.Select(x=>new ReportGroupOrder(x,x=="reports/r2"?2:1)).ToArray());
        public async Task<ReportGroupOrderingSnapshot?> ReadAsync(string period,IReadOnlyList<string> reports,CancellationToken token) {
            SourceCalls++; RequestedPeriod=period; RequestedReports=reports.ToArray(); return Source is null?DefaultSource(reports):await Source(reports,token);
        }
        public ValueTask DisposeAsync()=>F.DisposeAsync();
    }
}
