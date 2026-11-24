using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Application.Progress;

namespace IP.Verification.Api.Tests;

public sealed class ReportCheckCommandTests
{
    private const string Name = "verificationPeriods/p115/schoolVerifications/s01/reportChecks/c1";
    private const string ETag = "\"AAAAAAAAAAE=\"";
    private static readonly VerificationActor Actor = new("fixture-issuer", Guid.NewGuid(), "actual-user");
    private static PreUploadCheckWrite Request(PreUploadCheckOperation operation = PreUploadCheckOperation.Respond)
        => new(new(operation, Name, ETag, operation == PreUploadCheckOperation.Respond ? "資料:1" : null,
            operation == PreUploadCheckOperation.Respond ? "問題\r\n𠮷" : null), Guid.NewGuid());

    [Theory]
    [InlineData(PreUploadCheckOperation.Respond)]
    [InlineData(PreUploadCheckOperation.Withdraw)]
    public async Task Exact_school_operation_passes_verified_actor_and_input_once(PreUploadCheckOperation operation)
    {
        var f = new Fixture(operation); var request = Request(operation);
        var result = await f.Service.ExecuteAsync(Actor, request);
        Assert.Equal(ReportCheckCommandOutcome.Success, result.Outcome); Assert.Equal(Name, result.Resource!.Name);
        Assert.Equal(Actor, f.Repo.Actor); Assert.Equal(request, f.Repo.Request); Assert.Equal(1, f.Access.Calls); Assert.Equal(1, f.Repo.Calls);
        Assert.Equal(operation == PreUploadCheckOperation.Respond ? CheckProgressState.Completed : CheckProgressState.Pending, result.Resource.State);
    }

    [Theory]
    [InlineData("admin")][InlineData("other-school")][InlineData("read")]
    [InlineData("other-period")][InlineData("inactive")][InlineData("subject")][InlineData("mixed")]
    public async Task Invalid_authorization_cannot_read_receipt_or_learn_body_validation(string variant)
    {
        var f = new Fixture(); var g = f.Access.Grants[0];
        switch (variant)
        {
            case "admin": f.Access.Grants = [g with { Role = BusinessRole.SystemAdministrator }]; break;
            case "other-school": f.Access.Schools = ["s02"]; break;
            case "read": f.Access.Grants = [g with { Operation = VerificationOperation.ReadReportCheck }]; break;
            case "other-period": f.Access.Grants = [g with { ResourceName = Name.Replace("p115", "p114") }]; break;
            case "inactive": f.Access.Grants = [g with { Active = false }]; break;
            case "subject": f.Access.ActorMutation = a => a with { Subject = Guid.NewGuid() }; break;
            case "mixed": f.Access.Grants = [g with { Role = BusinessRole.SystemAdministrator }, g with { Operation = VerificationOperation.ReadReportCheck }]; break;
        }
        var request = Request(); request = request with { Command = request.Command with { ETag = "bad", Comment = new('x', 201) } };
        Assert.Equal(ReportCheckCommandOutcome.Denied, (await f.Service.ExecuteAsync(Actor, request)).Outcome); Assert.Equal(0, f.Repo.Calls);
    }

    [Theory]
    [InlineData(PreUploadCheckOperation.Respond)]
    [InlineData(PreUploadCheckOperation.Withdraw)]
    public async Task Replay_returns_the_original_receipt(PreUploadCheckOperation op)
    {
        var f = new Fixture(op); var request = Request(op);
        var first = await f.Service.ExecuteAsync(Actor, request); f.Repo.Status = PreUploadCheckWriteStatus.Replayed;
        var replay = await f.Service.ExecuteAsync(Actor, request);
        Assert.Equal(ReportCheckCommandOutcome.Success, first.Outcome);
        Assert.Equal(first, replay);
        Assert.Equal(2, f.Access.Calls); Assert.Equal(2, f.Repo.Calls);
    }

    [Theory]
    [InlineData(PreUploadCheckOperation.Respond)]
    [InlineData(PreUploadCheckOperation.Withdraw)]
    public async Task Revoked_permission_denies_replay_before_repository(PreUploadCheckOperation op)
    {
        var f = new Fixture(op); var request = Request(op);
        var first = await f.Service.ExecuteAsync(Actor, request);
        f.Repo.Status = PreUploadCheckWriteStatus.Replayed; f.Access.Grants = [];
        var denied = await f.Service.ExecuteAsync(Actor, request);
        Assert.Equal(ReportCheckCommandOutcome.Success, first.Outcome);
        Assert.Equal(ReportCheckCommandOutcome.Denied, denied.Outcome);
        Assert.Equal(2, f.Access.Calls); Assert.Equal(1, f.Repo.Calls);
    }

