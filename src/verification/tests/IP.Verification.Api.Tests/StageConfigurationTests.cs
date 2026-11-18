using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Catalog;
using IP.Verification.Application.Persistence;
using IP.Verification.Contracts;

namespace IP.Verification.Api.Tests;

public sealed class StageConfigurationTests
{
    private const string Parent = "verificationPeriods/p115";
    private const string Name = Parent + "/stages/first";
    private static readonly VerificationActor Actor = new("https://identity.example.invalid", Guid.NewGuid(), "user1");
    private static CreateVerificationStage Request(string stage = "first") => new(Parent, stage,
        new DateTimeOffset(2027, 1, 1, 8, 0, 0, TimeSpan.FromHours(8)),
        new DateTimeOffset(2027, 2, 1, 8, 0, 0, TimeSpan.FromHours(8)), Guid.NewGuid());
    private static StageSnapshot Snapshot(string name = Name) => new(name, Request().OpenTime.ToUniversalTime(),
        Request().CloseTime.ToUniversalTime(), "\"AAAAAAAAAAE=\"", null);

    [Theory]
    [InlineData("first")]
    [InlineData("second")]
    public async Task Initial_policy_uses_explicit_instants_and_trusted_actor_and_period_revision(string stage)
    {
        var f = new Fixture(); var request = Request(stage);
        var result = await f.Service.CreateAsync(Actor, request);
        Assert.Equal(StageOutcome.Success, result.Outcome); Assert.Equal(1, f.Repo.Writes);
        Assert.Equal(Actor, f.Repo.Actor); Assert.Equal("period-v1", f.Repo.Revision);
        Assert.Equal(Parent + "/stages/" + stage, result.Resource!.Name);
        Assert.Equal(TimeSpan.Zero, f.Repo.Write!.OpenTime.Offset); Assert.Equal(TimeSpan.Zero, f.Repo.Write.CloseTime.Offset);
        Assert.Equal(request.OpenTime, result.Resource.OpenTime); Assert.Equal(request.CloseTime, result.Resource.CloseTime);
        Assert.Equal(request.RequestId, f.Repo.Write.RequestId);
    }

    [Theory]
    [InlineData("none", StageOutcome.Denied)]
    [InlineData("school", StageOutcome.Denied)]
    [InlineData("read-only", StageOutcome.Denied)]
    [InlineData("other-period", StageOutcome.Denied)]
    [InlineData("inactive", StageOutcome.Denied)]
    [InlineData("actor-mismatch", StageOutcome.Denied)]
    [InlineData("unavailable", StageOutcome.AccessUnavailable)]
    public async Task Create_denial_precedes_catalog_receipt_and_write(string variant, StageOutcome expected)
    {
        var f = new Fixture(); var grant = f.Access.Grants[0];
        switch (variant)
        {
            case "none": f.Access.Grants = []; break;
            case "school": f.Access.Grants = [grant with { Role = BusinessRole.School }]; break;
            case "read-only": f.Access.Grants = [grant with { Operation = VerificationOperation.ReadVerificationStage, ResourceName = Name }]; break;
            case "other-period": f.Access.Grants = [grant with { ResourceName = "verificationPeriods/other" }]; break;
            case "inactive": f.Access.Active = false; break;
            case "actor-mismatch": f.Access.ActorMutation = a => a with { LegacyUserKey = "other" }; break;
            case "unavailable": f.Access.Unavailable = true; break;
        }
        Assert.Equal(expected, (await f.Service.CreateAsync(Actor, Request())).Outcome);
        Assert.Equal(0, f.Catalog.Calls); Assert.Equal(0, f.Repo.ReceiptReads); Assert.Equal(0, f.Repo.Writes);
    }

    [Theory]
    [InlineData("parent")]
    [InlineData("third")]
    [InlineData("case")]
    [InlineData("path")]
    [InlineData("equal")]
    [InlineData("reversed")]
    [InlineData("same-instant-offset")]
    [InlineData("request-id")]
    public async Task Invalid_policy_never_reaches_catalog_or_repository(string variant)
    {
        var f = new Fixture(); var request = Request();
        request = variant switch
        {
            "parent" => request with { Parent = Name }, "third" => request with { StageId = "third" },
            "case" => request with { StageId = "First" }, "path" => request with { StageId = "first/extra" },
            "equal" => request with { CloseTime = request.OpenTime },
            "reversed" => request with { CloseTime = request.OpenTime.AddTicks(-1) },
            "same-instant-offset" => request with { CloseTime = request.OpenTime.ToUniversalTime() },
            _ => request with { RequestId = Guid.Empty }
        };
        Assert.Equal(StageOutcome.InvalidRequest, (await f.Service.CreateAsync(Actor, request)).Outcome);
        Assert.Equal(0, f.Catalog.Calls); Assert.Equal(0, f.Repo.ReceiptReads); Assert.Equal(0, f.Repo.Writes);
    }

