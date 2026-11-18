using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Application.Progress;

namespace IP.Verification.Application.Reminders;

public enum ReminderPlanningOutcome { OutstandingChecks, AwaitingSignature, Skipped, Unavailable }

// This is an outstanding-work classification, not permission to queue or send mail.
public sealed record ReminderPlan(ReminderPlanningOutcome Outcome, string? SchoolName = null,
    string? ProgressETag = null, long? RequirementRevision = null, int? OutstandingCheckCount = null);

public static class ReminderPlanning
{
    public static ReminderPlan Evaluate(SchoolProgressReadResult? read)
    {
        if (read?.Outcome != SchoolProgressReadOutcome.Success || read.Resource is not { } view
            || !VerificationTarget.TryParse(view.Name, out var target)
            || target!.Kind != VerificationTargetKind.SchoolVerification
            || string.IsNullOrWhiteSpace(view.ETag) || view.RequirementRevision <= 0
            || view.Progress is not { } progress || progress.TotalCount is not { } total
            || progress.CompletedCount is not { } completed || progress.PendingCount is not { } pending
            || total < 0 || completed < 0 || pending < 0 || completed + pending != total)
            return new(ReminderPlanningOutcome.Unavailable);

        ReminderPlanningOutcome outcome;
        if (progress.State == SchoolProgressState.NoChecksRequired && total == 0
            && progress.SignatureState == ProgressSignatureState.NotApplicable
            && progress.RequiresSignature == false && progress.Reason == ProgressReason.None)
            outcome = ReminderPlanningOutcome.Skipped;
        else if (progress.State == SchoolProgressState.Completed && total > 0 && pending == 0
            && progress.SignatureState == ProgressSignatureState.Submitted
            && progress.RequiresSignature == true && progress.Reason == ProgressReason.None)
            outcome = ReminderPlanningOutcome.Skipped;
        else if (total > 0 && pending > 0 && progress.State is (SchoolProgressState.NotStarted or SchoolProgressState.InProgress)
            && progress.SignatureState == ProgressSignatureState.AwaitingChecks
            && progress.RequiresSignature == true && progress.Reason == ProgressReason.PendingChecks)
            outcome = ReminderPlanningOutcome.OutstandingChecks;
        else if (total > 0 && pending == 0 && progress.State == SchoolProgressState.InProgress
            && progress.SignatureState == ProgressSignatureState.AwaitingSignature
            && progress.RequiresSignature == true && progress.Reason == ProgressReason.AwaitingSignature)
            outcome = ReminderPlanningOutcome.AwaitingSignature;
        else
            return new(ReminderPlanningOutcome.Unavailable);

        return new(outcome, view.Name, view.ETag, view.RequirementRevision, pending);
    }
}
