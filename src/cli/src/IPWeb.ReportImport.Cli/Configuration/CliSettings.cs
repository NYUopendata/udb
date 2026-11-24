using System.Text.Json;
using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.ReportImport.Cli.Configuration;

public sealed class CliSettings
{
    private readonly IReadOnlyDictionary<string, string> _connectionStrings;
    private readonly IReadOnlyDictionary<string, int> _connectionStringVersions;
    private readonly IReadOnlyDictionary<string, string> _appSettings;
    private readonly IReadOnlyDictionary<string, int> _appSettingVersions;
    private readonly IReadOnlySet<string> _allowedTargets;

    private CliSettings(
        string environmentName,
        IReadOnlyDictionary<string, string> connectionStrings,
        IReadOnlyDictionary<string, int> connectionStringVersions,
        IReadOnlyDictionary<string, string> appSettings,
        IReadOnlyDictionary<string, int> appSettingVersions,
        IReadOnlySet<string> allowedTargets)
    {
        EnvironmentName = environmentName;
        _connectionStrings = connectionStrings;
        _connectionStringVersions = connectionStringVersions;
        _appSettings = appSettings;
        _appSettingVersions = appSettingVersions;
        _allowedTargets = allowedTargets;
    }

    public string EnvironmentName { get; }

    public static CliSettings LoadDefault()
    {
        var candidateDirectories = CandidateDirectories().ToArray();
        var environmentName = ResolveEnvironmentName(candidateDirectories);
        var connectionStrings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        var connectionStringVersions = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        var appSettings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        var appSettingVersions = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        var allowedTargets = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "json",
        };
        var order = 0;

        foreach (var directory in candidateDirectories)
        {
            LoadFile(Path.Combine(directory, "appsettings.json"), connectionStrings, connectionStringVersions, appSettings, appSettingVersions, allowedTargets, ref order);

            foreach (var fileName in EnvironmentFileNames(environmentName, isLocal: false))
            {
                LoadFile(Path.Combine(directory, fileName), connectionStrings, connectionStringVersions, appSettings, appSettingVersions, allowedTargets, ref order);
            }

            LoadFile(Path.Combine(directory, "appsettings.local.json"), connectionStrings, connectionStringVersions, appSettings, appSettingVersions, allowedTargets, ref order);

            foreach (var fileName in EnvironmentFileNames(environmentName, isLocal: true))
            {
                LoadFile(Path.Combine(directory, fileName), connectionStrings, connectionStringVersions, appSettings, appSettingVersions, allowedTargets, ref order);
            }
        }

        if (allowedTargets.Count == 0)
        {
            allowedTargets.Add("json");
        }

