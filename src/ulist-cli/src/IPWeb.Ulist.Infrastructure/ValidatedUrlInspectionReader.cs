using System.Text.Json;
using System.Text.Json.Serialization;
using IPWeb.Ulist.Application;
using IPWeb.Ulist.Domain.Rules;

namespace IPWeb.Ulist.Infrastructure;

/// <summary>只重用同一套件、相同規則與檢查實作的完整網址觀察；失效時回到新檢查。</summary>
public sealed class ValidatedUrlInspectionReader(string directory, TimeSpan maxAge, TimeProvider? clock = null)
{
    public UrlInspectionReuseCandidate Read(VerifiedImportPackage package)
    {
        if (maxAge <= TimeSpan.Zero || maxAge > TimeSpan.FromDays(1)) throw new ArgumentOutOfRangeException(nameof(maxAge));
        UrlInspectionReuseCandidate Miss(string reason) => new(null, new("Fresh", reason));
        try
        {
            using var document = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(directory, "import-result.json")));
            var root = document.RootElement;
            string? Text(string key) => root.GetProperty(key).GetString();
            if (Text("SchemaVersion") != "ulist.import-result.v1" || Text("Mode") != "validate" || root.GetProperty("Committed").GetBoolean() ||
                Text("Status") is not ("Validated" or "ValidatedWithIssues") || Text("UrlInspectionStatus") != "Completed") return Miss("NotValidated");
            if (root.GetProperty("Scope").Deserialize<ImportScope>() != package.Scope || Text("ContentFingerprint") != package.ContentFingerprint ||
                Text("ManifestSha256") != package.ManifestSha256 || Text("SemanticSha256") != package.SemanticSha256) return Miss("InputChanged");
            if (Text("RulesSha256") != ImportResultWriter.AssemblyHash(typeof(TeacherImportQuality)) ||
                Text("ApplicationSha256") != ImportResultWriter.AssemblyHash(typeof(ImportCandidatePlanner)) ||
                Text("ProgramSha256") != ImportResultWriter.AssemblyHash(typeof(HttpUrlAccessibilityProbe))) return Miss("RulesChanged");
            var inspection = root.GetProperty("UrlInspection").Deserialize<ImportUrlInspection>(new JsonSerializerOptions
                { Converters = { new JsonStringEnumConverter() } });
            if (inspection is null || Text("UrlInspectionSha256") != ImportCommitIdentity.Hash(inspection)) return Miss("InvalidSnapshot");
            if (!InspectImportUrls.CanReuse(package, inspection, (clock ?? TimeProvider.System).GetUtcNow(), maxAge)) return Miss("ExpiredOrIncomplete");
            return new(inspection, new("Reused", "ValidatedSnapshot"));
        }
        catch (FileNotFoundException) { return Miss("SnapshotMissing"); }
        catch (DirectoryNotFoundException) { return Miss("SnapshotMissing"); }
        catch (Exception e) when (e is JsonException or KeyNotFoundException or InvalidOperationException or FormatException)
        { return Miss("InvalidSnapshot"); }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        { return Miss("SnapshotUnreadable"); }
    }
}
