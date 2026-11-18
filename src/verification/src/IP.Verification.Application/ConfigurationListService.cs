using System.Security.Cryptography;
using System.Text.Json;
using System.Text.RegularExpressions;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;

namespace IP.Verification.Application;

public sealed partial class ConfigurationListService(ResourceAuthorizer authorizer, IConfigurationListRepository repository,
    IPageTokenCodec tokens, ConfigurationListPolicy policy, TimeProvider clock)
{
    public Task<ConfigurationPage<StageSnapshot>> ListStagesAsync(VerificationActor actor, ConfigurationListRequest request,
        CancellationToken cancellationToken = default)
        => List(actor, request, ConfigurationCollection.Stages, repository.ReadStagesAsync, x => new(x.Name, null), cancellationToken);
    public Task<ConfigurationPage<ReportConfigSnapshot>> ListConfigsAsync(VerificationActor actor, ConfigurationListRequest request,
        CancellationToken cancellationToken = default)
        => List(actor, request, ConfigurationCollection.ReportConfigs, repository.ReadConfigsAsync, x => new(x.Name, x.DisplayOrder), cancellationToken);

    private async Task<ConfigurationPage<T>> List<T>(VerificationActor actor, ConfigurationListRequest request, ConfigurationCollection collection,
        Func<string, IReadOnlyList<string>, CancellationToken, Task<IReadOnlyList<T>>> read,
        Func<T, Position> position, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (request is null || !VerificationTarget.TryParse(request.Parent, out var parent) || parent!.Kind != VerificationTargetKind.Period)
            return new(ConfigurationListOutcome.InvalidRequest, []);
        var operation = collection == ConfigurationCollection.Stages ? VerificationOperation.ListVerificationStages : VerificationOperation.ListReportConfigs;
        var access = await authorizer.AuthorizeCollectionAsync(actor, operation, parent, cancellationToken);
        if (access.Status != AccessStatus.Allowed)
            return new(access.Status == AccessStatus.Unavailable ? ConfigurationListOutcome.AccessUnavailable : ConfigurationListOutcome.Denied, []);
        if (request.PageSize < 0 || request.PageToken is null || !Query.TryParse(collection, request.Filter, request.OrderBy, out var query))
            return new(ConfigurationListOutcome.InvalidRequest, []);
        var size = request.PageSize == 0 ? policy.DefaultPageSize : Math.Min(request.PageSize, policy.MaximumPageSize);
        var context = Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(new
        { actor.Issuer, actor.Subject, actor.LegacyUserKey, collection, request.Parent, query, access.ReadableNames })));
        Position? after = null;
        if (request.PageToken.Length != 0)
        {
            if (!tokens.TryUnprotect(request.PageToken, out var content)) return new(ConfigurationListOutcome.InvalidRequest, []);
            Cursor? cursor;
            try { cursor = JsonSerializer.Deserialize<Cursor>(content!); }
            catch (JsonException) { return new(ConfigurationListOutcome.InvalidRequest, []); }
            if (cursor is null || cursor.Version != 1 || cursor.Context != context || cursor.ExpiresAt <= clock.GetUtcNow()
                || cursor.After is null || !access.ReadableNames.Contains(cursor.After.Name, StringComparer.Ordinal))
                return new(ConfigurationListOutcome.InvalidRequest, []);
            after = cursor.After;
        }
        IReadOnlyList<T> rows;
        try { rows = await read(request.Parent, access.ReadableNames, cancellationToken); }
        catch (VerificationPersistenceUnavailableException) { return new(ConfigurationListOutcome.PersistenceUnavailable, []); }
        var scope = access.ReadableNames.ToHashSet(StringComparer.Ordinal); var seen = new HashSet<string>(StringComparer.Ordinal);
        foreach (var row in rows)
            if (!scope.Contains(position(row).Name) || !seen.Add(position(row).Name)) throw new InvalidOperationException("Configuration list violated its authorized scope.");
        var comparer = Comparer<Position>.Create((a, b) => Compare(a, b, query!));
        var selected = rows.Where(x => x is not ReportConfigSnapshot config
                || (query!.Section is null || config.Stage == query.Section) && (query.State is null || config.State == query.State))
            .Where(x => after is null || comparer.Compare(position(x), after) > 0)
            .OrderBy(position, comparer).Take(size + 1L > int.MaxValue ? int.MaxValue : size + 1).ToArray();
        var page = selected.Take(size).ToArray();
        var next = selected.Length <= size ? "" : tokens.Protect(JsonSerializer.Serialize(new Cursor(1, context,
            position(page[^1]), clock.GetUtcNow().Add(policy.TokenLifetime))));
        return new(ConfigurationListOutcome.Success, page, next);
    }

    private sealed record Position(string Name, int? DisplayOrder);
    private sealed record Cursor(int Version, string Context, Position After, DateTimeOffset ExpiresAt);
    private static int Compare(Position a, Position b, Query query)
    {
        if (query.Order is "name" or "name desc")
            return query.Order == "name" ? StringComparer.Ordinal.Compare(a.Name, b.Name) : StringComparer.Ordinal.Compare(b.Name, a.Name);
        var result = (a.DisplayOrder is null).CompareTo(b.DisplayOrder is null);
        if (result == 0 && a.DisplayOrder is int aOrder && b.DisplayOrder is int bOrder)
            result = query.Order == "displayOrder desc,name" ? bOrder.CompareTo(aOrder) : aOrder.CompareTo(bOrder);
        return result != 0 ? result : StringComparer.Ordinal.Compare(a.Name, b.Name);
    }
    [GeneratedRegex("\\A(section|state)\\s*=\\s*\"([A-Za-z]+)\"\\z", RegexOptions.CultureInvariant)]
    private static partial Regex Clause();
    private sealed record Query(string? Section, string? State, string Order)
    {
        public static bool TryParse(ConfigurationCollection collection, string? filter, string? order, out Query? query)
        {
            query = null;
            if (filter is null || order is null || filter.Length > 256 || order.Length > 64) return false;
            var stage = collection == ConfigurationCollection.Stages;
            order = order.Trim();
            order = order switch { "" => stage ? "name" : "displayOrder,name", "displayOrder" => "displayOrder,name", "displayOrder desc" => "displayOrder desc,name", _ => order };
            if (order is not ("name" or "name desc") && (stage || order is not ("displayOrder,name" or "displayOrder desc,name"))) return false;
            string? section = null; string? state = null;
            if (filter.Trim().Length != 0)
            {
                if (stage) return false;
                foreach (var clause in filter.Split(" AND ", StringSplitOptions.None))
                {
                    var match = Clause().Match(clause.Trim()); if (!match.Success) return false;
                    var value = match.Groups[2].Value;
                    if (match.Groups[1].Value == "section") { if (section is not null || value is not ("first" or "second")) return false; section = value; }
                    else { if (state is not null || value is not ("OPEN" or "CLOSED")) return false; state = value; }
                }
            }
            query = new(section, state, order); return true;
        }
    }
}
