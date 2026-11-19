using IP.Verification.Domain;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Application.Progress;

namespace IP.Verification.Application;

// Maps a validated, transactionally loaded command scope into the period aggregate. No I/O.
public sealed class CheckWorkRestoration
{
    public PreUploadCheckDecision Execute(PreUploadCheckCommand command,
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
        var projected = new ReportCheckSnapshotProjection().Project(target, snapshot, TimeSpan.Zero, snapshot.SnapshotTime);
        if (projected.Outcome == ReportCheckReadOutcome.NotFound) return new(PreUploadCheckOutcome.NotFound);
        if (projected.Outcome != ReportCheckReadOutcome.Success) return new(PreUploadCheckOutcome.DataUnavailable);
        var check = snapshot.Check;
        var school = $"verificationPeriods/{target.Period}/schoolVerifications/{target.School}";
        if (submissions is null || submissions.SchoolName != school
            || submissions.RequirementRevision != check.RequirementRevision)
            return new(PreUploadCheckOutcome.DataUnavailable);
        var work = new VerificationWork(target.Period, snapshot.FirstStage!.OpenTime, snapshot.FirstStage.CloseTime,
            [new SchoolState(school, check.RequirementRevision, submissions.HasEverSubmitted,
                [new CheckState(check.Name, check.ETag, check.DataRevision, check.ResponseRevision,
                    check.CurrentResponseRevision, projected.Resource!.State == CheckProgressState.Completed, snapshot.Config!.State == "CLOSED", snapshot.Config.ReportId)])]);
        var result = command.Operation == PreUploadCheckOperation.Respond
            ? work.Respond(school, check.Name, command.ETag, command.DataRevision!, command.Comment!, snapshot.SnapshotTime)
            : work.Withdraw(school, check.Name, command.ETag, snapshot.SnapshotTime);
        if (result.Change is not { } change) return new(Map(result.Decision));
        return new(PreUploadCheckOutcome.Ready, new(change.Check.Id, change.Check.DataRevision,
            change.Check.Completed ? "COMPLETED" : "PENDING", change.Check.ResponseRevision,
            change.Check.CurrentResponseRevision, change.RequirementRevision, change.Comment, change.InvalidateSignature));
    }
    private PreUploadCheckOutcome Map(CheckDecision decision) => decision switch
    {
        CheckDecision.VersionConflict => PreUploadCheckOutcome.VersionConflict,
        CheckDecision.DataRevisionConflict => PreUploadCheckOutcome.DataRevisionConflict,
        CheckDecision.NotOpen => PreUploadCheckOutcome.PeriodNotOpen,
        CheckDecision.Closed => PreUploadCheckOutcome.PeriodClosed,
        CheckDecision.ReportClosed => PreUploadCheckOutcome.ReportClosed,
        CheckDecision.NotCompleted => PreUploadCheckOutcome.CheckNotCompleted,
        CheckDecision.RevisionExhausted => PreUploadCheckOutcome.DataUnavailable,
        _ => throw new InvalidOperationException("Unexpected aggregate decision.")
    };
}
