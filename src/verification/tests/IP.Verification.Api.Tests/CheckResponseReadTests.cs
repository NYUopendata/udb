using System.Globalization;
using System.Security.Cryptography;
using System.Text.Json;
using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Application.Progress;
using IP.Verification.Contracts;
using IP.Verification.Infrastructure;

namespace IP.Verification.Api.Tests;

public sealed class CheckResponseReadTests
{
    private const string Parent = "verificationPeriods/p115/schoolVerifications/s01/reportChecks/r1";
    private const string Config = "verificationPeriods/p115/reportConfigs/c1";
    private static readonly DateTimeOffset Now = new(2026, 11, 18, 0, 0, 0, TimeSpan.Zero);
    private static readonly VerificationActor Caller = new("fixture-issuer", Guid.Parse("11111111-1111-1111-1111-111111111111"), "current-reader");
    private static readonly VerificationActor Original = new("old-issuer", Guid.Parse("22222222-2222-2222-2222-222222222222"), "disabled-original-user");
    private static string Name(long n) => Parent + "/responses/" + n.ToString(CultureInfo.InvariantCulture);
    private static CheckResponseView Row(long n) => new(Name(n), " 問題\n😀 原文 ", "data:007 ' \"版", n, Original, Now.AddDays(-100));

    [Theory]
    [InlineData(1L)][InlineData(9007199254740993L)][InlineData(long.MaxValue)]
    public void Canonical_history_names_keep_int64_identity(long revision)
    { Assert.True(CheckResponseName.TryParse(Name(revision), out var name)); Assert.Equal(new(Name(revision), Parent, revision), name); }
    [Theory]
    [InlineData(null)][InlineData("")][InlineData(Parent)][InlineData(Parent + "/responses/0")]
    [InlineData(Parent + "/responses/01")][InlineData(Parent + "/responses/+1")][InlineData(Parent + "/responses/-1")]
    [InlineData(Parent + "/responses/1 ")][InlineData(Parent + "/responses/１")][InlineData(Parent + "/responses/1/extra")]
    [InlineData(Parent + "/responses/9223372036854775808")][InlineData(Parent + "/responses/%31")]
    [InlineData("/" + Parent + "/responses/1")][InlineData("v1/" + Parent + "/responses/1")]
    [InlineData("verificationPeriods/p115/stages/second/internalChecks/r1/responses/1")]
    public void Rejects_aliases_overflow_and_other_scopes(string? name)
    { Assert.False(CheckResponseName.TryParse(name, out var value)); Assert.Null(value); }

