using System.Security.Cryptography;
using System.Text.Json;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;

namespace IP.Verification.Application.Reminders;

public enum ReminderListOutcome
{
    Success, InvalidRequest, Denied, AccessUnavailable, NotFound, DataUnavailable, PersistenceUnavailable
}

public sealed record ReminderListPage(ReminderListOutcome Outcome, IReadOnlyList<ReminderStatusView> Reminders,
    string NextPageToken = "");

public sealed class ReminderListService(ResourceAuthorizer authorizer, IReminderListRepository repository,
    IPageTokenCodec tokens, ConfigurationListPolicy pagination, TimeProvider clock)
{
    public async Task<ReminderListPage> ListAsync(VerificationActor actor, ReminderListRequest request,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (request is null || !VerificationTarget.TryParse(request.Parent, out var parent)
            || parent!.Kind != VerificationTargetKind.SchoolVerification)
            return Fail(ReminderListOutcome.InvalidRequest);
        var denied = await Authorize(actor, parent, cancellationToken);
        if (denied is not null) return Fail(denied.Value);
        if (request.PageSize < 0 || request.PageToken is null || request.Filter is not ""
            || request.OrderBy is not ("" or "createTime desc"))
            return Fail(ReminderListOutcome.InvalidRequest);
        var size = Math.Min(request.PageSize == 0 ? pagination.DefaultPageSize
            : Math.Min(request.PageSize, pagination.MaximumPageSize), 200);
        var context = Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(new
        {
            purpose = "ReminderList/v1", actor.Issuer, actor.Subject, actor.LegacyUserKey,
            parent.Name, order = "createTime desc", pagination.TokenLifetime
        })));
        Cursor? cursor = null;
        if (request.PageToken.Length != 0)
        {
            if (!tokens.TryUnprotect(request.PageToken, out var content)) return Fail(ReminderListOutcome.InvalidRequest);
            try { cursor = JsonSerializer.Deserialize<Cursor>(content!); }
            catch (JsonException) { return Fail(ReminderListOutcome.InvalidRequest); }
            if (cursor is null || cursor.Version != 1 || cursor.Context != context
                || cursor.ExpiresAt <= clock.GetUtcNow() || cursor.Upper is null || !cursor.Upper.IsValid()
                || cursor.After is null || !cursor.After.IsValid() || cursor.After.CompareTo(cursor.Upper) > 0
                || cursor.Upper.CreateTime > clock.GetUtcNow())
                return Fail(ReminderListOutcome.InvalidRequest);
        }
        ReminderListRead read;
        try { read = await repository.ReadAsync(parent.Name, new(size, cursor?.Upper, cursor?.After), cancellationToken); }
        catch (VerificationPersistenceUnavailableException)
        { cancellationToken.ThrowIfCancellationRequested(); return Fail(ReminderListOutcome.PersistenceUnavailable); }
        denied = await Authorize(actor, parent, cancellationToken);
        if (denied is not null) return Fail(denied.Value);
        if (cursor is not null && cursor.ExpiresAt <= clock.GetUtcNow()) return Fail(ReminderListOutcome.InvalidRequest);
        if (read.Status != ReminderListReadStatus.Found) return read.Status switch
        {
            ReminderListReadStatus.NotFound => Fail(ReminderListOutcome.NotFound),
            ReminderListReadStatus.DataUnavailable => Fail(ReminderListOutcome.DataUnavailable),
            _ => throw new InvalidOperationException("Unknown reminder list read status.")
        };
        var snapshot = read.Snapshot;
        if (snapshot is null || snapshot.Parent != parent.Name || snapshot.Reminders is null
            || snapshot.Reminders.Count > size || snapshot.HasMore && snapshot.Reminders.Count != size
            || cursor is not null && snapshot.Upper != cursor.Upper
            || snapshot.Upper is not null && (!snapshot.Upper.IsValid() || snapshot.Upper.CreateTime > clock.GetUtcNow()))
            return Fail(ReminderListOutcome.DataUnavailable);
        var views = new List<ReminderStatusView>(); ReminderPosition? previous = null;
        foreach (var fact in snapshot.Reminders)
        {
            if (fact is null) return Fail(ReminderListOutcome.DataUnavailable);
            var position = new ReminderPosition(fact.CreatedAt, fact.ReminderId);
            var projection = ReminderStatusReadService.Project(parent.Name, fact.ReminderId, fact);
            if (projection.Outcome != ReminderStatusReadOutcome.Success || snapshot.Upper is null
                || position.CompareTo(snapshot.Upper) > 0
                || previous is not null && position.CompareTo(previous) >= 0
                || cursor is not null && position.CompareTo(cursor.After) >= 0)
                return Fail(ReminderListOutcome.DataUnavailable);
            if (views.Count == 0 && cursor is null && position != snapshot.Upper)
                return Fail(ReminderListOutcome.DataUnavailable);
            views.Add(projection.Resource!); previous = position;
        }
        if (cursor is null && views.Count == 0 && snapshot.Upper is not null
            || snapshot.HasMore && (snapshot.Upper is null || previous is null))
            return Fail(ReminderListOutcome.DataUnavailable);
        cancellationToken.ThrowIfCancellationRequested();
        if (cursor is not null && cursor.ExpiresAt <= clock.GetUtcNow()) return Fail(ReminderListOutcome.InvalidRequest);
        var next = snapshot.HasMore ? tokens.Protect(JsonSerializer.Serialize(new Cursor(1, context,
            snapshot.Upper!, previous!, cursor?.ExpiresAt ?? clock.GetUtcNow().Add(pagination.TokenLifetime)))) : "";
        return new(ReminderListOutcome.Success, views.AsReadOnly(), next);
    }

    private async Task<ReminderListOutcome?> Authorize(VerificationActor actor, VerificationTarget target, CancellationToken ct)
    {
        var decision = await authorizer.AuthorizeAsync(actor, VerificationOperation.ReadReminder, target, ct);
        return decision.Status == AccessStatus.Allowed ? null : decision.Status == AccessStatus.Unavailable
            ? ReminderListOutcome.AccessUnavailable : ReminderListOutcome.Denied;
    }
    private static ReminderListPage Fail(ReminderListOutcome outcome) => new(outcome, []);
    private sealed record Cursor(int Version, string Context, ReminderPosition Upper, ReminderPosition After,
        DateTimeOffset ExpiresAt);
}