        return new CliSettings(environmentName, connectionStrings, connectionStringVersions, appSettings, appSettingVersions, allowedTargets);
    }

    public string? GetConnectionString(string name)
    {
        var environmentOverride = Environment.GetEnvironmentVariable(
            $"IPWEB_ACCOUNTING_IMPORT_{name.ToUpperInvariant()}_CONNECTION_STRING");
        if (!string.IsNullOrWhiteSpace(environmentOverride))
        {
            return environmentOverride.Trim();
        }

        _connectionStrings.TryGetValue(name, out var directValue);
        var directVersion = _connectionStringVersions.GetValueOrDefault(name, int.MinValue);

        if (_appSettings.TryGetValue(name, out var connectionName) &&
            !string.IsNullOrWhiteSpace(connectionName) &&
            _connectionStrings.TryGetValue(connectionName, out var mappedValue))
        {
            var appSettingVersion = _appSettingVersions.GetValueOrDefault(name, int.MinValue);
            var mappedVersion = _connectionStringVersions.GetValueOrDefault(connectionName, int.MinValue);
            if (Math.Max(appSettingVersion, mappedVersion) >= directVersion)
            {
                return mappedValue;
            }
        }

        return directValue;
    }

    /// <summary>讀取 AppSettings 一般設定值（例如 ReportDisplayDatabase）；未設定回傳 null。</summary>
    public string? GetAppSetting(string name)
        => _appSettings.TryGetValue(name, out var value) && !string.IsNullOrWhiteSpace(value) ? value.Trim() : null;

    public bool IsTargetAllowed(ReportPersistenceTarget target)
        => IsTargetAllowed(target.ToString());

    public bool IsTargetAllowed(string target)
        => _allowedTargets.Contains(target.ToLowerInvariant());

    private static IEnumerable<string> CandidateDirectories()
        => new[]
            {
                AppContext.BaseDirectory,
                Directory.GetCurrentDirectory(),
            }
            .Where(static directory => !string.IsNullOrWhiteSpace(directory))
            .Distinct(StringComparer.OrdinalIgnoreCase);

    private static string ResolveEnvironmentName(IEnumerable<string> candidateDirectories)
    {
        var environmentName = Environment.GetEnvironmentVariable("IPWEB_ACCOUNTING_IMPORT_ENVIRONMENT");
        if (!string.IsNullOrWhiteSpace(environmentName))
        {
            return environmentName.Trim();
        }

        environmentName = Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT");
        if (!string.IsNullOrWhiteSpace(environmentName))
        {
            return environmentName.Trim();
        }

        string? resolved = null;
        foreach (var directory in candidateDirectories)
        {
            resolved = TryReadEnvironmentName(Path.Combine(directory, "appsettings.json")) ?? resolved;
            resolved = TryReadEnvironmentName(Path.Combine(directory, "appsettings.local.json")) ?? resolved;
        }

        return string.IsNullOrWhiteSpace(resolved) ? "Debug" : resolved.Trim();
    }

    private static IEnumerable<string> EnvironmentFileNames(string environmentName, bool isLocal)
    {
        var suffix = isLocal ? ".local.json" : ".json";
        var candidates = new[]
        {
            environmentName,
            environmentName.ToLowerInvariant(),
        }.Distinct(StringComparer.Ordinal);

        foreach (var candidate in candidates)
        {
            yield return $"appsettings.{candidate}{suffix}";
        }
    }

    private static string? TryReadEnvironmentName(string path)
    {
        if (!File.Exists(path))
        {
            return null;
        }

        using var document = JsonDocument.Parse(File.ReadAllText(path));
        return document.RootElement.TryGetProperty("EnvironmentName", out var environmentNameProperty) &&
               environmentNameProperty.ValueKind == JsonValueKind.String
            ? environmentNameProperty.GetString()
            : null;
    }

    private static void LoadFile(
        string path,
        IDictionary<string, string> connectionStrings,
        IDictionary<string, int> connectionStringVersions,
        IDictionary<string, string> appSettings,
        IDictionary<string, int> appSettingVersions,
        ISet<string> allowedTargets,
        ref int order)
    {
        if (!File.Exists(path))
        {
            return;
        }

        using var document = JsonDocument.Parse(File.ReadAllText(path));

        if (document.RootElement.TryGetProperty("ConnectionStrings", out var connectionSection) &&
            connectionSection.ValueKind == JsonValueKind.Object)
        {
            foreach (var property in connectionSection.EnumerateObject())
            {
                connectionStrings[property.Name] = property.Value.GetString() ?? string.Empty;
                connectionStringVersions[property.Name] = ++order;
            }
        }

        if (document.RootElement.TryGetProperty("AppSettings", out var appSettingsSection) &&
            appSettingsSection.ValueKind == JsonValueKind.Object)
        {
            foreach (var property in appSettingsSection.EnumerateObject())
            {
                appSettings[property.Name] = property.Value.GetString() ?? string.Empty;
                appSettingVersions[property.Name] = ++order;
            }
        }

        if (document.RootElement.TryGetProperty("Persistence", out var persistenceSection) &&
            persistenceSection.ValueKind == JsonValueKind.Object &&
            persistenceSection.TryGetProperty("AllowedTargets", out var allowedTargetsSection) &&
            allowedTargetsSection.ValueKind == JsonValueKind.Array)
        {
            allowedTargets.Clear();
            foreach (var item in allowedTargetsSection.EnumerateArray())
            {
                var value = item.GetString();
                if (!string.IsNullOrWhiteSpace(value))
                {
                    allowedTargets.Add(value.Trim().ToLowerInvariant());
                }
            }
        }
    }
}