    [Fact]
    public async Task Get_returns_original_history_without_current_account_or_assignment_dependencies()
    {
        var f = new Fixture(); var expected = Row(2); f.Repo.Rows[1] = expected;
        var result = await f.Get(2); Assert.Equal(CheckResponseReadOutcome.Success, result.Outcome); Assert.Equal(expected, result.Resource);
        Assert.Equal(2, f.Access.Calls); Assert.Equal(1, f.Repo.Calls); Assert.Equal(Caller, f.Access.LastActor);
        Assert.Equal(new CheckResponseWindow(2, null, null, false, 1), f.Repo.LastWindow);
        Assert.Equal(Parent, f.Repo.LastParent); Assert.Equal(Original, result.Resource!.Actor);
    }
    [Theory]
    [InlineData(BusinessRole.School)][InlineData(BusinessRole.DataProvider)][InlineData(BusinessRole.Workgroup)][InlineData(BusinessRole.SystemAdministrator)]
    public async Task Each_role_requires_its_explicit_history_capability(BusinessRole role)
    {
        var f = new Fixture(); f.Access.Grants = [f.Access.Grants[0] with { Role = role }]; if (role != BusinessRole.School) f.Access.Schools = [];
        Assert.Equal(CheckResponseReadOutcome.Success, (await f.Get()).Outcome); Assert.Equal(CheckResponseReadOutcome.Success, (await f.List()).Outcome);
    }
    [Theory]
    [InlineData("none")][InlineData("current-read")][InlineData("respond")][InlineData("school-progress")]
    [InlineData("wrong-check")][InlineData("wrong-school")][InlineData("wrong-period")][InlineData("wildcard")]
    [InlineData("response-grant")][InlineData("inactive-grant")][InlineData("inactive-reader")][InlineData("ambiguous-school")][InlineData("wrong-actor")]
    public async Task No_inferred_or_cross_scope_history_authority_and_denial_precedes_existence(string fault)
    {
        var f = new Fixture(); var grant = f.Access.Grants[0];
        f.Access.Grants = fault switch
        {
            "none" => [], "current-read" => [grant with { Operation = VerificationOperation.ReadReportCheck }],
            "respond" => [grant with { Operation = VerificationOperation.RespondReportCheck }],
            "school-progress" => [grant with { Operation = VerificationOperation.ReadSchoolProgress, ResourceName = Parent[..Parent.IndexOf("/reportChecks", StringComparison.Ordinal)] }],
            "wrong-check" => [grant with { ResourceName = Parent.Replace("r1", "r2") }],
            "wrong-school" => [grant with { ResourceName = Parent.Replace("s01", "s02") }],
            "wrong-period" => [grant with { ResourceName = Parent.Replace("p115", "p114") }],
            "wildcard" => [grant with { ResourceName = Parent[..^2] + "*" }],
            "response-grant" => [grant with { ResourceName = Name(1) }],
            "inactive-grant" => [grant with { Active = false }], _ => f.Access.Grants
        };
        if (fault == "inactive-reader") f.Access.Active = false;
        if (fault == "ambiguous-school") f.Access.Schools = ["s01", "s02"];
        if (fault == "wrong-actor") f.Access.ActorMutation = a => a with { Subject = Original.Subject };
        f.Repo.Absent = true;
        Assert.Equal(CheckResponseReadOutcome.Denied, (await f.Get()).Outcome);
        Assert.Equal(CheckResponseReadOutcome.Denied, (await f.Service.ListAsync(Caller, new(Parent, -1, "bad", "bad", "bad"))).Outcome);
        Assert.Equal(0, f.Repo.Calls);
    }
    [Theory]
    [InlineData(false,false)][InlineData(false,true)][InlineData(true,false)][InlineData(true,true)]
    public async Task Revocation_during_get_or_list_hides_rows_and_known_absence(bool list, bool absent)
    {
        var f = new Fixture(); f.Repo.Absent = absent; f.Repo.OnRead = () => f.Access.Grants = [];
        Assert.Equal(CheckResponseReadOutcome.Denied, list ? (await f.List()).Outcome : (await f.Get()).Outcome);
        Assert.Equal(2, f.Access.Calls);
    }
    [Theory]
    [InlineData(false)][InlineData(true)]
    public async Task Access_outage_after_read_never_discloses_history(bool list)
    {
        var f = new Fixture(); f.Repo.OnRead = () => f.Access.Unavailable = true;
        Assert.Equal(CheckResponseReadOutcome.AccessUnavailable, list ? (await f.List()).Outcome : (await f.Get()).Outcome);
    }
    [Theory]
    [InlineData(false)][InlineData(true)]
    public async Task Known_parent_absence_is_not_an_empty_history(bool list)
    { var f = new Fixture(); f.Repo.Absent = true; Assert.Equal(CheckResponseReadOutcome.NotFound, list ? (await f.List()).Outcome : (await f.Get()).Outcome); }
    [Fact]
    public async Task Never_responded_parent_is_known_empty_and_future_revision_is_not_found()
    {
        var f = new Fixture(); f.Repo.Rows = []; f.Repo.LastRevision = 0;
        var page = await f.List(); Assert.Equal(CheckResponseReadOutcome.Success, page.Outcome); Assert.Empty(page.Responses); Assert.Empty(page.NextPageToken);
        Assert.Equal(CheckResponseReadOutcome.NotFound, (await f.Get()).Outcome);
        f.Repo.Rows = [Row(1)]; f.Repo.LastRevision = 1; Assert.Equal(CheckResponseReadOutcome.NotFound, (await f.Get(2)).Outcome);
    }
    [Theory]
    [InlineData("")][InlineData("responseRevision")][InlineData("responseRevision desc")]
    public async Task Bounded_pages_preserve_numeric_order_allow_size_changes_and_ignore_new_appends(string order)
    {
        var f = new Fixture(); f.Repo.LastRevision = 12; f.Repo.Rows = Enumerable.Range(1,12).Select(x=>Row(x)).ToList();
        var first = await f.List(size:2, order:order); Assert.Equal(CheckResponseReadOutcome.Success, first.Outcome);
        Assert.Equal(2, f.Repo.LastWindow!.Limit); Assert.Equal(order != "responseRevision" ? new long[]{12,11} : [1,2], first.Responses.Select(x=>x.ResponseRevision));
        Assert.NotEmpty(first.NextPageToken); Assert.DoesNotContain(Parent, first.NextPageToken);
        f.Repo.Rows.Add(Row(13)); f.Repo.LastRevision = 13;
        var all = first.Responses.ToList(); var token = first.NextPageToken; var calls = 0;
        while (token.Length > 0)
        {
            var page = await f.List(size:3, token:token, order:order); Assert.Equal(CheckResponseReadOutcome.Success, page.Outcome);
            Assert.Equal(12, f.Repo.LastWindow!.UpperRevision); Assert.True(page.Responses.Count<=3); all.AddRange(page.Responses); token = page.NextPageToken;
            Assert.True(++calls < 10);
        }
        Assert.Equal(order == "responseRevision" ? Enumerable.Range(1,12).Select(x=>(long)x) : Enumerable.Range(1,12).Reverse().Select(x=>(long)x), all.Select(x=>x.ResponseRevision));
        Assert.Equal(Caller, f.Access.LastActor);
    }
    [Theory]
    [InlineData(0,2)][InlineData(100,3)][InlineData(1,1)]
    public async Task Page_size_uses_explicit_policy_and_caps_without_reading_all_history(int size,int expected)
    { var f = new Fixture(); var page = await f.List(size:size); Assert.Equal(CheckResponseReadOutcome.Success,page.Outcome); Assert.Equal(expected,f.Repo.LastWindow!.Limit); Assert.Equal(expected,page.Responses.Count); }
    [Theory]
    [InlineData("size")][InlineData("filter")][InlineData("order")][InlineData("null-token")][InlineData("null-filter")][InlineData("null-order")][InlineData("tampered")]
    public async Task Unsupported_queries_and_invalid_tokens_stop_before_storage(string fault)
    {
        var f = new Fixture(); var req = new CheckResponseListRequest(Parent);
        req = fault switch { "size"=>req with{PageSize=-1},"filter"=>req with{Filter="state=\"COMPLETED\""},"order"=>req with{OrderBy="name"},"null-token"=>req with{PageToken=null!},"null-filter"=>req with{Filter=null!},"null-order"=>req with{OrderBy=null!},_=>req with{PageToken="tampered"} };
        Assert.Equal(CheckResponseReadOutcome.InvalidRequest,(await f.Service.ListAsync(Caller,req)).Outcome); Assert.Equal(0,f.Repo.Calls);
    }
    [Theory]
    [InlineData("actor")][InlineData("issuer")][InlineData("legacy-key")][InlineData("parent")][InlineData("order")][InlineData("expired")][InlineData("malformed")][InlineData("version")][InlineData("purpose")][InlineData("after")][InlineData("upper")]
    public async Task Token_cannot_change_binding_or_continue_after_expiry(string change)
    {
        var f = new Fixture(); var token = (await f.List(size:1)).NextPageToken; Assert.NotEmpty(token); var calls = f.Repo.Calls;
        var actor = change switch { "actor"=>Caller with{Subject=Original.Subject},"issuer"=>Caller with{Issuer="other"},"legacy-key"=>Caller with{LegacyUserKey="other"},_=>Caller };
        var parent = change=="parent" ? Parent.Replace("r1","r2") : Parent;
        if (change=="parent") f.Access.Grants = [f.Access.Grants[0] with{ResourceName=parent}];
        if (change=="expired") f.Clock.Value=Now.AddMinutes(5);
        if (change is "malformed" or "version" or "purpose" or "after" or "upper")
        {
            Assert.True(f.Codec.TryUnprotect(token,out var text)); var json=System.Text.Json.Nodes.JsonNode.Parse(text!)!;
            if(change=="version")json["Version"]=2; if(change=="purpose")json["Context"]="other-purpose";
            if(change=="after")json["After"]=0; if(change=="upper")json["Upper"]=0;
            token=f.Codec.Protect(change=="malformed"?"{broken":json.ToJsonString());
        }
        var result=await f.Service.ListAsync(actor,new(parent,1,token,OrderBy:change=="order"?"responseRevision":""));
        Assert.Equal(CheckResponseReadOutcome.InvalidRequest,result.Outcome);Assert.Equal(calls,f.Repo.Calls);
    }
    [Fact]
    public async Task Token_reuse_needs_current_grant_and_expiry_is_not_extended_by_next_page()
    {
        var f=new Fixture();var first=await f.List(size:1);f.Clock.Value=Now.AddMinutes(4);var second=await f.List(size:1,token:first.NextPageToken);Assert.Equal(CheckResponseReadOutcome.Success,second.Outcome);
        f.Clock.Value=Now.AddMinutes(5);Assert.Equal(CheckResponseReadOutcome.InvalidRequest,(await f.List(token:second.NextPageToken)).Outcome);
        f.Access.Grants=[];Assert.Equal(CheckResponseReadOutcome.Denied,(await f.List(token:first.NextPageToken)).Outcome);
    }
    [Theory]
    [InlineData("parent")][InlineData("config")][InlineData("second")][InlineData("negative-sequence")][InlineData("null-rows")]
    [InlineData("missing-row")][InlineData("extra-row")][InlineData("cross-row")][InlineData("wrong-revision")][InlineData("duplicate")]
    [InlineData("null-row")][InlineData("null-comment")][InlineData("invalid-text")][InlineData("empty-data")][InlineData("missing-actor")]
    [InlineData("empty-issuer")][InlineData("empty-subject")][InlineData("empty-key")][InlineData("future-time")][InlineData("zero-time")]
    [InlineData("stale-snapshot")][InlineData("future-snapshot")]
    public async Task Invalid_snapshot_does_not_become_partial_history_or_false_absence(string fault)
    {
        var f=new Fixture(); f.Repo.Mutate=s=>fault switch
        {
            "parent"=>s with{Parent=Parent.Replace("s01","s02")},"config"=>s with{ReportConfig=Config.Replace("p115","p114")},"second"=>s with{Section="second"},"negative-sequence"=>s with{LastRevision=-1},"null-rows"=>s with{Responses=null},
            "missing-row"=>s with{Responses=[]},"extra-row"=>s with{Responses=[..s.Responses!,Row(1)]},"duplicate"=>s with{Responses=s.Responses!.Select(_=>s.Responses![0]).ToArray()},
            "stale-snapshot"=>s with{SnapshotTime=Now.AddSeconds(-61)},"future-snapshot"=>s with{SnapshotTime=Now.AddTicks(1)},
            _=>s with{Responses=s.Responses!.Select(r=>fault switch
            {
                "cross-row"=>r with{Name=r.Name.Replace("s01","s02")},"wrong-revision"=>r with{ResponseRevision=99},"null-row"=>null!,"null-comment"=>r with{Comment=null!},"invalid-text"=>r with{Comment="\ud800"},"empty-data"=>r with{DataRevision=" "},"missing-actor"=>r with{Actor=null!},"empty-issuer"=>r with{Actor=Original with{Issuer=" "}},"empty-subject"=>r with{Actor=Original with{Subject=Guid.Empty}},"empty-key"=>r with{Actor=Original with{LegacyUserKey=" "}},"future-time"=>r with{CreateTime=Now.AddTicks(1)},_=>r with{CreateTime=default}
            }).ToArray()}
        };
        Assert.Equal(CheckResponseReadOutcome.DataUnavailable,(await f.List()).Outcome);
        if(fault!="duplicate")Assert.Equal(CheckResponseReadOutcome.DataUnavailable,(await f.Get()).Outcome);
    }
    [Fact]
    public async Task Sequence_rollback_while_paging_is_not_successful_end_of_history()
    {
        var f=new Fixture();var token=(await f.List(size:1)).NextPageToken;f.Repo.LastRevision=1;
        Assert.Equal(CheckResponseReadOutcome.DataUnavailable,(await f.List(token:token)).Outcome);
    }
    [Fact]
    public async Task Get_int64_max_and_historical_text_are_not_limited_by_new_command_input_policy()
    {
        var f=new Fixture();var row=Row(long.MaxValue) with{Comment=new string('字',250)};f.Repo.Rows=[row];f.Repo.LastRevision=long.MaxValue;
        Assert.Equal(row,(await f.Get(long.MaxValue)).Resource);Assert.Equal(CheckResponseReadOutcome.DataUnavailable,(await f.List(size:2)).Outcome);
    }
    [Theory]
    [InlineData("access")][InlineData("storage")][InlineData("after-access")]
    public async Task Known_dependency_faults_remain_distinct(string fault)
    {
        var f=new Fixture();f.Access.Unavailable=fault=="access";f.Repo.Unavailable=fault=="storage";if(fault=="after-access")f.Repo.OnRead=()=>f.Access.Unavailable=true;
        var expected=fault=="storage"?CheckResponseReadOutcome.PersistenceUnavailable:CheckResponseReadOutcome.AccessUnavailable;
        Assert.Equal(expected,(await f.Get()).Outcome);Assert.Equal(expected,(await f.List()).Outcome);
    }
    [Theory]
    [InlineData(false)][InlineData(true)]
    public async Task Unexpected_storage_failure_is_not_swallowed(bool list)
    {var f=new Fixture();f.Repo.Crash=true;await Assert.ThrowsAsync<InvalidOperationException>(async()=>{if(list)await f.List();else await f.Get();});}
    [Theory]
    [InlineData(false,"before")][InlineData(true,"before")][InlineData(false,"after-read")][InlineData(true,"after-read")][InlineData(false,"storage-fault")][InlineData(true,"storage-fault")]
    public async Task Cancellation_wins_over_success_or_storage_outage(bool list,string point)
    {
        var f=new Fixture();using var c=new CancellationTokenSource();if(point=="before")c.Cancel();else f.Repo.OnRead=c.Cancel;f.Repo.Unavailable=point=="storage-fault";
        await Assert.ThrowsAnyAsync<OperationCanceledException>(async()=>{if(list)await f.Service.ListAsync(Caller,new(Parent),c.Token);else await f.Service.GetAsync(Caller,Name(1),c.Token);});
    }
    [Fact]
    public async Task Invalid_resource_shapes_never_reach_authorization_or_storage()
    {
        var f=new Fixture();Assert.Equal(CheckResponseReadOutcome.InvalidRequest,(await f.Service.GetAsync(Caller,Parent)).Outcome);
        Assert.Equal(CheckResponseReadOutcome.InvalidRequest,(await f.Service.ListAsync(Caller,new(Name(1)))).Outcome);
        Assert.Equal(CheckResponseReadOutcome.InvalidRequest,(await f.Service.ListAsync(Caller,null!)).Outcome);Assert.Equal(0,f.Access.Calls);Assert.Equal(0,f.Repo.Calls);
    }
    private sealed class Fixture
    {
        public FakeAccessSource Access=new(){Grants=[new(BusinessRole.School,VerificationOperation.ReadCheckResponseHistory,Parent,true)]};
        public Clock Clock=new();public Repo Repo; public AesPageTokenCodec Codec=new(RandomNumberGenerator.GetBytes(32));public CheckResponseReadService Service;
        public Fixture(){Repo=new(Clock);Service=new(new(Access),Repo,Codec,new(2,3,TimeSpan.FromMinutes(5)),new(TimeSpan.FromSeconds(60)),Clock);}
        public Task<CheckResponseReadResult> Get(long revision=1)=>Service.GetAsync(Caller,Name(revision));
        public Task<CheckResponseListPage> List(int size=0,string token="",string order="")=>Service.ListAsync(Caller,new(Parent,size,token,OrderBy:order));
    }
    private sealed class Clock:TimeProvider{public DateTimeOffset Value=Now;public override DateTimeOffset GetUtcNow()=>Value;}
    private sealed class Repo(Clock clock):ICheckResponseReadRepository
    {
        public List<CheckResponseView> Rows=[Row(1),Row(2),Row(3),Row(4)];public long LastRevision=4;
        public bool Absent,Unavailable,Crash;public int Calls;public Action? OnRead;public Func<CheckResponseReadSnapshot,CheckResponseReadSnapshot>? Mutate;public CheckResponseWindow? LastWindow;public string? LastParent;
        public Task<CheckResponseReadSnapshot?> ReadAsync(string parent,CheckResponseWindow window,CancellationToken token)
        {
            token.ThrowIfCancellationRequested();Calls++;LastParent=parent;LastWindow=window;OnRead?.Invoke();
            if(Unavailable)throw new VerificationPersistenceUnavailableException();if(Crash)throw new InvalidOperationException("fixture");if(Absent)return Task.FromResult<CheckResponseReadSnapshot?>(null);
            var rows=Rows.Where(x=>window.ExactRevision is {} exact?x.ResponseRevision==exact:x.ResponseRevision<=(window.UpperRevision??LastRevision)&&(window.AfterRevision is null||(window.Descending?x.ResponseRevision<window.AfterRevision:x.ResponseRevision>window.AfterRevision)));
            rows=window.Descending?rows.OrderByDescending(x=>x.ResponseRevision):rows.OrderBy(x=>x.ResponseRevision);
            var s=new CheckResponseReadSnapshot(parent,Config,"first",LastRevision,clock.Value,rows.Take(window.Limit).ToArray());
            return Task.FromResult<CheckResponseReadSnapshot?>(Mutate?.Invoke(s)??s);
        }
    }
}