    [Theory]
    [InlineData("missing", StageOutcome.CatalogNotFound)]
    [InlineData("unavailable", StageOutcome.CatalogUnavailable)]
    [InlineData("wrong-period", StageOutcome.CatalogUnavailable)]
    [InlineData("no-revision", StageOutcome.CatalogUnavailable)]
    [InlineData("inactive", StageOutcome.CatalogIneligible)]
    public async Task Catalog_binding_and_eligibility_are_required_for_new_policy(string variant, StageOutcome expected)
    {
        var f = new Fixture(); f.Catalog.Variant = variant;
        Assert.Equal(expected, (await f.Service.CreateAsync(Actor, Request())).Outcome); Assert.Equal(0, f.Repo.Writes);
    }

    [Theory]
    [InlineData(StageCreateStatus.Replayed, StageOutcome.Success)]
    [InlineData(StageCreateStatus.RequestIdReused, StageOutcome.RequestIdReused)]
    public async Task Receipt_is_resolved_after_current_auth_before_catalog(StageCreateStatus status, StageOutcome expected)
    {
        var f = new Fixture(); f.Repo.Replay = new(status, status == StageCreateStatus.Replayed ? Snapshot() : null);
        f.Catalog.Variant = "unavailable";
        Assert.Equal(expected, (await f.Service.CreateAsync(Actor, Request())).Outcome);
        Assert.Equal(0, f.Catalog.Calls); Assert.Equal(0, f.Repo.Writes);
        f.Access.Grants = [];
        Assert.Equal(StageOutcome.Denied, (await f.Service.CreateAsync(Actor, Request())).Outcome);
        Assert.Equal(1, f.Repo.ReceiptReads);
    }

    [Theory]
    [InlineData(false, StageOutcome.Denied)]
    [InlineData(true, StageOutcome.AlreadyExists)]
    public async Task Existing_policy_is_not_overwritten_and_conflict_requires_read_capability(bool canRead, StageOutcome expected)
    {
        var f = new Fixture(); f.Repo.Result = new(StageCreateStatus.AlreadyExists, Snapshot());
        if (canRead) f.Access.Grants = [.. f.Access.Grants, new(BusinessRole.SystemAdministrator, VerificationOperation.ReadVerificationStage, Name, true)];
        var result = await f.Service.CreateAsync(Actor, Request() with { CloseTime = Request().CloseTime.AddDays(1) });
        Assert.Equal(expected, result.Outcome); Assert.Null(result.Resource); Assert.Equal(1, f.Repo.Writes);
        // The repository contract is insert-only. Actual SQL immutability is verified in the later persistence round.
    }

    [Theory]
    [InlineData("wrong-result")]
    [InlineData("missing-result")]
    [InlineData("invalid-receipt-status")]
    public async Task Broken_repository_contract_is_never_a_success(string variant)
    {
        var f = new Fixture();
        if (variant == "invalid-receipt-status") f.Repo.Replay = new(StageCreateStatus.Committed, Snapshot());
        else f.Repo.Result = new(StageCreateStatus.Committed, variant == "wrong-result" ? Snapshot(Parent + "/stages/second") : null);
        await Assert.ThrowsAsync<InvalidOperationException>(() => f.Service.CreateAsync(Actor, Request()));
    }

    [Theory]
    [InlineData("receipt")]
    [InlineData("create")]
    [InlineData("read")]
    public async Task Storage_unavailable_is_typed_and_never_fabricates_policy(string point)
    {
        var f = new Fixture(); f.Repo.UnavailableAt = point;
        f.Access.Grants = [.. f.Access.Grants, new(BusinessRole.Workgroup, VerificationOperation.ReadVerificationStage, Name, true)];
        var result = point == "read" ? await f.Service.GetAsync(Actor, Name) : await f.Service.CreateAsync(Actor, Request());
        Assert.Equal(StageOutcome.PersistenceUnavailable, result.Outcome); Assert.Null(result.Resource);
    }

