using System.Security.Cryptography;
using System.Text.Json;
using System.Text.RegularExpressions;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;

namespace IP.Verification.Application;

public sealed class BatchOperationListService(ResourceAuthorizer authorizer, IBatchOperationListRepository repository,
    IPageTokenCodec tokens, ConfigurationListPolicy pagination, TimeProvider clock)
{
    public async Task<BatchOperationListPage> ListAsync(VerificationActor actor, BatchOperationListRequest request, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (request is null || !VerificationTarget.TryParse(request.Parent, out var parent) || parent!.Kind != VerificationTargetKind.SchoolVerification)
            return Fail(BatchOperationListOutcome.InvalidRequest);
        var denied = await Authorize(actor, parent, cancellationToken);
        if (denied is not null) return Fail(denied.Value);
        if (request.PageSize < 0 || request.PageToken is null || request.Filter is null || request.Filter.Length > 64)
            return Fail(BatchOperationListOutcome.InvalidRequest);
        if (request.ReturnPartialSuccess) return Fail(BatchOperationListOutcome.Unimplemented);
        bool? done = null;
        if (request.Filter.Trim().Length != 0)
        {
            var match = Regex.Match(request.Filter.Trim(), @"^done\s*=\s*(true|false)$", RegexOptions.CultureInvariant);
            if (!match.Success) return Fail(BatchOperationListOutcome.InvalidRequest);
            done = match.Groups[1].Value == "true";
        }
        var size = request.PageSize == 0 ? pagination.DefaultPageSize : Math.Min(request.PageSize, pagination.MaximumPageSize);
        var context = Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(new
            { purpose = "BatchOperationList/v1", actor.Issuer, actor.Subject, actor.LegacyUserKey, request.Parent, done, pagination.TokenLifetime })));
        Cursor? cursor = null;
        if (request.PageToken.Length != 0)
        {
            if (!tokens.TryUnprotect(request.PageToken, out var content)) return Fail(BatchOperationListOutcome.InvalidRequest);
            try { cursor = JsonSerializer.Deserialize<Cursor>(content!); }
            catch (JsonException) { return Fail(BatchOperationListOutcome.InvalidRequest); }
            if (cursor is null || cursor.Version != 1 || cursor.Context != context || cursor.ExpiresAt <= clock.GetUtcNow()
                || cursor.Upper is null || cursor.After is null || !cursor.Upper.IsValidFor(parent.Name) || !cursor.After.IsValidFor(parent.Name)
                || cursor.After.CompareTo(cursor.Upper) > 0 || cursor.Upper.CreateTime > clock.GetUtcNow())
                return Fail(BatchOperationListOutcome.InvalidRequest);
        }
        BatchOperationListRead read;
        try { read = await repository.ReadAsync(parent.Name, new(size, done, cursor?.Upper, cursor?.After), cancellationToken); }
        catch (VerificationPersistenceUnavailableException)
        { cancellationToken.ThrowIfCancellationRequested(); return Fail(BatchOperationListOutcome.PersistenceUnavailable); }
        denied = await Authorize(actor, parent, cancellationToken);
        if (denied is not null) return Fail(denied.Value);
        if (cursor is not null && cursor.ExpiresAt <= clock.GetUtcNow()) return Fail(BatchOperationListOutcome.InvalidRequest);
        if (read.Status != BatchJournalReadStatus.Found) return read.Status switch
        {
            BatchJournalReadStatus.NotFound => Fail(BatchOperationListOutcome.NotFound),
            BatchJournalReadStatus.DataUnavailable => Fail(BatchOperationListOutcome.DataUnavailable),
            _ => throw new InvalidOperationException("Unknown operation list read outcome.")
        };
        var snapshot = read.Snapshot;
        if (snapshot is null || snapshot.Parent != parent.Name || snapshot.Operations is null || snapshot.Operations.Count > size
            || (snapshot.HasMore && (snapshot.Operations.Count != size || snapshot.Operations.Count == 0))
            || (cursor is not null && snapshot.Upper != cursor.Upper)
            || (snapshot.Upper is not null && (!snapshot.Upper.IsValidFor(parent.Name) || snapshot.Upper.CreateTime > clock.GetUtcNow())))
            return Fail(BatchOperationListOutcome.DataUnavailable);
        var views = new List<BatchOperationView>(); BatchOperationPosition? previous = null;
        foreach (var operation in snapshot.Operations)
        {
            var view = BatchRespondService.Project(operation, parent.Name, null, clock);
            if (view is null) return Fail(BatchOperationListOutcome.DataUnavailable);
            var position = new BatchOperationPosition(view.CreateTime, view.Name);
            if (snapshot.Upper is null || position.CompareTo(snapshot.Upper) > 0
                || (previous is not null && position.CompareTo(previous) >= 0)
                || (cursor is not null && position.CompareTo(cursor.After) >= 0)
                || (done is not null && view.Done != done)) return Fail(BatchOperationListOutcome.DataUnavailable);
            if (views.Count == 0 && cursor is null && position != snapshot.Upper) return Fail(BatchOperationListOutcome.DataUnavailable);
            views.Add(view); previous = position;
        }
        if (cursor is null && views.Count == 0 && snapshot.Upper is not null) return Fail(BatchOperationListOutcome.DataUnavailable);
        cancellationToken.ThrowIfCancellationRequested();
        if (cursor is not null && cursor.ExpiresAt <= clock.GetUtcNow()) return Fail(BatchOperationListOutcome.InvalidRequest);
        var next = snapshot.HasMore ? tokens.Protect(JsonSerializer.Serialize(new Cursor(1, context, snapshot.Upper!, previous!,
            cursor?.ExpiresAt ?? clock.GetUtcNow().Add(pagination.TokenLifetime)))) : "";
        return new(BatchOperationListOutcome.Success, views.AsReadOnly(), next);
    }
    private async Task<BatchOperationListOutcome?> Authorize(VerificationActor actor, VerificationTarget parent, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();
        var decision = await authorizer.AuthorizeAsync(actor, VerificationOperation.ReadBatchOperation, parent, ct);
        ct.ThrowIfCancellationRequested();
        return decision.Status == AccessStatus.Allowed ? null : decision.Status == AccessStatus.Unavailable
            ? BatchOperationListOutcome.AccessUnavailable : BatchOperationListOutcome.Denied;
    }
    private static BatchOperationListPage Fail(BatchOperationListOutcome outcome) => new(outcome, []);
    private sealed record Cursor(int Version, string Context, BatchOperationPosition Upper, BatchOperationPosition After, DateTimeOffset ExpiresAt);
}
