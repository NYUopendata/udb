using System.Security.Cryptography;
using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Application.Progress;
using IP.Verification.Infrastructure;

namespace IP.Verification.Api.Tests;

public sealed class ReportCheckListTests
{
    private const string Parent = "verificationPeriods/p115/schoolVerifications/s01";
    private static string Name(int i) => Parent + "/reportChecks/c" + i;
    private static readonly DateTimeOffset Now = DateTimeOffset.Parse("2026-11-18T04:00:00Z");
    private static readonly VerificationActor Actor = new("issuer", Guid.Parse("11111111-1111-1111-1111-111111111111"), "user");

    [Theory]
    [InlineData(BusinessRole.School)]
    [InlineData(BusinessRole.DataProvider)]
    [InlineData(BusinessRole.Workgroup)]
    [InlineData(BusinessRole.SystemAdministrator)]
    public async Task Collection_scope_intersects_individual_grants_in_same_school_and_period(BusinessRole role)
    {
        var f = new Fixture(); f.Access.Grants = f.Access.Grants.Select(x => x with { Role = role }).Concat([
            new(role, VerificationOperation.ReadReportCheck, Name(1).Replace("s01", "s02"), true),
            new(role, VerificationOperation.ReadReportCheck, Name(1).Replace("p115", "p114"), true)]).ToArray();
        VerificationTarget.TryParse(Parent, out var target);
        var result = await new ResourceAuthorizer(f.Access).AuthorizeCollectionAsync(Actor, VerificationOperation.ListReportChecks, target!, default);
        Assert.Equal(AccessStatus.Allowed, result.Status); Assert.Equal(Enumerable.Range(1,4).Select(Name), result.ReadableNames);
    }
    [Fact]
    public async Task Default_group_report_name_order_and_effective_states_are_shared_with_get()
    {
        var f = new Fixture(); var result = await f.List(new(Parent, 3));
        Assert.Equal(ReportCheckListOutcome.Success, result.Outcome); Assert.Equal(new[] { Name(3), Name(4), Name(2) }, result.Checks.Select(x => x.Name));
        Assert.Equal(new[] { CheckProgressState.RecheckRequired, CheckProgressState.Completed, CheckProgressState.Pending }, result.Checks.Select(x => x.State));
        Assert.Null(result.Checks[0].CurrentResponse); Assert.Equal(Name(4)+"/responses/1", result.Checks[1].CurrentResponse);
        Assert.NotEmpty(result.NextPageToken); Assert.Equal(Parent, f.Repo.LastParent); Assert.Equal(4, f.Repo.LastNames!.Count); Assert.Equal(2, f.Access.Calls);
    }
    [Fact]
    public async Task Personal_scope_does_not_reduce_full_membership_and_removed_grants_do_not_add_rows()
    {
        var f = new Fixture(); f.Access.Grants = [f.Access.Grants[0], f.Access.Grants[1], new(BusinessRole.School, VerificationOperation.ReadReportCheck, Name(9), true)];
        var result = await f.List(); Assert.Equal(ReportCheckListOutcome.Success, result.Outcome); Assert.Equal(Name(1), Assert.Single(result.Checks).Name);
        Assert.Equal(4, f.Repo.Snapshot!.Membership!.ExpectedCount); Assert.Equal(new[] {Name(1),Name(9)}, f.Repo.LastNames); Assert.Empty(result.NextPageToken);
    }
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Known_empty_assignment_or_empty_authorized_intersection_is_empty_success(bool emptyAssignment)
    {
        var f = new Fixture(); var s=f.Repo.Snapshot!;
        if(emptyAssignment) f.Repo.Snapshot=s with { Membership=s.Membership! with { ExpectedCount=0, Names=[] }, Checks=[], OrderingRevision=null };
        else { f.Access.Grants=[f.Access.Grants[0]]; f.Repo.Snapshot=s with {OrderingRevision=null}; }
        var result=await f.List();Assert.Equal(ReportCheckListOutcome.Success,result.Outcome);Assert.Empty(result.Checks);Assert.Empty(result.NextPageToken);Assert.Equal(1,f.Repo.Calls);
    }
    [Theory]
    [InlineData("no-list")]
    [InlineData("wrong-parent")]
    [InlineData("period-list")]
    [InlineData("school-read")]
    [InlineData("ambiguous-school")]
    [InlineData("inactive")]
    public async Task Collection_capability_required_before_repository_and_invalid_query(string variant)
    {
        var f=new Fixture();var g=f.Access.Grants[0];
        f.Access.Grants=variant switch {"no-list"=>f.Access.Grants.Skip(1).ToArray(),"wrong-parent"=>[g with {ResourceName=Parent.Replace("s01","s02")}],"period-list"=>[g with {ResourceName="verificationPeriods/p115"}],"school-read"=>[g with {Operation=VerificationOperation.ReadSchoolProgress}],_=>f.Access.Grants};
        if(variant=="ambiguous-school")f.Access.Schools=["s01","s02"];if(variant=="inactive")f.Access.Active=false;
        Assert.Equal(ReportCheckListOutcome.Denied,(await f.List(new(Parent,-1,Filter:"invalid"))).Outcome);Assert.Equal(0,f.Repo.Calls);
    }
    [Theory]
    [InlineData("state=\"PENDING\"", "", "c2")]
    [InlineData("state=\"RECHECK_REQUIRED\" AND section=\"first\"", "", "c3")]
    [InlineData("reportConfig=\"verificationPeriods/p115/reportConfigs/config1\"", "", "c1")]
    [InlineData("state=\"COMPLETED\"", "name desc", "c4,c1")]
    [InlineData("", "name", "c1,c2,c3")]
    [InlineData("", "name desc", "c4,c3,c2")]
    [InlineData("", "groupOrder,reportOrder,name", "c3,c4,c2")]
    public async Task Whitelisted_filter_and_order_apply_after_complete_snapshot_validation(string filter,string order,string expected)
    {
        var f=new Fixture();var r=await f.List(new(Parent,3,Filter:filter,OrderBy:order));Assert.Equal(ReportCheckListOutcome.Success,r.Outcome);
        Assert.Equal(expected.Split(',').Select(x=>Parent+"/reportChecks/"+x),r.Checks.Select(x=>x.Name));
    }
    [Theory]
    [InlineData("section=\"second\"", "")]
    [InlineData("state=\"OPEN\"", "")]
    [InlineData("state=\"PENDING\" OR state=\"COMPLETED\"", "")]
    [InlineData("state=\"PENDING\" AND state=\"PENDING\"", "")]
    [InlineData("actor=\"other\"", "")]
    [InlineData("reportConfig=\"../other\"", "")]
    [InlineData("", "unknown")]
    [InlineData("", "groupOrder desc")]
    public async Task Invalid_filter_or_order_does_not_read_storage(string filter,string order)
    {var f=new Fixture();Assert.Equal(ReportCheckListOutcome.InvalidRequest,(await f.List(new(Parent,Filter:filter,OrderBy:order))).Outcome);Assert.Equal(0,f.Repo.Calls);}
    [Fact]
    public async Task Foreign_period_config_filter_does_not_broaden_parent_scope()
    {var f=new Fixture();var r=await f.List(new(Parent,Filter:"reportConfig=\"verificationPeriods/p114/reportConfigs/config1\""));Assert.Equal(ReportCheckListOutcome.Success,r.Outcome);Assert.Empty(r.Checks);}
    [Theory]
    [InlineData("verificationPeriods/p115")]
    [InlineData(Parent+"/reportChecks/c1")]
    [InlineData("verificationPeriods/p115/stages/second/internalChecks/c1")]
    public async Task Parent_must_be_one_school_verification(string parent)
    {var f=new Fixture();Assert.Equal(ReportCheckListOutcome.InvalidRequest,(await f.List(new(parent))).Outcome);Assert.Equal(0,f.Access.Calls);Assert.Equal(0,f.Repo.Calls);}
    [Fact]
    public async Task Pagination_has_opaque_scope_bound_tokens_and_allows_page_resize()
    {
        var f=new Fixture();var a=await f.List();Assert.Equal(2,a.Checks.Count);Assert.NotEmpty(a.NextPageToken);Assert.DoesNotContain("p115",a.NextPageToken);
        var b=await f.List(new(Parent,999,a.NextPageToken));Assert.Equal(ReportCheckListOutcome.Success,b.Outcome);Assert.Equal(new[]{Name(2),Name(1)},b.Checks.Select(x=>x.Name));Assert.Empty(b.NextPageToken);
        Assert.Equal(ReportCheckListOutcome.InvalidRequest,(await f.List(new(Parent,-1))).Outcome);
    }
    [Theory]
    [InlineData("tamper")]
    [InlineData("actor")]
    [InlineData("scope")]
    [InlineData("filter")]
    [InlineData("order")]
    [InlineData("expiry")]
    [InlineData("ordering-revision")]
    [InlineData("order-position")]
    [InlineData("membership")]
    public async Task Cursor_cannot_be_reused_with_changed_context_or_membership(string variant)
    {
        var f=new Fixture();var page=await f.List();var token=page.NextPageToken;var actor=Actor;var request=new ReportCheckListRequest(Parent,PageToken:token);var s=f.Repo.Snapshot!;
        switch(variant)
        {
            case "tamper":request=request with {PageToken="!"+token};break;
            case "actor":actor=Actor with {Subject=Guid.NewGuid()};break;
            case "scope":f.Access.Grants=f.Access.Grants.Where(x=>x.ResourceName!=Name(1)).ToArray();break;
            case "filter":request=request with {Filter="state=\"PENDING\""};break;
            case "order":request=request with {OrderBy="name"};break;
            case "expiry":f.Clock.Value=Now.AddSeconds(10);break;
            case "ordering-revision":f.Repo.Snapshot=s with {OrderingRevision="sort-v2"};break;
            case "order-position":f.Repo.Snapshot=s with {Checks=s.Checks!.Select(x=>x.Check.Name==Name(1)?x with {GroupOrder=0}:x).ToArray()};break;
            default:f.Repo.Snapshot=s with {Membership=s.Membership! with {Revision=2}};break;
        }
        var r=await f.Service.ListAsync(actor,request);Assert.Equal(ReportCheckListOutcome.InvalidRequest,r.Outcome);Assert.Empty(r.Checks);Assert.Empty(r.NextPageToken);
    }
    [Fact]
    public async Task Cursor_expiry_is_fixed_and_does_not_slide_on_next_page()
    {
        var f=new Fixture();var a=await f.List();f.Clock.Value=Now.AddSeconds(9);var b=await f.List(new(Parent,1,a.NextPageToken));Assert.NotEmpty(b.NextPageToken);
        f.Clock.Value=Now.AddSeconds(10);Assert.Equal(ReportCheckListOutcome.InvalidRequest,(await f.List(new(Parent,1,b.NextPageToken))).Outcome);
    }
    [Fact]
    public async Task State_updates_between_pages_return_current_facts_without_fixed_snapshot_claim()
    {
        var f=new Fixture();var a=await f.List();var s=f.Repo.Snapshot!;
        f.Repo.Snapshot=s with {Checks=s.Checks!.Select(x=>x.Check.Name==Name(2)?x with {Check=x.Check with {State="COMPLETED",ResponseRevision=1,CurrentResponseRevision=1},CurrentResponse=new(Name(2),1,"d1",Now)}:x).ToArray()};
        var b=await f.List(new(Parent,2,a.NextPageToken));Assert.Equal(ReportCheckListOutcome.Success,b.Outcome);Assert.Equal(CheckProgressState.Completed,b.Checks[0].State);
    }
    [Theory]
    [InlineData("unknown-membership")]
    [InlineData("missing-member-name")]
    [InlineData("duplicate-member")]
    [InlineData("cross-school-member")]
    [InlineData("future-membership")]
    [InlineData("unknown-ordering")]
    [InlineData("missing-group-order")]
    [InlineData("missing-report-order")]
    [InlineData("missing-visible-row")]
    [InlineData("duplicate-row")]
    [InlineData("mixed-requirement")]
    [InlineData("cross-school-row")]
    [InlineData("invalid-hidden-by-filter")]
    [InlineData("missing-first")]
    [InlineData("wrong-parent")]
    [InlineData("old-snapshot")]
    public async Task Inconsistent_snapshots_never_return_partial_success(string variant)
    {
        var f=new Fixture();var s=f.Repo.Snapshot!;var rows=s.Checks!;f.Repo.FilterScope=false;
        f.Repo.Snapshot=variant switch
        {
            "unknown-membership"=>s with {Membership=null},
            "missing-member-name"=>s with {Membership=s.Membership! with {Names=s.Membership.Names!.Skip(1).ToArray()}},
            "duplicate-member"=>s with {Membership=s.Membership! with {Names=[Name(1),Name(1),Name(3),Name(4)]}},
            "cross-school-member"=>s with {Membership=s.Membership! with {Names=[Name(1).Replace("s01","s02"),Name(2),Name(3),Name(4)]}},
            "future-membership"=>s with {Membership=s.Membership! with {EstablishedAt=Now.AddTicks(1)}},
            "unknown-ordering"=>s with {OrderingRevision=null},
            "missing-group-order"=>s with {Checks=[rows[0] with {GroupOrder=null},..rows.Skip(1)]},
            "missing-report-order"=>s with {Checks=[rows[0] with {ReportOrder=null},..rows.Skip(1)]},
            "missing-visible-row"=>s with {Checks=rows.Skip(1).ToArray()},
            "duplicate-row"=>s with {Checks=[rows[0],rows[0],rows[2],rows[3]]},
            "mixed-requirement"=>s with {Checks=[rows[0] with {Check=rows[0].Check with {RequirementRevision=12}},..rows.Skip(1)]},
            "cross-school-row"=>s with {Checks=[rows[0] with {Check=rows[0].Check with {Name=Name(1).Replace("s01","s02")}},..rows.Skip(1)]},
            "invalid-hidden-by-filter"=>s with {Checks=[rows[0] with {CurrentResponse=null},..rows.Skip(1)]},
            "missing-first"=>s with {FirstStage=null},"wrong-parent"=>s with {Parent=Parent.Replace("s01","s02")},
            _=>s with {SnapshotTime=Now.AddSeconds(-61)}
        };
        var r=await f.List(new(Parent,Filter:"state=\"PENDING\""));Assert.Equal(ReportCheckListOutcome.DataUnavailable,r.Outcome);Assert.Empty(r.Checks);Assert.Empty(r.NextPageToken);
    }
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Revocation_during_read_hides_result_including_known_absence(bool absent)
    {var f=new Fixture();if(absent)f.Repo.Snapshot=null;f.Repo.OnRead=()=>f.Access.Grants=[];Assert.Equal(ReportCheckListOutcome.Denied,(await f.List()).Outcome);}
    [Fact]
    public async Task Changed_individual_scope_during_read_requires_restart()
    {var f=new Fixture();f.Repo.OnRead=()=>f.Access.Grants=f.Access.Grants.Where(x=>x.ResourceName!=Name(1)).ToArray();Assert.Equal(ReportCheckListOutcome.InvalidRequest,(await f.List()).Outcome);}
    [Theory]
    [InlineData("access",ReportCheckListOutcome.AccessUnavailable)]
    [InlineData("storage",ReportCheckListOutcome.PersistenceUnavailable)]
    [InlineData("absent",ReportCheckListOutcome.NotFound)]
    public async Task Dependency_and_absence_results_are_distinct(string variant,ReportCheckListOutcome expected)
    {var f=new Fixture();f.Access.Unavailable=variant=="access";f.Repo.Unavailable=variant=="storage";if(variant=="absent")f.Repo.Snapshot=null;Assert.Equal(expected,(await f.List()).Outcome);}
    [Fact]
    public async Task Cancellation_during_storage_failure_has_priority()
    {var f=new Fixture();using var c=new CancellationTokenSource();f.Repo.OnRead=c.Cancel;f.Repo.Unavailable=true;await Assert.ThrowsAnyAsync<OperationCanceledException>(()=>f.Service.ListAsync(Actor,new(Parent),c.Token));}
    [Fact]
    public async Task Unexpected_storage_error_is_not_absence()
    {var f=new Fixture();f.Repo.Crash=true;await Assert.ThrowsAsync<InvalidOperationException>(()=>f.List());}

