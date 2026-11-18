using System.Data;
using System.Diagnostics;
using System.Security.Cryptography;
using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Application.Progress;
using IP.Verification.Infrastructure;
using Microsoft.Data.SqlClient;
using Xunit.Abstractions;

namespace IP.Verification.Sql.Tests;

public sealed partial class SchoolProgressListSqlTests(ITestOutputHelper output)
{
    [Fact]
    public async Task Complete_sql_roster_includes_unstarted_and_zero_applicability_with_same_get_facts_and_etags()
    {
        await using var f = await Fixture.Create(); var before = await f.Versions();
        var raw = await f.Read(); Assert.NotNull(raw); Assert.Equal(5, raw.ExpectedSchoolCount); Assert.Equal(5, raw.Schools!.Count);
        Assert.Equal(new[] { SchoolProgressState.NotStarted, SchoolProgressState.InProgress, SchoolProgressState.InProgress, SchoolProgressState.Completed, SchoolProgressState.NoChecksRequired }, raw.Schools.Select(x => SchoolProgress.Evaluate(x.Snapshot.Facts).State));
        Assert.All(raw.Schools, x => { Assert.Equal(raw.SnapshotTime, x.Snapshot.SnapshotTime); Assert.Equal(raw.Schools[0].Snapshot.FirstStage, x.Snapshot.FirstStage); });
        Assert.Equal("0012", raw.Schools[0].StatisticalCode); Assert.Equal("0012", raw.Schools[1].StatisticalCode);
        foreach (var row in raw.Schools)
        {
            var single = await f.Repo.ReadAsync(row.Name, default); Assert.Equal(single!.ETag, row.Snapshot.ETag);
            Assert.Equal(single.Facts.RequirementRevision, row.Snapshot.Facts.RequirementRevision);
            Assert.Equal(single.Facts.Reports, row.Snapshot.Facts.Reports); Assert.Equal(single.Facts.Signature, row.Snapshot.Facts.Signature);
        }
        var page = await f.List(); Assert.Equal(SchoolProgressListOutcome.Success, page.Outcome); Assert.Equal(5, page.Schools.Count);
        Assert.Equal(before, await f.Versions()); Assert.Equal(0, await f.Scalar("SELECT COUNT(*) FROM verification.AuditEvent WHERE ResourceName LIKE @parent+'/%'"));
    }

    [Theory]
    [InlineData("missing-root")]
    [InlineData("unknown-revision")]
    [InlineData("missing-member")]
    [InlineData("wrong-count")]
    [InlineData("future-time")]
    [InlineData("blank-source")]
    [InlineData("blank-code")]
    [InlineData("missing-first")]
    public async Task Unknown_or_invalid_complete_roster_is_never_an_empty_or_partial_success(string variant)
    {
        await using var f = await Fixture.Create();
        var sql = variant switch
        {
            "missing-root" => Fixture.DeleteRoster,
            "unknown-revision" => "UPDATE verification.PeriodSchoolRoster SET CurrentRosterRevision=NULL WHERE PeriodId=@p",
            "missing-member" => "DELETE verification.PeriodSchoolRosterMember WHERE PeriodId=@p AND SchoolId='s005'",
            "wrong-count" => "UPDATE verification.PeriodSchoolRosterRevision SET ExpectedSchoolCount=4 WHERE PeriodId=@p",
            "future-time" => "UPDATE verification.PeriodSchoolRosterRevision SET EstablishedAtUtc=DATEADD(day,1,SYSUTCDATETIME()) WHERE PeriodId=@p",
            "blank-source" => "UPDATE verification.PeriodSchoolRosterRevision SET SourceRevision=NCHAR(9) WHERE PeriodId=@p",
            "blank-code" => "UPDATE verification.PeriodSchoolRosterMember SET StatisticalCode=NCHAR(9) WHERE PeriodId=@p AND SchoolId='s005'",
            _ => "DELETE verification.ReportConfig WHERE PeriodId=@p; DELETE verification.VerificationStage WHERE PeriodId=@p"
        };
        await f.Execute(sql); f.Grants.Names = [f.Name(1)]; // Invalid hidden roster members still invalidate completeness.
        Assert.Null(await f.Read()); var result = await f.List(); Assert.Equal(SchoolProgressListOutcome.DataUnavailable, result.Outcome); Assert.Empty(result.Schools); Assert.Empty(result.NextPageToken); Assert.Equal(0, f.Verifier.Calls);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(5)]
    public async Task Established_empty_roster_or_empty_authorized_intersection_is_a_known_empty_page(int schools)
    {
        await using var f = await Fixture.Create(schools); f.Grants.Names = [];
        var raw = await f.Read(); Assert.NotNull(raw); Assert.Equal(0, raw.ExpectedSchoolCount); Assert.Empty(raw.Schools!);
        var page = await f.List(); Assert.Equal(SchoolProgressListOutcome.Success, page.Outcome); Assert.Empty(page.Schools); Assert.Equal(0, f.Verifier.Calls);
    }

