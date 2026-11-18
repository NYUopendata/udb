using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Application.Progress;

namespace IP.Verification.Api.Tests;

public sealed class BatchRespondRecoveryTests
{
    private const string Parent = "verificationPeriods/p1/schoolVerifications/s1";
    private const string Operation = Parent + "/operations/op-1";
    private static readonly VerificationActor Actor = new("fixture-issuer", Guid.Parse("31203c36-d203-4a3e-9102-3589000cfa12"), "school-user");
    private static readonly DateTimeOffset Time = DateTimeOffset.Parse("2026-11-18T10:00:00Z");
    private const string Before = "\"AAAAAAAAAAE=\"";
    private const string After = "\"AAAAAAAAAAI=\"";
    private static string Name(int i) => Parent + "/reportChecks/c" + i;
    private static BatchRespondJournal Journal(int count = 10) => new(1, Operation, 7, Actor,
        new(Parent, Guid.NewGuid(), Enumerable.Range(0, count).Select(i => new PreUploadCheckWrite(
            new(PreUploadCheckOperation.Respond, Name(i), Before, "data:1", i == 0 ? "問題仍視為完成" : ""), Guid.NewGuid())).ToArray()),
        Enumerable.Range(0, count).Select(i => new BatchItemJournal(i, Name(i), BatchItemState.Pending)).ToArray());
    private static PersistedCheckMutation Receipt(int i) => new(1, PreUploadCheckOperation.Respond,
        new(Name(i), "verificationPeriods/p1/reportConfigs/r1", "data:1", 1, CheckProgressState.Completed,
            Name(i) + "/responses/1", After), i + 2, Actor, Time);
    private static BatchRespondJournal With(BatchRespondJournal journal, int i, BatchItemJournal item)
        => journal with { Items = journal.Items.Select(x => x.Index == i ? item : x).ToArray() };
    private static BatchRespondJournal Success(BatchRespondJournal journal, int i)
        => With(journal, i, new(i, Name(i), BatchItemState.Succeeded, Success: Receipt(i)));
    private static BatchRespondJournal Running(BatchRespondJournal journal, int i)
        => With(journal, i, new(i, Name(i), BatchItemState.Running, Guid.NewGuid()));
    private static BatchItemReconciliation Evidence(BatchRespondJournal journal, int i, BatchReconciliationOutcome outcome,
        PersistedCheckMutation? receipt = null, BatchItemFailure? failure = null)
        => new(journal.Name, i, journal.Items[i].AttemptId!.Value, outcome, receipt, failure);
    private static BatchRecoveryPlan Plan(BatchRespondJournal j, params BatchItemReconciliation[] evidence)
    {
        var decision = BatchRespondRecoveryPolicy.Evaluate(j, evidence);
        Assert.Equal(BatchRecoveryOutcome.Valid, decision.Outcome); return Assert.IsType<BatchRecoveryPlan>(decision.Plan);
    }
    private static void Corrupt(BatchRespondJournal j, params BatchItemReconciliation[] evidence)
    {
        var decision = BatchRespondRecoveryPolicy.Evaluate(j, evidence);
        Assert.Equal(BatchRecoveryOutcome.JournalCorrupt, decision.Outcome); Assert.Null(decision.Plan);
    }

