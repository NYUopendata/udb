using System.Buffers;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Application.Progress;
using IP.Verification.Contracts;

namespace IP.Verification.Application;

public sealed class CheckResponseReadService(ResourceAuthorizer authorizer, ICheckResponseReadRepository repository,
    IPageTokenCodec tokens, ConfigurationListPolicy pagination, SchoolProgressReadPolicy freshness, TimeProvider clock)
{
    public async Task<CheckResponseReadResult> GetAsync(VerificationActor actor, string name, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (!CheckResponseName.TryParse(name, out var response)) return new(CheckResponseReadOutcome.InvalidRequest);
        VerificationTarget.TryParse(response!.Parent, out var parent);
        var denied = await CheckAccess(actor, parent!, cancellationToken);
        if (denied is not null) return new(denied.Value);
        var window = new CheckResponseWindow(response.Revision, null, null, false, 1);
        var read = await Read(actor, parent!, window, cancellationToken);
        if (read.Outcome != CheckResponseReadOutcome.Success) return new(read.Outcome);
        var snapshot = read.Snapshot!;
        return snapshot.Responses!.Count == 0 ? new(CheckResponseReadOutcome.NotFound) : new(CheckResponseReadOutcome.Success, snapshot.Responses[0]);
    }

    public async Task<CheckResponseListPage> ListAsync(VerificationActor actor, CheckResponseListRequest request, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (request is null || !VerificationTarget.TryParse(request.Parent, out var parent) || parent!.Kind != VerificationTargetKind.ReportCheck)
            return Fail(CheckResponseReadOutcome.InvalidRequest);
        var denied = await CheckAccess(actor, parent, cancellationToken);
        if (denied is not null) return Fail(denied.Value);
        if (request.PageSize < 0 || request.PageToken is null || request.Filter is null || request.Filter.Trim().Length != 0
            || request.OrderBy is null || request.OrderBy.Length > 64) return Fail(CheckResponseReadOutcome.InvalidRequest);
        var order = request.OrderBy.Trim(); if (order.Length == 0) order = "responseRevision desc";
        if (order is not ("responseRevision" or "responseRevision desc")) return Fail(CheckResponseReadOutcome.InvalidRequest);
        var descending = order == "responseRevision desc";
        var size = request.PageSize == 0 ? pagination.DefaultPageSize : Math.Min(request.PageSize, pagination.MaximumPageSize);
        var context = Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(new
            { purpose = "CheckResponseHistory/v1", actor.Issuer, actor.Subject, actor.LegacyUserKey, request.Parent, order, pagination.TokenLifetime })));
        Cursor? cursor = null;
        if (request.PageToken.Length != 0)
        {
            if (!tokens.TryUnprotect(request.PageToken, out var content)) return Fail(CheckResponseReadOutcome.InvalidRequest);
            try { cursor = JsonSerializer.Deserialize<Cursor>(content!); }
            catch (JsonException) { return Fail(CheckResponseReadOutcome.InvalidRequest); }
            if (cursor is null || cursor.Version != 1 || cursor.Context != context || cursor.ExpiresAt <= clock.GetUtcNow()
                || cursor.Upper <= 0 || cursor.After <= 0 || cursor.After > cursor.Upper
                || (descending ? cursor.After <= 1 : cursor.After >= cursor.Upper)) return Fail(CheckResponseReadOutcome.InvalidRequest);
        }
        var window = new CheckResponseWindow(null, cursor?.Upper, cursor?.After, descending, size);
        var read = await Read(actor, parent, window, cancellationToken);
        if (read.Outcome != CheckResponseReadOutcome.Success) return Fail(read.Outcome);
        if (cursor is not null && cursor.ExpiresAt <= clock.GetUtcNow()) return Fail(CheckResponseReadOutcome.InvalidRequest);
        var snapshot = read.Snapshot!; var upper = cursor?.Upper ?? snapshot.LastRevision; var page = snapshot.Responses!;
        var more = page.Count > 0 && (descending ? page[^1].ResponseRevision > 1 : page[^1].ResponseRevision < upper);
        var next = more ? tokens.Protect(JsonSerializer.Serialize(new Cursor(1, context, upper, page[^1].ResponseRevision,
            cursor?.ExpiresAt ?? clock.GetUtcNow().Add(pagination.TokenLifetime)))) : "";
        cancellationToken.ThrowIfCancellationRequested();
        return new(CheckResponseReadOutcome.Success, page.ToArray(), next);
    }

    private async Task<CheckResponseReadOutcome?> CheckAccess(VerificationActor actor, VerificationTarget parent, CancellationToken token)
    {
        // A distinct capability on this exact ReportCheck grants history, not a prefix or an inferred current-read permission.
        var decision = await authorizer.AuthorizeAsync(actor, VerificationOperation.ReadCheckResponseHistory, parent, token);
        token.ThrowIfCancellationRequested();
        return decision.Status == AccessStatus.Allowed ? null : decision.Status == AccessStatus.Unavailable
            ? CheckResponseReadOutcome.AccessUnavailable : CheckResponseReadOutcome.Denied;
    }

    private async Task<(CheckResponseReadOutcome Outcome, CheckResponseReadSnapshot? Snapshot)> Read(VerificationActor actor,
        VerificationTarget parent, CheckResponseWindow window, CancellationToken token)
    {
        CheckResponseReadSnapshot? snapshot;
        try { snapshot = await repository.ReadAsync(parent.Name, window, token); }
        catch (VerificationPersistenceUnavailableException)
        { token.ThrowIfCancellationRequested(); return (CheckResponseReadOutcome.PersistenceUnavailable, null); }
        token.ThrowIfCancellationRequested();
        // Recheck even known absence. Historical actor status never replaces current reader authorization.
        var denied = await CheckAccess(actor, parent, token);
        if (denied is not null) return (denied.Value, null);
        if (snapshot is null) return (CheckResponseReadOutcome.NotFound, null);
        if (!Valid(snapshot, parent, window)) return (CheckResponseReadOutcome.DataUnavailable, null);
        return (CheckResponseReadOutcome.Success, snapshot);
    }

    private bool Valid(CheckResponseReadSnapshot snapshot, VerificationTarget parent, CheckResponseWindow window)
    {
        var age = clock.GetUtcNow() - snapshot.SnapshotTime;
        if (snapshot.Parent != parent.Name || snapshot.LastRevision < 0 || snapshot.Section != "first"
            || !ReportConfigName.TryParse(snapshot.ReportConfig, out var config) || config!.Period != parent.Period
            || age < TimeSpan.Zero || age > freshness.MaximumSnapshotAge || snapshot.Responses is null)
            return false;
        var upper = window.UpperRevision ?? snapshot.LastRevision;
        if (upper > snapshot.LastRevision) return false; // A retained immutable sequence cannot roll back while paging.
        long start; long available;
        if (window.ExactRevision is { } exact) { start = exact; available = exact <= snapshot.LastRevision ? 1 : 0; }
        else if (window.Descending) { start = window.AfterRevision is { } after ? after - 1 : upper; available = start; }
        else { var after = window.AfterRevision ?? 0; available = upper - after; start = available > 0 ? after + 1 : 0; }
        var expected = (int)Math.Min(available, window.Limit);
        if (snapshot.Responses.Count != expected) return false;
        for (var i = 0; i < expected; i++)
        {
            var row = snapshot.Responses[i]; var revision = window.Descending ? start - i : start + i;
            if (row is null || !CheckResponseName.TryParse(row.Name, out var name) || name!.Parent != parent.Name
                || name.Revision != revision || row.ResponseRevision != revision
                || string.IsNullOrWhiteSpace(row.DataRevision) || !ValidText(row.DataRevision)
                || row.Comment is null || !ValidText(row.Comment) || row.Actor is null
                || string.IsNullOrWhiteSpace(row.Actor.Issuer) || row.Actor.Subject == Guid.Empty || string.IsNullOrWhiteSpace(row.Actor.LegacyUserKey)
                || row.CreateTime == default || row.CreateTime > snapshot.SnapshotTime) return false;
        }
        // No current input length limit, active-account lookup or completion filter is applied to retained history.
        return true;
    }
    private static bool ValidText(string value)
    {
        var remaining = value.AsSpan();
        while (!remaining.IsEmpty)
        {
            if (Rune.DecodeFromUtf16(remaining, out _, out var consumed) != OperationStatus.Done) return false;
            remaining = remaining[consumed..];
        }
        return true;
    }
    private static CheckResponseListPage Fail(CheckResponseReadOutcome outcome) => new(outcome, []);
    private sealed record Cursor(int Version, string Context, long Upper, long After, DateTimeOffset ExpiresAt);
}
