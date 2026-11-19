using IP.Verification.Contracts;

namespace IP.Verification.Application.Catalog;

// These rows are a structural precondition only. They do not establish source authority,
// prove that content changed, order opaque revisions, or permit a database write.
public sealed record CurrentSourceCheck(string Name, string DataRevision, bool IsFirstStage, bool IsApplicable);
public sealed record SourceChangeCandidate(string Name, string PreviousDataRevision, string NewDataRevision);
public sealed record ValidatedSourceChangePair(string Name, string School, string PreviousDataRevision, string NewDataRevision);

public static class SourceChangePairValidation
{
    public static IReadOnlyList<ValidatedSourceChangePair>? CopyValidated(string parentName,
        IReadOnlyList<CurrentSourceCheck>? current, IReadOnlyList<SourceChangeCandidate>? changes,
        int expectedPairCount)
    {
        if (!VerificationResourceName.TryParse(parentName, out var parent) || parent!.School is not null
            || current is null || changes is null || expectedPairCount <= 0
            || changes.Count != expectedPairCount) return null;

        var assignments = new Dictionary<string, CurrentSourceCheck>(StringComparer.Ordinal);
        foreach (var check in current)
        {
            if (check is null || ParseCheck(check.Name, parent.Period) is null
                || string.IsNullOrWhiteSpace(check.DataRevision)
                || !assignments.TryAdd(check.Name, check)) return null;
        }

        var names = new HashSet<string>(StringComparer.Ordinal);
        var selected = new List<ValidatedSourceChangePair>(expectedPairCount);
        foreach (var change in changes)
        {
            var resource = ParseCheck(change?.Name, parent.Period);
            if (change is null || resource is null
                || !names.Add(change.Name) || !assignments.TryGetValue(change.Name, out var assignment)
                || !assignment.IsFirstStage || !assignment.IsApplicable
                || string.IsNullOrWhiteSpace(change.PreviousDataRevision)
                || string.IsNullOrWhiteSpace(change.NewDataRevision)
                || !string.Equals(assignment.DataRevision, change.PreviousDataRevision, StringComparison.Ordinal)
                || string.Equals(change.PreviousDataRevision, change.NewDataRevision, StringComparison.Ordinal)) return null;
            selected.Add(new(change.Name, resource!.School!, change.PreviousDataRevision, change.NewDataRevision));
        }

        selected.Sort((left, right) => StringComparer.Ordinal.Compare(left.Name, right.Name));
        return selected.AsReadOnly();
    }

    private static VerificationResourceName? ParseCheck(string? name, string period)
    {
        return VerificationResourceName.TryParse(name, out var resource)
            && resource!.Period == period && resource.School is not null && resource.Check is not null
            ? resource : null;
    }
}