    [Fact]
    public void Ten_selected_checks_recover_nine_success_one_failure_at_original_index_without_reexecution()
    {
        var j = Journal(); for (var i = 0; i < 10; i++) if (i != 3) j = Success(j, i);
        j = With(j, 3, new(3, Name(3), BatchItemState.Failed, Failure: BatchItemFailure.StorageRolledBack));
        var p = Plan(j);
        Assert.Equal(Operation, p.OperationName); Assert.Equal(7, p.ExpectedRevision);
        Assert.Equal((9, 1, 0, true), (p.SucceededCount, p.FailedCount, p.PendingCount, p.NormallyCompleted));
        Assert.Equal(BatchItemFailure.StorageRolledBack, p.Items[3].Failure);
        Assert.Equal(Enumerable.Range(0, 10), p.Items.Select(x => x.Index));
        Assert.Empty(p.RevalidateBeforeExecution); Assert.Empty(p.AwaitReconciliation);
        Assert.Equal(j.Items, p.Items); Assert.Equal(Receipt(0), p.Items[0].Success);
    }
    [Fact]
    public void Confirmed_success_remains_historical_after_later_withdrawal_and_only_pending_revalidates()
    {
        var j = Success(Journal(2), 0);
        // Current table is legitimately Pending after withdrawal. Recovery has no current-state input:
        // the durable success, not the current table, decides whether an item may run again.
        var currentAfterWithdrawal = Receipt(0).Resource with { State = CheckProgressState.Pending, CurrentResponse = null };
        var p = Plan(j);
        Assert.Equal(CheckProgressState.Pending, currentAfterWithdrawal.State);
        Assert.Equal(CheckProgressState.Completed, p.Items[0].Success!.Resource.State);
        Assert.Equal(new[] { 1 }, p.RevalidateBeforeExecution); Assert.Equal(1, p.PendingCount); Assert.False(p.NormallyCompleted);
        // The plan cannot assert that pending work is still authorized/open. Execution must recheck.
        Assert.Equal(BatchItemState.Pending, p.Items[1].State);
    }
    [Fact]
    public void New_batch_runs_exact_selected_indices_in_original_order_and_preserves_input()
    {
        var j = Journal(3); var original = j.Items.ToArray(); var p = Plan(j);
        Assert.Equal(new[] { 0, 1, 2 }, p.RevalidateBeforeExecution); Assert.Equal(original, j.Items);
        Assert.Equal((0, 0, 3, false), (p.SucceededCount, p.FailedCount, p.PendingCount, p.NormallyCompleted));
    }
    [Theory]
    [InlineData(false)] [InlineData(true)]
    public void Missing_or_explicit_unknown_evidence_holds_only_running_item_and_does_not_fake_failure(bool explicitUnknown)
    {
        var j = Running(Success(Journal(3), 0), 1);
        var p = explicitUnknown ? Plan(j, Evidence(j, 1, BatchReconciliationOutcome.Unknown)) : Plan(j);
        Assert.Equal(new[] { 2 }, p.RevalidateBeforeExecution); Assert.Equal(new[] { 1 }, p.AwaitReconciliation);
        Assert.Equal((1, 0, 2, false), (p.SucceededCount, p.FailedCount, p.PendingCount, p.NormallyCompleted));
        Assert.Equal(j.Items[1], p.Items[1]); Assert.Null(p.Items[1].Failure);
    }
    [Fact]
    public void Committed_attempt_restores_original_receipt_without_replaying_even_if_receipt_cache_expired()
    {
        var j = Running(Journal(2), 0); var oldReceipt = Receipt(0) with { UpdateTime = Time.AddYears(-2) };
        var p = Plan(j, Evidence(j, 0, BatchReconciliationOutcome.Committed, oldReceipt));
        Assert.Equal(oldReceipt, p.Items[0].Success); Assert.Null(p.Items[0].AttemptId);
        Assert.Equal(new[] { 1 }, p.RevalidateBeforeExecution); Assert.Empty(p.AwaitReconciliation);
        Assert.Equal(BatchItemState.Running, j.Items[0].State); // pure planning, no ledger mutation
        var persisted = j with { Revision = 8, Items = p.Items };
        Assert.Equal(new[] { 1 }, Plan(persisted).RevalidateBeforeExecution);
    }
    [Fact]
    public void Fenced_proof_of_no_commit_returns_only_that_attempt_to_pending_for_current_validation()
    {
        var j = Running(Success(Journal(2), 0), 1); var p = Plan(j, Evidence(j, 1, BatchReconciliationOutcome.NotCommitted));
        Assert.Equal(new[] { 1 }, p.RevalidateBeforeExecution); Assert.Empty(p.AwaitReconciliation);
        Assert.Equal(BatchItemState.Pending, p.Items[1].State); Assert.Null(p.Items[1].AttemptId);
        Assert.Equal(1, p.SucceededCount); Assert.False(p.NormallyCompleted);
    }
    [Fact]
    public void Confirmed_failed_attempt_is_terminal_while_other_items_can_continue()
    {
        var j = Running(Journal(2), 0); var p = Plan(j, Evidence(j, 0, BatchReconciliationOutcome.Failed, failure: BatchItemFailure.StorageRolledBack));
        Assert.Equal(new[] { 1 }, p.RevalidateBeforeExecution); Assert.Equal(1, p.FailedCount);
        Assert.Equal(BatchItemState.Failed, p.Items[0].State); Assert.Equal(BatchItemFailure.StorageRolledBack, p.Items[0].Failure);
    }
    [Theory]
    [InlineData(BatchItemFailure.InvalidRequest)] [InlineData(BatchItemFailure.Denied)] [InlineData(BatchItemFailure.AccessUnavailable)]
    [InlineData(BatchItemFailure.NotFound)] [InlineData(BatchItemFailure.DataUnavailable)] [InlineData(BatchItemFailure.VersionConflict)]
    [InlineData(BatchItemFailure.DataRevisionConflict)] [InlineData(BatchItemFailure.RequestIdReused)] [InlineData(BatchItemFailure.PeriodNotOpen)]
    [InlineData(BatchItemFailure.PeriodClosed)] [InlineData(BatchItemFailure.ReportClosed)] [InlineData(BatchItemFailure.PostUploadPolicyRequired)]
    [InlineData(BatchItemFailure.StorageRolledBack)]
    public void All_failed_is_normal_completion_and_never_retries_previous_failure(BatchItemFailure failure)
    {
        var j = Journal(2); j = j with { Items = j.Items.Select(x => x with { State = BatchItemState.Failed, Failure = failure }).ToArray() };
        var p = Plan(j); Assert.Equal((0, 2, 0, true), (p.SucceededCount, p.FailedCount, p.PendingCount, p.NormallyCompleted));
        Assert.Empty(p.RevalidateBeforeExecution); Assert.All(p.Items, x => Assert.Equal(failure, x.Failure));
    }
    [Fact]
    public void Per_item_invalid_fields_stay_in_accepted_journal_for_individual_failure_not_whole_batch_rejection()
    {
        var j = Journal(1); j = j with { Request = j.Request with { Requests = [new(new(PreUploadCheckOperation.Respond, Name(0), "invalid", null, ""), Guid.Empty)] } };
        Assert.Equal(new[] { 0 }, Plan(j).RevalidateBeforeExecution);
        j = With(j, 0, j.Items[0] with { State = BatchItemState.Failed, Failure = BatchItemFailure.InvalidRequest });
        Assert.True(Plan(j).NormallyCompleted);
    }
    [Fact]
    public void Historical_replay_can_have_old_legacy_key_but_same_authenticated_issuer_and_subject()
    {
        var j = Success(Journal(1), 0); var receipt = j.Items[0].Success! with { Actor = Actor with { LegacyUserKey = "old-key" } };
        j = With(j, 0, j.Items[0] with { Success = receipt }); Assert.Equal(receipt, Plan(j).Items[0].Success);
    }
    [Fact]
    public void Large_original_revision_is_preserved_without_arithmetic_or_reopening_terminal_work()
    {
        var j = Success(Journal(1), 0) with { Revision = long.MaxValue };
        var receipt = Receipt(0) with { Resource = Receipt(0).Resource with { ResponseRevision = long.MaxValue, CurrentResponse = Name(0) + "/responses/9223372036854775807" }, RequirementRevision = long.MaxValue };
        j = With(j, 0, j.Items[0] with { Success = receipt }); var p = Plan(j);
        Assert.Equal(long.MaxValue, p.ExpectedRevision); Assert.Equal(long.MaxValue, p.Items[0].Success!.Resource.ResponseRevision);
        Assert.True(p.NormallyCompleted);
    }
    [Theory]
    [InlineData("version")] [InlineData("revision")] [InlineData("operation")] [InlineData("parent")] [InlineData("actor")]
    [InlineData("empty")] [InlineData("count")] [InlineData("duplicate")] [InlineData("index")] [InlineData("name")]
    [InlineData("cross-school")] [InlineData("withdraw")] [InlineData("batch-request-id")] [InlineData("null-item")]
    [InlineData("null-request")] [InlineData("null-command")] [InlineData("null-journal")]
    public void Structural_corruption_stops_whole_batch_and_returns_no_execution_plan(string fault)
    {
        var j = Journal(2);
        j = fault switch
        {
            "version" => j with { FormatVersion = 2 }, "revision" => j with { Revision = 0 },
            "operation" => j with { Name = Parent + "/operations/../bad" }, "parent" => j with { Name = "verificationPeriods/p2/schoolVerifications/s1/operations/op-1" },
            "actor" => j with { Actor = Actor with { Subject = Guid.Empty } }, "empty" => j with { Items = [], Request = j.Request with { Requests = [] } },
            "count" => j with { Items = [j.Items[0]] }, "duplicate" => j with { Request = j.Request with { Requests = [j.Request.Requests[0], j.Request.Requests[0]] } },
            "index" => With(j, 1, j.Items[1] with { Index = 0 }), "name" => With(j, 1, j.Items[1] with { Name = Name(0) }),
            "cross-school" => j with { Request = j.Request with { Requests = [j.Request.Requests[0] with { Command = j.Request.Requests[0].Command with { Name = "verificationPeriods/p1/schoolVerifications/s2/reportChecks/c0" } }, j.Request.Requests[1]] } },
            "withdraw" => j with { Request = j.Request with { Requests = [j.Request.Requests[0] with { Command = j.Request.Requests[0].Command with { Operation = PreUploadCheckOperation.Withdraw } }, j.Request.Requests[1]] } },
            "batch-request-id" => j with { Request = j.Request with { RequestId = Guid.Empty } },
            "null-item" => j with { Items = [null!, j.Items[1]] }, "null-request" => j with { Request = null! },
            "null-command" => j with { Request = j.Request with { Requests = [new(null!, null), j.Request.Requests[1]] } },
            "null-journal" => null!, _ => throw new ArgumentException(fault)
        };
        Corrupt(j);
    }
    [Theory]
    [InlineData("pending-success")] [InlineData("pending-failure")] [InlineData("pending-attempt")]
    [InlineData("running-no-attempt")] [InlineData("running-empty-attempt")] [InlineData("running-success")]
    [InlineData("succeeded-no-result")] [InlineData("succeeded-failure")] [InlineData("succeeded-attempt")]
    [InlineData("failed-no-error")] [InlineData("failed-success")] [InlineData("failed-unknown-error")] [InlineData("unknown-state")]
    public void Inconsistent_item_states_are_not_silently_repaired(string fault)
    {
        var j = Journal(1); var x = j.Items[0]; x = fault switch
        {
            "pending-success" => x with { Success = Receipt(0) }, "pending-failure" => x with { Failure = BatchItemFailure.Denied },
            "pending-attempt" => x with { AttemptId = Guid.NewGuid() }, "running-no-attempt" => x with { State = BatchItemState.Running },
            "running-empty-attempt" => x with { State = BatchItemState.Running, AttemptId = Guid.Empty },
            "running-success" => x with { State = BatchItemState.Running, AttemptId = Guid.NewGuid(), Success = Receipt(0) },
            "succeeded-no-result" => x with { State = BatchItemState.Succeeded },
            "succeeded-failure" => x with { State = BatchItemState.Succeeded, Success = Receipt(0), Failure = BatchItemFailure.Denied },
            "succeeded-attempt" => x with { State = BatchItemState.Succeeded, Success = Receipt(0), AttemptId = Guid.NewGuid() },
            "failed-no-error" => x with { State = BatchItemState.Failed },
            "failed-success" => x with { State = BatchItemState.Failed, Failure = BatchItemFailure.Denied, Success = Receipt(0) },
            "failed-unknown-error" => x with { State = BatchItemState.Failed, Failure = (BatchItemFailure)99 },
            "unknown-state" => x with { State = (BatchItemState)99 }, _ => throw new ArgumentException(fault)
        }; Corrupt(With(j, 0, x));
    }
    [Theory]
    [InlineData("other-operation")] [InlineData("other-index")] [InlineData("other-attempt")] [InlineData("duplicate")]
    [InlineData("not-running")] [InlineData("committed-no-receipt")] [InlineData("not-committed-receipt")]
    [InlineData("unknown-failure")] [InlineData("failed-no-error")] [InlineData("unknown-outcome")] [InlineData("null")]
    public void Reconciliation_must_match_exact_operation_index_and_attempt_and_valid_outcome(string fault)
    {
        var j = Running(Journal(2), 0); var e = Evidence(j, 0, BatchReconciliationOutcome.Unknown);
        e = fault switch
        {
            "other-operation" => e with { OperationName = Parent + "/operations/other" }, "other-index" => e with { Index = 2 },
            "other-attempt" => e with { AttemptId = Guid.NewGuid() }, "not-running" => e with { Index = 1 },
            "committed-no-receipt" => e with { Outcome = BatchReconciliationOutcome.Committed },
            "not-committed-receipt" => e with { Outcome = BatchReconciliationOutcome.NotCommitted, Success = Receipt(0) },
            "unknown-failure" => e with { Failure = BatchItemFailure.Denied }, "failed-no-error" => e with { Outcome = BatchReconciliationOutcome.Failed },
            "unknown-outcome" => e with { Outcome = (BatchReconciliationOutcome)99 }, "null" => null!, _ => e
        }; Corrupt(j, fault == "duplicate" ? [e, e] : [e]);
    }
    [Theory]
    [InlineData("format")] [InlineData("operation")] [InlineData("actor")] [InlineData("key")] [InlineData("requirement")]
    [InlineData("time")] [InlineData("name")] [InlineData("config")] [InlineData("data")] [InlineData("state")]
    [InlineData("revision")] [InlineData("pointer")] [InlineData("etag")] [InlineData("unchanged-etag")]
    public void Invalid_success_receipt_blocks_whole_recovery_for_durable_and_reconciled_success(string fault)
    {
        var r = Receipt(0); r = fault switch
        {
            "format" => r with { FormatVersion = 2 }, "operation" => r with { Operation = PreUploadCheckOperation.Withdraw },
            "actor" => r with { Actor = Actor with { Subject = Guid.NewGuid() } }, "key" => r with { Actor = Actor with { LegacyUserKey = "" } },
            "requirement" => r with { RequirementRevision = 1 }, "time" => r with { UpdateTime = default },
            "name" => r with { Resource = r.Resource with { Name = Name(1) } },
            "config" => r with { Resource = r.Resource with { ReportConfig = "verificationPeriods/p2/reportConfigs/r1" } },
            "data" => r with { Resource = r.Resource with { DataRevision = "changed" } },
            "state" => r with { Resource = r.Resource with { State = CheckProgressState.Pending } },
            "revision" => r with { Resource = r.Resource with { ResponseRevision = 0 } },
            "pointer" => r with { Resource = r.Resource with { CurrentResponse = Name(0) + "/responses/2" } },
            "etag" => r with { Resource = r.Resource with { ETag = "bad" } },
            "unchanged-etag" => r with { Resource = r.Resource with { ETag = Before } }, _ => throw new ArgumentException(fault)
        };
        Corrupt(With(Journal(1), 0, new(0, Name(0), BatchItemState.Succeeded, Success: r)));
        var j = Running(Journal(1), 0); Corrupt(j, Evidence(j, 0, BatchReconciliationOutcome.Committed, r));
    }
}
