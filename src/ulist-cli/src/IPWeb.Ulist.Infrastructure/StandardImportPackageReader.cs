using System.Collections.ObjectModel;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using IPWeb.Ulist.Application;

namespace IPWeb.Ulist.Infrastructure;

/// <summary>核對標準Excel、四項產物、來源逐列紀錄及跨語言語意hash；不連資料庫。</summary>
public sealed class StandardImportPackageReader : IStandardImportPackageReader
{
    private static readonly string[] ArtifactNames = ["standard.xlsx", "provenance.jsonl", "normalization-errors.xlsx", "normalization-result.json"];
    private static readonly string[] Dispositions = ["declared_header_or_note", "blank", "explicitly_excluded", "emitted", "rejected"];
    private static readonly JsonSerializerOptions CoordinateJson = new() { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };

    public VerifiedImportPackage Read(string workbookPath, string manifestPath, ImportScope expectedScope)
    {
        if (expectedScope.Year < 0 || expectedScope.Semester is not (1 or 2) || expectedScope.Section is not ("first" or "second" or "third") || string.IsNullOrWhiteSpace(expectedScope.BatchId))
            throw new ImportPackageException("InvalidExpectedScope");
        try { return ReadCore(Path.GetFullPath(workbookPath), Path.GetFullPath(manifestPath), expectedScope); }
        catch (ImportPackageException) { throw; }
        catch (Exception e) when (e is JsonException or KeyNotFoundException or FormatException or InvalidOperationException or OverflowException or ArgumentException)
        { throw new ImportPackageException("MalformedPackage"); }
    }

    private static VerifiedImportPackage ReadCore(string workbookPath, string manifestPath, ImportScope scope)
    {
        var directory = Path.GetDirectoryName(manifestPath)!;
        if (workbookPath != Path.Combine(directory, "standard.xlsx")) throw new ImportPackageException("WorkbookMustBelongToPackage");
        var manifestBytes = File.ReadAllBytes(manifestPath);
        var manifestHash = Convert.ToHexStringLower(SHA256.HashData(manifestBytes));
        using var json = JsonDocument.Parse(manifestBytes);
        var manifest = json.RootElement;
        var contract = new StandardWorkbookContract();
        if (Text(manifest, "schema_version") != "ulist.standard-manifest.v1" || Text(manifest, "contract_sha256") != contract.Sha256 ||
            Text(manifest, "decimal_encoding") != "invariant_text" || Text(manifest, "cleaning_policy") != "trim-whitespace-null-to-dash-v2" || Text(manifest, "missing_value_marker") != "-")
            throw new ImportPackageException("ManifestContractMismatch");
        if (manifest.GetProperty("year").GetInt32() != scope.Year || manifest.GetProperty("semester").GetInt32() != scope.Semester ||
            Text(manifest, "section") != scope.Section || Text(manifest, "batch_id") != scope.BatchId)
            throw new ImportPackageException("ManifestScopeMismatch");
        var artifacts = manifest.GetProperty("artifacts").EnumerateObject().ToDictionary(p => p.Name, p => p.Value.GetString()!, StringComparer.Ordinal);
        if (!artifacts.Keys.Order(StringComparer.Ordinal).SequenceEqual(ArtifactNames.Order(StringComparer.Ordinal)))
            throw new ImportPackageException("ArtifactSetMismatch");
        VerifyArtifacts(directory, artifacts);

        var (tables, semanticHash) = StandardWorkbookDataReader.Read(workbookPath, contract, scope);
        if (semanticHash != Text(manifest, "semantic_sha256")) throw new ImportPackageException("SemanticHashMismatch");
        var declaredSheets = manifest.GetProperty("sheets").EnumerateArray().ToArray();
        if (!declaredSheets.Select(s => Text(s, "name")).SequenceEqual(tables.Select(t => t.Schema.Name)))
            throw new ImportPackageException("ManifestSheetsMismatch");
        for (var i = 0; i < tables.Count; i++)
            if (declaredSheets[i].GetProperty("rows").GetInt32() != tables[i].Rows.Count ||
                declaredSheets[i].GetProperty("declared_empty").GetBoolean() != (tables[i].Rows.Count == 0))
                throw new ImportPackageException("ManifestRowCountMismatch", tables[i].Schema.Name);
        var sources = manifest.GetProperty("sources").EnumerateArray().ToArray();
        ValidateSources(sources, contract);
        var origins = ReadOrigins(Path.Combine(directory, "provenance.jsonl"), tables, sources);
        ValidateCounts(Path.Combine(directory, "normalization-result.json"), tables, origins, semanticHash);
        using var fingerprint = new PackageTokenHash("ulist-batch-v1\n");
        fingerprint.Add(scope.Year); fingerprint.Add(scope.Semester);
        foreach (var value in new[] { scope.Section, Text(manifest, "cleaning_policy"), contract.Sha256, semanticHash, artifacts["provenance.jsonl"] })
            fingerprint.Add(value, 's');
        foreach (var source in sources)
        {
            foreach (var key in new[] { "provider", "id", "profile", "profile_sha256" }) fingerprint.Add(Text(source, key), 's');
            foreach (var table in source.GetProperty("tables").EnumerateArray()) fingerprint.Add(table.GetString(), 's');
        }
        var contentFingerprint = fingerprint.Finish();
        if (contentFingerprint != Text(manifest, "content_fingerprint")) throw new ImportPackageException("ContentFingerprintMismatch");
        VerifyArtifacts(directory, artifacts);
        if (HashFile(manifestPath) != manifestHash) throw new ImportPackageException("ManifestChangedDuringRead");
        return new(scope, manifestHash, contentFingerprint, semanticHash, tables,
            new ReadOnlyDictionary<string, SourceOrigin>(origins), new ReadOnlyDictionary<string, string>(artifacts));
    }