    [Fact]
    public async Task Current_read_scope_is_intersected_with_complete_roster_without_reading_hidden_school_progress()
    {
        await using var f = await Fixture.Create();
        await f.Execute("UPDATE verification.SchoolVerification SET CurrentApplicabilityRevision=NULL WHERE PeriodId=@p AND SchoolId='s001'");
        f.Grants.Names = [f.Name(3), f.Name(3), f.Name(99)]; // Unknown grant target is not a roster member.
        var raw = await f.Read(); Assert.NotNull(raw); Assert.Equal(1, raw.ExpectedSchoolCount); Assert.Equal(f.Name(3), Assert.Single(raw.Schools!).Name);
        Assert.Equal(f.Name(3), Assert.Single(f.Verifier.Observations).SchoolName);
        var page = await f.List(); Assert.Equal(SchoolProgressListOutcome.Success, page.Outcome); Assert.Equal(f.Name(3), Assert.Single(page.Schools).Name);
    }

    [Theory]
    [InlineData("manifest")]
    [InlineData("signature")]
    [InlineData("source-rejects")]
    public async Task A_visible_school_with_unknown_evidence_prevents_the_entire_application_page(string variant)
    {
        await using var f = await Fixture.Create();
        if (variant == "source-rejects") f.Verifier.RejectedName = f.Name(4);
        else await f.Execute(variant == "manifest" ? "UPDATE verification.SchoolVerification SET CurrentApplicabilityRevision=NULL WHERE PeriodId=@p AND SchoolId='s004'" : "UPDATE verification.SchoolVerification SET CurrentSignatureEvidenceId=NULL WHERE PeriodId=@p AND SchoolId='s004'");
        var page = await f.List(); Assert.Equal(SchoolProgressListOutcome.DataUnavailable, page.Outcome); Assert.Empty(page.Schools); Assert.Empty(page.NextPageToken);
    }

    [Fact]
    public async Task Other_period_and_second_stage_do_not_enter_first_stage_list()
    {
        await using var f = await Fixture.Create(); await using var other = await Fixture.Create(10);
        await f.Execute("INSERT verification.VerificationStage(PeriodId,Stage,OpenTimeUtc,CloseTimeUtc) VALUES(@p,'second',DATEADD(day,-1,SYSUTCDATETIME()),DATEADD(day,1,SYSUTCDATETIME())); INSERT verification.ReportConfig(PeriodId,ConfigId,ReportId,Stage) VALUES(@p,'second-only','r1','second')");
        var raw = await f.Read(); Assert.NotNull(raw); Assert.Equal(5, raw.ExpectedSchoolCount);
        Assert.All(raw.Schools!, x => { Assert.StartsWith(f.Parent + "/", x.Name); Assert.Equal(f.Parent + "/stages/first", x.Snapshot.FirstStage!.Name); });
        Assert.Null(await f.Repo.ReadAsync("verificationPeriods/absent", ["verificationPeriods/absent/schoolVerifications/s001"], default));
    }

