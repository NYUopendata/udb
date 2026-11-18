using System.Security.Cryptography;
using System.Text.Json;
using System.Text.RegularExpressions;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Application.Progress;
using IP.Verification.Contracts;

namespace IP.Verification.Application;

public sealed partial class SchoolProgressListService(ResourceAuthorizer authorizer, ISchoolProgressListRepository repository,
    IPageTokenCodec tokens, ConfigurationListPolicy pagination, SchoolProgressReadPolicy freshness, TimeProvider clock)
{
    public async Task<SchoolProgressListPage> ListAsync(VerificationActor actor, SchoolProgressListRequest request, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (request is null || !VerificationTarget.TryParse(request.Parent, out var parent) || parent!.Kind != VerificationTargetKind.Period)
            return Fail(SchoolProgressListOutcome.InvalidRequest);
        var access = await authorizer.AuthorizeCollectionAsync(actor, VerificationOperation.ListSchoolVerifications, parent, cancellationToken);
        if (access.Status != AccessStatus.Allowed) return Fail(AccessFailure(access.Status));
        if (request.PageSize < 0 || request.PageToken is null || !Query.TryParse(request.Filter, request.OrderBy, out var query))
            return Fail(SchoolProgressListOutcome.InvalidRequest);
        var size = request.PageSize == 0 ? pagination.DefaultPageSize : Math.Min(request.PageSize, pagination.MaximumPageSize);
        var context = Hash(new { purpose = "SchoolProgressList/v1", actor.Issuer, actor.Subject, actor.LegacyUserKey,
            request.Parent, query, access.ReadableNames, pagination.TokenLifetime });
        Cursor? cursor = null;
        if (request.PageToken.Length != 0)
        {
            if (!tokens.TryUnprotect(request.PageToken, out var content)) return Fail(SchoolProgressListOutcome.InvalidRequest);
            try { cursor = JsonSerializer.Deserialize<Cursor>(content!); }
            catch (JsonException) { return Fail(SchoolProgressListOutcome.InvalidRequest); }
            if (cursor is null || cursor.Version != 1 || cursor.Context != context || cursor.ExpiresAt <= clock.GetUtcNow()
                || cursor.After is null || string.IsNullOrWhiteSpace(cursor.After.StatisticalCode)
                || !access.ReadableNames.Contains(cursor.After.Name, StringComparer.Ordinal)) return Fail(SchoolProgressListOutcome.InvalidRequest);
        }
        SchoolProgressListSnapshot? snapshot;
        try { snapshot = await repository.ReadAsync(request.Parent, access.ReadableNames, cancellationToken); }
        catch (VerificationPersistenceUnavailableException) { return Fail(SchoolProgressListOutcome.PersistenceUnavailable); }
        if (snapshot is null || snapshot.Parent != request.Parent || string.IsNullOrWhiteSpace(snapshot.RosterRevision)
            || snapshot.ExpectedSchoolCount < 0 || snapshot.Schools is null || snapshot.ExpectedSchoolCount != snapshot.Schools.Count
            || !Fresh(snapshot.SnapshotTime)) return Fail(SchoolProgressListOutcome.DataUnavailable);
        var scope = access.ReadableNames.ToHashSet(StringComparer.Ordinal); var seen = new HashSet<string>(StringComparer.Ordinal);
        foreach (var entry in snapshot.Schools)
            if (entry is null || !scope.Contains(entry.Name) || !seen.Add(entry.Name) || string.IsNullOrWhiteSpace(entry.StatisticalCode)
                || !VerificationTarget.TryParse(entry.Name, out var target) || target!.Kind != VerificationTargetKind.SchoolVerification || target.Period != parent.Period
                || entry.Snapshot is null || entry.Snapshot.SnapshotTime != snapshot.SnapshotTime)
                return Fail(SchoolProgressListOutcome.DataUnavailable);
        var roster = Hash(new { snapshot.RosterRevision, entries = snapshot.Schools.OrderBy(x => x.Name, StringComparer.Ordinal).Select(x => new Position(x.Name, x.StatisticalCode)).ToArray() });
        if (cursor is not null && (cursor.Roster != roster || !snapshot.Schools.Any(x => x.Name == cursor.After.Name && x.StatisticalCode == cursor.After.StatisticalCode)))
            return Fail(SchoolProgressListOutcome.InvalidRequest);
        var candidates = new List<Candidate>(); StageSnapshot? firstStage = null;
        foreach (var entry in snapshot.Schools)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (firstStage is not null && entry.Snapshot.FirstStage != firstStage) return Fail(SchoolProgressListOutcome.DataUnavailable);
            VerificationTarget.TryParse(entry.Name, out var target);
            var result = SchoolProgressReadService.Project(target!, entry.Snapshot, freshness, clock);
            if (result.Outcome != SchoolProgressReadOutcome.Success) return Fail(SchoolProgressListOutcome.DataUnavailable);
            firstStage ??= entry.Snapshot.FirstStage;
            candidates.Add(new(new(entry.Name, entry.StatisticalCode), result.Resource!));
        }
        // A slow read must not return a page under a scope that was revoked while obtaining it.
        var current = await authorizer.AuthorizeCollectionAsync(actor, VerificationOperation.ListSchoolVerifications, parent, cancellationToken);
        if (current.Status != AccessStatus.Allowed) return Fail(AccessFailure(current.Status));
        if (!current.ReadableNames.SequenceEqual(access.ReadableNames, StringComparer.Ordinal)) return Fail(SchoolProgressListOutcome.InvalidRequest);
        if (cursor is not null && cursor.ExpiresAt <= clock.GetUtcNow()) return Fail(SchoolProgressListOutcome.InvalidRequest);
        if (!Fresh(snapshot.SnapshotTime)) return Fail(SchoolProgressListOutcome.DataUnavailable);
        cancellationToken.ThrowIfCancellationRequested();
        var comparer = Comparer<Position>.Create((a,b) => Compare(a,b,query!.Order));
        var selected = candidates.Where(x => (query!.School is null || x.Position.Name == request.Parent + "/schoolVerifications/" + query.School)
                && (query.State is null || x.View.Progress.State == query.State))
            .Where(x => cursor is null || comparer.Compare(x.Position, cursor.After) > 0)
            .OrderBy(x => x.Position, comparer).ToArray();
        var page = selected.Take(size).ToArray();
        var next = selected.Length <= size ? "" : tokens.Protect(JsonSerializer.Serialize(new Cursor(1, context, roster, page[^1].Position,
            cursor?.ExpiresAt ?? clock.GetUtcNow().Add(pagination.TokenLifetime))));
        return new(SchoolProgressListOutcome.Success, page.Select(x => x.View).ToArray(), next);
    }
    private bool Fresh(DateTimeOffset time) { var age = clock.GetUtcNow() - time; return age >= TimeSpan.Zero && age <= freshness.MaximumSnapshotAge; }
    private static SchoolProgressListOutcome AccessFailure(AccessStatus status) => status == AccessStatus.Unavailable ? SchoolProgressListOutcome.AccessUnavailable : SchoolProgressListOutcome.Denied;
    private static SchoolProgressListPage Fail(SchoolProgressListOutcome outcome) => new(outcome, []);
    private static string Hash<T>(T value) => Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(value)));
    private sealed record Position(string Name, string StatisticalCode);
    private sealed record Candidate(Position Position, SchoolProgressView View);
    private sealed record Cursor(int Version, string Context, string Roster, Position After, DateTimeOffset ExpiresAt);
    private static int Compare(Position a, Position b, string order)
    {
        if (order is "name" or "name desc") return order == "name" ? StringComparer.Ordinal.Compare(a.Name,b.Name) : StringComparer.Ordinal.Compare(b.Name,a.Name);
        var code = order == "statisticalCode desc,name" ? StringComparer.Ordinal.Compare(b.StatisticalCode,a.StatisticalCode) : StringComparer.Ordinal.Compare(a.StatisticalCode,b.StatisticalCode);
        return code != 0 ? code : StringComparer.Ordinal.Compare(a.Name,b.Name);
    }
    [GeneratedRegex("\\A(school|state)\\s*=\\s*\"([A-Za-z0-9_-]+)\"\\z", RegexOptions.CultureInvariant)]
    private static partial Regex Clause();
    private sealed record Query(string? School, SchoolProgressState? State, string Order)
    {
        public static bool TryParse(string? filter, string? order, out Query? query)
        {
            query = null;
            if (filter is null || order is null || filter.Length > 256 || order.Length > 64) return false;
            order = order.Trim() switch { "" or "statisticalCode" => "statisticalCode,name", "statisticalCode desc" => "statisticalCode desc,name", var value => value };
            if (order is not ("name" or "name desc" or "statisticalCode,name" or "statisticalCode desc,name")) return false;
            string? school = null; SchoolProgressState? state = null;
            if (filter.Trim().Length != 0)
                foreach (var text in filter.Split(" AND ", StringSplitOptions.None))
                {
                    var match = Clause().Match(text.Trim()); if (!match.Success) return false; var value = match.Groups[2].Value;
                    if (match.Groups[1].Value == "school")
                    {
                        if (school is not null || !VerificationResourceName.TryParse("verificationPeriods/p/schoolVerifications/" + value, out var name) || name!.School is null || name.Check is not null) return false;
                        school = value;
                    }
                    else
                    {
                        if (state is not null) return false;
                        state = value switch { "NOT_STARTED" => SchoolProgressState.NotStarted, "IN_PROGRESS" => SchoolProgressState.InProgress, "COMPLETED" => SchoolProgressState.Completed, "NOT_REQUIRED" => SchoolProgressState.NoChecksRequired, _ => null };
                        if (state is null) return false;
                    }
                }
            query = new(school,state,order); return true;
        }
    }
}
