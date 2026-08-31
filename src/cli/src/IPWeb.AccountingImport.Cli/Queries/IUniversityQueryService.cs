namespace IPWeb.AccountingImport.Cli.Queries;

public interface IUniversityQueryService
{
    // Existing accounting imports retain this legacy-compatible lookup predicate.
    UniversityKeyDto? GetUniversityKey(string universityId);

    // Institutional-evaluation input is normalized before this exact, parameterized lookup.
    UniversityKeyDto? GetUniversityKeyByNormalizedId(string universityId);
}
