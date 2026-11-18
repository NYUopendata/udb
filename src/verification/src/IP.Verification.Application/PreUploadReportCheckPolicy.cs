using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Application.Progress;

namespace IP.Verification.Application;

public enum PreUploadCheckOperation { Respond, Withdraw }
// Internal policy input after authentication/authorization, request validation and receipt lookup.
public sealed record PreUploadCheckCommand(PreUploadCheckOperation Operation, string Name, string ETag,
    string? DataRevision = null, string? Comment = null);
// Must be established from complete durable submission history inside the mutation transaction.
// A null current signature, obsolete evidence or missing file cannot prove HasEverSubmitted=false.
public sealed record SchoolSubmissionHistory(string SchoolName, long RequirementRevision, bool HasEverSubmitted);
public enum PreUploadCheckOutcome
{
    Ready, InvalidRequest, NotFound, DataUnavailable, VersionConflict, DataRevisionConflict,
    PeriodNotOpen, PeriodClosed, ReportClosed, PostUploadPolicyRequired, CheckNotCompleted
}
// A transition plan is not a committed resource, ETag, history record or authorization grant.
public sealed record PreUploadCheckTransition(string Name, string DataRevision, string State,
    long ResponseRevision, long? CurrentResponseRevision, long RequirementRevision, string? NewResponseComment);
public sealed record PreUploadCheckDecision(PreUploadCheckOutcome Outcome, PreUploadCheckTransition? Transition = null);

public static class PreUploadReportCheckPolicy
{
    // Caller supplies the authoritative locked snapshot and database time; never a cached GET response.
    public static PreUploadCheckDecision Evaluate(PreUploadCheckCommand command,
        ReportCheckReadSnapshot? snapshot, SchoolSubmissionHistory? submissions)
    {
        if (command is null || !Enum.IsDefined(command.Operation)
            || !VerificationTarget.TryParse(command.Name, out var target)
            || target!.Kind != VerificationTargetKind.ReportCheck || string.IsNullOrWhiteSpace(command.ETag)
            || (command.Operation == PreUploadCheckOperation.Respond
                ? string.IsNullOrWhiteSpace(command.DataRevision) || command.Comment is null
                : command.DataRevision is not null || command.Comment is not null))
            return new(PreUploadCheckOutcome.InvalidRequest);
        if (snapshot is null) return new(PreUploadCheckOutcome.NotFound);

        // This is an in-transaction decision, not freshness validation of a detached read.
        var projected = ReportCheckReadService.Project(target, snapshot, TimeSpan.Zero, snapshot.SnapshotTime);
        if (projected.Outcome == ReportCheckReadOutcome.NotFound) return new(PreUploadCheckOutcome.NotFound);
        if (projected.Outcome != ReportCheckReadOutcome.Success) return new(PreUploadCheckOutcome.DataUnavailable);
        var check = snapshot.Check;
        var school = $"verificationPeriods/{target.Period}/schoolVerifications/{target.School}";
        if (submissions is null || submissions.SchoolName != school
            || submissions.RequirementRevision != check.RequirementRevision)
            return new(PreUploadCheckOutcome.DataUnavailable);
        if (!string.Equals(command.ETag, check.ETag, StringComparison.Ordinal))
            return new(PreUploadCheckOutcome.VersionConflict);
        if (command.Operation == PreUploadCheckOperation.Respond
            && !string.Equals(command.DataRevision, check.DataRevision, StringComparison.Ordinal))
            return new(PreUploadCheckOutcome.DataRevisionConflict);
        if (snapshot.SnapshotTime < snapshot.FirstStage!.OpenTime) return new(PreUploadCheckOutcome.PeriodNotOpen);
        if (snapshot.SnapshotTime >= snapshot.FirstStage.CloseTime) return new(PreUploadCheckOutcome.PeriodClosed);
        if (snapshot.Config!.State == "CLOSED") return new(PreUploadCheckOutcome.ReportClosed);
        // The caller must not interpret obsolete/missing current evidence as first-time eligibility.
        // Effective scoped grants and source-change allowances belong to the post-upload workflow.
        if (submissions.HasEverSubmitted) return new(PreUploadCheckOutcome.PostUploadPolicyRequired);
        if (command.Operation == PreUploadCheckOperation.Withdraw && projected.Resource!.State != CheckProgressState.Completed)
            return new(PreUploadCheckOutcome.CheckNotCompleted);
        if (check.RequirementRevision == long.MaxValue
            || (command.Operation == PreUploadCheckOperation.Respond && check.ResponseRevision == long.MaxValue))
            return new(PreUploadCheckOutcome.DataUnavailable);

        var respond = command.Operation == PreUploadCheckOperation.Respond;
        var revision = respond ? check.ResponseRevision + 1 : check.ResponseRevision;
        return new(PreUploadCheckOutcome.Ready, new(check.Name, check.DataRevision, respond ? "COMPLETED" : "PENDING",
            revision, respond ? revision : null, check.RequirementRevision + 1, respond ? command.Comment : null));
    }
}
