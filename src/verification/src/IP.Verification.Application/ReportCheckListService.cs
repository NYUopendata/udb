using System.Security.Cryptography;
using System.Text.Json;
using System.Text.RegularExpressions;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Application.Progress;
using IP.Verification.Contracts;

namespace IP.Verification.Application;

public sealed partial class ReportCheckListService(ResourceAuthorizer authorizer, IReportCheckListRepository repository,
    IPageTokenCodec tokens, ConfigurationListPolicy pagination, SchoolProgressReadPolicy freshness, TimeProvider clock)
{
    public async Task<ReportCheckListPage> ListAsync(VerificationActor actor, ReportCheckListRequest request, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (request is null || !VerificationTarget.TryParse(request.Parent, out var parent) || parent!.Kind != VerificationTargetKind.SchoolVerification)
            return Fail(ReportCheckListOutcome.InvalidRequest);
        var access = await authorizer.AuthorizeCollectionAsync(actor, VerificationOperation.ListReportChecks, parent, cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();
        if (access.Status != AccessStatus.Allowed) return Fail(AccessFailure(access.Status));
        if (request.PageSize < 0 || request.PageToken is null || !Query.TryParse(request.Filter, request.OrderBy, out var query))
            return Fail(ReportCheckListOutcome.InvalidRequest);
        var size = request.PageSize == 0 ? pagination.DefaultPageSize : Math.Min(request.PageSize, pagination.MaximumPageSize);
        var context = Hash(new { purpose = "ReportCheckList/v1", actor.Issuer, actor.Subject, actor.LegacyUserKey,
            request.Parent, query, access.ReadableNames, pagination.TokenLifetime });
        Cursor? cursor = null;
        if (request.PageToken.Length != 0)
        {
            if (!tokens.TryUnprotect(request.PageToken, out var content)) return Fail(ReportCheckListOutcome.InvalidRequest);
            try { cursor = JsonSerializer.Deserialize<Cursor>(content!); }
            catch (JsonException) { return Fail(ReportCheckListOutcome.InvalidRequest); }
            if (cursor is null || cursor.Version != 1 || cursor.Context != context || cursor.ExpiresAt <= clock.GetUtcNow()
                || cursor.After is null || !access.ReadableNames.Contains(cursor.After.Name, StringComparer.Ordinal))
                return Fail(ReportCheckListOutcome.InvalidRequest);
        }
        ReportCheckListSnapshot? snapshot;
        try { snapshot = await repository.ReadAsync(parent.Name, access.ReadableNames, cancellationToken); }
        catch (VerificationPersistenceUnavailableException)
        { cancellationToken.ThrowIfCancellationRequested(); return Fail(ReportCheckListOutcome.PersistenceUnavailable); }
        cancellationToken.ThrowIfCancellationRequested();
        // Reauthorize before returning even absence or an invalid snapshot; never disclose a revoked scope.
        var current = await authorizer.AuthorizeCollectionAsync(actor, VerificationOperation.ListReportChecks, parent, cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();
        if (current.Status != AccessStatus.Allowed) return Fail(AccessFailure(current.Status));
        if (!current.ReadableNames.SequenceEqual(access.ReadableNames, StringComparer.Ordinal)) return Fail(ReportCheckListOutcome.InvalidRequest);
        if (cursor is not null && cursor.ExpiresAt <= clock.GetUtcNow()) return Fail(ReportCheckListOutcome.InvalidRequest);
        if (snapshot is null) return Fail(ReportCheckListOutcome.NotFound);
        var membership = snapshot.Membership; var stage = snapshot.FirstStage;
        if (snapshot.Parent != parent.Name || snapshot.RequirementRevision <= 0 || !Fresh(snapshot.SnapshotTime)
            || stage is null || stage.Name != $"verificationPeriods/{parent.Period}/stages/first"
            || string.IsNullOrWhiteSpace(stage.ETag) || stage.OpenTime >= stage.CloseTime
            || membership is null || membership.Revision <= 0 || membership.ExpectedCount < 0
            || membership.Names is null || membership.Names.Count != membership.ExpectedCount
            || string.IsNullOrWhiteSpace(membership.SourceRevision) || membership.EstablishedAt > snapshot.SnapshotTime
            || snapshot.Checks is null) return Fail(ReportCheckListOutcome.DataUnavailable);
        var members = new HashSet<string>(StringComparer.Ordinal);
        foreach (var name in membership.Names)
            if (!VerificationTarget.TryParse(name, out var target) || target!.Kind != VerificationTargetKind.ReportCheck
                || target.Period != parent.Period || target.School != parent.School || !members.Add(name))
                return Fail(ReportCheckListOutcome.DataUnavailable);
        var visible = members.Intersect(access.ReadableNames, StringComparer.Ordinal).ToHashSet(StringComparer.Ordinal);
        if (snapshot.Checks.Count != visible.Count || (visible.Count > 0 && string.IsNullOrWhiteSpace(snapshot.OrderingRevision)))
            return Fail(ReportCheckListOutcome.DataUnavailable);
        var seen = new HashSet<string>(StringComparer.Ordinal); var reports = new HashSet<string>(StringComparer.Ordinal);
        var configs = new HashSet<string>(StringComparer.Ordinal); var candidates = new List<Candidate>();
        var app = new ReportCheckApplicability(parent.Name, membership.Revision, membership.ExpectedCount,
            members.Count, true, membership.SourceRevision, membership.EstablishedAt);
        foreach (var entry in snapshot.Checks)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (entry is null || entry.Check is null || !visible.Contains(entry.Check.Name) || !seen.Add(entry.Check.Name)
                || !reports.Add(entry.Check.ReportId) || entry.Config is null || !configs.Add(entry.Config.Name)
                || entry.Check.RequirementRevision != snapshot.RequirementRevision || entry.GroupOrder is null || entry.ReportOrder is null)
                return Fail(ReportCheckListOutcome.DataUnavailable);
            VerificationTarget.TryParse(entry.Check.Name, out var target);
            var projected = new ReportCheckSnapshotProjection().Project(target!, new(entry.Check, stage, entry.Config, app,
                entry.CurrentResponse, snapshot.SnapshotTime), freshness, clock);
            if (projected.Outcome != ReportCheckReadOutcome.Success) return Fail(ReportCheckListOutcome.DataUnavailable);
            candidates.Add(new(new(entry.Check.Name, entry.GroupOrder.Value, entry.ReportOrder.Value), projected.Resource!));
        }
        var revision = Hash(new { membership.Revision, membership.SourceRevision,
            members = members.Order(StringComparer.Ordinal).ToArray(), snapshot.OrderingRevision,
            positions = candidates.OrderBy(x => x.Position.Name, StringComparer.Ordinal)
                .Select(ProjectPosition).ToArray() });
        if (cursor is not null && (cursor.Revision != revision || !candidates.Any(x => x.Position == cursor.After)))
            return Fail(ReportCheckListOutcome.InvalidRequest);
        if (!Fresh(snapshot.SnapshotTime)) return Fail(ReportCheckListOutcome.DataUnavailable);
        if (cursor is not null && cursor.ExpiresAt <= clock.GetUtcNow()) return Fail(ReportCheckListOutcome.InvalidRequest);
        cancellationToken.ThrowIfCancellationRequested();
        var comparer = Comparer<Position>.Create((a,b) => Compare(a,b,query!.Order));
        var selected = candidates.Where(x => (query!.State is null || x.View.State == query.State)
                && (query.ReportConfig is null || x.View.ReportConfig == query.ReportConfig))
            .Where(x => cursor is null || comparer.Compare(x.Position, cursor.After) > 0)
            .OrderBy(x => x.Position, comparer).ToArray();
        var page = selected.Take(size).ToArray();
        var next = selected.Length <= size ? "" : tokens.Protect(JsonSerializer.Serialize(new Cursor(1, context, revision,
            page[^1].Position, cursor?.ExpiresAt ?? clock.GetUtcNow().Add(pagination.TokenLifetime))));
        return new(ReportCheckListOutcome.Success, page.Select(x => x.View).ToArray(), next);
    }
    private object ProjectPosition(Candidate candidate) => new { candidate.Position, candidate.View.ReportConfig };
    private bool Fresh(DateTimeOffset time) { var age = clock.GetUtcNow() - time; return age >= TimeSpan.Zero && age <= freshness.MaximumSnapshotAge; }
    private static ReportCheckListOutcome AccessFailure(AccessStatus status) => status == AccessStatus.Unavailable ? ReportCheckListOutcome.AccessUnavailable : ReportCheckListOutcome.Denied;
    private static ReportCheckListPage Fail(ReportCheckListOutcome outcome) => new(outcome, []);
    private static string Hash<T>(T value) => Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(value)));
    private sealed record Position(string Name, int GroupOrder, int ReportOrder);
    private sealed record Candidate(Position Position, ReportCheckView View);
    private sealed record Cursor(int Version, string Context, string Revision, Position After, DateTimeOffset ExpiresAt);
    private static int Compare(Position a, Position b, string order)
    {
        if (order == "name") return StringComparer.Ordinal.Compare(a.Name,b.Name);
        if (order == "name desc") return StringComparer.Ordinal.Compare(b.Name,a.Name);
        var group = a.GroupOrder.CompareTo(b.GroupOrder); if (group != 0) return group;
        var report = a.ReportOrder.CompareTo(b.ReportOrder); return report != 0 ? report : StringComparer.Ordinal.Compare(a.Name,b.Name);
    }
    [GeneratedRegex("\\A(section|state|reportConfig)\\s*=\\s*\"([A-Za-z0-9_/-]+)\"\\z", RegexOptions.CultureInvariant)]
    private static partial Regex Clause();
    private sealed record Query(string? Section, CheckProgressState? State, string? ReportConfig, string Order)
    {
        public static bool TryParse(string? filter, string? order, out Query? query)
        {
            query = null;
            if (filter is null || order is null || filter.Length > 512 || order.Length > 64) return false;
            order = order.Trim() switch { "" => "groupOrder,reportOrder,name", var value => value };
            if (order is not ("groupOrder,reportOrder,name" or "name" or "name desc")) return false;
            string? section = null; CheckProgressState? state = null; string? config = null;
            if (filter.Trim().Length != 0)
                foreach (var text in filter.Split(" AND ", StringSplitOptions.None))
                {
                    var match = Clause().Match(text.Trim()); if (!match.Success) return false;
                    var value = match.Groups[2].Value;
                    switch (match.Groups[1].Value)
                    {
                        case "section": if (section is not null || value != "first") return false; section = value; break;
                        case "state":
                            if (state is not null) return false;
                            state = value switch { "PENDING" => CheckProgressState.Pending, "COMPLETED" => CheckProgressState.Completed, "RECHECK_REQUIRED" => CheckProgressState.RecheckRequired, _ => null };
                            if (state is null) return false; break;
                        default:
                            if (config is not null || !ReportConfigName.TryParse(value, out _)) return false;
                            config = value; break;
                    }
                }
            query = new(section,state,config,order); return true;
        }
    }
}
