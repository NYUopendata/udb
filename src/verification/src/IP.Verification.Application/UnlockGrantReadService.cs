using System.Security.Cryptography;
using System.Text.Json;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Contracts;

namespace IP.Verification.Application;

public sealed class UnlockGrantReadService(ResourceAuthorizer authorizer, IUnlockGrantReadRepository repository,
    IPageTokenCodec tokens, ConfigurationListPolicy pagination, SchoolProgressReadPolicy freshness, TimeProvider clock)
{
    public async Task<UnlockGrantReadResult> GetAsync(VerificationActor actor, string name,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var parent = ParseParent(name);
        if (parent is null) return new(UnlockGrantReadOutcome.InvalidRequest);
        var access = await authorizer.AuthorizeAsync(actor, VerificationOperation.ReadUnlockGrant, parent!, cancellationToken);
        if (access.Status != AccessStatus.Allowed) return new(AccessFailure(access.Status));
        UnlockGrantReadSnapshot? snapshot;
        try { snapshot = await repository.ReadAsync(parent!.Name, cancellationToken); }
        catch (VerificationPersistenceUnavailableException) { return new(UnlockGrantReadOutcome.PersistenceUnavailable); }
        var current = await authorizer.AuthorizeAsync(actor, VerificationOperation.ReadUnlockGrant, parent!, cancellationToken);
        if (current.Status != AccessStatus.Allowed) return new(AccessFailure(current.Status));
        if (snapshot is null) return new(UnlockGrantReadOutcome.NotFound);
        var projected = Project(parent!, snapshot);
        if (projected.Outcome != UnlockGrantReadOutcome.Success) return new(projected.Outcome);
        var match = projected.Grants.SingleOrDefault(x => x.Name == name);
        return match is null ? new(UnlockGrantReadOutcome.NotFound) : new(UnlockGrantReadOutcome.Success, match);
    }

    public async Task<UnlockGrantListPage> ListAsync(VerificationActor actor, UnlockGrantListRequest request,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (request is null || !VerificationTarget.TryParse(request.Parent, out var parent)
            || parent!.Kind != VerificationTargetKind.SchoolVerification) return Fail(UnlockGrantReadOutcome.InvalidRequest);
        var access = await authorizer.AuthorizeAsync(actor, VerificationOperation.ListUnlockGrants, parent, cancellationToken);
        if (access.Status != AccessStatus.Allowed) return Fail(AccessFailure(access.Status));
        var query = ParseQuery(request.Filter, request.OrderBy);
        if (request.PageSize < 0 || request.PageToken is null || request.Filter is null || request.OrderBy is null
            || query is null) return Fail(UnlockGrantReadOutcome.InvalidRequest);
        var (state, order) = query.Value;
        var size = request.PageSize == 0 ? pagination.DefaultPageSize : Math.Min(request.PageSize, pagination.MaximumPageSize);
        var context = Hash(new { purpose = "UnlockGrantList/v1", actor.Issuer, actor.Subject, actor.LegacyUserKey,
            parent.Name, state, order, pagination.TokenLifetime });
        Cursor? cursor = null;
        if (request.PageToken.Length != 0)
        {
            if (!tokens.TryUnprotect(request.PageToken, out var content)) return Fail(UnlockGrantReadOutcome.InvalidRequest);
            try { cursor = JsonSerializer.Deserialize<Cursor>(content!); }
            catch (JsonException) { return Fail(UnlockGrantReadOutcome.InvalidRequest); }
            if (cursor is null || cursor.Version != 1 || cursor.Context != context || cursor.ExpiresAt <= clock.GetUtcNow()
                || ParseParent(cursor.After)?.Name != parent.Name)
                return Fail(UnlockGrantReadOutcome.InvalidRequest);
        }
        UnlockGrantReadSnapshot? snapshot;
        try { snapshot = await repository.ReadAsync(parent.Name, cancellationToken); }
        catch (VerificationPersistenceUnavailableException) { return Fail(UnlockGrantReadOutcome.PersistenceUnavailable); }
        var current = await authorizer.AuthorizeAsync(actor, VerificationOperation.ListUnlockGrants, parent, cancellationToken);
        if (current.Status != AccessStatus.Allowed) return Fail(AccessFailure(current.Status));
        if (snapshot is null) return Fail(UnlockGrantReadOutcome.NotFound);
        var projected = Project(parent, snapshot);
        if (projected.Outcome != UnlockGrantReadOutcome.Success) return projected;
        var now = clock.GetUtcNow();
        var revision = Hash(new { snapshot.FirstStage!.ETag, expired = now >= snapshot.FirstStage.CloseTime,
            snapshot.CurrentGrantId, rows = projected.Grants.OrderBy(x => x.Name, StringComparer.Ordinal)
                .Select(VersionRow).ToArray() });
        if (cursor is not null && (cursor.ExpiresAt <= now || cursor.Revision != revision
            || !projected.Grants.Any(x => x.Name == cursor.After))) return Fail(UnlockGrantReadOutcome.InvalidRequest);
        var selected = projected.Grants.Where(x => state is null || x.State == state)
            .Where(x => cursor is null || (order == "name desc" ? StringComparer.Ordinal.Compare(x.Name, cursor.After) < 0
                : StringComparer.Ordinal.Compare(x.Name, cursor.After) > 0));
        var sorted = order == "name desc" ? selected.OrderByDescending(x => x.Name, StringComparer.Ordinal).ToArray()
            : selected.OrderBy(x => x.Name, StringComparer.Ordinal).ToArray();
        var page = sorted.Take(size).ToArray();
        var next = sorted.Length <= size ? "" : tokens.Protect(JsonSerializer.Serialize(new Cursor(1, context, revision,
            page[^1].Name, cursor?.ExpiresAt ?? now.Add(pagination.TokenLifetime))));
        return new(UnlockGrantReadOutcome.Success, page, next);
    }

    private UnlockGrantListPage Project(VerificationTarget parent, UnlockGrantReadSnapshot snapshot)
    {
        var stage = snapshot.FirstStage; var now = clock.GetUtcNow(); var age = now - snapshot.SnapshotTime;
        if (snapshot.SchoolName != parent.Name || !snapshot.IntegrityValid || stage is null
            || stage.Name != $"verificationPeriods/{parent.Period}/stages/first" || stage.OpenTime >= stage.CloseTime
            || age < TimeSpan.Zero || age > freshness.MaximumSnapshotAge || snapshot.Grants is null)
            return Fail(UnlockGrantReadOutcome.DataUnavailable);
        var views = new List<UnlockGrantReadView>(); var names = new HashSet<string>(StringComparer.Ordinal);
        foreach (var fact in snapshot.Grants)
        {
            if (fact is null || ParseParent(fact.Name)?.Name != parent.Name
                || !names.Add(fact.Name) || string.IsNullOrWhiteSpace(fact.Reason) || string.IsNullOrWhiteSpace(fact.ETag)
                || fact.CreateTime == default || fact.CreateTime > snapshot.SnapshotTime
                || fact.Actor is null || fact.Actor.Subject == Guid.Empty || string.IsNullOrWhiteSpace(fact.Actor.Issuer)
                || string.IsNullOrWhiteSpace(fact.Actor.LegacyUserKey)
                || (fact.ConsumedSubmissionId is null) != (fact.ConsumedAt is null)
                || fact.ConsumedAt is { } consumedAt && consumedAt < fact.CreateTime
                || fact.Scope == "SCHOOL_PERIOD" && fact.ReportCheck is not null
                || fact.Scope == "REPORT_CHECK" && (!VerificationResourceName.TryParse(fact.ReportCheck, out var check)
                    || check!.Check is null || check.Period != parent.Period || check.School != parent.School)
                || fact.Scope is not ("SCHOOL_PERIOD" or "REPORT_CHECK")) return Fail(UnlockGrantReadOutcome.DataUnavailable);
            if (fact.ConsumedSubmissionId is null && snapshot.CurrentGrantId is null)
                return Fail(UnlockGrantReadOutcome.DataUnavailable);
            var state = fact.ConsumedSubmissionId is not null ? "CONSUMED"
                : now >= stage.CloseTime ? "EXPIRED"
                : now < stage.OpenTime ? null : "ACTIVE";
            if (state is null) return Fail(UnlockGrantReadOutcome.DataUnavailable);
            views.Add(new(fact.Name, fact.Scope, fact.ReportCheck, fact.Reason,
                UnlockGrantRepresentationVersion.Compute(fact.ETag, stage.ETag, state), state,
                fact.CreateTime, stage.CloseTime, fact.Actor));
        }
        return new(UnlockGrantReadOutcome.Success, views);
    }

    private sealed record GrantVersion(string Name, string ETag, string State);
    private GrantVersion VersionRow(UnlockGrantReadView grant) => new(grant.Name, grant.ETag, grant.State);

    private static VerificationTarget? ParseParent(string? name)
    {
        const string marker = "/unlockGrants/";
        var offset = name?.LastIndexOf(marker, StringComparison.Ordinal) ?? -1;
        return offset > 0 && Guid.TryParseExact(name![(offset + marker.Length)..], "N", out var id)
            && id != Guid.Empty && name[(offset + marker.Length)..] == id.ToString("N")
            && VerificationTarget.TryParse(name[..offset], out var parent)
            && parent!.Kind == VerificationTargetKind.SchoolVerification ? parent : null;
    }
    private static (string? State, string Order)? ParseQuery(string? filter, string? order)
    {
        if (filter is null || order is null) return null;
        var canonicalOrder = order.Trim();
        if (filter.Length > 128 || order.Length > 64 || canonicalOrder is not ("" or "name" or "name desc")) return null;
        if (canonicalOrder.Length == 0) canonicalOrder = "name";
        if (filter.Length == 0) return (null, canonicalOrder);
        if (!filter.StartsWith("state=\"", StringComparison.Ordinal) || !filter.EndsWith('"')) return null;
        var state = filter[7..^1];
        return state is "ACTIVE" or "EXPIRED" or "CONSUMED" ? (state, canonicalOrder) : null;
    }
    private static UnlockGrantReadOutcome AccessFailure(AccessStatus status)
        => status == AccessStatus.Unavailable ? UnlockGrantReadOutcome.AccessUnavailable : UnlockGrantReadOutcome.Denied;
    private static UnlockGrantListPage Fail(UnlockGrantReadOutcome outcome) => new(outcome, []);
    private static string Hash<T>(T value) => Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(value)));
    private sealed record Cursor(int Version, string Context, string Revision, string After, DateTimeOffset ExpiresAt);
}
