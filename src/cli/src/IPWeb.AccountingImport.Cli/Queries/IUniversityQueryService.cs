namespace IPWeb.AccountingImport.Cli.Queries;

public interface IUniversityQueryService
{
    // Imports preserve the active, non-old source master key using existing four-character matching.
    UniversityKeyDto? GetUniversityKey(string universityId);

    // Institutional evaluation and research-5 retain approved exact-ID, active, non-old matching.
    UniversityKeyDto? GetUniversityKeyByNormalizedId(string universityId);
}
