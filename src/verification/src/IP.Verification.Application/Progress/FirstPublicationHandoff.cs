using IP.Verification.Contracts;

namespace IP.Verification.Application.Progress;

public enum FirstPublicationHandoffState
{
    Scheduled,
    DueCompleteCandidate,
    DueIncompletePolicyRequired,
    NoSchoolsPolicyRequired,
    DataUnavailable
}

// A trusted, complete period roster snapshot. It is not a caller-provided or paged school list.
public sealed record FirstPublicationSchool(string Name, string ETag, SchoolProgressFacts Progress);
public sealed record FirstPublicationFacts(string StageName, string StageETag,
    DateTimeOffset ScheduledPublicationTime, string RosterRevision, int ExpectedSchoolCount,
    DateTimeOffset SnapshotTime, IReadOnlyList<FirstPublicationSchool>? Schools);
public sealed record FirstPublicationSchoolVersion(string Name, string ETag, long RequirementRevision);
public sealed record FirstPublicationHandoffResult(FirstPublicationHandoffState State,
    string? StageName = null, string? StageETag = null, string? RosterRevision = null,
    IReadOnlyList<FirstPublicationSchoolVersion>? Schools = null,
    int? CompletedSchools = null, int? IncompleteSchools = null, int? NoChecksRequiredSchools = null);

public static class FirstPublicationHandoff
{
    public static FirstPublicationHandoffResult Evaluate(FirstPublicationFacts? facts,
        DateTimeOffset now, TimeSpan maximumSnapshotAge)
    {
        if (facts is null || !VerificationStageName.TryParse(facts.StageName, out var stage)
            || stage!.Stage != "first" || string.IsNullOrWhiteSpace(facts.StageETag)
            || string.IsNullOrWhiteSpace(facts.RosterRevision)
            || facts.ScheduledPublicationTime == DateTimeOffset.MinValue
            || facts.ExpectedSchoolCount < 0 || facts.Schools is null
            || facts.ExpectedSchoolCount != facts.Schools.Count || maximumSnapshotAge <= TimeSpan.Zero
            || now - facts.SnapshotTime < TimeSpan.Zero
            || now - facts.SnapshotTime > maximumSnapshotAge)
            return Unavailable();

        var names = new HashSet<string>(StringComparer.Ordinal);
        var versions = new List<FirstPublicationSchoolVersion>(facts.Schools.Count);
        var completed = 0;
        var incomplete = 0;
        var notRequired = 0;
        foreach (var school in facts.Schools)
        {
            if (school is null || string.IsNullOrWhiteSpace(school.ETag)
                || !VerificationResourceName.TryParse(school.Name, out var name)
                || name!.School is null || name.Check is not null || name.Period != stage.Period
                || !names.Add(school.Name) || school.Progress is null || school.Progress.Name != school.Name)
                return Unavailable();
            var result = SchoolProgress.Evaluate(school.Progress);
            if (result.State == SchoolProgressState.DataUnavailable) return Unavailable();
            switch (result.State)
            {
                case SchoolProgressState.Completed: completed++; break;
                case SchoolProgressState.NoChecksRequired: notRequired++; break;
                default: incomplete++; break;
            }
            versions.Add(new(school.Name, school.ETag, school.Progress.RequirementRevision));
        }

        var state = facts.ExpectedSchoolCount == 0 ? FirstPublicationHandoffState.NoSchoolsPolicyRequired
            : now < facts.ScheduledPublicationTime ? FirstPublicationHandoffState.Scheduled
            : incomplete > 0 ? FirstPublicationHandoffState.DueIncompletePolicyRequired
            : FirstPublicationHandoffState.DueCompleteCandidate;
        return new(state, facts.StageName, facts.StageETag, facts.RosterRevision,
            versions, completed, incomplete, notRequired);
    }

    private static FirstPublicationHandoffResult Unavailable()
        => new(FirstPublicationHandoffState.DataUnavailable);
}
