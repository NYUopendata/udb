using IPWeb.Ulist.Domain.Campuses;
namespace IPWeb.Ulist.Application;

public sealed record PreparedImport(VerifiedImportPackage Package, ImportReferenceSnapshot References,
    CampusComparison Campuses, ImportCandidatePlan Plan, ImportUrlInspection? UrlInspection = null,
    UrlInspectionReuseDecision? UrlInspectionReuse = null);

public sealed class PrepareImportService(IImportReferenceQueryService references, ICampusQueryService campuses, IImportStorageContract storage,
    IUrlAccessibilityProbe urls, Func<VerifiedImportPackage, UrlInspectionReuseCandidate>? reuseUrls = null)
{
    public async Task<PreparedImport> ExecuteAsync(VerifiedImportPackage package, DateTimeOffset now,
        CampusQueryScope baselineScope, IReadOnlyCollection<CampusSchoolKey> skips, CancellationToken cancellationToken = default)
    {
        var reference = await references.ReadAsync(package.Scope, cancellationToken);
        var inputs = package.Tables.Single(t => t.Schema.Name == "校區").Rows.Select(r => new CampusInput(r.SourceRowId,
            r.Provider, r.Text("校庫學校唯一識別碼"), r["校區名稱"], r["地址"], r["公函發送地"])).ToArray();
        var comparison = await new CompareCampusDeliveryService(campuses).ExecuteAsync(inputs, baselineScope, cancellationToken, skips);
        cancellationToken.ThrowIfCancellationRequested();
        var reuse = reuseUrls?.Invoke(package);
        var inspection = reuse?.Inspection ?? await new InspectImportUrls(urls).ExecuteAsync(package, cancellationToken);
        var plan = new ImportCandidatePlanner(storage).Build(package, reference, comparison, now, inspection);
        return new(package, reference, comparison, plan, inspection,
            reuse?.Decision ?? new UrlInspectionReuseDecision("Fresh", "NotRequested"));
    }
}