    [Theory]
    [InlineData("null")][InlineData("null-command")][InlineData("operation")][InlineData("school-target")][InlineData("internal-target")][InlineData("noncanonical")]
    public async Task Malformed_target_or_operation_stops_before_access_lookup(string variant)
    {
        var f = new Fixture(); var request = Request();
        request = variant switch
        {
            "null" => null!, "null-command" => request with { Command = null! },
            "operation" => request with { Command = request.Command with { Operation = (PreUploadCheckOperation)99 } },
            "school-target" => request with { Command = request.Command with { Name = "verificationPeriods/p115/schoolVerifications/s01" } },
            "internal-target" => request with { Command = request.Command with { Name = "verificationPeriods/p115/stages/second/internalChecks/c1" } },
            _ => request with { Command = request.Command with { Name = Name.Replace("p115", "P115") } }
        };
        Assert.Equal(ReportCheckCommandOutcome.InvalidRequest, (await f.Service.ExecuteAsync(Actor, request)).Outcome);
        Assert.Equal(0, f.Access.Calls); Assert.Equal(0, f.Repo.Calls);
    }

    [Theory]
    [InlineData("etag-weak")][InlineData("data-blank")][InlineData("data-surrogate")]
    [InlineData("comment-201")][InlineData("id-version")][InlineData("id-variant")]
    [InlineData("comment-emoji")][InlineData("comment-emoji-selector")][InlineData("comment-keycap")][InlineData("comment-flag")]
    public async Task Authorized_invalid_payload_is_rejected_before_repository(string variant)
    {
        var f = new Fixture(); var request = Request(); var c = request.Command;
        request = variant switch
        {
            "etag-weak" => request with { Command = c with { ETag = "W/" + ETag } },
            "data-blank" => request with { Command = c with { DataRevision = " \t" } },
            "data-surrogate" => request with { Command = c with { DataRevision = "\ud800" } },
            "comment-201" => request with { Command = c with { Comment = string.Concat(Enumerable.Repeat("𠮷", 201)) } },
            "id-version" => request with { RequestId = Guid.Parse("11111111-1111-1111-8111-111111111111") },
            // Business rule (2026-11-24): comments must not contain emoji. Escapes keep emoji characters out of source.
            "comment-emoji" => request with { Command = c with { Comment = "\u554F\u984C\U0001F9EA" } },
            "comment-emoji-selector" => request with { Command = c with { Comment = "\u2605\uFE0F" } },
            "comment-keycap" => request with { Command = c with { Comment = "1\uFE0F\u20E3" } },
            "comment-flag" => request with { Command = c with { Comment = "\U0001F1F9\U0001F1FC" } },
            _ => request with { RequestId = Guid.Parse("11111111-1111-4111-7111-111111111111") }
        };
        Assert.Equal(ReportCheckCommandOutcome.InvalidRequest, (await f.Service.ExecuteAsync(Actor, request)).Outcome);
        Assert.Equal(1, f.Access.Calls); Assert.Equal(0, f.Repo.Calls);
    }

    [Theory]
    [InlineData(null)][InlineData("")][InlineData("  \r\n")][InlineData("e\u0301")]
    // Ordinary text symbols are not emoji: black and white stars, check marks, copyright and trademark signs.
    [InlineData("\u2605\u2606\u2713\u2714\u00A9\u2122")]
    public async Task Optional_comment_and_opaque_revision_are_preserved(string? comment)
    {
        var f = new Fixture(); var request = Request(); request = request with { RequestId = null, Command = request.Command with { Comment = comment, DataRevision = " 原始版:𠮷 " } };
        var result = await f.Service.ExecuteAsync(Actor, request);
        Assert.Equal(ReportCheckCommandOutcome.Success, result.Outcome);
        Assert.Equal(comment ?? "", f.Repo.Request!.Command.Comment); Assert.Equal(" 原始版:𠮷 ", f.Repo.Request.Command.DataRevision); Assert.Null(f.Repo.Request.RequestId);
    }

    [Fact]
    public async Task Two_hundred_unicode_scalars_in_comment_are_accepted()
    {
        var comment = string.Concat(Enumerable.Repeat("𠮷", 200));
        var f = new Fixture(); var request = Request(); request = request with { RequestId = null, Command = request.Command with { Comment = comment, DataRevision = " 原始版:𠮷 " } };
        var result = await f.Service.ExecuteAsync(Actor, request);
        Assert.Equal(ReportCheckCommandOutcome.Success, result.Outcome);
        Assert.Equal(comment, f.Repo.Request!.Command.Comment); Assert.Equal(" 原始版:𠮷 ", f.Repo.Request.Command.DataRevision); Assert.Null(f.Repo.Request.RequestId);
    }