    private static void ValidateSources(JsonElement[] sources, StandardWorkbookContract contract)
    {
        if (sources.Length == 0) throw new ImportPackageException("MissingSources");
        var identities = new HashSet<(string, string)>();
        foreach (var source in sources)
        {
            var provider = Text(source, "provider"); var id = Text(source, "id");
            if (provider is not ("HEDB" or "TVEDB") || string.IsNullOrEmpty(id) || !identities.Add((provider, id)))
                throw new ImportPackageException("InvalidManifestSource");
            foreach (var name in new[] { "sha256", "profile_sha256" })
                if (!IsHash(Text(source, name))) throw new ImportPackageException("InvalidSourceHash");
            var names = source.GetProperty("tables").EnumerateArray().Select(v => v.GetString()).ToArray();
            if (names.Length == 0 || names.Distinct().Count() != names.Length || names.Any(n => !contract.Sheets.Any(s => s.Name == n)))
                throw new ImportPackageException("InvalidSourceTables");
        }
        foreach (var provider in sources.Select(s => Text(s, "provider")).Distinct())
            if (!sources.Where(s => Text(s, "provider") == provider).SelectMany(s => s.GetProperty("tables").EnumerateArray().Select(v => v.GetString())).Order(StringComparer.Ordinal)
                .SequenceEqual(contract.Sheets.Select(s => s.Name).Order(StringComparer.Ordinal)))
                throw new ImportPackageException("IncompleteProviderTables");
    }

