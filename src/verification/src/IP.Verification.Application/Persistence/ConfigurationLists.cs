namespace IP.Verification.Application.Persistence;

public enum ConfigurationCollection { Stages, ReportConfigs }
public sealed record ConfigurationListRequest(string Parent, int PageSize = 0, string PageToken = "", string Filter = "", string OrderBy = "");
public sealed record ConfigurationListPolicy
{
    public ConfigurationListPolicy(int defaultPageSize, int maximumPageSize, TimeSpan tokenLifetime)
    {
        if (defaultPageSize <= 0 || maximumPageSize < defaultPageSize || tokenLifetime <= TimeSpan.Zero)
            throw new ArgumentException("Explicit valid pagination policy is required.");
        DefaultPageSize = defaultPageSize; MaximumPageSize = maximumPageSize; TokenLifetime = tokenLifetime;
    }
    public int DefaultPageSize { get; }
    public int MaximumPageSize { get; }
    public TimeSpan TokenLifetime { get; }
}
public enum ConfigurationListOutcome { Success, Denied, AccessUnavailable, InvalidRequest, PersistenceUnavailable }
public sealed record ConfigurationPage<T>(ConfigurationListOutcome Outcome, IReadOnlyList<T> Items, string NextPageToken = "");
public interface IConfigurationListRepository
{
    // Names are the current, explicit server-resolved readable scope. Never broaden to the parent.
    Task<IReadOnlyList<StageSnapshot>> ReadStagesAsync(string parent, IReadOnlyList<string> names, CancellationToken cancellationToken);
    Task<IReadOnlyList<ReportConfigSnapshot>> ReadConfigsAsync(string parent, IReadOnlyList<string> names, CancellationToken cancellationToken);
}
public interface IPageTokenCodec
{
    string Protect(string content);
    bool TryUnprotect(string token, out string? content);
}
