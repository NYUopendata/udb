using IP.Verification.Application.Authorization;
using IP.Verification.Contracts;

namespace IP.Verification.Application.Progress;

public enum InternalTaskProgressState { Pending, Completed }
public enum SecondStageProgressState { NoTasks, NotStarted, InProgress, ReadyForPublication, DataUnavailable }
public enum PublicationReadiness { NotReady, ReadyForPublication, Unknown }

// Trusted complete assignment snapshot, never a caller-provided list or a school report projection.
public sealed record InternalTaskProgressFact(string Name, long AssignmentRevision, string DataRevision,
    InternalTaskProgressState State, VerificationActor? CompletedBy, DateTimeOffset? CompletedAt);
public sealed record SecondStageProgressFacts(string StageName, long AssignmentRevision, int ExpectedTaskCount,
    DateTimeOffset SnapshotTime, IReadOnlyList<InternalTaskProgressFact>? Tasks);
public sealed record SecondStageProgressResult(SecondStageProgressState State, PublicationReadiness Readiness,
    int? TotalCount, int? CompletedCount, int? PendingCount, bool? RequiresSignature);

public static class SecondStageProgress
{
    public static SecondStageProgressResult Evaluate(SecondStageProgressFacts? facts)
    {
        if (facts is null || !VerificationStageName.TryParse(facts.StageName, out var stage)
            || stage!.Stage != "second" || facts.AssignmentRevision <= 0 || facts.ExpectedTaskCount < 0
            || facts.Tasks is null || facts.Tasks.Count != facts.ExpectedTaskCount)
            return Unavailable();

        var names = new HashSet<string>(StringComparer.Ordinal);
        var complete = 0;
        foreach (var task in facts.Tasks)
        {
            if (task is null || !InternalCheckName.TryParse(task.Name, out var name)
                || name!.Period != stage.Period || task.AssignmentRevision != facts.AssignmentRevision
                || string.IsNullOrWhiteSpace(task.DataRevision) || !Enum.IsDefined(task.State)
                || !names.Add(task.Name)) return Unavailable();
            if (task.State == InternalTaskProgressState.Completed)
            {
                var actor = task.CompletedBy;
                if (actor is null || actor.Subject == Guid.Empty || string.IsNullOrWhiteSpace(actor.Issuer)
                    || string.IsNullOrWhiteSpace(actor.LegacyUserKey) || task.CompletedAt is null
                    || task.CompletedAt.Value == DateTimeOffset.MinValue || task.CompletedAt > facts.SnapshotTime)
                    return Unavailable();
                complete++;
            }
            else if (task.CompletedBy is not null || task.CompletedAt is not null) return Unavailable();
        }

        if (facts.ExpectedTaskCount == 0)
            return new(SecondStageProgressState.NoTasks, PublicationReadiness.NotReady, 0, 0, 0, false);
        var pending = facts.ExpectedTaskCount - complete;
        if (pending == 0)
            return new(SecondStageProgressState.ReadyForPublication, PublicationReadiness.ReadyForPublication,
                facts.ExpectedTaskCount, complete, 0, false);
        return new(complete == 0 ? SecondStageProgressState.NotStarted : SecondStageProgressState.InProgress,
            PublicationReadiness.NotReady, facts.ExpectedTaskCount, complete, pending, false);
    }

    private static SecondStageProgressResult Unavailable()
        => new(SecondStageProgressState.DataUnavailable, PublicationReadiness.Unknown, null, null, null, null);
}
