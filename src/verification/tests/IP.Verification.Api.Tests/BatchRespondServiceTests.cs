using System.Text.Json;
using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Application.Progress;

namespace IP.Verification.Api.Tests;

public sealed class BatchRespondServiceTests
{
    private const string Parent = "verificationPeriods/p115/schoolVerifications/s01";
    private const string Name = Parent + "/operations/op1";
    private static readonly VerificationActor Actor = new("issuer-secret", Guid.NewGuid(), "user-secret");
    private static readonly DateTimeOffset Now = new(2026, 11, 18, 0, 0, 0, TimeSpan.Zero);
    private static BatchRespondRequest Request() => new(Parent, Guid.NewGuid(), [new(new(PreUploadCheckOperation.Respond,
        Parent + "/reportChecks/c1", "\"AAAAAAAAAAE=\"", "data1", "comment-secret"), Guid.NewGuid())]);
    private static BatchOperationSnapshot Snapshot(BatchRespondRequest r) => new(new(1, Name, 1, Actor, r,
        r.Requests.Select((x, i) => new BatchItemJournal(i, x.Command.Name, BatchItemState.Pending)).ToArray()),
        BatchOperationState.Running, Now.AddMinutes(-1), null, r.RequestId is null ? null : Now.AddDays(1), null, null);
    private static FakeAccessSource Source(BusinessRole role = BusinessRole.School) => new() { Grants = [
        new(role, VerificationOperation.BatchRespondReportChecks, Parent, true), new(role, VerificationOperation.ReadBatchOperation, Parent, true)] };
    private static BatchRespondService Service(FakeAccessSource source, Repo repo) => new(new(source), repo, new Clock());
    private sealed class Clock : TimeProvider { public override DateTimeOffset GetUtcNow() => Now; }
    private sealed class Repo : IBatchRespondRepository
    {
        public int Calls; public Action? After; public Exception? Fault;
        public BatchAdmissionStatus Admission = BatchAdmissionStatus.Created;
        public BatchJournalReadStatus Read = BatchJournalReadStatus.Found;
        public BatchOperationSnapshot? Saved; public BatchRespondRequest? Received; public VerificationActor? ReceivedActor;
        public Task<BatchAdmissionResult> AdmitAsync(VerificationActor actor, BatchRespondRequest request, CancellationToken cancellationToken = default)
        {
            Calls++; Received = request; ReceivedActor = actor; if (Fault is not null) throw Fault;
            var result = new BatchAdmissionResult(Admission, Admission is BatchAdmissionStatus.Created or BatchAdmissionStatus.Replayed ? Saved ?? Snapshot(request) : null);
            After?.Invoke(); return Task.FromResult(result);
        }
        public Task<BatchJournalReadResult> ReadAsync(string name, CancellationToken cancellationToken = default)
        {
            Calls++; if (Fault is not null) throw Fault; After?.Invoke();
            return Task.FromResult(new BatchJournalReadResult(Read, Read == BatchJournalReadStatus.Found ? Saved : null));
        }
    }

