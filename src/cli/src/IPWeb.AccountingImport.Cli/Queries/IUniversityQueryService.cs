namespace IPWeb.AccountingImport.Cli.Queries;

public interface IUniversityQueryService
{
    UniversityKeyDto? GetUniversityKey(string universityId);
}
