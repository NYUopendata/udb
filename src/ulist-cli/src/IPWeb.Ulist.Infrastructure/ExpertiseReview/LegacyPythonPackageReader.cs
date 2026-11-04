using System.Collections.ObjectModel;
using System.Text.Json;
using System.Text.Json.Serialization;
using IPWeb.Ulist.Application.ExpertiseReview;
namespace IPWeb.Ulist.Infrastructure.ExpertiseReview;

public sealed record LegacyPythonManifestCase(string CaseId,IReadOnlyList<ReviewArtifactRef> Artifacts);
public sealed record LegacyPythonManifest(int SchemaVersion,string BaselineCommit,ReviewArtifactRef Prepared,
    ReviewArtifactRef Run,ReviewArtifactRef Decisions,ReviewArtifactRef? Remarks,ReviewArtifactRef? RemarkJournal,
    IReadOnlyList<LegacyPythonManifestCase> Cases);
public enum LegacyPythonFileStatus { Verified,Missing,HashMismatch,Unreadable }
public sealed record LegacyPythonFileCheck(ReviewArtifactRef Expected,string? ObservedHash,LegacyPythonFileStatus Status);
public sealed record LegacyPythonCaseFiles(string CaseId,ReadOnlyCollection<string> FailedFiles);
public sealed record LegacyPythonPackageReport(string ManifestHash,string ReportHash,LegacyPythonManifest Manifest,
    ReadOnlyCollection<LegacyPythonFileCheck> Files,ReadOnlyCollection<LegacyPythonCaseFiles> Cases,
    int Total,int VerifiedCases,int Exceptions);

// Verifies bytes only. Semantic parsing and SQL report/commit must re-read the pinned references.
public sealed class LegacyPythonPackageReader(string root)
{
    private readonly ReviewArtifactStore artifacts=new(root);
    private const string Baseline="096546cfc6bd17f29f9f9f1825c03f3f88916daf";
    private static readonly JsonSerializerOptions Json=new(){PropertyNamingPolicy=JsonNamingPolicy.CamelCase,
        UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow};
    public async Task<LegacyPythonPackageReport> ReadAsync(string manifestPath,string? expectedManifestHash=null,CancellationToken ct=default)
    {
        ct.ThrowIfCancellationRequested();
        var reference=expectedManifestHash is null?await artifacts.FindAsync(manifestPath,ct)
            :new ReviewArtifactRef(manifestPath,expectedManifestHash);
        if(reference is null)throw new InvalidDataException("ExpertiseReview.LegacyManifestMissing");
        var manifest=Parse(await artifacts.ReadAsync(reference,ct));
        var shared=Shared(manifest).ToArray();
        var all=shared.Concat(manifest.Cases.SelectMany(c=>c.Artifacts)).OrderBy(f=>f.Path,StringComparer.Ordinal).ToArray();
        var checks=new List<LegacyPythonFileCheck>();
        foreach(var expected in all)
        {
            ct.ThrowIfCancellationRequested();
            try
            {
                var observed=await artifacts.FindAsync(expected.Path,ct);
                checks.Add(new(expected,observed?.Sha256,observed is null?LegacyPythonFileStatus.Missing
                    :observed.Sha256==expected.Sha256?LegacyPythonFileStatus.Verified:LegacyPythonFileStatus.HashMismatch));
            }
            catch(Exception ex) when(ex is IOException or UnauthorizedAccessException)
            {checks.Add(new(expected,null,LegacyPythonFileStatus.Unreadable));}
        }
        // No approval can be produced from a manifest replaced while its inventory was being checked.
        await artifacts.ReadAsync(reference,ct);
        var failed=checks.Where(f=>f.Status!=LegacyPythonFileStatus.Verified).Select(f=>f.Expected.Path).ToHashSet(StringComparer.Ordinal);
        var cases=manifest.Cases.OrderBy(c=>c.CaseId,StringComparer.Ordinal).Select(c=>new LegacyPythonCaseFiles(c.CaseId,
            Array.AsReadOnly(shared.Concat(c.Artifacts).Select(f=>f.Path).Where(failed.Contains).Order(StringComparer.Ordinal).ToArray()))).ToArray();
        var exceptions=cases.Count(c=>c.FailedFiles.Count!=0);
        var hash=ReviewPreparation.Hash(ReviewPreparation.CanonicalJson(new{SchemaVersion=1,ManifestHash=reference.Sha256,Files=checks}));
        return new(reference.Sha256,hash,manifest,checks.AsReadOnly(),Array.AsReadOnly(cases),cases.Length,cases.Length-exceptions,exceptions);
    }
    private static LegacyPythonManifest Parse(byte[] bytes)
    {
        try
        {
            using var doc=JsonDocument.Parse(bytes);RejectDuplicates(doc.RootElement);
            var m=JsonSerializer.Deserialize<LegacyPythonManifest>(bytes,Json)??throw Invalid();
            if(m.SchemaVersion!=1||m.BaselineCommit!=Baseline||m.Prepared is null||m.Run is null||m.Decisions is null||m.Cases is null)throw Invalid();
            if(m.Cases.Any(c=>c is null||!Token(c.CaseId)||c.Artifacts is null)
                ||m.Cases.Select(c=>c.CaseId).Distinct(StringComparer.Ordinal).Count()!=m.Cases.Count)throw Invalid();
            var all=Shared(m).Concat(m.Cases.SelectMany(c=>c.Artifacts)).ToArray();
            foreach(var f in all)
                if(f is null||!RelativePath(f.Path)||!Hash(f.Sha256))throw Invalid();
            if(all.Select(f=>f.Path).Distinct(StringComparer.Ordinal).Count()!=all.Length)throw Invalid();
            return m with{Cases=Array.AsReadOnly(m.Cases.Select(c=>c with{Artifacts=Array.AsReadOnly(c.Artifacts.ToArray())}).ToArray())};
        }
        catch(Exception ex) when(ex is JsonException or InvalidOperationException or NotSupportedException)
        {throw Invalid();}
    }
    private static IEnumerable<ReviewArtifactRef> Shared(LegacyPythonManifest m)
    {
        yield return m.Prepared;yield return m.Run;yield return m.Decisions;
        if(m.Remarks is not null)yield return m.Remarks;
        if(m.RemarkJournal is not null)yield return m.RemarkJournal;
    }
    private static void RejectDuplicates(JsonElement value)
    {
        if(value.ValueKind==JsonValueKind.Object)
        {
            var names=new HashSet<string>(StringComparer.Ordinal);
            foreach(var p in value.EnumerateObject())
            {if(!names.Add(p.Name))throw Invalid();RejectDuplicates(p.Value);}
        }
        else if(value.ValueKind==JsonValueKind.Array)foreach(var item in value.EnumerateArray())RejectDuplicates(item);
    }
    private static bool Token(string? value)=>!string.IsNullOrWhiteSpace(value)&&value==value.Trim()&&!value.Any(char.IsControl);
    private static bool Hash(string? value)=>value is {Length:64}&&value.All(c=>c is >= '0' and <= '9' or >= 'a' and <= 'f');
    private static bool RelativePath(string? value)=>Token(value)&&value!.Length<=1024&&!Path.IsPathRooted(value)
        &&!value.Contains('\\')&&!value.Contains(':')&&!value.Split('/').Any(p=>p is "" or "." or "..");
    private static InvalidDataException Invalid()=>new("ExpertiseReview.LegacyManifestInvalid");
}
