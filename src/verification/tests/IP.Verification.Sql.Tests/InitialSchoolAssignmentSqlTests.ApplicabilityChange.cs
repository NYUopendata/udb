using IP.Verification.Application.Authorization;
using IP.Verification.Application.Catalog;
using IP.Verification.Application.Persistence;
using IP.Verification.Infrastructure;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Sql.Tests;

public sealed partial class InitialSchoolAssignmentSqlTests
{
    [Fact]
    public async Task Identical_target_set_does_not_create_a_new_revision_or_audit()
    {
        await using var f = await Fixture.Create();
        await f.Service.InitializeAsync(f.Actor, f.Request);
        var school = f.SchoolName(1);
        var source = await ApplicabilitySource(f, school, "c1", "c2");
        var request = new ChangeSchoolApplicability(school,
            source.Reports.Select(x => x.ReportConfigName).ToArray(), await Progress(f, school),
            "保持現有集合", Guid.NewGuid());
        var repository = new SqlSchoolApplicabilityChangeRepository(f.Db,
            new(new ApplicabilityAccess(school)), TimeSpan.FromMinutes(5));

        var result = await repository.ChangeAsync(f.Actor, new(request, source, TimeSpan.FromMinutes(5)), default);
        var revision = await f.Scalar("SELECT CurrentApplicabilityRevision FROM verification.SchoolVerification WHERE PeriodId=@p AND SchoolId='s001'");
        var changes = await f.Count("SchoolApplicabilityChange");
        var audit = await f.Scalar("SELECT COUNT(*) FROM verification.AuditEvent WHERE ResourceName=@parent+'/schoolVerifications/s001' AND Operation='ChangeSchoolApplicability'");

        Assert.Equal(SchoolApplicabilityChangeStatus.Unchanged, result.Status);
        Assert.Equal(1L, revision);
        Assert.Equal(0, changes);
        Assert.Equal(0, audit);
    }

    [Fact]
    public async Task Adding_one_report_changes_only_target_school_membership_and_preserves_other_checks()
    {
        await using var f = await Fixture.Create();
        await f.Service.InitializeAsync(f.Actor, f.Request);
        await f.Execute("INSERT verification.ReportConfig(PeriodId,ConfigId,ReportId,Stage) VALUES(@p,'c3','r3','first')");
        var school = f.SchoolName(1);
        var repository = new SqlSchoolApplicabilityChangeRepository(f.Db, new(new ApplicabilityAccess(school)), TimeSpan.FromMinutes(5));
        var before = await Progress(f, school);
        var other = await Progress(f, f.SchoolName(2));
        var source = await ApplicabilitySource(f, school, "c1", "c2", "c3");
        var request = new ChangeSchoolApplicability(school, source.Reports.Select(x => x.ReportConfigName).ToArray(),
            before, "新增該校表冊", Guid.NewGuid());

        var result = await repository.ChangeAsync(f.Actor, new(request, source, TimeSpan.FromMinutes(5)), default);
        var replay = await repository.FindReplayAsync(f.Actor, request, default);
        var retry = await repository.ChangeAsync(f.Actor, new(request, source, TimeSpan.FromMinutes(5)), default);
        var schoolRevision = await f.Scalar("SELECT CurrentApplicabilityRevision FROM verification.SchoolVerification WHERE PeriodId=@p AND SchoolId='s001'");
        var schoolRequirement = await f.Scalar("SELECT RequirementRevision FROM verification.SchoolVerification WHERE PeriodId=@p AND SchoolId='s001'");
        var pending = await f.Scalar("SELECT COUNT(*) FROM verification.ReportCheck WHERE PeriodId=@p AND SchoolId='s001' AND CheckId='r3' AND State='PENDING' AND CurrentResponseRevision IS NULL");
        var oldChecks = await f.Scalar("SELECT COUNT(*) FROM verification.ReportCheck WHERE PeriodId=@p AND SchoolId='s001' AND CheckId IN ('r1','r2') AND State='PENDING' AND ResponseRevision=0");
        var otherAfter = await Progress(f, f.SchoolName(2));
        var changes = await f.Count("SchoolApplicabilityChange");

        Assert.Equal(SchoolApplicabilityChangeStatus.Committed, result.Status);
        Assert.Equal(SchoolApplicabilityChangeStatus.Replayed, replay!.Status);
        Assert.Equal(SchoolApplicabilityChangeStatus.Replayed, retry.Status);
        Assert.Equal(2L, schoolRevision);
        Assert.Equal(2L, schoolRequirement);
        Assert.Equal(1, pending);
        Assert.Equal(2, oldChecks);
        Assert.Equal(other, otherAfter);
        Assert.Equal(1, changes);
    }

