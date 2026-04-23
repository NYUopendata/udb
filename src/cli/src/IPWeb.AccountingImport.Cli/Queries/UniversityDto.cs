namespace IPWeb.AccountingImport.Cli.Queries;

public sealed record UniversityDto(
    string BuildType,
    string EducationSystem,
    string UniversityKey,
    string UniversityId,
    string UniversityName,
    bool IsOld,
    string? State);