    [Theory]
    [InlineData(BusinessRole.School, "first", true)]
    [InlineData(BusinessRole.School, "second", false)]
    [InlineData(BusinessRole.Workgroup, "second", true)]
    [InlineData(BusinessRole.DataProvider, "first", true)]
    [InlineData(BusinessRole.SystemAdministrator, "second", true)]
    public async Task Get_requires_exact_read_assignment_and_school_cannot_read_internal_stage(BusinessRole role, string stage, bool allowed)
    {
        var f = new Fixture(); var name = Parent + "/stages/" + stage;
        f.Access.Grants = [new(role, VerificationOperation.ReadVerificationStage, name, true)]; f.Repo.ReadResult = Snapshot(name);
        Assert.Equal(allowed ? StageOutcome.Success : StageOutcome.Denied, (await f.Service.GetAsync(Actor, name)).Outcome);
        Assert.Equal(allowed ? 1 : 0, f.Repo.Reads); Assert.Equal(0, f.Catalog.Calls);
    }

    [Theory]
    [InlineData("create-only")]
    [InlineData("other-period")]
    [InlineData("other-stage")]
    [InlineData("no-school")]
    [InlineData("ambiguous-school")]
    [InlineData("school-path")]
    public async Task Read_denial_never_discloses_missing_policy(string variant)
    {
        var f = new Fixture();
        if (variant != "create-only") f.Access.Grants = [new(BusinessRole.School, VerificationOperation.ReadVerificationStage,
            variant == "other-period" ? Name.Replace("p115", "p114") : variant == "other-stage" ? Name.Replace("first", "second") : Name, true)];
        if (variant == "no-school") f.Access.Schools = [];
        if (variant == "ambiguous-school") f.Access.Schools = ["s01", "s02"];
        if (variant == "school-path") f.Access.Schools = ["s01/reportChecks/r1"];
        Assert.Equal(StageOutcome.Denied, (await f.Service.GetAsync(Actor, Name)).Outcome); Assert.Equal(0, f.Repo.Reads);
    }

    [Fact]
    public async Task Authorized_missing_read_returns_not_found_without_catalog_or_write()
    {
        var f = new Fixture(); f.Access.Grants = [new(BusinessRole.Workgroup, VerificationOperation.ReadVerificationStage, Name, true)];
        Assert.Equal(StageOutcome.NotFound, (await f.Service.GetAsync(Actor, Name)).Outcome);
        Assert.Equal(1, f.Repo.Reads); Assert.Equal(0, f.Catalog.Calls); Assert.Equal(0, f.Repo.Writes);
    }

