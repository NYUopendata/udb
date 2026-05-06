using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.Cli.Accounting;

public interface IUniversityKeyResolver
{
    string Mode { get; }

    string Resolve(string universityId, int sourceRowNumber);
}

public sealed class LegacyUniversityKeyResolver(
    IUniversityQueryService universityQueryService,
    string mode = "Legacy") : IUniversityKeyResolver
{
    public string Mode => mode;

    public string Resolve(string universityId, int sourceRowNumber)
    {
        UniversityKeyDto? university;
        try
        {
            university = universityQueryService.GetUniversityKey(universityId);
        }
        catch (Exception ex) when (ex is not OutOfMemoryException)
        {
            throw new AccountingImportException(
            [
                new("UniversityLookupUnavailable", ex.Message, sourceRowNumber, CashFlowsField.UniversityId.ToString()),
            ]);
        }

        return university?.UNIVERSITY_KEY?.Trim() ?? string.Empty;
    }
}
