using System.Text.Json;

namespace IPWeb.AccountingImport.Cli.Configuration;

public sealed class CliSettings
{
    private readonly IReadOnlyDictionary<string, string> _connectionStrings;

    private CliSettings(IReadOnlyDictionary<string, string> connectionStrings)
    {
        _connectionStrings = connectionStrings;
    }

    public static CliSettings LoadDefault()
    {
        var connectionStrings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var directory in CandidateDirectories())
        {
            LoadFile(Path.Combine(directory, "appsettings.json"), connectionStrings);
            LoadFile(Path.Combine(directory, "appsettings.local.json"), connectionStrings);
        }

        return new CliSettings(connectionStrings);
    }

    public string? GetConnectionString(string name)
        => _connectionStrings.GetValueOrDefault(name);

    private static IEnumerable<string> CandidateDirectories()
        => new[]
            {
                AppContext.BaseDirectory,
                Directory.GetCurrentDirectory(),
            }
            .Where(static directory => !string.IsNullOrWhiteSpace(directory))
            .Distinct(StringComparer.OrdinalIgnoreCase);

    private static void LoadFile(string path, IDictionary<string, string> connectionStrings)
    {
        if (!File.Exists(path))
        {
            return;
        }

        using var document = JsonDocument.Parse(File.ReadAllText(path));
        if (!document.RootElement.TryGetProperty("ConnectionStrings", out var section) ||
            section.ValueKind != JsonValueKind.Object)
        {
            return;
        }

        foreach (var property in section.EnumerateObject())
        {
            connectionStrings[property.Name] = property.Value.GetString() ?? string.Empty;
        }
    }
}
