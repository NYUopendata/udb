using IP.Verification.Application.Persistence;
using IP.Verification.Application.Progress;
using IP.Verification.Application.Reminders;

namespace IP.Verification.Api.Tests;

public sealed class ReminderPlanningTests
{
    private const string School = "verificationPeriods/p115/schoolVerifications/s01";
    private static readonly DateTimeOffset Now = new(2026, 11, 19, 0, 0, 0, TimeSpan.Zero);

    [Fact]
    public void First_stage_outstanding_reason_distinguishes_checks_signature_and_completed_school()
    {
        var checks = ReminderPlanning.Evaluate(Read(new(SchoolProgressState.InProgress,
            ProgressSignatureState.AwaitingChecks, 2, 1, 1, true, ProgressReason.PendingChecks)));
        Assert.Equal(ReminderPlanningOutcome.OutstandingChecks, checks.Outcome);
        Assert.Equal(1, checks.OutstandingCheckCount);

        var signature = ReminderPlanning.Evaluate(Read(new(SchoolProgressState.InProgress,
            ProgressSignatureState.AwaitingSignature, 2, 2, 0, true, ProgressReason.AwaitingSignature)));
        Assert.Equal(ReminderPlanningOutcome.AwaitingSignature, signature.Outcome);
        Assert.Equal(0, signature.OutstandingCheckCount);

        var complete = ReminderPlanning.Evaluate(Read(new(SchoolProgressState.Completed,
            ProgressSignatureState.Submitted, 2, 2, 0, true, ProgressReason.None)));
        Assert.Equal(ReminderPlanningOutcome.Skipped, complete.Outcome);
        Assert.Equal(ReminderPlanningOutcome.Skipped, ReminderPlanning.Evaluate(Read(new(
            SchoolProgressState.NoChecksRequired, ProgressSignatureState.NotApplicable,
            0, 0, 0, false, ProgressReason.None))).Outcome);
    }

    [Fact]
    public void Incomplete_or_second_stage_evidence_never_becomes_a_first_stage_reminder()
    {
        Assert.Equal(ReminderPlanningOutcome.Unavailable,
            ReminderPlanning.Evaluate(new(SchoolProgressReadOutcome.DataUnavailable)).Outcome);
        Assert.Equal(ReminderPlanningOutcome.Unavailable,
            ReminderPlanning.Evaluate(Read(new(SchoolProgressState.Completed,
                ProgressSignatureState.AwaitingSignature, 2, 2, 0, true, ProgressReason.None))).Outcome);
        Assert.Equal(ReminderPlanningOutcome.Unavailable,
            ReminderPlanning.Evaluate(Read(new(SchoolProgressState.InProgress,
                ProgressSignatureState.AwaitingChecks, 2, 1, 1, true, ProgressReason.PendingChecks),
                "verificationPeriods/p115/stages/second")).Outcome);
    }

    [Fact]
    public void Delivery_result_separates_queue_acceptance_failure_and_unknown_without_automatic_retry()
    {
        var queued = ReminderDelivery.Queued;
        var dispatching = queued.StartAttempt("attempt-1", Now);
        Assert.Equal(ReminderDeliveryState.Dispatching, dispatching.State);
        Assert.Null(dispatching.AcceptedAt);

        var accepted = dispatching.RecordAccepted(Now.AddSeconds(1));
        Assert.Equal(ReminderDeliveryState.Accepted, accepted.State);
        Assert.Equal(Now.AddSeconds(1), accepted.AcceptedAt);
        Assert.Throws<InvalidOperationException>(() => accepted.StartAttempt("attempt-2", Now.AddMinutes(1)));

        var failed = dispatching.RecordFailed("smtp-rejected", Now.AddSeconds(1));
        Assert.Equal(ReminderDeliveryState.Failed, failed.State);
        Assert.Null(failed.AcceptedAt);
        Assert.Throws<InvalidOperationException>(() => failed.StartAttempt("attempt-2", Now.AddMinutes(1)));

        var unknown = dispatching.RecordUnknown("connection-lost-after-send", Now.AddSeconds(1));
        Assert.Equal(ReminderDeliveryState.Unknown, unknown.State);
        Assert.Equal("attempt-1", unknown.AttemptId);
        Assert.Null(unknown.AcceptedAt);
        Assert.Throws<InvalidOperationException>(() => unknown.StartAttempt("attempt-2", Now.AddMinutes(1)));
    }

    private static SchoolProgressReadResult Read(SchoolProgressResult progress, string name = School)
        => new(SchoolProgressReadOutcome.Success,
            new SchoolProgressView(name, "revision-1", 1, Now, SchoolPeriodState.Open, progress, []));
}