    private static Dictionary<string, SourceOrigin> ReadOrigins(string path, IReadOnlyList<StandardSourceTable> tables, JsonElement[] sources)
    {
        var rows = tables.SelectMany(t => t.Rows).ToDictionary(r => r.SourceRowId, StringComparer.Ordinal);
        var origins = new Dictionary<string, SourceOrigin>(StringComparer.Ordinal);
        var sourceTables = sources.ToDictionary(s => (Text(s, "provider"), Text(s, "id")), s => s.GetProperty("tables").EnumerateArray().Select(v => v.GetString()).ToHashSet());
        foreach (var line in File.ReadLines(path, Encoding.UTF8))
        {
            using var json = JsonDocument.Parse(line);
            var item = json.RootElement;
            var provider = Text(item, "provider"); var sourceId = Text(item, "source_id");
            var sheet = Text(item, "standard_sheet"); var sourceSheet = Text(item, "source_sheet");
            var sourceRow = item.GetProperty("source_row").GetInt32(); var disposition = Text(item, "disposition");
            var id = Text(item, "source_row_id");
            if (!sourceTables.TryGetValue((provider, sourceId), out var allowed) || !allowed.Contains(sheet) || sourceRow < 1 || !Dispositions.Contains(disposition))
                throw new ImportPackageException("InvalidProvenanceOrigin", sheet);
            var coordinate = JsonSerializer.Serialize(new object[] { provider, sourceId, sourceSheet, sourceRow }, CoordinateJson);
            if (Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(coordinate))) != id)
                throw new ImportPackageException("SourceRowIdMismatch", sheet);
            int? standardRow = item.TryGetProperty("standard_row", out var number) ? number.GetInt32() : null;
            var issues = item.TryGetProperty("issues", out var issueArray)
                ? issueArray.EnumerateArray().Select(i => new SourceRepresentationIssue(i.GetProperty("column").GetInt32(), i.GetProperty("target").GetString(), Text(i, "code"))).ToArray()
                : [];
            if (!origins.TryAdd(id, new(id, provider, sourceId, sourceSheet, sourceRow, sheet, standardRow, disposition, Array.AsReadOnly(issues))))
                throw new ImportPackageException("DuplicateProvenanceIdentity", sheet);
            if (disposition == "emitted")
            {
                if (!rows.TryGetValue(id, out var row) || row.Schema.Name != sheet || row.RowNumber != standardRow || row.Provider != provider || issues.Length != 0)
                    throw new ImportPackageException("ProvenanceRowMismatch", sheet, standardRow);
            }
            else if (standardRow is not null || rows.ContainsKey(id) || (disposition == "rejected" && issues.Length == 0))
                throw new ImportPackageException("ProvenanceDispositionMismatch", sheet, standardRow);
        }
        if (rows.Keys.Any(id => !origins.ContainsKey(id))) throw new ImportPackageException("MissingProvenanceRows");
        return origins;
    }

    private static void ValidateCounts(string path, IReadOnlyList<StandardSourceTable> tables, Dictionary<string, SourceOrigin> origins, string semanticHash)
    {
        using var document = JsonDocument.Parse(File.ReadAllBytes(path));
        var result = document.RootElement;
        if (Text(result, "schema_version") != "ulist.normalization-result.v1" || Text(result, "semantic_sha256") != semanticHash)
            throw new ImportPackageException("NormalizationResultMismatch");
        var expectedStatus = origins.Values.Any(r => r.Disposition == "rejected") ? "completed_with_rejections" : "completed";
        if (Text(result, "status") != expectedStatus) throw new ImportPackageException("NormalizationStatusMismatch");
        var counts = result.GetProperty("counts");
        if (!counts.EnumerateObject().Select(p => p.Name).Order(StringComparer.Ordinal).SequenceEqual(tables.Select(t => t.Schema.Name).Order(StringComparer.Ordinal)))
            throw new ImportPackageException("NormalizationSheetsMismatch");
        var grouped = origins.Values.GroupBy(r => r.StandardSheet).ToDictionary(g => g.Key, g => g.ToArray());
        foreach (var table in tables)
        {
            var values = grouped.GetValueOrDefault(table.Schema.Name) ?? [];
            var count = counts.GetProperty(table.Schema.Name);
            if (count.GetProperty("scanned").GetInt32() != values.Length)
                throw new ImportPackageException("SourceCountMismatch", table.Schema.Name);
            foreach (var state in Dispositions)
                if (count.GetProperty(state).GetInt32() != values.Count(r => r.Disposition == state))
                    throw new ImportPackageException("SourceDispositionCountMismatch", table.Schema.Name);
        }
    }

    private static void VerifyArtifacts(string directory, Dictionary<string, string> artifacts)
    {
        foreach (var (name, hash) in artifacts)
        {
            if (!File.Exists(Path.Combine(directory, name))) throw new ImportPackageException("MissingArtifact");
            if (!IsHash(hash) || HashFile(Path.Combine(directory, name)) != hash)
                throw new ImportPackageException("ArtifactHashMismatch");
        }
    }
    private static bool IsHash(string value) => value.Length == 64 && value.All(c => c is >= '0' and <= '9' or >= 'a' and <= 'f');
    private static string Text(JsonElement value, string name) => value.GetProperty(name).GetString() ?? throw new ImportPackageException("NullManifestProperty");
    private static string HashFile(string path)
    {
        using var stream = File.OpenRead(path);
        return Convert.ToHexStringLower(SHA256.HashData(stream));
    }
}