    [Theory]
    [InlineData(BusinessRole.School, BatchServiceOutcome.Success)]
    [InlineData(BusinessRole.DataProvider, BatchServiceOutcome.Denied)]
    [InlineData(BusinessRole.Workgroup, BatchServiceOutcome.Denied)]
    [InlineData(BusinessRole.SystemAdministrator, BatchServiceOutcome.Denied)]
    public async Task Only_school_admits_even_with_explicit_grant(BusinessRole role, BatchServiceOutcome expected)
    {
        var repo = new Repo(); var result = await Service(Source(role), repo).AdmitAsync(Actor, Request());
        Assert.Equal(expected, result.Outcome); Assert.Equal(expected == BatchServiceOutcome.Success ? 1 : 0, repo.Calls);
    }
    [Theory]
    [InlineData(BusinessRole.School)] [InlineData(BusinessRole.DataProvider)]
    [InlineData(BusinessRole.Workgroup)] [InlineData(BusinessRole.SystemAdministrator)]
    public async Task Explicit_parent_read_allows_current_reader_not_only_original_author(BusinessRole role)
    {
        var repo = new Repo { Saved = Snapshot(Request()) }; var reader = Actor with { Subject = Guid.NewGuid() };
        var source = Source(role); var result = await Service(source, repo).GetAsync(reader, Name);
        Assert.Equal(BatchServiceOutcome.Success, result.Outcome); Assert.Equal(2, source.Calls);
        Assert.Equal(Actor, repo.Saved.Journal.Actor);
    }
    [Theory]
    [InlineData("other-school")] [InlineData("ambiguous")] [InlineData("disabled")]
    [InlineData("wrong-parent")] [InlineData("item-grant")] [InlineData("mixed-grants")]
    [InlineData("inactive-grant")] [InlineData("actor")] [InlineData("unknown-role")]
    public async Task Invalid_authorization_denies_before_body_and_repository(string variant)
    {
        var source = Source(); var g = source.Grants[0];
        switch (variant)
        {
            case "other-school": source.Schools = ["s02"]; break;
            case "ambiguous": source.Schools = ["s01", "s02"]; break;
            case "disabled": source.Active = false; break;
            case "wrong-parent": source.Grants = [g with { ResourceName = Parent.Replace("p115", "p114") }]; break;
            case "item-grant": source.Grants = [g with { ResourceName = Parent + "/reportChecks/c1", Operation = VerificationOperation.RespondReportCheck }]; break;
            case "mixed-grants": source.Grants = [g with { Operation = VerificationOperation.ReadBatchOperation }, g with { Role = BusinessRole.Workgroup }]; break;
            case "inactive-grant": source.Grants = [g with { Active = false }]; break;
            case "actor": source.ActorMutation = a => a with { Subject = Guid.NewGuid() }; break;
            case "unknown-role": source.Grants = [g with { Role = (BusinessRole)999 }]; break;
        }
        var repo = new Repo(); var result = await Service(source, repo).AdmitAsync(Actor, Request() with { Requests = [] });
        Assert.Equal(BatchServiceOutcome.Denied, result.Outcome); Assert.Equal(0, repo.Calls);
    }
    [Theory]
    [InlineData("empty")] [InlineData("duplicate")] [InlineData("cross-school")]
    [InlineData("withdraw")] [InlineData("id")] [InlineData("unicode")]
    public async Task Malformed_structure_stops_after_current_authorization(string variant)
    {
        var r = Request(); var w = r.Requests[0];
        r = variant switch
        {
            "empty" => r with { Requests = [] }, "duplicate" => r with { Requests = [w, w] },
            "cross-school" => r with { Requests = [w with { Command = w.Command with { Name = w.Command.Name.Replace("s01", "s02") } }] },
            "withdraw" => r with { Requests = [w with { Command = w.Command with { Operation = PreUploadCheckOperation.Withdraw } }] },
            "id" => r with { RequestId = Guid.Empty },
            _ => r with { Requests = [w with { Command = w.Command with { Comment = "\ud800" } }] }
        };
        var source = Source(); var repo = new Repo();
        Assert.Equal(BatchServiceOutcome.InvalidRequest, (await Service(source, repo).AdmitAsync(Actor, r)).Outcome);
        Assert.Equal(1, source.Calls); Assert.Equal(0, repo.Calls);
    }
    [Fact]
    public async Task Individual_bad_fields_defer_to_execution_and_null_comment_normalizes()
    {
        var r = Request(); var w = r.Requests[0]; r = r with { Requests = [w with { RequestId = Guid.Empty,
            Command = w.Command with { ETag = "bad", DataRevision = null, Comment = null } }] };
        var repo = new Repo(); var result = await Service(Source(), repo).AdmitAsync(Actor, r);
        Assert.Equal(BatchServiceOutcome.Success, result.Outcome); Assert.Equal("", repo.Received!.Requests[0].Command.Comment);
        Assert.Equal(Guid.Empty, repo.Received.Requests[0].RequestId); Assert.Equal(Actor, repo.ReceivedActor);
        Assert.Null(r.Requests[0].Command.Comment);
    }
    [Theory]
    [InlineData(BatchAdmissionStatus.Replayed)] [InlineData(BatchAdmissionStatus.ParentNotFound)]
    [InlineData(BatchAdmissionStatus.RequestIdReused)] [InlineData(BatchAdmissionStatus.DataUnavailable)]
    [InlineData(BatchAdmissionStatus.InvalidRequest)]
    public async Task Revocation_after_noncreated_admission_hides_result(BatchAdmissionStatus status)
    {
        var source = Source(); var repo = new Repo { Admission = status, After = () => source.Grants = [] };
        var result = await Service(source, repo).AdmitAsync(Actor, Request());
        Assert.Equal(BatchServiceOutcome.Denied, result.Outcome); Assert.Null(result.Operation); Assert.Equal(2, source.Calls);
    }
    [Theory]
    [InlineData(BatchJournalReadStatus.Found)] [InlineData(BatchJournalReadStatus.NotFound)] [InlineData(BatchJournalReadStatus.DataUnavailable)]
    public async Task Read_rechecks_permission_even_for_absence(BatchJournalReadStatus status)
    {
        var source = Source(); var repo = new Repo { Read = status, Saved = Snapshot(Request()), After = () => source.Grants = [] };
        Assert.Equal(BatchServiceOutcome.Denied, (await Service(source, repo).GetAsync(Actor, Name)).Outcome);
        Assert.Equal(2, source.Calls);
    }
    [Fact]
    public async Task Known_created_commit_survives_late_cancel_and_revoke()
    {
        using var ct = new CancellationTokenSource(); var source = Source();
        var repo = new Repo { After = () => { source.Grants = []; ct.Cancel(); } };
        var result = await Service(source, repo).AdmitAsync(Actor, Request(), ct.Token);
        Assert.Equal(BatchServiceOutcome.Success, result.Outcome); Assert.Equal(1, source.Calls);
    }
    [Theory]
    [InlineData(false)] [InlineData(true)]
    public async Task Replay_and_read_honor_late_cancellation(bool read)
    {
        using var ct = new CancellationTokenSource(); var repo = new Repo { Saved = Snapshot(Request()), Admission = BatchAdmissionStatus.Replayed, After = ct.Cancel };
        var service = Service(Source(), repo);
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => read ? service.GetAsync(Actor, Name, ct.Token) : service.AdmitAsync(Actor, Request(), ct.Token));
    }
    [Theory]
    [InlineData(false)] [InlineData(true)]
    public async Task Precancel_stops_all_access(bool read)
    {
        using var ct = new CancellationTokenSource(); ct.Cancel(); var source = Source(); var repo = new Repo(); var service = Service(source, repo);
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => read ? service.GetAsync(Actor, Name, ct.Token) : service.AdmitAsync(Actor, Request(), ct.Token));
        Assert.Equal(0, source.Calls); Assert.Equal(0, repo.Calls);
    }
    [Fact]
    public async Task Same_subject_replay_keeps_original_legacy_mapping_and_safe_projection()
    {
        var r = Request(); var repo = new Repo { Admission = BatchAdmissionStatus.Replayed, Saved = Snapshot(r) };
        var result = await Service(Source(), repo).AdmitAsync(Actor with { LegacyUserKey = "remapped" }, r);
        Assert.Equal(BatchServiceOutcome.Success, result.Outcome); Assert.True(result.Replayed);
        var json = JsonSerializer.Serialize(result); Assert.DoesNotContain("secret", json); Assert.DoesNotContain("RequestId", json);
        Assert.Equal(1, result.Operation!.PendingCount); Assert.False(result.Operation.Done);
    }
    [Theory]
    [InlineData("name")] [InlineData("actor")] [InlineData("payload")]
    public async Task Invalid_created_receipt_throws_without_claiming_rollback(string variant)
    {
        var r = Request(); var saved = Snapshot(r); var j = saved.Journal;
        j = variant switch { "name" => j with { Name = Name.Replace("s01", "s02") }, "actor" => j with { Actor = Actor with { LegacyUserKey = "wrong" } },
            _ => j with { Request = r with { RequestId = Guid.NewGuid() } } };
        var repo = new Repo { Saved = saved with { Journal = j } };
        await Assert.ThrowsAsync<InvalidOperationException>(() => Service(Source(), repo).AdmitAsync(Actor, r));
    }
    [Theory]
    [InlineData("future")] [InlineData("premature-complete")] [InlineData("expiry")]
    [InlineData("retention")] [InlineData("unknown-state")] [InlineData("wrong-name")]
    [InlineData("null-comment")] [InlineData("bad-error")]
    public async Task Invalid_read_snapshot_fails_closed(string variant)
    {
        var saved = Snapshot(Request());
        saved = variant switch
        {
            "future" => saved with { CreateTime = Now.AddHours(1) },
            "premature-complete" => saved with { State = BatchOperationState.Completed, CompleteTime = Now },
            "expiry" => saved with { RequestIdExpiresAt = null },
            "retention" => saved with { RetainUntil = Now.AddDays(1) },
            "unknown-state" => saved with { State = (BatchOperationState)999 },
            "wrong-name" => saved with { Journal = saved.Journal with { Name = Name.Replace("op1", "op2") } },
            "null-comment" => saved with { Journal = saved.Journal with { Request = saved.Journal.Request with { Requests = [saved.Journal.Request.Requests[0] with { Command = saved.Journal.Request.Requests[0].Command with { Comment = null } }] } } },
            _ => saved with { State = BatchOperationState.Failed, CompleteTime = Now, Error = new((BatchOperationFailureKind)999) }
        };
        var result = await Service(Source(), new Repo { Saved = saved }).GetAsync(Actor, Name);
        Assert.Equal(BatchServiceOutcome.DataUnavailable, result.Outcome); Assert.Null(result.Operation);
    }
    [Theory]
    [InlineData(false)] [InlineData(true)]
    public async Task Terminal_counts_keep_original_index_and_safe_success_resource(bool operationFailure)
    {
        var r = Request(); r = r with { Requests = Enumerable.Range(0, 10).Select(i => r.Requests[0] with { Command = r.Requests[0].Command with { Name = Parent + "/reportChecks/c" + i } }).ToArray() };
        var items = r.Requests.Select((w, i) => i == 3
            ? new BatchItemJournal(i, w.Command.Name, operationFailure ? BatchItemState.Running : BatchItemState.Failed,
                operationFailure ? Guid.NewGuid() : null, Failure: operationFailure ? null : BatchItemFailure.StorageRolledBack)
            : new BatchItemJournal(i, w.Command.Name, BatchItemState.Succeeded, Success: new(1, PreUploadCheckOperation.Respond,
                new(w.Command.Name, "verificationPeriods/p115/reportConfigs/r1", "data1", 1, CheckProgressState.Completed,
                    w.Command.Name + "/responses/1", "\"AAAAAAAAAAI=\""), 2, Actor, Now.AddMinutes(-2)))).ToArray();
        var saved = Snapshot(r) with { State = operationFailure ? BatchOperationState.Failed : BatchOperationState.Completed,
            CompleteTime = Now, Error = operationFailure ? new(BatchOperationFailureKind.Unavailable) : null };
        saved = saved with { Journal = saved.Journal with { Items = items } };
        var result = await Service(Source(), new Repo { Saved = saved }).GetAsync(Actor, Name);
        Assert.Equal(BatchServiceOutcome.Success, result.Outcome); var view = result.Operation!;
        Assert.True(view.Done); Assert.Equal(10, view.TotalCount); Assert.Equal(9, view.SucceededCount);
        Assert.Equal(operationFailure ? 0 : 1, view.FailedCount); Assert.Equal(operationFailure ? 1 : 0, view.PendingCount);
        Assert.Equal(Enumerable.Range(0, 10).Where(i => i != 3), view.SuccessfulResults.Select(x => x.Index));
        Assert.Equal(items[3].State, view.Items[3].State); Assert.DoesNotContain("secret", JsonSerializer.Serialize(view));
    }
    [Theory]
    [InlineData(BatchAdmissionStatus.InvalidRequest, BatchServiceOutcome.InvalidRequest)]
    [InlineData(BatchAdmissionStatus.ParentNotFound, BatchServiceOutcome.NotFound)]
    [InlineData(BatchAdmissionStatus.RequestIdReused, BatchServiceOutcome.RequestIdReused)]
    [InlineData(BatchAdmissionStatus.DataUnavailable, BatchServiceOutcome.DataUnavailable)]
    public async Task Known_admission_failures_are_distinct(BatchAdmissionStatus status, BatchServiceOutcome expected)
    {
        Assert.Equal(expected, (await Service(Source(), new Repo { Admission = status }).AdmitAsync(Actor, Request())).Outcome);
    }
    [Theory]
    [InlineData(false)] [InlineData(true)]
    public async Task Known_dependency_outage_is_safe_and_unexpected_exception_propagates(bool read)
    {
        var source = Source(); var repo = new Repo(); var service = Service(source, repo);
        Task<BatchServiceResult> Run() => read ? service.GetAsync(Actor, Name) : service.AdmitAsync(Actor, Request());
        source.Unavailable = true; Assert.Equal(BatchServiceOutcome.AccessUnavailable, (await Run()).Outcome); Assert.Equal(0, repo.Calls);
        source.Unavailable = false; repo.Fault = new VerificationPersistenceUnavailableException();
        Assert.Equal(BatchServiceOutcome.PersistenceUnavailable, (await Run()).Outcome);
        repo.Fault = new InvalidOperationException("unexpected"); await Assert.ThrowsAsync<InvalidOperationException>(Run);
    }
}
