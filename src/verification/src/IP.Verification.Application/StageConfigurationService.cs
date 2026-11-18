using IP.Verification.Application.Authorization;
using IP.Verification.Application.Catalog;
using IP.Verification.Application.Persistence;

namespace IP.Verification.Application;

public enum StageOutcome
{
    Success, Denied, AccessUnavailable, InvalidRequest, NotFound, CatalogNotFound, CatalogUnavailable,
    CatalogIneligible, AlreadyExists, RequestIdReused, PersistenceUnavailable
}
public sealed record StageResponse(StageOutcome Outcome, StageSnapshot? Resource = null);

public sealed class StageConfigurationService(ResourceAuthorizer authorizer, IPeriodCatalog catalog, IStageRepository repository)
{
    public async Task<StageResponse> CreateAsync(VerificationActor actor, CreateVerificationStage request,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (request is null || !VerificationTarget.TryParse(request.Parent, out var parent)
            || !parent!.Supports(VerificationOperation.CreateVerificationStage)) return new(StageOutcome.InvalidRequest);
        var access = await authorizer.AuthorizeAsync(actor, VerificationOperation.CreateVerificationStage, parent, cancellationToken);
        if (access.Status != AccessStatus.Allowed) return Denied(access.Status);
        var write = new StageCreationWrite(request.Parent + "/stages/" + request.StageId,
            request.OpenTime.ToUniversalTime(), request.CloseTime.ToUniversalTime(), request.RequestId);
        if (!write.IsValid()) return new(StageOutcome.InvalidRequest);
        try
        {
            var replay = await repository.FindReplayAsync(access.Actor!, write, cancellationToken);
            if (replay is not null)
            {
                if (replay.Status is not (StageCreateStatus.Replayed or StageCreateStatus.RequestIdReused))
                    throw new InvalidOperationException("Invalid stage receipt status.");
                return Map(replay, write);
            }
            PeriodCatalogEntry? entry;
            try { entry = await catalog.FindAsync(request.Parent, cancellationToken); }
            catch (CatalogUnavailableException) { return new(StageOutcome.CatalogUnavailable); }
            if (entry is null) return new(StageOutcome.CatalogNotFound);
            if (entry.Name != request.Parent || string.IsNullOrWhiteSpace(entry.Revision)) return new(StageOutcome.CatalogUnavailable);
            if (!entry.Active) return new(StageOutcome.CatalogIneligible);
            var result = await repository.CreateAsync(access.Actor!, write, entry.Revision, cancellationToken);
            if (result.Status == StageCreateStatus.AlreadyExists)
            {
                // Fixed stage ID has a single possible conflict. Never disclose it using create permission alone.
                VerifyResource(result.Resource, write.Name);
                VerificationTarget.TryParse(write.Name, out var existing);
                var readable = await authorizer.AuthorizeAsync(actor, VerificationOperation.ReadVerificationStage, existing!, cancellationToken);
                if (readable.Status != AccessStatus.Allowed) return Denied(readable.Status);
            }
            return Map(result, write);
        }
        catch (VerificationPersistenceUnavailableException) { return new(StageOutcome.PersistenceUnavailable); }
    }

    public async Task<StageResponse> GetAsync(VerificationActor actor, string name,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (!VerificationTarget.TryParse(name, out var target) || !target!.Supports(VerificationOperation.ReadVerificationStage))
            return new(StageOutcome.InvalidRequest);
        var access = await authorizer.AuthorizeAsync(actor, VerificationOperation.ReadVerificationStage, target, cancellationToken);
        if (access.Status != AccessStatus.Allowed) return Denied(access.Status);
        try
        {
            var resource = await repository.ReadAsync(target.Name, cancellationToken);
            if (resource is null) return new(StageOutcome.NotFound);
            VerifyResource(resource, target.Name);
            return new(StageOutcome.Success, resource);
        }
        catch (VerificationPersistenceUnavailableException) { return new(StageOutcome.PersistenceUnavailable); }
    }

    private static StageResponse Denied(AccessStatus status) => new(status == AccessStatus.Unavailable
        ? StageOutcome.AccessUnavailable : StageOutcome.Denied);

    private static StageResponse Map(StageCreateResult result, StageCreationWrite write)
    {
        if (result.Status is StageCreateStatus.Committed or StageCreateStatus.Replayed)
        {
            VerifyResource(result.Resource, write.Name);
            if (result.Resource!.OpenTime != write.OpenTime || result.Resource.CloseTime != write.CloseTime)
                throw new InvalidOperationException("Stage creation result does not match the requested policy.");
            return new(StageOutcome.Success, result.Resource);
        }
        return result.Status switch
        {
            StageCreateStatus.AlreadyExists => new(StageOutcome.AlreadyExists),
            StageCreateStatus.RequestIdReused => new(StageOutcome.RequestIdReused),
            _ => throw new InvalidOperationException("Unknown stage creation status.")
        };
    }

    private static void VerifyResource(StageSnapshot? resource, string name)
    {
        if (resource is null || resource.Name != name || resource.OpenTime >= resource.CloseTime || string.IsNullOrWhiteSpace(resource.ETag))
            throw new InvalidOperationException("Missing or invalid stage snapshot.");
    }
}
