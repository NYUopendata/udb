using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Catalog;
using IP.Verification.Application.Persistence;

namespace IP.Verification.Api.Tests;

public sealed class SchoolApplicabilityChangeServiceTests
{
    private const string School = "verificationPeriods/p115/schoolVerifications/s01";
    private const string Config = "verificationPeriods/p115/reportConfigs/c1";
    private static readonly VerificationActor Actor = new("https://identity.example.invalid",
        Guid.Parse("11111111-1111-1111-1111-111111111111"), "manager");
    private static readonly string ETag = "\"" + new string('A', 64) + "\"";
    private static readonly Guid RequestId = Guid.Parse("88888888-8888-4888-8888-888888888888");

    [Fact]
    public async Task Management_grant_for_exact_school_passes_an_immutable_config_snapshot_to_repository()
    {
        var fixture = new Fixture();
        var desired = new List<string> { Config };
        var request = NewRequest() with { DesiredReportConfigs = desired };

        var result = await fixture.Service.ChangeAsync(Actor, request);
        desired.Clear();
        fixture.Source.Reports.Clear();

        Assert.Equal(SchoolApplicabilityChangeOutcome.Success, result.Outcome);
        Assert.Equal(School, fixture.Repository.Request!.SchoolName);
        Assert.Equal([Config], fixture.Repository.Request.DesiredReportConfigs);
        Assert.NotSame(desired, fixture.Repository.Request.DesiredReportConfigs);
        Assert.Equal("data-revision-1", fixture.Repository.Source!.Reports[0].DataRevision);
        Assert.Equal(1, fixture.Repository.Calls);
    }

    [Theory]
    [InlineData(BusinessRole.School, false)]
    [InlineData(BusinessRole.Workgroup, true)]
    public async Task School_role_and_cross_school_management_grant_cannot_change_applicability(BusinessRole role, bool crossSchool)
    {
        var fixture = new Fixture();
        fixture.Access.Grants = [new(role, VerificationOperation.ChangeSchoolApplicability,
            crossSchool ? School.Replace("s01", "s02", StringComparison.Ordinal) : School, true)];

        var result = await fixture.Service.ChangeAsync(Actor, NewRequest());

        Assert.Equal(SchoolApplicabilityChangeOutcome.Denied, result.Outcome);
        Assert.Equal(0, fixture.Repository.Calls);
    }

    // Business rule (2026-11-24): administrator reasons must not contain emoji. Written as escapes.
    [Fact]
    public async Task Reason_with_emoji_is_rejected_without_entering_repository()
    {
        var fixture = new Fixture();

        var result = await fixture.Service.ChangeAsync(Actor, NewRequest() with { Reason = "\u8ABF\u6574\U0001F9EA" });

        Assert.Equal(SchoolApplicabilityChangeOutcome.InvalidRequest, result.Outcome);
        Assert.Equal(0, fixture.Repository.Calls);
    }

    [Fact]
    public async Task Cross_period_config_is_rejected_without_entering_repository()
    {
        var fixture = new Fixture();
        var request = NewRequest() with
        {
            DesiredReportConfigs = ["verificationPeriods/p114/reportConfigs/c1"]
        };

        var result = await fixture.Service.ChangeAsync(Actor, request);

        Assert.Equal(SchoolApplicabilityChangeOutcome.InvalidRequest, result.Outcome);
        Assert.Equal(0, fixture.Repository.Calls);
    }

    [Fact]
    public async Task Persistence_outage_does_not_claim_an_applicability_change()
    {
        var fixture = new Fixture();
        fixture.Repository.Unavailable = true;

        var result = await fixture.Service.ChangeAsync(Actor, NewRequest());

        Assert.Equal(SchoolApplicabilityChangeOutcome.PersistenceUnavailable, result.Outcome);
        Assert.Equal(1, fixture.Repository.Calls);
    }

    [Fact]
    public async Task Untrusted_source_binding_cannot_create_a_new_report_check()
    {
        var fixture = new Fixture();
        fixture.Source.InvalidBinding = true;

        var result = await fixture.Service.ChangeAsync(Actor, NewRequest());

        Assert.Equal(SchoolApplicabilityChangeOutcome.SourceUnavailable, result.Outcome);
        Assert.Equal(0, fixture.Repository.Calls);
    }

    [Fact]
    public async Task Committed_retry_is_returned_when_source_is_unavailable()
    {
        var fixture = new Fixture();
        fixture.Repository.Replay = true;
        fixture.Source.Unavailable = true;

        var result = await fixture.Service.ChangeAsync(Actor, NewRequest());

        Assert.Equal(SchoolApplicabilityChangeOutcome.Success, result.Outcome);
        Assert.Equal(0, fixture.Source.Calls);
        Assert.Equal(0, fixture.Repository.Calls);
    }

    private static ChangeSchoolApplicability NewRequest() => new(School, [Config], ETag,
        "期程中調整適用表冊", RequestId);

    private sealed class Fixture
    {
        public FakeAccessSource Access { get; } = new()
        {
            Grants = [new ResourceGrant(BusinessRole.Workgroup,
                VerificationOperation.ChangeSchoolApplicability, School, true)]
        };
        public RepositoryProbe Repository { get; } = new();
        public SourceProbe Source { get; } = new();
        public SchoolApplicabilityChangeService Service => new(new(Access), Source, Repository,
            new InitialSchoolAssignmentPolicy(TimeSpan.FromMinutes(5)), TimeProvider.System);
    }

    private sealed class SourceProbe : ISchoolApplicabilitySource
    {
        public bool InvalidBinding;
        public bool Unavailable;
        public int Calls;
        public List<SchoolApplicabilityReportSource> Reports { get; } = [new(Config,
            "config-etag", "c1", "data-revision-1")];
        public Task<SchoolApplicabilitySourceSnapshot?> ReadAsync(string schoolName,
            IReadOnlyList<string> desiredReportConfigs, CancellationToken cancellationToken)
        {
            Calls++;
            if (Unavailable) throw new SchoolApplicabilitySourceUnavailableException();
            if (InvalidBinding) Reports[0] = Reports[0] with { DataRevision = "" };
            return Task.FromResult<SchoolApplicabilitySourceSnapshot?>(new(School,
                "source-fixture-1", DateTimeOffset.UtcNow, Reports));
        }
    }

    private sealed class RepositoryProbe : ISchoolApplicabilityChangeRepository
    {
        public int Calls;
        public bool Unavailable;
        public bool Replay;
        public ChangeSchoolApplicability? Request;
        public SchoolApplicabilitySourceSnapshot? Source;

        public Task<SchoolApplicabilityChangeResult?> FindReplayAsync(VerificationActor actor,
            ChangeSchoolApplicability request, CancellationToken cancellationToken)
            => Task.FromResult<SchoolApplicabilityChangeResult?>(Replay
                ? new(SchoolApplicabilityChangeStatus.Replayed, Snapshot()) : null);

        public Task<SchoolApplicabilityChangeResult> ChangeAsync(VerificationActor actor,
            SchoolApplicabilityChangeWrite write, CancellationToken cancellationToken)
        {
            Calls++;
            Request = write.Request;
            Source = write.Source;
            if (Unavailable) throw new VerificationPersistenceUnavailableException();
            return Task.FromResult(new SchoolApplicabilityChangeResult(SchoolApplicabilityChangeStatus.Committed,
                Snapshot()));
        }
        private static SchoolApplicabilityChangeSnapshot Snapshot()
            => new(School, 2, 2, 1, ETag, DateTimeOffset.UtcNow);
    }
}