    [Theory]
    [InlineData("comment")][InlineData("data-revision")]
    public async Task Withdraw_cannot_carry_response_content(string field)
    {
        var f = new Fixture(PreUploadCheckOperation.Withdraw); var request = Request(PreUploadCheckOperation.Withdraw);
        var command = field == "comment" ? request.Command with { Comment = "" } : request.Command with { DataRevision = "d1" };
        var result = await f.Service.ExecuteAsync(Actor, request with { Command = command });
        Assert.Equal(ReportCheckCommandOutcome.InvalidRequest, result.Outcome);
        Assert.Equal(0, f.Repo.Calls);
    }

    [Fact]
    public async Task Respond_permission_does_not_authorize_withdraw()
    {
        var f = new Fixture(PreUploadCheckOperation.Withdraw); var request = Request(PreUploadCheckOperation.Withdraw);
        f.Access.Grants = [new(BusinessRole.School, VerificationOperation.RespondReportCheck, Name, true)];
        Assert.Equal(ReportCheckCommandOutcome.Denied, (await f.Service.ExecuteAsync(Actor, request)).Outcome); Assert.Equal(0, f.Repo.Calls);
    }

    [Theory]
    [InlineData(PreUploadCheckWriteStatus.NotFound, ReportCheckCommandOutcome.NotFound)]
    [InlineData(PreUploadCheckWriteStatus.DataUnavailable, ReportCheckCommandOutcome.DataUnavailable)]
    [InlineData(PreUploadCheckWriteStatus.VersionConflict, ReportCheckCommandOutcome.VersionConflict)]
    [InlineData(PreUploadCheckWriteStatus.DataRevisionConflict, ReportCheckCommandOutcome.DataRevisionConflict)]
    [InlineData(PreUploadCheckWriteStatus.RequestIdReused, ReportCheckCommandOutcome.RequestIdReused)]
    [InlineData(PreUploadCheckWriteStatus.PeriodNotOpen, ReportCheckCommandOutcome.PeriodNotOpen)]
    [InlineData(PreUploadCheckWriteStatus.PeriodClosed, ReportCheckCommandOutcome.PeriodClosed)]
    [InlineData(PreUploadCheckWriteStatus.ReportClosed, ReportCheckCommandOutcome.ReportClosed)]
    [InlineData(PreUploadCheckWriteStatus.PostUploadPolicyRequired, ReportCheckCommandOutcome.PostUploadPolicyRequired)]
    [InlineData(PreUploadCheckWriteStatus.CheckNotCompleted, ReportCheckCommandOutcome.CheckNotCompleted)]
    public async Task Transaction_rejections_do_not_become_success_or_expose_a_resource(PreUploadCheckWriteStatus status, ReportCheckCommandOutcome expected)
    {
        var f = new Fixture(); f.Repo.Status = status; var result = await f.Service.ExecuteAsync(Actor, Request());
        Assert.Equal(expected, result.Outcome); Assert.Null(result.Resource); Assert.Equal(1, f.Repo.Calls);
    }

    [Theory]
    [InlineData("access-unavailable")][InlineData("access-crash")][InlineData("persistence-unavailable")][InlineData("persistence-crash")][InlineData("cancel")]
    public async Task Dependency_failures_and_cancellation_remain_distinct(string fault)
    {
        var f = new Fixture(); using var stop = new CancellationTokenSource();
        f.Access.Unavailable = fault == "access-unavailable"; f.Access.Crash = fault == "access-crash";
        f.Repo.OnWrite = () => { if (fault == "cancel") stop.Cancel(); if (fault == "persistence-crash") throw new InvalidOperationException("fixture"); throw new VerificationPersistenceUnavailableException(); };
        if (fault.EndsWith("crash", StringComparison.Ordinal)) await Assert.ThrowsAsync<InvalidOperationException>(() => f.Service.ExecuteAsync(Actor, Request()));
        else if (fault == "cancel") await Assert.ThrowsAnyAsync<OperationCanceledException>(() => f.Service.ExecuteAsync(Actor, Request(), stop.Token));
        else Assert.Equal(fault == "access-unavailable" ? ReportCheckCommandOutcome.AccessUnavailable : ReportCheckCommandOutcome.PersistenceUnavailable,
            (await f.Service.ExecuteAsync(Actor, Request())).Outcome);
        Assert.Equal(fault.StartsWith("access", StringComparison.Ordinal) ? 0 : 1, f.Repo.Calls);
    }

