using IP.Verification.Application.Authorization;
using IP.Verification.Application.Catalog;
using IP.Verification.Application.Persistence;
using IP.Verification.Contracts;

namespace IP.Verification.Application;

public enum ConfigCreationOutcome
{
    Success, Denied, AccessUnavailable, InvalidRequest, CatalogNotFound, CatalogUnavailable,
    CatalogIneligible, AlreadyExists, RequestIdReused, StageMissing, PeriodClosed, UnboundChecks, PersistenceUnavailable
}
public sealed record ConfigCreationResponse(ConfigCreationOutcome Outcome, ReportConfigSnapshot? Resource = null);

public sealed class ReportConfigCreationService(ResourceAuthorizer authorizer, IConfigurationCatalog catalog,
    IReportConfigCreationRepository repository)
{
    public async Task<ConfigCreationResponse> CreateAsync(VerificationActor actor, CreateReportConfig request,
        CancellationToken cancellationToken = default)
    {
        if (request is null || !VerificationTarget.TryParse(request.Parent, out var target)
            || !target!.Supports(VerificationOperation.CreateReportConfig)) return new(ConfigCreationOutcome.InvalidRequest);
        var access = await authorizer.AuthorizeAsync(actor, VerificationOperation.CreateReportConfig, target, cancellationToken);
        if (access.Status != AccessStatus.Allowed)
            return new(access.Status == AccessStatus.Unavailable ? ConfigCreationOutcome.AccessUnavailable : ConfigCreationOutcome.Denied);
        var report = request.Report?.Split('/');
        if (report is not { Length: 2 } || report[0] != "reports" || !ReportConfigCreationWrite.ValidRequestId(request.RequestId))
            return new(ConfigCreationOutcome.InvalidRequest);
        var id = request.ReportConfigId ?? (request.RequestId ?? Guid.NewGuid()).ToString("N");
        var write = new ReportConfigCreationWrite(request.Parent + "/reportConfigs/" + id, report[1], request.Section, request.DisplayOrder, request.RequestId);
        if (!write.IsValid()) return new(ConfigCreationOutcome.InvalidRequest);
        try
        {
            var replay = await repository.FindReplayAsync(access.Actor!, write, cancellationToken);
            if (replay is not null) return Map(replay);
            ConfigurationCatalogEntry? entry;
            try { entry = await catalog.FindAsync(request.Parent, request.Report!, cancellationToken); }
            catch (CatalogUnavailableException) { return new(ConfigCreationOutcome.CatalogUnavailable); }
            if (entry is null) return new(ConfigCreationOutcome.CatalogNotFound);
            if (entry.PeriodName != request.Parent || entry.ReportName != request.Report || string.IsNullOrWhiteSpace(entry.Revision)
                || entry.AllowedStages is null || entry.AllowedStages.Any(x => x is not ("first" or "second")))
                return new(ConfigCreationOutcome.CatalogUnavailable);
            if (!entry.PeriodActive || !entry.ReportSelectable || !entry.AllowedStages.Contains(request.Section, StringComparer.Ordinal))
                return new(ConfigCreationOutcome.CatalogIneligible);
            var result = await repository.CreateAsync(access.Actor!, write, entry.Revision, cancellationToken);
            if (result.Status == ConfigCreateStatus.AlreadyExists)
            {
                if (result.Resource is null || !VerificationTarget.TryParse(result.Resource.Name, out var existing)
                    || existing!.Period != target.Period || !existing.Supports(VerificationOperation.ReadReportConfig))
                    throw new InvalidOperationException("Missing or invalid conflicting configuration.");
                var readable = await authorizer.AuthorizeAsync(actor, VerificationOperation.ReadReportConfig, existing, cancellationToken);
                if (readable.Status != AccessStatus.Allowed)
                    return new(readable.Status == AccessStatus.Unavailable ? ConfigCreationOutcome.AccessUnavailable : ConfigCreationOutcome.Denied);
            }
            return Map(result);
        }
        catch (VerificationPersistenceUnavailableException) { return new(ConfigCreationOutcome.PersistenceUnavailable); }
    }

    private static ConfigCreationResponse Map(ConfigCreateResult result) => result.Status switch
    {
        ConfigCreateStatus.Committed or ConfigCreateStatus.Replayed => new(ConfigCreationOutcome.Success,
            result.Resource ?? throw new InvalidOperationException("Missing created configuration.")),
        ConfigCreateStatus.AlreadyExists => new(ConfigCreationOutcome.AlreadyExists),
        ConfigCreateStatus.RequestIdReused => new(ConfigCreationOutcome.RequestIdReused),
        ConfigCreateStatus.StageMissing => new(ConfigCreationOutcome.StageMissing),
        ConfigCreateStatus.PeriodClosed => new(ConfigCreationOutcome.PeriodClosed),
        ConfigCreateStatus.UnboundChecks => new(ConfigCreationOutcome.UnboundChecks),
        _ => throw new InvalidOperationException("Unknown creation result.")
    };
}
