using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Contracts.Evaluation;

namespace IPWeb.AccountingImport.Cli.Evaluation;

public interface IInstitutionalEvaluationUniversityKeyResolver
{
    string Resolve(string universityId, int sourceRowNumber);
}

public sealed class InstitutionalEvaluationUniversityKeyResolver(
    IUniversityQueryService universityQueryService) : IInstitutionalEvaluationUniversityKeyResolver
{
    public string Resolve(string universityId, int sourceRowNumber)
    {
        try
        {
            return universityQueryService.GetUniversityKeyByNormalizedId(universityId)?.UNIVERSITY_KEY?.Trim() ?? string.Empty;
        }
        catch (Exception ex) when (ex is not OutOfMemoryException)
        {
            throw new InstitutionalEvaluationImportException(
            [new InstitutionalEvaluationValidationIssue("UniversityLookupUnavailable", ex.Message, sourceRowNumber, InstitutionalEvaluationField.UniversityId.ToString())]);
        }
    }
}
