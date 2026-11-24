using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;

namespace IP.Verification.Api.Tests;

public sealed class VerificationSummaryReadTests
{
    private const string School="verificationPeriods/p115/schoolVerifications/s01",Name=School+"/summary";
    private static readonly DateTimeOffset Now=DateTimeOffset.Parse("2026-11-18T06:00:00Z");
    private static readonly VerificationActor Actor=new("fixture-issuer",Guid.NewGuid(),"school-user");
    [Fact]
    public async Task Complete_school_summary_contains_all_current_versions_and_exact_comments_without_actor_disclosure()
    {
        var f=new Fixture();var result=await f.Get();Assert.Equal(VerificationSummaryOutcome.Success,result.Outcome);var view=result.Resource!;Assert.Equal(Name,view.Name);Assert.Equal(10,view.Entries.Count);Assert.Equal(17,view.SignatureRequirementRevision);Assert.Equal(Now,view.GeneratedTime);Assert.Equal("s01",view.School);Assert.Equal("p115",view.Period);
        Assert.Equal(f.Repo.Snapshot!.Checks!.Select(x=>x.Read.Check.Name).Order(StringComparer.Ordinal),view.Entries.Select(x=>x.ReportCheck));Assert.All(view.Entries,x=>{Assert.Equal("資料:007 ' \"",x.DataRevision);Assert.Equal(3,x.ResponseRevision);Assert.Equal(" 原始意見\r\n𠮷 ",x.Comment);});Assert.Equal(School,f.Repo.LastName);
    }
    [Fact]
    public async Task Nine_of_ten_complete_cannot_use_three_visible_completed_checks_as_school_denominator()
    {
        var f=new Fixture();f.Access.Grants=[..f.Access.Grants,
            new(BusinessRole.School,VerificationOperation.ReadReportCheck,School+"/reportChecks/c1",true),
            new(BusinessRole.School,VerificationOperation.ReadReportCheck,School+"/reportChecks/c2",true),
            new(BusinessRole.School,VerificationOperation.ReadReportCheck,School+"/reportChecks/c3",true)];
        f.Pending(9);var result=await f.Get();
        Assert.Equal(VerificationSummaryOutcome.ChecksIncomplete,result.Outcome);Assert.Null(result.Resource);
    }
    [Theory]
    [InlineData("withdraw")][InlineData("data-change")]
    public async Task Withdrawn_or_changed_data_is_incomplete_even_with_old_history(string change)
    {
        var f=new Fixture();var old=Success(await f.Get()).ETag;if(change=="withdraw")f.Pending(0);else f.Row(0,x=>x with{Read=x.Read with{Check=x.Read.Check with{DataRevision="new"}}});
        Assert.Equal(VerificationSummaryOutcome.ChecksIncomplete,(await f.Service.ReadForDownloadAsync(Actor,Name,old)).Outcome);
    }
    [Fact]
    public async Task Known_zero_applicable_reports_requires_no_signature()
    {var f=new Fixture();f.Repo.Snapshot=f.Repo.Snapshot! with{ExpectedCount=0,Checks=[]};Assert.Equal(VerificationSummaryOutcome.SignatureNotApplicable,(await f.Get()).Outcome);}
    [Theory]
    [InlineData("requirement")][InlineData("membership")][InlineData("source")][InlineData("response")][InlineData("comment")][InlineData("data")][InlineData("period-policy")]
    public async Task Changed_semantic_snapshot_rejects_old_version_and_issues_new_version(string change)
    {
        var f=new Fixture();var original=await f.Get();var old=original.Resource?.ETag??"";var s=f.Repo.Snapshot!;
        if(change=="requirement")f.Repo.Snapshot=s with{RequirementRevision=18,Checks=s.Checks!.Select(x=>x with{Read=x.Read with{Check=x.Read.Check with{RequirementRevision=18}}}).ToArray()};
        if(change=="membership")f.Repo.Snapshot=s with{ApplicabilityRevision=4,Checks=s.Checks!.Select(x=>x with{Read=x.Read with{Applicability=x.Read.Applicability! with{Revision=4}}}).ToArray()};
        if(change=="source")f.Repo.Snapshot=s with{SourceRevision="new-source",Checks=s.Checks!.Select(x=>x with{Read=x.Read with{Applicability=x.Read.Applicability! with{SourceRevision="new-source"}}}).ToArray()};
        if(change=="response")f.Row(0,x=>x with{Read=x.Read with{Check=x.Read.Check with{ResponseRevision=4,CurrentResponseRevision=4},CurrentResponse=x.Read.CurrentResponse! with{ResponseRevision=4}},Response=x.Response! with{Name=x.Read.Check.Name+"/responses/4",ResponseRevision=4}});
        if(change=="comment")f.Row(0,x=>x with{Response=x.Response! with{Comment="修正後意見"}});
        if(change=="data")f.Row(0,x=>x with{Read=x.Read with{Check=x.Read.Check with{DataRevision="new"},CurrentResponse=x.Read.CurrentResponse! with{DataRevision="new"}},Response=x.Response! with{DataRevision="new"}});
        if(change=="period-policy"){var stage=s.FirstStage! with{ETag="next-stage",CloseTime=Now.AddDays(2)};f.Repo.Snapshot=s with{FirstStage=stage,Checks=s.Checks!.Select(x=>x with{Read=x.Read with{FirstStage=stage}}).ToArray()};}
        var download=await f.Service.ReadForDownloadAsync(Actor,Name,old);var updated=await f.Get();
        Assert.Equal(VerificationSummaryOutcome.Success,original.Outcome);Assert.NotEmpty(old);
        Assert.Equal(VerificationSummaryOutcome.SummaryOutdated,download.Outcome);
        Assert.Equal(VerificationSummaryOutcome.Success,updated.Outcome);Assert.NotNull(updated.Resource);Assert.NotEqual(old,updated.Resource.ETag);
    }
    [Fact]
    public async Task Same_content_keeps_etag_across_observation_time_input_order_and_other_reader()
    {
        var f=new Fixture();var original=await f.Get();var a=original.Resource!;var s=f.Repo.Snapshot!;f.Clock.Value=Now.AddTicks(10);f.Repo.Snapshot=s with{SnapshotTime=Now.AddTicks(10),Checks=s.Checks!.Reverse().Select(x=>x with{Read=x.Read with{SnapshotTime=Now.AddTicks(10),Check=x.Read.Check with{ETag="different-row-version"}}}).ToArray()};
        var changed=await f.Service.GetAsync(Actor with{LegacyUserKey="other-school-user"},Name);var b=changed.Resource!;
        var download=await f.Service.ReadForDownloadAsync(Actor,Name,a.ETag);
        Assert.Equal(VerificationSummaryOutcome.Success,original.Outcome);Assert.NotNull(original.Resource);
        Assert.Equal(VerificationSummaryOutcome.Success,changed.Outcome);Assert.NotNull(changed.Resource);
        Assert.Equal(a.ETag,b.ETag);Assert.NotEqual(a.GeneratedTime,b.GeneratedTime);Assert.Equal(a.Entries,b.Entries);
        Assert.Equal(VerificationSummaryOutcome.Success,download.Outcome);
    }
    [Theory]
    [InlineData("none")][InlineData("progress-only")][InlineData("individual-read")][InlineData("other-school")][InlineData("other-period")][InlineData("ambiguous")][InlineData("inactive")]
    public async Task Exact_summary_capability_precedes_read_and_does_not_infer_personal_scope(string change)
    {
        var f=new Fixture();var g=f.Access.Grants[0];f.Access.Grants=change switch{"none"=>[],"progress-only"=>[g with{Operation=VerificationOperation.ReadSchoolProgress}],"individual-read"=>[g with{Operation=VerificationOperation.ReadReportCheck,ResourceName=School+"/reportChecks/c1"}],"other-school"=>[g with{ResourceName=School.Replace("s01","s02")}],"other-period"=>[g with{ResourceName=School.Replace("p115","p114")}],_=>[g]};if(change=="ambiguous")f.Access.Schools=["s01","s02"];if(change=="inactive")f.Access.Active=false;
        Assert.Equal(VerificationSummaryOutcome.Denied,(await f.Get()).Outcome);Assert.Equal(0,f.Repo.Calls);
    }
    [Theory]
    [InlineData(BusinessRole.DataProvider)][InlineData(BusinessRole.Workgroup)][InlineData(BusinessRole.SystemAdministrator)]
    public async Task Existing_school_only_summary_rule_is_not_broadened(BusinessRole role)
    {var f=new Fixture();f.Access.Grants=[f.Access.Grants[0] with{Role=role}];Assert.Equal(VerificationSummaryOutcome.Denied,(await f.Get()).Outcome);Assert.Equal(0,f.Repo.Calls);}
    [Theory]
    [InlineData(false,false)][InlineData(false,true)][InlineData(true,false)][InlineData(true,true)]
    public async Task Revocation_during_read_hides_snapshot_and_absence(bool absent,bool unavailable)
    {var f=new Fixture();if(absent)f.Repo.Snapshot=null;f.Repo.After=()=>{f.Access.Grants=[];f.Access.Unavailable=unavailable;};Assert.Equal(unavailable?VerificationSummaryOutcome.AccessUnavailable:VerificationSummaryOutcome.Denied,(await f.Get()).Outcome);}
    [Theory]
    [InlineData("")][InlineData(School)][InlineData(Name+"/extra")][InlineData("verificationPeriods/p115/stages/second/summary")]
    public async Task Only_canonical_school_summary_name_is_accepted(string name)
    {var f=new Fixture();Assert.Equal(VerificationSummaryOutcome.InvalidRequest,(await f.Service.GetAsync(Actor,name)).Outcome);Assert.Equal(0,f.Repo.Calls);Assert.Equal(0,f.Access.Calls);}
    [Theory]
    [InlineData("")][InlineData(" ")][InlineData(null)]
    public async Task Download_validation_requires_nonblank_etag(string? etag)
    {var f=new Fixture();Assert.Equal(VerificationSummaryOutcome.InvalidRequest,(await f.Service.ReadForDownloadAsync(Actor,Name,etag!)).Outcome);Assert.Equal(0,f.Repo.Calls);}
    [Theory]
    [InlineData("missing-rows")][InlineData("partial")][InlineData("duplicate")][InlineData("cross-school")][InlineData("root-school")][InlineData("unknown-count")][InlineData("requirement")][InlineData("membership")][InlineData("source")][InlineData("time")][InlineData("missing-history")][InlineData("wrong-history")][InlineData("history-data")][InlineData("history-time")][InlineData("null-comment")][InlineData("bad-unicode")][InlineData("second")][InlineData("duplicate-report")][InlineData("removed")]
    public async Task Inconsistent_or_incomplete_evidence_is_not_a_downloadable_or_empty_summary(string fault)
    {
        var f=new Fixture();var s=f.Repo.Snapshot!;
        if(fault=="missing-rows")f.Repo.Snapshot=s with{Checks=null};if(fault=="partial")f.Repo.Snapshot=s with{Checks=s.Checks!.Take(3).ToArray()};if(fault=="duplicate")f.Row(1,_=>s.Checks![0]);if(fault=="root-school")f.Repo.Snapshot=s with{SchoolName=School.Replace("s01","s02")};if(fault=="unknown-count")f.Repo.Snapshot=s with{ExpectedCount=-1};
        if(fault=="cross-school")f.Row(0,x=>x with{Read=x.Read with{Check=x.Read.Check with{Name=x.Read.Check.Name.Replace("s01","s02")}}});
        if(fault=="requirement")f.Repo.Snapshot=s with{RequirementRevision=18};if(fault=="membership")f.Repo.Snapshot=s with{ApplicabilityRevision=4};if(fault=="source")f.Repo.Snapshot=s with{SourceRevision="changed"};if(fault=="time")f.Row(0,x=>x with{Read=x.Read with{SnapshotTime=Now.AddTicks(-1)}});
        if(fault=="missing-history")f.Row(0,x=>x with{Response=null});if(fault=="wrong-history")f.Row(0,x=>x with{Response=x.Response! with{Name=x.Read.Check.Name+"/responses/2"}});if(fault=="history-data")f.Row(0,x=>x with{Response=x.Response! with{DataRevision="other"}});if(fault=="history-time")f.Row(0,x=>x with{Response=x.Response! with{CreateTime=Now}});if(fault=="null-comment")f.Row(0,x=>x with{Response=x.Response! with{Comment=null!}});if(fault=="bad-unicode")f.Row(0,x=>x with{Response=x.Response! with{Comment="\ud800"}});
        if(fault=="second")f.Repo.Snapshot=s with{FirstStage=s.FirstStage! with{Name="verificationPeriods/p115/stages/second"}};
        if(fault=="duplicate-report")f.Row(1,x=>x with{Read=x.Read with{Check=x.Read.Check with{ReportId="r1"},Config=x.Read.Config! with{ReportId="r1"}}});
        if(fault=="removed")f.Row(0,x=>x with{Read=x.Read with{Applicability=x.Read.Applicability! with{ContainsCheck=false}}});
        var result=await f.Get();Assert.Equal(VerificationSummaryOutcome.DataUnavailable,result.Outcome);Assert.Null(result.Resource);
    }
    [Theory]
    [InlineData(-101)][InlineData(1)]
    public async Task Stale_or_future_snapshot_rejected_after_read(int ticks)
    {var f=new Fixture();f.Clock.Value=Now.AddTicks(-ticks);Assert.Equal(VerificationSummaryOutcome.DataUnavailable,(await f.Get()).Outcome);}
    [Fact]
    public async Task Exact_freshness_boundary_is_accepted()
    {var f=new Fixture();f.Clock.Value=Now.AddTicks(100);Assert.Equal(VerificationSummaryOutcome.Success,(await f.Get()).Outcome);}
    [Fact]
    public async Task Snapshot_expiring_during_read_is_rejected()
    {var f=new Fixture();f.Clock.Value=Now.AddTicks(100);f.Repo.After=()=>f.Clock.Value=Now.AddTicks(101);Assert.Equal(VerificationSummaryOutcome.DataUnavailable,(await f.Get()).Outcome);}
    [Theory]
    [InlineData("access",VerificationSummaryOutcome.AccessUnavailable)][InlineData("storage",VerificationSummaryOutcome.PersistenceUnavailable)][InlineData("absent",VerificationSummaryOutcome.NotFound)]
    public async Task Missing_dependency_and_known_absence_are_distinct(string fault,VerificationSummaryOutcome outcome)
    {var f=new Fixture();f.Access.Unavailable=fault=="access";f.Repo.Unavailable=fault=="storage";if(fault=="absent")f.Repo.Snapshot=null;Assert.Equal(outcome,(await f.Get()).Outcome);}
    [Theory]
    [InlineData("before")][InlineData("after")][InlineData("fault")]
    public async Task Cancellation_does_not_become_success_or_dependency_failure(string point)
    {var f=new Fixture();using var stop=new CancellationTokenSource();if(point=="before")stop.Cancel();else f.Repo.After=stop.Cancel;f.Repo.Unavailable=point=="fault";await Assert.ThrowsAnyAsync<OperationCanceledException>(()=>f.Service.GetAsync(Actor,Name,stop.Token));}
    [Fact]
    public async Task Unexpected_repository_fault_propagates()
    {var f=new Fixture();f.Repo.Crash=true;await Assert.ThrowsAsync<InvalidOperationException>(()=>f.Get());}
    private static VerificationSummaryView Success(VerificationSummaryResult result)
    {Assert.Equal(VerificationSummaryOutcome.Success,result.Outcome);Assert.NotNull(result.Resource);return result.Resource;}
    private sealed class Fixture
    {
        public FakeAccessSource Access=new(){Grants=[new(BusinessRole.School,VerificationOperation.DownloadSignatureSummary,School,true)]};public Repo Repo=new();public Clock Clock=new();public VerificationSummaryReadService Service;
        public Fixture()=>Service=new(new(Access),Repo,new(TimeSpan.FromTicks(100)),Clock);
        public Task<VerificationSummaryResult> Get()=>Service.GetAsync(Actor,Name);
        public void Row(int i,Func<SummaryCheckSnapshot,SummaryCheckSnapshot> change){var rows=Repo.Snapshot!.Checks!.ToArray();rows[i]=change(rows[i]);Repo.Snapshot=Repo.Snapshot with{Checks=rows};}
        public void Pending(int i)=>Row(i,x=>x with{Read=x.Read with{Check=x.Read.Check with{State="PENDING",CurrentResponseRevision=null},CurrentResponse=null},Response=null});
    }
    private sealed class Clock:TimeProvider{public DateTimeOffset Value=Now;public override DateTimeOffset GetUtcNow()=>Value;}
    private sealed class Repo:IVerificationSummaryReadRepository
    {
        public VerificationSummaryReadSnapshot? Snapshot=Create();public int Calls;public string? LastName;public Action? After;public bool Unavailable,Crash;
        public Task<VerificationSummaryReadSnapshot?> ReadAsync(string name,CancellationToken ct){ct.ThrowIfCancellationRequested();Calls++;LastName=name;After?.Invoke();if(Unavailable)throw new VerificationPersistenceUnavailableException();if(Crash)throw new InvalidOperationException("fixture");return Task.FromResult(Snapshot);}
        private static VerificationSummaryReadSnapshot Create()
        {
            var stage=new StageSnapshot("verificationPeriods/p115/stages/first",Now.AddDays(-1),Now.AddDays(1),"stage-v1",null);
            var rows=Enumerable.Range(1,10).Select(i=>
            {
                var name=School+"/reportChecks/c"+i;var read=new ReportCheckReadSnapshot(new(name,"r"+i,"資料:007 ' \"",3,3,"COMPLETED","row-v1",17),stage,new("verificationPeriods/p115/reportConfigs/r"+i,"r"+i,"first","OPEN","config-v1",null),new(School,3,10,10,true,"source-v1",Now.AddDays(-1)),new(name,3,"資料:007 ' \"",Now.AddMinutes(-1)),Now);
                return new SummaryCheckSnapshot(read,new(name+"/responses/3"," 原始意見\r\n𠮷 ","資料:007 ' \"",3,Actor,Now.AddMinutes(-1)));
            }).ToArray();return new(School,17,3,"source-v1",Now.AddDays(-1),10,stage,Now,rows);
        }
    }
}
