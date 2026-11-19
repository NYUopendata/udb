using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;

namespace IP.Verification.Api.Tests;

public sealed class ReportConfigUpdateTests
{
    private const string Name="verificationPeriods/p115/reportConfigs/c1";
    private const string ETag="\"AAAAAAAAAAE=\"";
    private static readonly VerificationActor Actor=new("https://identity.example.invalid",Guid.Parse("11111111-1111-1111-1111-111111111111"),"user1");
    private static UpdateReportConfig Request()=>new(Name,ETag,9,UpdateMask:["displayOrder"]);
    [Theory]
    [InlineData(BusinessRole.DataProvider)][InlineData(BusinessRole.Workgroup)][InlineData(BusinessRole.SystemAdministrator)]
    public async Task Exact_non_school_capability_supplies_verified_actor_to_atomic_write(BusinessRole role)
    {
        var f=new Fixture();f.Access.Grants=[new(role,VerificationOperation.UpdateReportConfig,Name,true)];
        var result=await f.Service.UpdateAsync(Actor,Request());Assert.Equal(ConfigUpdateOutcome.Success,result.Outcome);
        Assert.Equal(1,f.Repo.Calls);Assert.Equal(Actor,f.Repo.Actor);Assert.Equal(new(Name,ETag,9,null,null),f.Repo.Write);
    }
    [Theory]
    [InlineData("none")][InlineData("school")][InlineData("read")][InlineData("create")][InlineData("close")][InlineData("other-period")][InlineData("other-config")][InlineData("inactive")][InlineData("account")][InlineData("undefined-role")]
    public async Task Missing_update_capability_never_looks_up_or_changes_config_even_with_invalid_payload(string variant)
    {
        var f=new Fixture();var g=f.Access.Grants[0];f.Access.Grants=variant switch {
            "none"=>[],"school"=>[g with{Role=BusinessRole.School}],"read"=>[g with{Operation=VerificationOperation.ReadReportConfig}],
            "create"=>[g with{Operation=VerificationOperation.CreateReportConfig,ResourceName="verificationPeriods/p115"}],"close"=>[g with{Operation=VerificationOperation.CloseReportConfig}],
            "other-period"=>[g with{ResourceName=Name.Replace("p115","p114")}],"other-config"=>[g with{ResourceName=Name.Replace("c1","c2")}],
            "inactive"=>[g with{Active=false}],"undefined-role"=>[g with{Role=(BusinessRole)99}],_=>[g]};
        f.Access.Active=variant!="account";
        Assert.Equal(ConfigUpdateOutcome.Denied,(await f.Service.UpdateAsync(Actor,Request() with{ETag="bad",UpdateMask=["unknown"]})).Outcome);Assert.Equal(0,f.Repo.Calls);
    }
    [Theory]
    [InlineData(null)][InlineData(0)][InlineData(int.MinValue)][InlineData(int.MaxValue)]
    public async Task Omitted_mask_uses_presence_including_explicit_zero_without_inventing_a_default(int? value)
    {
        var f=new Fixture();await f.Service.UpdateAsync(Actor,new(Name,ETag,value));Assert.Equal(value,f.Repo.Write!.DisplayOrder);
        Assert.Null(f.Repo.Write.ExpectedReportId);Assert.Null(f.Repo.Write.ExpectedSection);
    }
    [Fact]
    public async Task Explicit_empty_mask_ignores_populated_fields_but_still_checks_version_in_repository()
    {
        var f=new Fixture();f.Repo.Status=ConfigUpdateStatus.Unchanged;
        var result=await f.Service.UpdateAsync(Actor,new(Name,ETag,123,"not-a-report","third",[]));
        Assert.Equal(ConfigUpdateOutcome.Success,result.Outcome);Assert.Equal(new(Name,ETag,null,null,null),f.Repo.Write);Assert.Equal(ETag,result.Resource!.ETag);
    }
    [Theory]
    [InlineData("displayOrder")][InlineData("*")]
    public async Task Selected_missing_scalar_explicitly_clears_to_zero(string mask)
    {
        var f=new Fixture();await f.Service.UpdateAsync(Actor,new(Name,ETag,UpdateMask:[mask]));Assert.Equal(0,f.Repo.Write!.DisplayOrder);
    }
    [Fact]
    public async Task Wildcard_uses_mutable_field_and_asserts_supplied_immutable_binding()
    {
        var f=new Fixture();await f.Service.UpdateAsync(Actor,new(Name,ETag,-9,"reports/r1","second",["*"]));
        Assert.Equal(new(Name,ETag,-9,"r1","second"),f.Repo.Write);
    }
    [Fact]
    public async Task Omitted_mask_infers_immutable_fields_for_locked_row_comparison()
    {
        var f=new Fixture();await f.Service.UpdateAsync(Actor,new(Name,ETag,Report:"reports/r1",Section:"first"));
        Assert.Equal(new(Name,ETag,null,"r1","first"),f.Repo.Write);
    }
    [Fact]
    public async Task Mask_preserves_unselected_fields_and_normalizes_duplicates()
    {
        var f=new Fixture();await f.Service.UpdateAsync(Actor,new(Name,ETag,2,"invalid","invalid",["displayOrder","displayOrder"]));
        Assert.Equal(new(Name,ETag,2,null,null),f.Repo.Write);
    }
    [Theory]
    [InlineData("name")][InlineData("state")][InlineData("etag")][InlineData("createTime")][InlineData("updateTime")]
    public async Task Output_only_mask_paths_do_not_request_state_or_metadata_mutations(string field)
    {
        var f=new Fixture();f.Repo.Status=ConfigUpdateStatus.Unchanged;
        await f.Service.UpdateAsync(Actor,new(Name,ETag,88,UpdateMask:[field]));Assert.Equal(new(Name,ETag,null,null,null),f.Repo.Write);
    }
    [Theory]
    [InlineData("unknown")][InlineData("DisplayOrder")][InlineData("reportConfig.displayOrder")][InlineData("displayOrder.value")][InlineData("")][InlineData(" displayOrder")]
    public async Task Invalid_mask_paths_fail_before_repository(string field)
    {
        var f=new Fixture();Assert.Equal(ConfigUpdateOutcome.InvalidRequest,(await f.Service.UpdateAsync(Actor,Request() with{UpdateMask=[field]})).Outcome);Assert.Equal(0,f.Repo.Calls);
    }
    [Fact]
    public async Task Wildcard_combination_and_null_mask_entry_are_invalid()
    {
        var f=new Fixture();foreach(var paths in new string[][]{["*","displayOrder"],[null!]})
            Assert.Equal(ConfigUpdateOutcome.InvalidRequest,(await f.Service.UpdateAsync(Actor,Request() with{UpdateMask=paths})).Outcome);
        Assert.Equal(0,f.Repo.Calls);
    }
    [Theory]
    [InlineData("report",null)][InlineData("report","")][InlineData("report","reports/R1")][InlineData("report","reports/r1/extra")]
    [InlineData("section",null)][InlineData("section","third")][InlineData("section","First")]
    public async Task Selected_immutable_fields_cannot_be_cleared_or_malformed(string field,string? value)
    {
        var f=new Fixture();var request=new UpdateReportConfig(Name,ETag,Report:field=="report"?value:null,Section:field=="section"?value:null,UpdateMask:[field]);
        Assert.Equal(ConfigUpdateOutcome.InvalidRequest,(await f.Service.UpdateAsync(Actor,request)).Outcome);Assert.Equal(0,f.Repo.Calls);
    }
    [Theory]
    [InlineData("")][InlineData("AAAAAAAAAAE=")][InlineData("W/\"AAAAAAAAAAE=\"")][InlineData("\"AAA=\"")][InlineData("\"AAAAAAAAAAF=\"")]
    public async Task Invalid_noncanonical_etag_is_not_a_write(string etag)
    {
        var f=new Fixture();Assert.Equal(ConfigUpdateOutcome.InvalidRequest,(await f.Service.UpdateAsync(Actor,Request() with{ETag=etag})).Outcome);Assert.Equal(0,f.Repo.Calls);
    }
    [Theory]
    [InlineData("verificationPeriods/p115")][InlineData("verificationPeriods/p115/schoolVerifications/s01")][InlineData("verificationPeriods/p115/stages/first")][InlineData("verificationPeriods/P115/reportConfigs/c1")]
    public async Task Invalid_target_stops_before_authorization(string name)
    {
        var f=new Fixture();Assert.Equal(ConfigUpdateOutcome.InvalidRequest,(await f.Service.UpdateAsync(Actor,Request() with{Name=name})).Outcome);Assert.Equal(0,f.Access.Calls);Assert.Equal(0,f.Repo.Calls);
    }
    [Theory]
    [InlineData(ConfigUpdateStatus.NotFound,ConfigUpdateOutcome.NotFound)]
    [InlineData(ConfigUpdateStatus.VersionConflict,ConfigUpdateOutcome.VersionConflict)]
    [InlineData(ConfigUpdateStatus.ImmutableConflict,ConfigUpdateOutcome.InvalidRequest)]
    public async Task Atomic_precondition_failures_return_no_resource(ConfigUpdateStatus status,ConfigUpdateOutcome expected)
    {
        var f=new Fixture();f.Repo.Status=status;var result=await f.Service.UpdateAsync(Actor,Request());Assert.Equal(expected,result.Outcome);Assert.Null(result.Resource);Assert.Equal(1,f.Repo.Calls);
    }
    [Theory]
    [InlineData("first","OPEN")][InlineData("first","CLOSED")][InlineData("second","OPEN")][InlineData("second","CLOSED")]
    public async Task Display_update_preserves_returned_stage_state_and_creation_metadata(string stage,string state)
    {
        var f=new Fixture();f.Repo.Stage=stage;f.Repo.State=state;var result=await f.Service.UpdateAsync(Actor,Request());
        Assert.Equal(ConfigUpdateOutcome.Success,result.Outcome);Assert.Equal(stage,result.Resource!.Stage);Assert.Equal(state,result.Resource.State);
        Assert.Equal(Repo.Created,result.Resource.CreateTime);Assert.Equal(state=="CLOSED"?Repo.Closed:null,result.Resource.ClosedAt);
    }
    [Fact]
    public async Task Access_outage_or_cancel_prevents_repository_entry()
    {
        var f=new Fixture();f.Access.Unavailable=true;Assert.Equal(ConfigUpdateOutcome.AccessUnavailable,(await f.Service.UpdateAsync(Actor,Request())).Outcome);Assert.Equal(0,f.Repo.Calls);
        using var cancel=new CancellationTokenSource();cancel.Cancel();await Assert.ThrowsAnyAsync<OperationCanceledException>(()=>f.Service.UpdateAsync(Actor,Request(),cancel.Token));Assert.Equal(1,f.Access.Calls);
    }
    [Fact]
    public async Task Cancellation_after_authorization_takes_priority_over_outage()
    {
        using var cancel=new CancellationTokenSource();var f=new Fixture();var source=new CancelAccess(cancel);
        var service=new ReportConfigUpdateService(new(source),f.Repo);await Assert.ThrowsAnyAsync<OperationCanceledException>(()=>service.UpdateAsync(Actor,Request(),cancel.Token));Assert.Equal(0,f.Repo.Calls);
    }
    [Theory]
    [InlineData("unavailable")][InlineData("cancel")][InlineData("unexpected")]
    public async Task Storage_failure_cancel_and_programming_error_remain_distinct(string fault)
    {
        var f=new Fixture();using var cancel=new CancellationTokenSource();f.Repo.OnWrite=()=> {
            if(fault=="cancel")cancel.Cancel();if(fault=="unexpected")throw new InvalidOperationException("fixture bug");throw new VerificationPersistenceUnavailableException();};
        if(fault=="unavailable")Assert.Equal(ConfigUpdateOutcome.PersistenceUnavailable,(await f.Service.UpdateAsync(Actor,Request())).Outcome);
        else if(fault=="cancel")await Assert.ThrowsAnyAsync<OperationCanceledException>(()=>f.Service.UpdateAsync(Actor,Request(),cancel.Token));
        else await Assert.ThrowsAsync<InvalidOperationException>(()=>f.Service.UpdateAsync(Actor,Request()));
    }
    [Fact]
    public async Task Late_cancellation_does_not_change_known_commit_into_claimed_rollback()
    {
        var f=new Fixture();using var cancel=new CancellationTokenSource();f.Repo.OnWrite=()=>cancel.Cancel();
        Assert.Equal(ConfigUpdateOutcome.Success,(await f.Service.UpdateAsync(Actor,Request(),cancel.Token)).Outcome);Assert.Equal(1,f.Repo.Calls);
    }
    [Theory]
    [InlineData("missing")][InlineData("name")][InlineData("display")][InlineData("report")][InlineData("section")][InlineData("status")]
    public async Task Repository_contract_violation_is_not_success(string fault)
    {
        var f=new Fixture();f.Repo.Fault=fault;
        await Assert.ThrowsAsync<InvalidOperationException>(()=>f.Service.UpdateAsync(Actor,new(Name,ETag,9,"reports/r1","first")));
    }
    private sealed class Fixture
    {
        public FakeAccessSource Access{get;}=new(){Grants=[new(BusinessRole.SystemAdministrator,VerificationOperation.UpdateReportConfig,Name,true)]};
        public Repo Repo{get;}=new();public ReportConfigUpdateService Service{get;}
        public Fixture()=>Service=new(new(Access),Repo);
    }
    private sealed class CancelAccess(CancellationTokenSource cancel):IAccessGrantSource
    {public Task<AccessSnapshot?> ReadAsync(VerificationActor actor,CancellationToken token){cancel.Cancel();throw new AccessSourceUnavailableException();}}
    private sealed class Repo:IReportConfigUpdateRepository
    {
        public static readonly DateTimeOffset Created=DateTimeOffset.Parse("2026-11-17T00:00:00Z"),Closed=DateTimeOffset.Parse("2026-11-18T00:00:00Z");
        public int Calls;public VerificationActor? Actor;public ReportConfigUpdateWrite? Write;public Action? OnWrite;public ConfigUpdateStatus Status=ConfigUpdateStatus.Updated;
        public string Stage="first",State="OPEN";public string? Fault;
        public Task<ConfigUpdateResult> UpdateAsync(VerificationActor actor,ReportConfigUpdateWrite request,CancellationToken token)
        {
            token.ThrowIfCancellationRequested();Calls++;Actor=actor;Write=request;OnWrite?.Invoke();
            var r=new ReportConfigSnapshot(Name,request.ExpectedReportId??"r1",request.ExpectedSection??Stage,State,Status==ConfigUpdateStatus.Unchanged?ETag:"\"AAAAAAAAAAI=\"",State=="CLOSED"?Closed:null,request.DisplayOrder??7,Created);
            r=Fault switch{"missing"=>null,"name"=>r with{Name=Name.Replace("p115","p114")},"display"=>r with{DisplayOrder=999},"report"=>r with{ReportId="other"},"section"=>r with{Stage="second"},_=>r};
            return Task.FromResult(new ConfigUpdateResult(Fault=="status"?(ConfigUpdateStatus)99:Status,r));
        }
    }
}