    [Fact]
    public async Task Cancellation_before_authorization_prevents_access_and_repository_entry()
    {
        var f = new Fixture(); using var stop = new CancellationTokenSource(); stop.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => f.Service.ExecuteAsync(Actor, Request(), stop.Token));
        Assert.Equal(0, f.Access.Calls); Assert.Equal(0, f.Repo.Calls);
    }

    [Fact]
    public async Task Cancellation_during_authorization_prevents_repository_entry()
    {
        var f = new Fixture();
        using var during = new CancellationTokenSource(); var service = new ReportCheckCommandService(new(new CancelAccess(during)), f.Repo);
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => service.ExecuteAsync(Actor, Request(), during.Token)); Assert.Equal(0, f.Repo.Calls);
    }

    [Theory]
    [InlineData(PreUploadCheckWriteStatus.Committed)][InlineData(PreUploadCheckWriteStatus.Replayed)]
    public async Task Late_cancellation_and_revocation_do_not_relabel_known_success(PreUploadCheckWriteStatus status)
    {
        var f = new Fixture(); using var stop = new CancellationTokenSource(); f.Repo.Status = status;
        f.Repo.OnWrite = () => { stop.Cancel(); f.Access.Grants = []; };
        Assert.Equal(ReportCheckCommandOutcome.Success, (await f.Service.ExecuteAsync(Actor, Request(), stop.Token)).Outcome); Assert.Equal(1, f.Access.Calls);
    }

    [Theory]
    [InlineData("missing")][InlineData("name")][InlineData("data")]
    [InlineData("pointer")][InlineData("actor")][InlineData("status")]
    public async Task Malformed_persisted_success_never_becomes_a_valid_response(string fault)
    {
        var f = new Fixture(); f.Repo.Fault = fault;
        await Assert.ThrowsAsync<InvalidOperationException>(() => f.Service.ExecuteAsync(Actor, Request()));
    }

    private sealed class Fixture
    {
        public FakeAccessSource Access { get; } = new(); public Repo Repo { get; } = new(); public ReportCheckCommandService Service { get; }
        public Fixture(PreUploadCheckOperation operation = PreUploadCheckOperation.Respond)
        {
            Access.Grants = [new(BusinessRole.School, operation == PreUploadCheckOperation.Respond ? VerificationOperation.RespondReportCheck : VerificationOperation.WithdrawReportCheck, Name, true)];
            Service = new(new(Access), Repo);
        }
    }
    private sealed class CancelAccess(CancellationTokenSource stop) : IAccessGrantSource
    { public Task<AccessSnapshot?> ReadAsync(VerificationActor actor, CancellationToken token) { stop.Cancel(); throw new AccessSourceUnavailableException(); } }
    private sealed class Repo : IPreUploadCheckRepository
    {
        public int Calls; public VerificationActor? Actor; public PreUploadCheckWrite? Request; public Action? OnWrite;
        public PreUploadCheckWriteStatus Status = PreUploadCheckWriteStatus.Committed; public string? Fault;
        public Task<PreUploadCheckWriteResult> ExecuteAsync(VerificationActor actor, PreUploadCheckWrite request, CancellationToken token)
        {
            token.ThrowIfCancellationRequested(); Calls++; Actor = actor; Request = request; OnWrite?.Invoke();
            var respond = request.Command.Operation == PreUploadCheckOperation.Respond;
            var resource = new ReportCheckView(Name, "verificationPeriods/p115/reportConfigs/r1", request.Command.DataRevision ?? "資料:1", 1,
                respond ? CheckProgressState.Completed : CheckProgressState.Pending, respond ? Name + "/responses/1" : null, "\"AAAAAAAAAAI=\"");
            resource = Fault switch
            {
                "name" => resource with { Name = Name.Replace("s01", "s02") },
                "data" => resource with { DataRevision = "other" },
                "pointer" => resource with { CurrentResponse = Name + "/responses/2" },
                _ => resource
            };
            var receipt = new PersistedCheckMutation(1, request.Command.Operation, resource, 2, actor, DateTimeOffset.Parse("2026-11-18T00:00:00Z"));
            receipt = Fault switch { "missing" => null,
                "actor" => receipt with { Actor = actor with { Subject = Guid.NewGuid() } }, _ => receipt };
            return Task.FromResult(new PreUploadCheckWriteResult(Fault == "status" ? (PreUploadCheckWriteStatus)99 : Status, receipt));
        }
    }
}