    [Theory]
    [InlineData("parent")]
    [InlineData("cross-period")]
    [InlineData("check")]
    public async Task Malformed_or_cross_scope_repository_input_is_rejected_before_sql(string variant)
    {
        // A bad machine would fail if SQL were opened. Input validation must happen first.
        var db = new IsolatedSqlDatabase(Environment.GetEnvironmentVariable("VERIFICATION_SQL_CONNECTION") ?? "", "wrong-machine");
        var repo = new SqlSchoolProgressReadRepository(db, new UnconfiguredSignatureEvidenceVerifier());
        var parent = variant == "parent" ? "verificationPeriods/p/schoolVerifications/s001" : "verificationPeriods/p";
        var name = variant == "cross-period" ? "verificationPeriods/q/schoolVerifications/s001" : "verificationPeriods/p/schoolVerifications/s001/reportChecks/c1";
        await Assert.ThrowsAsync<ArgumentException>(() => repo.ReadAsync(parent, [name], default));
    }

    [Fact]
    public async Task Roster_revision_changes_for_metadata_but_not_progress_and_invalidates_encrypted_cursor()
    {
        await using var f = await Fixture.Create(); var a = await f.Read(); var first = await f.List(size: 2); Assert.NotEmpty(first.NextPageToken);
        await f.Execute("UPDATE verification.ReportCheck SET DataRevision=N'd2' WHERE PeriodId=@p AND SchoolId='s003' AND CheckId='c1'");
        var b = await f.Read(); Assert.Equal(a!.RosterRevision, b!.RosterRevision); Assert.NotEqual(a.Schools![2].Snapshot.ETag, b.Schools![2].Snapshot.ETag);
        var next = await f.List(size: 2, token: first.NextPageToken); Assert.Equal(SchoolProgressListOutcome.Success, next.Outcome); Assert.Equal(9, next.Schools[0].Progress.CompletedCount);
        await f.Execute("UPDATE verification.PeriodSchoolRosterMember SET StatisticalCode=N'0099' WHERE PeriodId=@p AND SchoolId='s005'");
        var c = await f.Read(); Assert.NotEqual(b.RosterRevision, c!.RosterRevision);
        Assert.Equal(SchoolProgressListOutcome.InvalidRequest, (await f.List(size: 2, token: first.NextPageToken)).Outcome);
    }

