using IP.Report.Domain.Common;

namespace IP.Report.Domain.Shared;

public sealed class UniversityInfo : ValueObject
{
    private UniversityInfo(
        string? buildType,
        string? educationSystem,
        string? universityKey,
        string? universityId,
        string? universityName,
        bool isOld,
        string? state)
    {
        BuildType = buildType ?? string.Empty;
        EducationSystem = educationSystem ?? string.Empty;
        UniversityKey = universityKey ?? string.Empty;
        UniversityId = universityId ?? string.Empty;
        UniversityName = universityName ?? string.Empty;
        IsOld = isOld;
        State = state ?? string.Empty;
    }

    public string BuildType { get; }

    public string EducationSystem { get; }

    public string UniversityKey { get; }

    public string UniversityId { get; }

    public string UniversityName { get; }

    public bool IsOld { get; }

    public string State { get; }

    public bool IsCurrent => State.Equals("CURRENT", StringComparison.OrdinalIgnoreCase);

    public static UniversityInfo Create(
        string? buildType,
        string? educationSystem,
        string? universityKey,
        string? universityId,
        string? universityName,
        bool isOld,
        string? state)
        => new(buildType, educationSystem, universityKey, universityId, universityName, isOld, state);

    public static UniversityInfo NotFound(string universityId)
        => new(null, null, null, universityId, null, isOld: false, state: null);

    public IReadOnlyList<DomainValidationIssue> Validate()
    {
        var issues = new List<DomainValidationIssue>();
        if (string.IsNullOrWhiteSpace(UniversityKey))
        {
            issues.Add(new(nameof(UniversityInfo), "查無此學校基本資料"));
        }

        if (IsOld)
        {
            issues.Add(new(nameof(UniversityInfo), "學校代碼已不在最新名單中"));
        }

        return issues;
    }

    public static implicit operator string(UniversityInfo university) => university.UniversityKey;

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return BuildType;
        yield return EducationSystem;
        yield return UniversityKey;
        yield return UniversityId;
        yield return UniversityName;
        yield return IsOld;
        yield return State;
    }
}
