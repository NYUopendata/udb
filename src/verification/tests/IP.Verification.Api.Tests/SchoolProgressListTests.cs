using System.Security.Cryptography;
using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Application.Progress;
using IP.Verification.Infrastructure;

namespace IP.Verification.Api.Tests;

public sealed class SchoolProgressListTests
{
    private const string Parent = "verificationPeriods/p115";
    private static readonly DateTimeOffset Now = DateTimeOffset.Parse("2026-11-18T00:00:00Z");
    private static readonly VerificationActor Actor = new("fixture", Guid.Parse("11111111-1111-1111-1111-111111111111"), "user");
    private static string Name(string school) => Parent + "/schoolVerifications/" + school;
    private static SchoolProgressListEntry Entry(string id, string code, int total=10, int completed=0, long? signature=null)
        => new(Name(id),code,new(new(Name(id),11,total,Enumerable.Range(1,total).Select(i=>new ReportProgressFact(Name(id)+"/reportChecks/c"+i,"r"+i,11,i<=completed?CheckProgressState.Completed:CheckProgressState.Pending)).ToArray(),new(Name(id),11,signature)),"v11",Now,new(Parent+"/stages/first",Now.AddDays(-1),Now.AddDays(1),"stage-v1",null)));
    [Fact]
    public async Task Full_roster_includes_unstarted_and_zero_schools()
    {
        var f=new Fixture(); var result=await f.List(new(Parent,99)); Assert.Equal(SchoolProgressListOutcome.Success,result.Outcome);
        Assert.Equal(new[]{"s02","s01","s03","s04"},result.Schools.Select(x=>x.Name.Split('/')[3]));
        Assert.Equal(new[]{SchoolProgressState.InProgress,SchoolProgressState.NotStarted,SchoolProgressState.Completed,SchoolProgressState.NoChecksRequired},result.Schools.Select(x=>x.Progress.State));
        Assert.Empty(result.NextPageToken);
    }
    [Theory]
    [InlineData("s01")][InlineData("s02")][InlineData("s03")][InlineData("s04")]
    public async Task List_projection_matches_get_for_each_progress_state(string school)
    {
        var f=new Fixture();var result=await f.List(new(Parent,99));
        var row=result.Schools.Single(x=>x.Name==Name(school));
        var source=f.Repo.Snapshot!.Schools!.Single(x=>x.Name==row.Name).Snapshot;
        var get=await new SchoolProgressReadService(new(f.Source),new SingleRepo(source),new(TimeSpan.FromMinutes(1)),f.Clock).GetAsync(Actor,row.Name);
        Assert.Equal(SchoolProgressListOutcome.Success,result.Outcome);Assert.NotNull(get.Resource);
        Assert.Equal(get.Resource.Progress,row.Progress);Assert.Equal(get.Resource.ETag,row.ETag);Assert.Equal(get.Resource.SnapshotTime,row.SnapshotTime);
    }
    [Fact]
    public async Task Stable_statistical_code_tie_break_and_page_resize_reach_end()
    {
        var f=new Fixture();var first=await f.List(new(Parent,1));
        var next=await f.List(new(Parent,99,first.NextPageToken));
        Assert.Equal(Name("s02"),Assert.Single(first.Schools).Name);Assert.NotEmpty(first.NextPageToken);
        Assert.DoesNotContain(Name("s02"),first.NextPageToken);
        Assert.Equal(new[]{Name("s01"),Name("s03"),Name("s04")},next.Schools.Select(x=>x.Name));Assert.Empty(next.NextPageToken);
        Assert.Equal(4,f.Source.Calls);
    }
    [Theory]
    [InlineData(0,2)]
    [InlineData(1,1)]
    [InlineData(99,4)]
    public async Task Explicit_page_policy_defaults_and_caps(int size,int count)
    {var f=new Fixture();Assert.Equal(count,(await f.List(new(Parent,size))).Schools.Count);}
    [Theory]
    [InlineData("name desc","s04")]
    [InlineData("statisticalCode desc","s04")]
    [InlineData("statisticalCode,name","s02")]
    public async Task Explicit_whitelisted_sort_has_stable_name_tie_break(string order,string first)
    {var f=new Fixture();Assert.Equal(Name(first),(await f.List(new(Parent,1,OrderBy:order))).Schools[0].Name);}
    [Theory]
    [InlineData("school = \"s03\"","s03")]
    [InlineData("state = \"NOT_REQUIRED\"","s04")]
    [InlineData("school = \"s02\" AND state = \"IN_PROGRESS\"","s02")]
    public async Task Filters_apply_to_same_get_projection_before_pagination(string filter,string school)
    {var f=new Fixture();Assert.Equal(Name(school),Assert.Single((await f.List(new(Parent,1,Filter:filter))).Schools).Name);}
    [Fact]
    public async Task Collection_permission_does_not_implicitly_grant_school_data()
    {
        var f=new Fixture();f.SetGrants();f.Repo.Snapshot=f.Repo.Snapshot! with{ExpectedSchoolCount=0,Schools=[]};
        var result=await f.List(new(Parent));Assert.Equal(SchoolProgressListOutcome.Success,result.Outcome);Assert.Empty(result.Schools);Assert.Empty(f.Repo.Names);
    }
    [Fact]
    public async Task School_list_grant_restricts_rows_to_its_single_school()
    {
        var f=new Fixture();f.Source.Grants=f.Source.Grants.Select(x=>x with{Role=BusinessRole.School}).ToArray();
        f.Repo.Snapshot=f.Repo.Snapshot! with{ExpectedSchoolCount=1,Schools=[f.Repo.Snapshot.Schools![0]]};
        var result=await f.List(new(Parent));Assert.Equal(Name("s01"),Assert.Single(result.Schools).Name);Assert.Equal(new[]{Name("s01")},f.Repo.Names);
    }
    [Theory]
    [InlineData("no-list",SchoolProgressListOutcome.Denied)]
    [InlineData("inactive",SchoolProgressListOutcome.Denied)]
    [InlineData("other-parent",SchoolProgressListOutcome.Denied)]
    [InlineData("ambiguous-school",SchoolProgressListOutcome.Denied)]
    [InlineData("source-failure",SchoolProgressListOutcome.AccessUnavailable)]
    public async Task Collection_authorization_precedes_invalid_query_and_source_read(string variant,SchoolProgressListOutcome expected)
    {
        var f=new Fixture();switch(variant){case "no-list":f.Source.Grants=f.Source.Grants.Skip(1).ToArray();break;case "inactive":f.Source.Active=false;break;case "other-parent":f.Source.Grants=[f.Source.Grants[0] with{ResourceName="verificationPeriods/other"}];break;case "ambiguous-school":f.Source.Grants=f.Source.Grants.Select(x=>x with{Role=BusinessRole.School}).ToArray();f.Source.Schools=["s01","s02"];break;default:f.Source.Unavailable=true;break;}
        Assert.Equal(expected,(await f.List(new(Parent,-1))).Outcome);Assert.Equal(0,f.Repo.Calls);
    }
    [Theory]
    [InlineData("unknown = \"x\"","",1)]
    [InlineData("state = \"UNKNOWN\"","",1)]
    [InlineData("school = \"s01\" OR school = \"s02\"","",1)]
    [InlineData("school = \"s01\" AND school = \"s02\"","",1)]
    [InlineData("school = \"BAD\"","",1)]
    [InlineData("","name;DROP",1)]
    [InlineData("","",-1)]
    public async Task Invalid_query_does_not_read_roster(string filter,string order,int size)
    {var f=new Fixture();Assert.Equal(SchoolProgressListOutcome.InvalidRequest,(await f.List(new(Parent,size,Filter:filter,OrderBy:order))).Outcome);Assert.Equal(0,f.Repo.Calls);}
    [Theory]
    [InlineData("unknown")]
    [InlineData("missing-rows")]
    [InlineData("count")]
    [InlineData("scope")]
    [InlineData("duplicate")]
    [InlineData("statistical-code")]
    [InlineData("revision")]
    [InlineData("old")]
    [InlineData("future")]
    [InlineData("mixed-time")]
    [InlineData("mixed-stage")]
    [InlineData("signature")]
    public async Task Incomplete_or_untrusted_collection_is_not_empty_success(string variant)
    {
        var f=new Fixture();var s=f.Repo.Snapshot!;var row=s.Schools![0];
        f.Repo.Snapshot=variant switch{
            "unknown"=>null,"missing-rows"=>s with{Schools=null},"count"=>s with{ExpectedSchoolCount=5},
            "scope"=>s with{Schools=[row with{Name=Name("other")},..s.Schools.Skip(1)]},"duplicate"=>s with{Schools=[row,row,..s.Schools.Skip(2)]},
            "statistical-code"=>s with{Schools=[row with{StatisticalCode=" "},..s.Schools.Skip(1)]},"revision"=>s with{RosterRevision=""},
            "old"=>s with{SnapshotTime=Now.AddMinutes(-2)},"future"=>s with{SnapshotTime=Now.AddTicks(1)},
            "mixed-time"=>s with{Schools=[row with{Snapshot=row.Snapshot with{SnapshotTime=Now.AddTicks(-1)}},..s.Schools.Skip(1)]},
            "mixed-stage"=>s with{Schools=[row with{Snapshot=row.Snapshot with{FirstStage=row.Snapshot.FirstStage! with{ETag="stage-v2"}}},..s.Schools.Skip(1)]},
            _=>s with{Schools=[row with{Snapshot=row.Snapshot with{Facts=row.Snapshot.Facts with{Signature=null}}},..s.Schools.Skip(1)]}};
        var result=await f.List(new(Parent));Assert.Equal(SchoolProgressListOutcome.DataUnavailable,result.Outcome);Assert.Empty(result.Schools);Assert.Empty(result.NextPageToken);
    }
    [Theory]
    [InlineData("actor")]
    [InlineData("scope")]
    [InlineData("filter")]
    [InlineData("order")]
    [InlineData("expired")]
    [InlineData("tamper")]
    [InlineData("roster-revision")]
    [InlineData("roster-code")]
    public async Task Cursor_is_bound_to_current_actor_query_scope_and_roster(string variant)
    {
        var f=new Fixture();var first=await f.List(new(Parent,1));var request=new SchoolProgressListRequest(Parent,1,first.NextPageToken);var actor=Actor;
        switch(variant){case "actor":actor=actor with{Subject=Guid.NewGuid()};break;case "scope":f.SetGrants("s01");break;case "filter":request=request with{Filter="state = \"COMPLETED\""};break;case "order":request=request with{OrderBy="name desc"};break;case "expired":f.Clock.Now=Now.AddMinutes(5);break;case "tamper":request=request with{PageToken=request.PageToken+"x"};break;case "roster-revision":f.Repo.Snapshot=f.Repo.Snapshot! with{RosterRevision="v2"};break;default:var rows=f.Repo.Snapshot!.Schools!.ToArray();rows[0]=rows[0] with{StatisticalCode="999"};f.Repo.Snapshot=f.Repo.Snapshot with{Schools=rows};break;}
        Assert.Equal(SchoolProgressListOutcome.InvalidRequest,(await f.Service.ListAsync(actor,request)).Outcome);
    }
    [Fact]
    public async Task Revoked_collection_capability_cannot_be_replaced_by_saved_cursor()
    {var f=new Fixture();var first=await f.List(new(Parent,1));f.Source.Grants=[];Assert.Equal(SchoolProgressListOutcome.Denied,(await f.List(new(Parent,1,first.NextPageToken))).Outcome);Assert.Equal(1,f.Repo.Calls);}
    [Theory]
    [InlineData(false,SchoolProgressListOutcome.Denied)]
    [InlineData(true,SchoolProgressListOutcome.InvalidRequest)]
    public async Task Permissions_changed_while_reading_prevent_return_of_stale_scope(bool readOnly,SchoolProgressListOutcome expected)
    {var f=new Fixture();f.Repo.AfterRead=()=>{if(readOnly)f.SetGrants("s01");else f.Source.Grants=[];};var page=await f.List(new(Parent));Assert.Equal(expected,page.Outcome);Assert.Empty(page.Schools);}
    [Fact]
    public async Task Slow_source_does_not_refresh_old_observation_time()
    {var f=new Fixture();f.Repo.AfterRead=()=>f.Clock.Now=Now.AddMinutes(2);Assert.Equal(SchoolProgressListOutcome.DataUnavailable,(await f.List(new(Parent))).Outcome);}
    [Fact]
    public async Task Missing_persistence_is_not_an_empty_success()
    {var f=new Fixture();f.Repo.Unavailable=true;Assert.Equal(SchoolProgressListOutcome.PersistenceUnavailable,(await f.List(new(Parent))).Outcome);}
    [Fact]
    public async Task Progress_changes_can_be_seen_on_next_page_without_changing_roster_cursor()
    {
        var f=new Fixture();var first=await f.List(new(Parent,1));f.Clock.Now=Now.AddSeconds(1);
        var changed=Entry("s03","020",10,9);var facts=changed.Snapshot.Facts;
        changed=changed with{Snapshot=changed.Snapshot with{ETag="v12",Facts=facts with{RequirementRevision=12,Reports=facts.Reports!.Select(x=>x with{RequirementRevision=12}).ToArray(),Signature=new(Name("s03"),12,null)}}};
        var rows=f.Repo.Snapshot!.Schools!.Select(x=>(x.Name==changed.Name?changed:x)).Select(x=>x with{Snapshot=x.Snapshot with{SnapshotTime=f.Clock.Now}}).ToArray();
        f.Repo.Snapshot=f.Repo.Snapshot with{SnapshotTime=f.Clock.Now,Schools=rows};
        var next=await f.List(new(Parent,4,first.NextPageToken));Assert.Equal(SchoolProgressListOutcome.Success,next.Outcome);
        var updated=next.Schools.Single(x=>x.Name==Name("s03"));Assert.Equal(9,updated.Progress.CompletedCount);Assert.Equal(SchoolProgressState.InProgress,updated.Progress.State);Assert.Equal("v12",updated.ETag);
    }
    [Fact]
    public async Task Cancellation_precedes_authorization_and_roster()
    {var f=new Fixture();using var token=new CancellationTokenSource();token.Cancel();await Assert.ThrowsAnyAsync<OperationCanceledException>(()=>f.Service.ListAsync(Actor,new(Parent),token.Token));Assert.Equal(0,f.Source.Calls);Assert.Equal(0,f.Repo.Calls);}
    private sealed class Fixture
    {
        public FakeAccessSource Source {get;}=new();public Repo Repo {get;}=new();public Clock Clock {get;}=new();
        private readonly AesPageTokenCodec codec=new(RandomNumberGenerator.GetBytes(32));
        public SchoolProgressListService Service=>new(new(Source),Repo,codec,new(2,4,TimeSpan.FromMinutes(5)),new(TimeSpan.FromMinutes(1)),Clock);
        public Fixture()=>SetGrants("s01","s02","s03","s04");
        public void SetGrants(params string[] names)=>Source.Grants=[new(BusinessRole.Workgroup,VerificationOperation.ListSchoolVerifications,Parent,true),..names.Select(x=>new ResourceGrant(BusinessRole.Workgroup,VerificationOperation.ReadSchoolProgress,Name(x),true))];
        public Task<SchoolProgressListPage> List(SchoolProgressListRequest request)=>Service.ListAsync(Actor,request);
    }
    private sealed class Clock : TimeProvider {public DateTimeOffset Now=SchoolProgressListTests.Now;public override DateTimeOffset GetUtcNow()=>Now;}
    private sealed class Repo : ISchoolProgressListRepository
    {
        public SchoolProgressListSnapshot? Snapshot=new(Parent,"roster-v1",4,Now,[Entry("s01","020"),Entry("s02","010",10,4),Entry("s03","020",10,10,11),Entry("s04","030",0)]);
        public int Calls;public IReadOnlyList<string> Names=[];public bool Unavailable;public Action? AfterRead;
        public Task<SchoolProgressListSnapshot?> ReadAsync(string parent,IReadOnlyList<string> names,CancellationToken token)
        {token.ThrowIfCancellationRequested();Calls++;Names=names;if(Unavailable)throw new VerificationPersistenceUnavailableException();AfterRead?.Invoke();return Task.FromResult(Snapshot);}
    }
    private sealed class SingleRepo(SchoolProgressReadSnapshot snapshot) : ISchoolProgressReadRepository
    {public Task<SchoolProgressReadSnapshot?> ReadAsync(string name,CancellationToken token)=>Task.FromResult<SchoolProgressReadSnapshot?>(snapshot);}
}
