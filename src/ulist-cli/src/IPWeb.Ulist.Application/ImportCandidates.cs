using System.Collections.ObjectModel;

namespace IPWeb.Ulist.Application;

/// <summary>尚未取號的資料庫鍵；同一Token在一個交易中只配置一次。</summary>
public sealed record CandidateKey(string Token);
public sealed record CandidateIssue(string SourceRowId, string Code, string Column, string Message,
    string Disposition = "Quality", string? LegacyTable = null, string? LegacyForm = null,
    string? LegacyKind = null, string? CheckId = null, string? ReportEligibility = null);
public sealed record CandidateDisposition(string SourceRowId, string Status, string? RepresentativeSourceRowId = null);
public sealed record CandidateStorageIssue(string Column, string Code, string Message);
public sealed record DatabaseCandidate(string SourceRowId, string Table, string KeyColumn, CandidateKey Key,
    IReadOnlyDictionary<string, object?> Values);
public sealed record ImportCandidatePlan(ImportScope Scope, string PeriodKey,
    IReadOnlyList<DatabaseCandidate> Candidates, IReadOnlyList<CandidateDisposition> Dispositions,
    IReadOnlyList<CandidateIssue> Issues);
public interface IImportStorageContract
{
    IReadOnlyList<CandidateStorageIssue> Validate(DatabaseCandidate candidate);
    IReadOnlyList<CandidateStorageIssue> DescribeAdjustments(DatabaseCandidate candidate) => [];
}
public sealed record SchoolSystemReference(string Key, string? HigherEducationCode, string? TechnicalEducationCode);
public sealed record CityReference(string Id, string Name);

/// <summary>本批共用的唯讀字典；不在逐列處理中查資料庫。缺碼沿用Public回空字串；多筆沿用查詢快照首筆，另揭露所選鍵。</summary>
public sealed class ImportReferenceSnapshot
{
    public string PeriodKey { get; }
    public IReadOnlyList<SchoolSystemReference> Systems { get; }
    public IReadOnlyList<CityReference> Cities { get; }
    private readonly IReadOnlyDictionary<string, string[]> higher, technical, cities;
    public ImportReferenceSnapshot(string periodKey, IEnumerable<SchoolSystemReference> systems, IEnumerable<CityReference> cityRows)
    {
        PeriodKey = periodKey;
        var rows = systems.ToArray();
        Systems = Array.AsReadOnly(rows);
        Cities = Array.AsReadOnly(cityRows.ToArray());
        higher = Index(rows.Where(x => x.HigherEducationCode is not null).Select(x => (x.HigherEducationCode!, x.Key.Trim())));
        technical = Index(rows.Where(x => x.TechnicalEducationCode is not null).Select(x => (x.TechnicalEducationCode!, x.Key.Trim())));
        cities = Index(Cities.Select(x => (x.Name, x.Id)));
    }
    private static IReadOnlyDictionary<string, string[]> Index(IEnumerable<(string Code, string Key)> rows)
    {
        var result = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase);
        foreach (var group in rows.GroupBy(x => x.Code.TrimEnd(), StringComparer.OrdinalIgnoreCase))
        {
            var keys = group.Select(x => x.Key).Distinct(StringComparer.Ordinal).ToArray();
            result.Add(group.Key, keys);
        }
        return new ReadOnlyDictionary<string, string[]>(result);
    }
    public IReadOnlyList<string> SchoolSystemMatches(string provider, string code) => Array.AsReadOnly((provider == "HEDB" ? higher : technical).GetValueOrDefault(code.TrimEnd(), []));
    public string SchoolSystem(string provider, string code) => SchoolSystemMatches(provider, code).FirstOrDefault() ?? "";
    public string City(string name) => cities.GetValueOrDefault(name.TrimEnd(), []).FirstOrDefault() ?? "";
}
public interface IImportReferenceQueryService
{
    Task<ImportReferenceSnapshot> ReadAsync(ImportScope scope, CancellationToken cancellationToken);
}