    [Fact]
    public async Task Provenance_insert_failure_rolls_back_new_membership_and_audit()
    {
        await using var f = await Fixture.Create();
        await f.Service.InitializeAsync(f.Actor, f.Request);
        await f.Execute("INSERT verification.ReportConfig(PeriodId,ConfigId,ReportId,Stage) VALUES(@p,'c3','r3','first')");
        var school = f.SchoolName(1);
        var repository = new SqlSchoolApplicabilityChangeRepository(f.Db, new(new ApplicabilityAccess(school)), TimeSpan.FromMinutes(5));
        var before = await Progress(f, school);
        var source = await ApplicabilitySource(f, school, "c1", "c2", "c3");
        var request = new ChangeSchoolApplicability(school,
            source.Reports.Select(x => x.ReportConfigName).ToArray(), before, "故障模擬", Guid.NewGuid());
        // Period is generated from a GUID by this fixture; the trigger cannot affect other test periods.
        await f.Execute($"CREATE TRIGGER verification.wi07_applicability_fault ON verification.SchoolApplicabilityChange AFTER INSERT AS BEGIN IF EXISTS(SELECT 1 FROM inserted WHERE PeriodId='{f.Period}') THROW 51040,'Synthetic applicability fault',1; END");
        Exception? failure;
        try { failure = await Record.ExceptionAsync(() => repository.ChangeAsync(f.Actor,
            new(request, source, TimeSpan.FromMinutes(5)), default)); }
        finally { await f.Execute("DROP TRIGGER verification.wi07_applicability_fault"); }
        var after = await Progress(f, school);
        var newCheck = await f.Scalar("SELECT COUNT(*) FROM verification.ReportCheck WHERE PeriodId=@p AND SchoolId='s001' AND CheckId='r3'");
        var changes = await f.Count("SchoolApplicabilityChange");
        var audit = await f.Scalar("SELECT COUNT(*) FROM verification.AuditEvent WHERE ResourceName=@parent+'/schoolVerifications/s001' AND Operation='ChangeSchoolApplicability'");

        Assert.IsType<SqlException>(failure);
        Assert.Equal(before, after);
        Assert.Equal(0, newCheck);
        Assert.Equal(0, changes);
        Assert.Equal(0, audit);
    }