    [Fact]
    public async Task Cancellation_does_not_create_or_become_success()
    {
        var f = new Fixture(); using var cts = new CancellationTokenSource(); cts.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => f.Service.CreateAsync(Actor, Request(), cts.Token));
        Assert.Equal(0, f.Catalog.Calls); Assert.Equal(0, f.Repo.Writes);
    }

    [Fact]
    public async Task Unconfigured_period_catalog_refuses_to_infer_dates_or_eligibility()
        => await Assert.ThrowsAsync<CatalogUnavailableException>(() => new UnconfiguredPeriodCatalog().FindAsync(Parent, default));

    [Theory]
    [InlineData(Name, true)]
    [InlineData(Parent + "/stages/second", true)]
    [InlineData(Parent + "/stages/third", false)]
    [InlineData(Parent + "/stages/First", false)]
    [InlineData(Parent + "/stages/%66irst", false)]
    [InlineData(Parent + "/stages/first/extra", false)]
    [InlineData("verificationPeriods/P115/stages/first", false)]
    public void Fixed_stage_names_are_canonical(string name, bool valid)
        => Assert.Equal(valid, VerificationStageName.TryParse(name, out _));

    [Theory]
    [InlineData(BusinessRole.Workgroup)]
    [InlineData(BusinessRole.DataProvider)]
    public async Task Management_is_an_explicit_capability_not_an_administrator_role_requirement(BusinessRole role)
    {
        var f = new Fixture(); f.Access.Grants = [f.Access.Grants[0] with { Role = role }];
        Assert.Equal(StageOutcome.Success, (await f.Service.CreateAsync(Actor, Request() with { RequestId = null })).Outcome);
        Assert.Null(f.Repo.Write!.RequestId);
    }

    [Theory]
    [InlineData(Parent)]
    [InlineData(Parent + "/stages/third")]
    public async Task Invalid_get_target_does_not_query_access_or_storage(string name)
    {
        var f = new Fixture();
        Assert.Equal(StageOutcome.InvalidRequest, (await f.Service.GetAsync(Actor, name)).Outcome);
        Assert.Equal(0, f.Access.Calls); Assert.Equal(0, f.Repo.Reads);
    }

    [Theory]
    [InlineData("wrong-name")]
    [InlineData("equal-times")]
    [InlineData("no-etag")]
    public async Task Corrupt_read_snapshot_is_not_returned_as_valid_policy(string variant)
    {
        var f = new Fixture(); f.Access.Grants = [new(BusinessRole.Workgroup, VerificationOperation.ReadVerificationStage, Name, true)];
        var snapshot = Snapshot();
        f.Repo.ReadResult = variant switch
        {
            "wrong-name" => snapshot with { Name = "verificationPeriods/other/stages/first" },
            "equal-times" => snapshot with { CloseTime = snapshot.OpenTime },
            _ => snapshot with { ETag = " " }
        };
        await Assert.ThrowsAsync<InvalidOperationException>(() => f.Service.GetAsync(Actor, Name));
    }

    [Fact]
    public async Task Repository_cannot_substitute_different_policy_in_success_receipt()
    {
        var f = new Fixture(); f.Repo.Replay = new(StageCreateStatus.Replayed, Snapshot() with { CloseTime = Request().CloseTime.AddDays(1) });
        await Assert.ThrowsAsync<InvalidOperationException>(() => f.Service.CreateAsync(Actor, Request()));
    }

    private sealed class Fixture
    {
        public FakeAccessSource Access { get; } = new() { Grants = [new(BusinessRole.SystemAdministrator, VerificationOperation.CreateVerificationStage, Parent, true)] };
        public CatalogProbe Catalog { get; } = new();
        public RepositoryProbe Repo { get; } = new();
        public StageConfigurationService Service => new(new(Access), Catalog, Repo);
    }
    private sealed class CatalogProbe : IPeriodCatalog
    {
        public string Variant = "ok"; public int Calls;
        public Task<PeriodCatalogEntry?> FindAsync(string periodName, CancellationToken cancellationToken)
        {
            Calls++; if (Variant == "unavailable") throw new CatalogUnavailableException();
            return Task.FromResult<PeriodCatalogEntry?>(Variant == "missing" ? null :
                new(Variant == "wrong-period" ? "verificationPeriods/other" : periodName, Variant == "no-revision" ? " " : "period-v1", Variant != "inactive"));
        }
    }
    private sealed class RepositoryProbe : IStageRepository
    {
        public int Writes; public int Reads; public int ReceiptReads;
        public VerificationActor? Actor; public StageCreationWrite? Write; public string? Revision;
        public StageCreateResult? Replay; public StageCreateResult? Result; public StageSnapshot? ReadResult;
        public string? UnavailableAt;
        public Task<StageSnapshot?> ReadAsync(string name, CancellationToken cancellationToken)
        { Reads++; if (UnavailableAt == "read") throw new VerificationPersistenceUnavailableException(); return Task.FromResult(ReadResult); }
        public Task<StageCreateResult?> FindReplayAsync(VerificationActor actor, StageCreationWrite request, CancellationToken cancellationToken)
        { ReceiptReads++; if (UnavailableAt == "receipt") throw new VerificationPersistenceUnavailableException(); return Task.FromResult(Replay); }
        public Task<StageCreateResult> CreateAsync(VerificationActor actor, StageCreationWrite request, string catalogRevision, CancellationToken cancellationToken)
        {
            Writes++; if (UnavailableAt == "create") throw new VerificationPersistenceUnavailableException();
            Actor = actor; Write = request; Revision = catalogRevision;
            return Task.FromResult(Result ?? new(StageCreateStatus.Committed, new(request.Name, request.OpenTime, request.CloseTime, "\"AAAAAAAAAAE=\"", DateTimeOffset.UtcNow)));
        }
    }
}