    private sealed class Fixture
    {
        public FakeAccessSource Access {get;}=new(){Grants=[new(BusinessRole.School,VerificationOperation.ListReportChecks,Parent,true),..Enumerable.Range(1,4).Select(i=>new ResourceGrant(BusinessRole.School,VerificationOperation.ReadReportCheck,Name(i),true))]};
        public Repo Repo {get;}=new();public Clock Clock {get;}=new();public ReportCheckListService Service {get;}
        public Fixture()=>Service=new(new(Access),Repo,new AesPageTokenCodec(RandomNumberGenerator.GetBytes(32)),new(2,3,TimeSpan.FromSeconds(10)),new(TimeSpan.FromMinutes(1)),Clock);
        public Task<ReportCheckListPage> List(ReportCheckListRequest? request=null)=>Service.ListAsync(Actor,request??new(Parent));
    }
    private sealed class Clock:TimeProvider {public DateTimeOffset Value=Now;public override DateTimeOffset GetUtcNow()=>Value;}
    private sealed class Repo:IReportCheckListRepository
    {
        public ReportCheckListSnapshot? Snapshot=new(Parent,11,new("verificationPeriods/p115/stages/first",Now.AddDays(-1),Now.AddDays(1),"stage-v1",null),
            new(1,4,Enumerable.Range(1,4).Select(Name).ToArray(),"set-v1",Now.AddDays(-1)),"sort-v1",Now,
            Enumerable.Range(1,4).Select(i=>new ReportCheckListEntry(new(Name(i),"r"+i,i==3?"d2":"d1",i==2?0:1,i==2?null:1,i==2?"PENDING":"COMPLETED","etag"+i,11),
                new("verificationPeriods/p115/reportConfigs/config"+i,"r"+i,"first","OPEN","config-v1",null),i==2?null:new(Name(i),1,"d1",Now.AddMinutes(-1)),i==1?2:1,i==1?1:i==2?20:10)).ToArray());
        public bool FilterScope=true;public int Calls;public string? LastParent;public IReadOnlyList<string>? LastNames;public Action? OnRead;public bool Unavailable;public bool Crash;
        public Task<ReportCheckListSnapshot?> ReadAsync(string parent,IReadOnlyList<string> names,CancellationToken token)
        {
            token.ThrowIfCancellationRequested();Calls++;LastParent=parent;LastNames=names.ToArray();OnRead?.Invoke();
            if(Unavailable)throw new VerificationPersistenceUnavailableException();if(Crash)throw new InvalidOperationException("fixture fault");
            return Task.FromResult(Snapshot is null?null:FilterScope?Snapshot with {Checks=Snapshot.Checks!.Where(x=>names.Contains(x.Check.Name,StringComparer.Ordinal)).ToArray()}:Snapshot);
        }
    }
}