    [Fact]
    public async Task Reintroduced_report_is_pending_while_previous_response_history_is_retained()
    {
        await using var f = await Fixture.Create();
        await f.Service.InitializeAsync(f.Actor, f.Request);
        var school = f.SchoolName(1);
        var repository = new SqlSchoolApplicabilityChangeRepository(f.Db, new(new ApplicabilityAccess(school)), TimeSpan.FromMinutes(5));
        await f.Execute("INSERT verification.CheckResponseHistory(PeriodId,SchoolId,CheckId,ResponseRevision,DataRevision,Comment,ActorIssuer,ActorSubject,LegacyUserKey) VALUES(@p,'s001','r2',1,N'd:s001/007 '' \" 版',N'舊答覆',N'fixture-issuer',@actor,N'fixture-admin'); UPDATE verification.ReportCheck SET State='COMPLETED',ResponseRevision=1,CurrentResponseRevision=1 WHERE PeriodId=@p AND SchoolId='s001' AND CheckId='r2'", new SqlParameter("@actor", f.Actor.Subject));
        var sourceOne = await ApplicabilitySource(f, school, "c1");
        var remove = new ChangeSchoolApplicability(school, [sourceOne.Reports[0].ReportConfigName],
            await Progress(f, school), "暫時移除", Guid.NewGuid());
        await repository.ChangeAsync(f.Actor, new(remove, sourceOne, TimeSpan.FromMinutes(5)), default);
        var sourceBoth = await ApplicabilitySource(f, school, "c1", "c2");
        var readd = new ChangeSchoolApplicability(school,
            sourceBoth.Reports.Select(x => x.ReportConfigName).ToArray(), await Progress(f, school),
            "重新加入", Guid.NewGuid());

        var result = await repository.ChangeAsync(f.Actor, new(readd, sourceBoth, TimeSpan.FromMinutes(5)), default);
        var check = await f.Scalar("SELECT CONCAT(State,':',ResponseRevision,':',COALESCE(CONVERT(varchar(20),CurrentResponseRevision),'NULL')) FROM verification.ReportCheck WHERE PeriodId=@p AND SchoolId='s001' AND CheckId='r2'");
        var history = await f.Scalar("SELECT COUNT(*) FROM verification.CheckResponseHistory WHERE PeriodId=@p AND SchoolId='s001' AND CheckId='r2'");
        var oldMembers = await f.Scalar("SELECT COUNT(*) FROM verification.SchoolApplicabilityMember WHERE PeriodId=@p AND SchoolId='s001' AND ApplicabilityRevision=1");
        var currentMembers = await f.Scalar("SELECT COUNT(*) FROM verification.SchoolApplicabilityMember WHERE PeriodId=@p AND SchoolId='s001' AND ApplicabilityRevision=3");

        Assert.Equal(SchoolApplicabilityChangeStatus.Committed, result.Status);
        Assert.Equal("PENDING:1:NULL", check);
        Assert.Equal(1, history);
        Assert.Equal(2, oldMembers);
        Assert.Equal(2, currentMembers);
    }

    private static async Task<string> Progress(Fixture f, string school)
        => (await new SqlSchoolProgressReadRepository(f.Db, new UnconfiguredSignatureEvidenceVerifier())
            .ReadAsync(school, default))!.ETag;

    private static async Task<SchoolApplicabilitySourceSnapshot> ApplicabilitySource(Fixture f,
        string school, params string[] configIds)
    {
        var rows = await Task.WhenAll(configIds.Select(async id =>
        {
            await using var c = await f.Db.OpenAsync();
            using var cmd = new SqlCommand("SELECT ReportId,Version FROM verification.ReportConfig WHERE PeriodId=@p AND ConfigId=@config", c);
            cmd.Parameters.AddWithValue("@p", f.Period);
            cmd.Parameters.AddWithValue("@config", id);
            await using var r = await cmd.ExecuteReaderAsync();
            await r.ReadAsync();
            return new SchoolApplicabilityReportSource(f.Parent + "/reportConfigs/" + id,
                "\"" + Convert.ToBase64String((byte[])r[1]) + "\"", r.GetString(0),
                id == "c3" ? "new-d3" : "d:s001/007 ' \" 版");
        }));
        var observed = new DateTimeOffset(DateTime.SpecifyKind(
            (DateTime)(await f.Scalar("SELECT SYSUTCDATETIME()"))!, DateTimeKind.Utc));
        return new(school, "applicability-source-v1", observed.AddSeconds(-1), rows);
    }

    private sealed class ApplicabilityAccess(string school) : IAccessGrantSource
    {
        public Task<AccessSnapshot?> ReadAsync(VerificationActor actor, CancellationToken cancellationToken)
            => Task.FromResult<AccessSnapshot?>(new(actor, true, [],
                [new(BusinessRole.Workgroup, VerificationOperation.ChangeSchoolApplicability, school, true)]));
    }
}
