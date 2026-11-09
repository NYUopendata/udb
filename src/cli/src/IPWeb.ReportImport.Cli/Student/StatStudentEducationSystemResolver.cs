using IPWeb.ReportImport.Cli.Queries;

namespace IPWeb.ReportImport.Cli.Student;

public sealed record ResolvedStatStudentEducationSystem(string? Dns, string? Level);

public sealed class StatStudentEducationSystemResolutionException(
    string code,
    string message,
    int sourceRowNumber,
    string field = "EducationSystemName",
    Exception? innerException = null)
    : Exception(message, innerException)
{
    public string Code { get; } = code;
    public int SourceRowNumber { get; } = sourceRowNumber;
    public string Field { get; } = field;
}

public interface IStatStudentEducationSystemResolver
{
    string Mode { get; }

    ResolvedStatStudentEducationSystem Resolve(
        string educationSystemName,
        int sourceRowNumber,
        bool requireDns = true,
        bool requireLevel = true);
}

public sealed class DapperStatStudentEducationSystemResolver(
    IStatStudentEducationSystemReferenceQueryService queryService) : IStatStudentEducationSystemResolver
{
    private readonly Dictionary<string, IReadOnlyList<StatStudentEducationSystemReference>> cache =
        new(StringComparer.Ordinal);

    public DapperStatStudentEducationSystemResolver(IDbConnectionFactory connectionFactory)
        : this(new DapperStatStudentEducationSystemReferenceQueryService(connectionFactory))
    {
    }

    public string Mode => "Dapper";

    public ResolvedStatStudentEducationSystem Resolve(
        string educationSystemName,
        int sourceRowNumber,
        bool requireDns = true,
        bool requireLevel = true)
    {
        if (string.IsNullOrWhiteSpace(educationSystemName))
        {
            throw new StatStudentEducationSystemResolutionException(
                "EducationSystemNameMissing",
                "Education system name is required for DNS/LEVEL lookup.",
                sourceRowNumber);
        }

        var name = educationSystemName.Trim();
        if (!cache.TryGetValue(name, out var matches))
        {
            try
            {
                matches = queryService.GetActiveByName(name);
                cache[name] = matches;
            }
            catch (Exception ex) when (ex is not OutOfMemoryException)
            {
                throw new StatStudentEducationSystemResolutionException(
                    ex is StatStudentEducationSystemSchemaUnsupportedException
                        ? "EducationSystemLookupSchemaUnsupported"
                        : "EducationSystemLookupUnavailable",
                    ex.Message,
                    sourceRowNumber,
                    innerException: ex);
            }
        }

        if (matches.Count == 0)
        {
            throw new StatStudentEducationSystemResolutionException(
                "EducationSystemLookupNotFound",
                $"Cannot resolve active education system '{name}'.",
                sourceRowNumber);
        }

        if (matches.Any(match =>
                (requireDns && string.IsNullOrWhiteSpace(match.Dns)) ||
                (requireLevel && string.IsNullOrWhiteSpace(match.Level))))
        {
            throw new StatStudentEducationSystemResolutionException(
                "EducationSystemLookupIncomplete",
                $"Active education system name '{name}' has a record without a required DNS/LEVEL value.",
                sourceRowNumber,
                requireDns && requireLevel ? "Dns,Level" : requireDns ? "Dns" : "Level");
        }

        var dimensions = matches
            .Select(match => (
                Dns: requireDns ? match.Dns!.Trim() : null,
                Level: requireLevel ? match.Level!.Trim() : null))
            .Distinct()
            .ToArray();
        if (dimensions.Length != 1)
        {
            throw new StatStudentEducationSystemResolutionException(
                "EducationSystemLookupAmbiguous",
                $"Active education system name '{name}' maps to multiple DNS/LEVEL pairs.",
                sourceRowNumber,
                requireDns && requireLevel ? "Dns,Level" : requireDns ? "Dns" : "Level");
        }

        return new ResolvedStatStudentEducationSystem(dimensions[0].Dns, dimensions[0].Level);
    }
}

public static class StatStudentEducationSystemResolverSupport
{
    public static (string Dns, string Level) ResolveDimensions(
        IStatStudentEducationSystemResolver? resolver,
        string? dns,
        string? level,
        string? educationSystemName,
        int sourceRowNumber)
    {
        var needDns = string.IsNullOrWhiteSpace(dns);
        var needLevel = string.IsNullOrWhiteSpace(level);
        if (!needDns && !needLevel)
        {
            return (dns!.Trim(), level!.Trim());
        }

        if (resolver is null)
        {
            throw new StatStudentEducationSystemResolutionException(
                "EducationSystemResolverUnavailable",
                "DNS/LEVEL values are missing and no education-system resolver is configured.",
                sourceRowNumber,
                needDns && needLevel ? "Dns,Level" : needDns ? "Dns" : "Level");
        }

        var resolved = resolver.Resolve(educationSystemName ?? string.Empty, sourceRowNumber, needDns, needLevel);
        return (
            needDns ? resolved.Dns! : dns!.Trim(),
            needLevel ? resolved.Level! : level!.Trim());
    }
}

