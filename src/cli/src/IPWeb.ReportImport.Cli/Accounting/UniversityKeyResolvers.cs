using IPWeb.ReportImport.Cli.Queries;
using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.ReportImport.Cli.Accounting;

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

public static class UniversityKeyResolverExtensions
{
    /// <summary>
    /// Resolves a university key and rejects the row when no ACTIVE, non-old school matches. Used where an empty
    /// key would otherwise be persisted; callers collect the per-row issue so the whole batch fails with row numbers.
    /// </summary>
    public static string ResolveRequired(this IUniversityKeyResolver resolver, string universityId, int sourceRowNumber)
    {
        var key = resolver.Resolve(universityId, sourceRowNumber);
        if (!string.IsNullOrWhiteSpace(key)) return key;
        throw new AccountingImportException(
        [
            new("UniversityLookupNotFound", $"學校代碼 {universityId} 查無有效學校（ACTIVE 且非舊校），不可寫入空的學校 key。", sourceRowNumber, "UniversityId"),
        ]);
    }
}
