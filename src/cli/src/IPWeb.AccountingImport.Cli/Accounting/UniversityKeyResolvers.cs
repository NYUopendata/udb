using IP.Report.Domain.Shared;
using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.Cli.Accounting;

public interface IUniversityKeyResolver
{
    string Mode { get; }

    string Resolve(string universityId, int sourceRowNumber);
}

public sealed class PassthroughUniversityKeyResolver : IUniversityKeyResolver
{
    public string Mode => "Passthrough";

    public string Resolve(string universityId, int sourceRowNumber) => universityId;
}

public sealed class DapperUniversityKeyResolver : IUniversityKeyResolver
{
    private readonly IReadOnlyDictionary<string, UniversityInfo> _universitiesById;

    public DapperUniversityKeyResolver(IEnumerable<UniversityDto> universities)
    {
        _universitiesById = universities
            .Select(static dto => UniversityInfo.Create(
                dto.BuildType,
                dto.EducationSystem,
                dto.UniversityKey,
                dto.UniversityId,
                dto.UniversityName,
                dto.IsOld,
                dto.State))
            .Where(static university => university.IsCurrent && !university.IsOld)
            .GroupBy(static university => university.UniversityId, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(static group => group.Key, static group => group.First(), StringComparer.OrdinalIgnoreCase);
    }

    public string Mode => "Dapper";

    public string Resolve(string universityId, int sourceRowNumber)
    {
        if (_universitiesById.TryGetValue(universityId, out var university))
        {
            return university.UniversityKey;
        }

        throw new CashFlowsImportException(
        [
            new("UniversityLookupNotFound", $"University '{universityId}' was not found in current university data.", sourceRowNumber, CashFlowsField.UniversityId.ToString()),
        ]);
    }
}
