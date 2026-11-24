using System.Net.Http.Json;
using System.Text.Json;
using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;

namespace IP.Verification.Api.Tests;

public sealed class BatchAdmissionApiTests
{
    private const string Parent="verificationPeriods/p115/schoolVerifications/s01";
    private static readonly Guid RequestId=Guid.NewGuid();
    private static object Body()=>new{requestId=RequestId,requests=new[]{new{name=Parent+"/reportChecks/c1",etag="\"AAAAAAAAAAE=\"",dataRevision="d1",comment="意見",requestId=Guid.NewGuid()}}};
    [Fact]
    public async Task Accepted_post_returns_pending_standard_operation_with_verified_actor_and_exact_selection()
    {
        await using var f=new Fixture();var data=await f.Post(Body());Assert.Equal(Parent+"/operations/op1",data.GetProperty("name").GetString());Assert.False(data.GetProperty("done").GetBoolean());Assert.False(data.TryGetProperty("response",out _));
        var m=data.GetProperty("metadata");Assert.Equal(1,m.GetProperty("totalCount").GetInt32());Assert.Equal(1,m.GetProperty("pendingCount").GetInt32());Assert.Equal(Parent+"/reportChecks/c1",m.GetProperty("items")[0].GetProperty("name").GetString());
        Assert.Equal("legacy-user-1",f.Repo.Actor!.LegacyUserKey);Assert.Equal("https://identity.example.invalid",f.Repo.Actor.Issuer);Assert.Equal(Parent,f.Repo.Request!.Parent);Assert.Equal("意見",f.Repo.Request.Requests[0].Command.Comment);Assert.Equal(2,f.Access.Calls);
    }
    [Fact]
    public async Task Missing_item_business_fields_are_deferred_and_null_comment_is_normalized()
    {
        await using var f=new Fixture();await f.Post(new{requests=new[]{new{name=Parent+"/reportChecks/c1",requestId=Guid.Empty}}});var item=Assert.Single(f.Repo.Request!.Requests);Assert.Null(item.Command.ETag);Assert.Null(item.Command.DataRevision);Assert.Equal("",item.Command.Comment);Assert.Equal(Guid.Empty,item.RequestId);
    }
    [Fact]
    public async Task Body_actor_and_parent_do_not_override_verified_route_context()
    {await using var f=new Fixture();await f.Post(new{actor="admin",parent="other",requests=new[]{new{name=Parent+"/reportChecks/c1",etag="bad"}}});Assert.Equal(Parent,f.Repo.Request!.Parent);Assert.Equal("legacy-user-1",f.Repo.Actor!.LegacyUserKey);}
    [Theory]
    [InlineData("empty")][InlineData("duplicate")][InlineData("cross-school")][InlineData("bad-name")][InlineData("batch-id")]
    public async Task Structural_errors_reject_before_admission(string variant)
    {
        await using var f=new Fixture();var name=variant=="cross-school"?Parent.Replace("s01","s02")+"/reportChecks/c1":variant=="bad-name"?"bad":Parent+"/reportChecks/c1";
        var requests=Enumerable.Repeat(new{name,etag="bad"},variant=="empty"?0:variant=="duplicate"?2:1).ToArray();await f.Post(new{requests,requestId=variant=="batch-id"?Guid.Empty:Guid.NewGuid()},400,"REQUEST_INVALID");Assert.Equal(0,f.Repo.Calls);
    }
    [Theory]
    [InlineData(BusinessRole.DataProvider)][InlineData(BusinessRole.Workgroup)][InlineData(BusinessRole.SystemAdministrator)]
    public async Task Non_school_roles_cannot_submit_even_with_parent_grant(BusinessRole role)
    {await using var f=new Fixture();f.Access.Grants=[f.Access.Grants[0] with{Role=role}];await f.Post(Body(),403,"ACCESS_DENIED");Assert.Equal(0,f.Repo.Calls);}
    [Theory]
    [InlineData("none")][InlineData("read")][InlineData("other-parent")][InlineData("ambiguous")][InlineData("inactive")]
    public async Task Current_parent_permission_precedes_body_and_storage(string variant)
    {
        await using var f=new Fixture();var g=f.Access.Grants[0];f.Access.Grants=variant switch{"none"=>[],"read"=>[g with{Operation=VerificationOperation.ReadBatchOperation}],"other-parent"=>[g with{ResourceName=Parent.Replace("s01","s02")}],_=>[g]};if(variant=="ambiguous")f.Access.Schools=["s01","s02"];if(variant=="inactive")f.Access.Active=false;
        await f.Post(new{requests=Array.Empty<object>()},403,"ACCESS_DENIED");Assert.Equal(0,f.Repo.Calls);
    }
    [Fact]
    public async Task Anonymous_never_reaches_source_or_admission()
    {await using var f=new Fixture();f.Client.DefaultRequestHeaders.Authorization=null;await f.Post(Body(),401,"IDENTITY_REQUIRED");Assert.Equal(0,f.Repo.Calls);Assert.Equal(0,f.Access.Calls);}
    [Theory]
    [InlineData("?requestId=spoof")][InlineData("?actor=spoof")][InlineData("?parent=other")]
    public async Task Query_overrides_rejected(string query)
    {await using var f=new Fixture();await f.Post(Body(),400,"REQUEST_INVALID",query);Assert.Equal(0,f.Repo.Calls);}
    [Fact]
    public async Task Disabled_execution_rejects_without_creating_orphaned_work()
    {await using var f=new Fixture(enabled:false,resolver:false);await f.Post(Body(),503,"BATCH_EXECUTION_UNAVAILABLE");Assert.Equal(0,f.Repo.Calls);}
    [Theory]
    [InlineData(BatchAdmissionStatus.ParentNotFound,404,"RESOURCE_NOT_FOUND")]
    [InlineData(BatchAdmissionStatus.RequestIdReused,400,"REQUEST_ID_REUSED")]
    [InlineData(BatchAdmissionStatus.DataUnavailable,503,"BATCH_OPERATION_DATA_UNAVAILABLE")]
    [InlineData(BatchAdmissionStatus.InvalidRequest,400,"REQUEST_INVALID")]
    public async Task Admission_failure_maps_without_fabricated_operation(BatchAdmissionStatus result,int status,string reason)
    {await using var f=new Fixture();f.Repo.Status=result;await f.Post(Body(),status,reason);}
    [Theory]
    [InlineData("access",503,"ACCESS_SOURCE_UNAVAILABLE")][InlineData("storage",503,"PERSISTENCE_UNAVAILABLE")][InlineData("crash",500,"INTERNAL_ERROR")]
    public async Task Dependencies_return_safe_errors(string fault,int status,string reason)
    {await using var f=new Fixture();f.Access.Unavailable=fault=="access";f.Repo.Unavailable=fault=="storage";f.Repo.Crash=fault=="crash";await f.Post(Body(),status,reason);}
    [Fact]
    public async Task Confirmed_admission_survives_late_revocation_but_replay_requires_current_permission()
    {
        await using var f=new Fixture();var body=Body();f.Repo.After=()=>f.Access.Grants=[];await f.Post(body);Assert.Equal(2,f.Access.Calls);
        f.Repo.Status=BatchAdmissionStatus.Replayed;f.Access.Grants=[new(BusinessRole.School,VerificationOperation.BatchRespondReportChecks,Parent,true)];await f.Post(body,403,"ACCESS_DENIED");Assert.Equal(5,f.Access.Calls);
    }
    [Theory]
    [InlineData("resolver")][InlineData("limit")][InlineData("interval")][InlineData("storage")]
    public async Task Enabled_worker_requires_explicit_valid_configuration_and_current_actor_adapter(string invalid)
    {
        await using var f=new Fixture(resolver:invalid!="resolver",configureOnly:true,invalid:invalid);
        Assert.Throws<OptionsValidationException>(()=>f.Start());
    }
    private sealed class Repo:IBatchRespondRepository
    {
        public int Calls;public VerificationActor? Actor;public BatchRespondRequest? Request;public Action? After;public bool Unavailable,Crash;public BatchAdmissionStatus Status=BatchAdmissionStatus.Created;public BatchOperationSnapshot? Saved;
        public Task<BatchAdmissionResult> AdmitAsync(VerificationActor actor,BatchRespondRequest request,CancellationToken cancellationToken=default)
        {
            Calls++;Actor=actor;Request=request;if(Unavailable)throw new VerificationPersistenceUnavailableException();if(Crash)throw new InvalidOperationException("secret-sentinel");var now=DateTimeOffset.UtcNow;
            var snapshot=Saved??new(new(1,request.Parent+"/operations/op1",1,actor,request,request.Requests.Select((x,i)=>new BatchItemJournal(i,x.Command.Name,BatchItemState.Pending)).ToArray()),BatchOperationState.Running,now,null,request.RequestId is null?null:now.AddMinutes(5),null,null);
            Saved=snapshot;After?.Invoke();return Task.FromResult(new BatchAdmissionResult(Status,Status is BatchAdmissionStatus.Created or BatchAdmissionStatus.Replayed?snapshot:null));
        }
        public Task<BatchJournalReadResult> ReadAsync(string name,CancellationToken cancellationToken=default)=>Task.FromResult(new BatchJournalReadResult(BatchJournalReadStatus.Found,Saved));
    }
    private sealed class EmptyWork:IBatchWorkSource
    {public Task<BatchWorkPage> ReadAsync(BatchWorkCursor? after,int limit,CancellationToken cancellationToken)=>Task.FromResult(new BatchWorkPage([],null,0));}
    private sealed class Resolver:IBatchActorResolver
    {public Task<BatchActorResolution> ResolveAsync(string issuer,Guid subject,CancellationToken cancellationToken)=>throw new InvalidOperationException("Empty discovery must not resolve an actor.");}
    private sealed class Fixture:IAsyncDisposable
    {
        private readonly IdentityTestFactory identity=new();private readonly WebApplicationFactory<Program> factory;
        public FakeAccessSource Access=new(){Grants=[new(BusinessRole.School,VerificationOperation.BatchRespondReportChecks,Parent,true)]};public Repo Repo=new();public HttpClient Client=null!;
        public Fixture(bool enabled=true,bool resolver=true,bool configureOnly=false,string? invalid=null)
        {
            factory=identity.WithWebHostBuilder(b=>
            {
                b.ConfigureAppConfiguration((_,c)=>c.AddInMemoryCollection(new Dictionary<string,string?>
                {
                    ["VerificationBatch:Mode"]="Enabled",["VerificationBatch:MaximumItems"]="10",
                    ["VerificationPersistence:Mode"]=invalid=="storage"?"Unconfigured":"LegacyConsolidatedSql",["VerificationPersistence:ConnectionString"]="Server=127.0.0.1,14339;Database=VerificationLegacyConsolidated;User Id=verification_migration;Password=unused-fixture;TrustServerCertificate=true",["VerificationPersistence:ExpectedMachine"]="fixture",["VerificationPersistence:IdempotencyRetentionSeconds"]="300",
                    ["VerificationBatchExecution:Mode"]=enabled?"Enabled":"Unconfigured",["VerificationBatchExecution:MaximumOperationsPerScan"]=invalid=="limit"?"0":"4",["VerificationBatchExecution:PollIntervalMilliseconds"]=invalid=="interval"?"0":"10"
                }));
                b.ConfigureServices(s=>{s.RemoveAll<IAccessGrantSource>();s.AddSingleton<IAccessGrantSource>(Access);s.RemoveAll<IBatchRespondRepository>();s.AddSingleton<IBatchRespondRepository>(Repo);s.RemoveAll<IBatchWorkSource>();s.AddSingleton<IBatchWorkSource>(new EmptyWork());if(resolver)s.AddSingleton<IBatchActorResolver>(new Resolver());});
            });if(!configureOnly)Start();
        }
        public void Start(){Client=factory.CreateClient();Client.DefaultRequestHeaders.Authorization=new("Bearer",identity.Token());}
        public async Task<JsonElement> Post(object body,int status=200,string? reason=null,string query="")
        {
            using var response=await Client.PostAsJsonAsync("/v1/"+Parent+"/reportChecks:batchRespond"+query,body);var text=await response.Content.ReadAsStringAsync();Assert.Equal(status,(int)response.StatusCode);Assert.True(response.Headers.CacheControl?.NoStore);Assert.DoesNotContain("secret-sentinel",text);using var json=JsonDocument.Parse(text);
            if(reason is not null){var error=json.RootElement.GetProperty("error");Assert.Equal(status,error.GetProperty("code").GetInt32());Assert.Contains(error.GetProperty("details").EnumerateArray(),x=>x.GetProperty("@type").GetString()=="type.googleapis.com/google.rpc.ErrorInfo"&&x.GetProperty("reason").GetString()==reason);}return json.RootElement.Clone();
        }
        public async ValueTask DisposeAsync(){Client?.Dispose();await factory.DisposeAsync();await identity.DisposeAsync();}
    }
}
