namespace IPWeb.AccountingImport.Cli.Queries;

public interface IUniversityQueryService
{
    // Student/accounting/school imports use the shared CURRENT, active, non-old contract.
    UniversityKeyDto? GetUniversityKey(string universityId);

    // Institutional evaluation retains its approved exact-ID, active, non-old contract.
    UniversityKeyDto? GetUniversityKeyByNormalizedId(string universityId);
}