    [Fact]
    public async Task All_sql_facts_are_captured_before_external_verification_and_locks_and_connection_are_released()
    {
        await using var f = await Fixture.Create();
        // Updating every school from the first external callback would deadlock if SQL locks were held,
        // and later schools would mix revisions if List simply looped over independent Get calls.
        var singlePool = TimeoutDatabase(); var repo = new SqlSchoolProgressReadRepository(singlePool, f.Verifier);
        f.Verifier.OnVerify = async _ =>
        {
            if (f.Verifier.Calls != 1) return;
            await using var c = await singlePool.OpenAsync(); using var cmd = c.CreateCommand();
            cmd.CommandText = "UPDATE verification.SchoolVerification SET RequirementRevision=12 WHERE PeriodId=@p";
            cmd.Parameters.AddWithValue("@p", f.Period); await cmd.ExecuteNonQueryAsync();
        };
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(10));
        var raw = await repo.ReadAsync(f.Parent, f.Grants.Names, timeout.Token); Assert.NotNull(raw);
        Assert.All(raw.Schools!, x => Assert.Equal(11, x.Snapshot.Facts.RequirementRevision));
        Assert.All(f.Verifier.Observations, x => Assert.Equal(11, x.ObservedRequirementRevision));
        Assert.Equal(5, await f.Scalar("SELECT COUNT(*) FROM verification.SchoolVerification WHERE PeriodId=@p AND RequirementRevision=12"));
    }

    [Fact]
    public async Task Concurrent_atomic_roster_and_school_changes_never_mix_versions()
    {
        await using var f = await Fixture.Create();
        await f.Execute("""
            INSERT verification.PeriodSchoolRosterRevision VALUES(@p,2,2,SYSUTCDATETIME(),N'roster-v2');
            INSERT verification.PeriodSchoolRosterMember VALUES(@p,2,'s001',N'0001'),(@p,2,'s002',N'0002');
            INSERT verification.SchoolSignatureEvidence(PeriodId,SchoolId,EvidenceId,ObservedRequirementRevision,SubmittedRequirementRevision,SubmissionReference,VerifiedAtUtc,SourceRevision)
                SELECT PeriodId,SchoolId,'22222222-2222-2222-2222-222222222222',12,NULL,NULL,SYSUTCDATETIME(),N'proof-v2'
                FROM verification.SchoolVerification WHERE PeriodId=@p;
            """);
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(30));
        var writer = Task.Run(async () =>
        {
            for (var i=0; i<12; i++) await f.Execute("""
                SET XACT_ABORT ON; BEGIN TRANSACTION;
                SELECT Stage FROM verification.VerificationStage WITH(XLOCK,HOLDLOCK) WHERE PeriodId=@p AND Stage='first';
                UPDATE verification.PeriodSchoolRoster SET CurrentRosterRevision=@roster WHERE PeriodId=@p;
                UPDATE verification.SchoolVerification SET RequirementRevision=@revision,CurrentSignatureEvidenceId=@evidence WHERE PeriodId=@p;
                COMMIT;
                """, ("@roster", i%2==0 ? 2 : 1), ("@revision", i%2==0 ? 12 : 11), ("@evidence", Guid.Parse(i%2==0 ? "22222222-2222-2222-2222-222222222222" : "11111111-1111-1111-1111-111111111111")));
        }, timeout.Token);
        try
        {
            for (var i=0; i<12; i++)
            {
                var raw = await f.Repo.ReadAsync(f.Parent, f.Grants.Names, timeout.Token); Assert.NotNull(raw); Assert.Contains(raw.ExpectedSchoolCount, new[] {2,5});
                Assert.All(raw.Schools!, x => { Assert.Equal(raw.ExpectedSchoolCount==2 ? 12L : 11L, x.Snapshot.Facts.RequirementRevision); Assert.Equal(raw.SnapshotTime,x.Snapshot.SnapshotTime); });
            }
        }
        finally { await writer; }
    }

    [Fact]
    public async Task Real_sql_timeout_releases_pool_and_recovers_without_partial_snapshot()
    {
        await using var f = await Fixture.Create(); var db = TimeoutDatabase(); var repo = new SqlSchoolProgressReadRepository(db, f.Verifier);
        await using (var c = await f.Db.OpenAsync())
        await using (var t = (SqlTransaction)await c.BeginTransactionAsync())
        {
            await HoldRoster(c,t,f.Period);
            try { for (var i=0;i<2;i++) await Assert.ThrowsAsync<VerificationPersistenceUnavailableException>(() => repo.ReadAsync(f.Parent,f.Grants.Names,default)); }
            finally { await t.RollbackAsync(); }
        }
        Assert.Equal(0,f.Verifier.Calls); Assert.Equal(5,(await repo.ReadAsync(f.Parent,f.Grants.Names,default))!.Schools!.Count);
    }

    [Fact]
    public async Task Cancellation_of_blocked_list_remains_cancellation_then_reader_recovers()
    {
        await using var f = await Fixture.Create();
        await using (var c = await f.Db.OpenAsync())
        await using (var t = (SqlTransaction)await c.BeginTransactionAsync())
        {
            await HoldRoster(c,t,f.Period); using var cancel = new CancellationTokenSource(TimeSpan.FromMilliseconds(250));
            try { await Assert.ThrowsAnyAsync<OperationCanceledException>(() => f.Repo.ReadAsync(f.Parent,f.Grants.Names,cancel.Token)); }
            finally { await t.RollbackAsync(); }
        }
        Assert.Equal(0,f.Verifier.Calls); Assert.NotNull(await f.Read());
    }

    [Fact]
    public async Task Cancellation_during_external_verification_stops_remaining_schools()
    {
        await using var f = await Fixture.Create(); using var cancel = new CancellationTokenSource();
        f.Verifier.OnVerify = _ => { cancel.Cancel(); return Task.CompletedTask; };
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => f.Repo.ReadAsync(f.Parent,f.Grants.Names,cancel.Token)); Assert.Equal(1,f.Verifier.Calls);
        f.Verifier.OnVerify=null; Assert.NotNull(await f.Read());
    }

    [Fact]
    public async Task External_sql_exception_is_not_reclassified_as_repository_unavailability()
    {
        await using var f = await Fixture.Create(); f.Verifier.OnVerify = async _ =>
        {
            await using var c = await f.Db.OpenAsync(); using var cmd = c.CreateCommand();
            cmd.CommandTimeout=1; cmd.CommandText="WAITFOR DELAY '00:00:03'"; await cmd.ExecuteNonQueryAsync();
        };
        var error = await Assert.ThrowsAsync<SqlException>(() => f.Read()); Assert.Equal(-2,error.Number);
    }

    [Fact]
    public async Task Application_reauthorizes_after_real_sql_snapshot_and_denies_mid_read_revocation()
    {
        await using var f = await Fixture.Create(); f.Verifier.OnVerify = _ => { f.Grants.CollectionAllowed=false; return Task.CompletedTask; };
        var page = await f.List(); Assert.Equal(SchoolProgressListOutcome.Denied,page.Outcome); Assert.Empty(page.Schools);
    }

    [Fact]
    public async Task One_hundred_fifty_school_fixture_is_complete_with_consistent_counts_and_observation()
    {
        await using var f = await Fixture.Create(150); var clock=Stopwatch.StartNew(); var raw=await f.Read(); clock.Stop();
        Assert.NotNull(raw); Assert.Equal(150,raw.ExpectedSchoolCount); Assert.Equal(150,raw.Schools!.Count);
        Assert.Equal(150,raw.Schools.Select(x=>x.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.All(raw.Schools,x=>Assert.Equal(raw.SnapshotTime,x.Snapshot.SnapshotTime));
        var states=raw.Schools.Select(x=>SchoolProgress.Evaluate(x.Snapshot.Facts).State).ToArray();
        Assert.Equal(30,states.Count(x=>x==SchoolProgressState.NotStarted)); Assert.Equal(60,states.Count(x=>x==SchoolProgressState.InProgress));
        Assert.Equal(30,states.Count(x=>x==SchoolProgressState.Completed)); Assert.Equal(30,states.Count(x=>x==SchoolProgressState.NoChecksRequired));
        Assert.Equal(120,f.Verifier.Calls); output.WriteLine($"150-school isolated SQL read elapsed milliseconds: {clock.ElapsedMilliseconds}; synthetic immediate verifier; not an X09 acceptance threshold.");
    }

    private static IsolatedSqlDatabase TimeoutDatabase()
    {
        var s=new SqlConnectionStringBuilder(Environment.GetEnvironmentVariable("VERIFICATION_SQL_CONNECTION")??"") {CommandTimeout=1,MaxPoolSize=1,ConnectTimeout=3,ApplicationName="verification-progress-list-fault-test"};
        return new(s.ConnectionString,Environment.GetEnvironmentVariable("VERIFICATION_SQL_MACHINE")??"");
    }
    private static async Task HoldRoster(SqlConnection c,SqlTransaction t,string period)
    { using var cmd=new SqlCommand("SELECT PeriodId FROM verification.PeriodSchoolRoster WITH(XLOCK,HOLDLOCK) WHERE PeriodId=@p",c,t);cmd.Parameters.AddWithValue("@p",period);Assert.Equal(period,await cmd.ExecuteScalarAsync()); }
    private sealed class Verifier : ISignatureEvidenceVerifier
    {
        public int Calls; public string? RejectedName; public Func<SignatureEvidenceObservation,Task>? OnVerify; public List<SignatureEvidenceObservation> Observations {get;}=[];
        public async Task<bool> VerifyAsync(SignatureEvidenceObservation observation,CancellationToken token)
        { token.ThrowIfCancellationRequested();Calls++;Observations.Add(observation);if(OnVerify is not null)await OnVerify(observation);return observation.SchoolName!=RejectedName; }
    }
    private sealed class Grants(string parent) : IAccessGrantSource
    {
        public bool CollectionAllowed=true; public string[] Names=[];
        public Task<AccessSnapshot?> ReadAsync(VerificationActor actor,CancellationToken token)=>Task.FromResult<AccessSnapshot?>(new(actor,true,[],[
            new(BusinessRole.SystemAdministrator,VerificationOperation.ListSchoolVerifications,parent,CollectionAllowed),
            ..Names.Select(x=>new ResourceGrant(BusinessRole.SystemAdministrator,VerificationOperation.ReadSchoolProgress,x,true))]));
    }
    private sealed class Fixture : IAsyncDisposable
    {
        public IsolatedSqlDatabase Db {get;} public string Period {get;}="fixture-list-"+Guid.NewGuid().ToString("N"); public string Parent=>"verificationPeriods/"+Period;
        public string Name(int n)=>Parent+"/schoolVerifications/s"+n.ToString("D3");
        public Verifier Verifier {get;}=new();public SqlSchoolProgressReadRepository Repo {get;} public Grants Grants {get;}
        private readonly IPageTokenCodec codec=new AesPageTokenCodec(RandomNumberGenerator.GetBytes(32));
        private Fixture(IsolatedSqlDatabase db){Db=db;Repo=new(db,Verifier);Grants=new(Parent);}
        public static async Task<Fixture> Create(int schools=5)
        {
            var db=new IsolatedSqlDatabase(Environment.GetEnvironmentVariable("VERIFICATION_SQL_CONNECTION")??"",Environment.GetEnvironmentVariable("VERIFICATION_SQL_MACHINE")??"");await new SchemaMigrator(db).ApplyAsync();var f=new Fixture(db);
            try
            {
                await f.Execute("""
                    INSERT verification.VerificationStage(PeriodId,Stage,OpenTimeUtc,CloseTimeUtc) VALUES(@p,'first',DATEADD(day,-1,SYSUTCDATETIME()),DATEADD(day,1,SYSUTCDATETIME()));
                    INSERT verification.PeriodSchoolRoster(PeriodId) VALUES(@p);
                    INSERT verification.PeriodSchoolRosterRevision VALUES(@p,1,@schools,SYSUTCDATETIME(),N'roster-v1');
                    DECLARE @r int=1; WHILE @r<=10 BEGIN
                        INSERT verification.ReportConfig(PeriodId,ConfigId,ReportId,Stage) VALUES(@p,CONCAT('c',@r),CONCAT('r',@r),'first'); SET @r+=1;
                    END;
                    DECLARE @n int=1; WHILE @n<=@schools BEGIN
                        DECLARE @school varchar(63)=CONCAT('s',RIGHT(CONCAT('000',@n),3)), @kind int=(@n-1)%5;
                        DECLARE @total int=CASE WHEN @kind=4 THEN 0 ELSE 10 END, @done int=CASE WHEN @kind=0 OR @kind=4 THEN 0 WHEN @kind=1 THEN 4 ELSE 10 END;
                        INSERT verification.SchoolVerification(PeriodId,SchoolId,RequirementRevision) VALUES(@p,@school,11);
                        INSERT verification.PeriodSchoolRosterMember VALUES(@p,1,@school,CASE WHEN @n<=2 THEN N'0012' ELSE CONCAT(N'00',@n) END);
                        INSERT verification.SchoolApplicabilityRevision VALUES(@p,@school,1,@total,SYSUTCDATETIME(),N'set-v1');
                        SET @r=1; WHILE @r<=@total BEGIN
                            DECLARE @check varchar(63)=CONCAT('c',@r), @report varchar(63)=CONCAT('r',@r);
                            INSERT verification.ReportCheck(PeriodId,SchoolId,CheckId,ReportId,DataRevision) VALUES(@p,@school,@check,@report,N'd1');
                            INSERT verification.SchoolApplicabilityMember VALUES(@p,@school,1,@check);
                            IF @r<=@done BEGIN
                                INSERT verification.CheckResponseHistory(PeriodId,SchoolId,CheckId,ResponseRevision,DataRevision,Comment,ActorIssuer,ActorSubject,LegacyUserKey)
                                VALUES(@p,@school,@check,1,N'd1',N'fixture',N'fixture','11111111-1111-1111-1111-111111111111',N'fixture');
                                UPDATE verification.ReportCheck SET ResponseRevision=1,CurrentResponseRevision=1,State='COMPLETED' WHERE PeriodId=@p AND SchoolId=@school AND CheckId=@check;
                            END; SET @r+=1;
                        END;
                        INSERT verification.SchoolSignatureEvidence VALUES(@p,@school,'11111111-1111-1111-1111-111111111111',11,CASE WHEN @kind=3 THEN 11 ELSE NULL END,CASE WHEN @kind=3 THEN N'fixture-file' ELSE NULL END,SYSUTCDATETIME(),N'proof-v1');
                        UPDATE verification.SchoolVerification SET CurrentApplicabilityRevision=1,CurrentSignatureEvidenceId='11111111-1111-1111-1111-111111111111' WHERE PeriodId=@p AND SchoolId=@school;
                        SET @n+=1;
                    END;
                    UPDATE verification.PeriodSchoolRoster SET CurrentRosterRevision=1 WHERE PeriodId=@p;
                    """,("@schools",schools));
                f.Grants.Names=Enumerable.Range(1,schools).Select(f.Name).ToArray();return f;
            }
            catch { await f.DisposeAsync();throw; }
        }
        public Task<SchoolProgressListSnapshot?> Read()=>Repo.ReadAsync(Parent,Grants.Names,default);
        public Task<SchoolProgressListPage> List(int size=10,string token="")=>new SchoolProgressListService(new(Grants),Repo,codec,new(10,200,TimeSpan.FromMinutes(5)),new(TimeSpan.FromMinutes(1)),TimeProvider.System)
            .ListAsync(new("fixture",Guid.Parse("11111111-1111-1111-1111-111111111111"),"fixture"),new(Parent,size,token));
        public async Task<object?> Scalar(string sql){await using var c=await Db.OpenAsync();using var cmd=c.CreateCommand();cmd.CommandText=sql;cmd.Parameters.AddWithValue("@p",Period);cmd.Parameters.AddWithValue("@parent",Parent);return await cmd.ExecuteScalarAsync();}
        public async Task Execute(string sql,params(string Name,object Value)[] values){await using var c=await Db.OpenAsync();using var cmd=c.CreateCommand();cmd.CommandText=sql;cmd.Parameters.AddWithValue("@p",Period);foreach(var v in values)cmd.Parameters.AddWithValue(v.Name,v.Value);await cmd.ExecuteNonQueryAsync();}
        public async Task<string> Versions()=>string.Join("\n",await Scalar("SELECT PeriodId,SchoolId,Version FROM verification.SchoolVerification WHERE PeriodId=@p ORDER BY SchoolId FOR JSON PATH"),await Scalar("SELECT * FROM verification.PeriodSchoolRoster WHERE PeriodId=@p FOR JSON PATH"));
        public const string DeleteRoster="""
            UPDATE verification.PeriodSchoolRoster SET CurrentRosterRevision=NULL WHERE PeriodId=@p;
            DELETE verification.PeriodSchoolRosterMember WHERE PeriodId=@p; DELETE verification.PeriodSchoolRosterRevision WHERE PeriodId=@p; DELETE verification.PeriodSchoolRoster WHERE PeriodId=@p;
            """;
        public async ValueTask DisposeAsync()=>await Execute(DeleteRoster+"""
            UPDATE verification.SchoolVerification SET CurrentApplicabilityRevision=NULL,CurrentSignatureEvidenceId=NULL WHERE PeriodId=@p;
            DELETE verification.SchoolApplicabilityMember WHERE PeriodId=@p; DELETE verification.SchoolApplicabilityRevision WHERE PeriodId=@p; DELETE verification.SchoolSignatureEvidence WHERE PeriodId=@p;
            UPDATE verification.ReportCheck SET CurrentResponseRevision=NULL,State='PENDING' WHERE PeriodId=@p;
            DELETE verification.CheckResponseHistory WHERE PeriodId=@p; DELETE verification.ReportCheck WHERE PeriodId=@p; DELETE verification.SchoolVerification WHERE PeriodId=@p;
            DELETE verification.ReportConfig WHERE PeriodId=@p; DELETE verification.VerificationStage WHERE PeriodId=@p;
            """);
    }
}
