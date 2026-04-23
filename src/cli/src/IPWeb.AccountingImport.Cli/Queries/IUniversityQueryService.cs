namespace IPWeb.AccountingImport.Cli.Queries;

public interface IUniversityQueryService
{
    IReadOnlyList<UniversityDto> ListUniversities();
}
