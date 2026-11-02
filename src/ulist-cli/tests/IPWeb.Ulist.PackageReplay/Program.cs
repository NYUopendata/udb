using System.Security.Cryptography;
using System.Text.Json;
using IPWeb.Ulist.Application;
using IPWeb.Ulist.Infrastructure;

// Acceptance harness, not a product command: no database configuration or IO.
if (args.Length != 2) throw new ArgumentException("ExpectedPackageDirectoryAndNewReport");
var packagePath = Path.GetFullPath(args[0]);
var reportPath = Path.GetFullPath(args[1]);
using var manifest = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(packagePath, "manifest.json")));
var root = manifest.RootElement;
var scope = new ImportScope(root.GetProperty("year").GetInt32(), root.GetProperty("semester").GetInt32(),
    root.GetProperty("section").GetString()!, root.GetProperty("batch_id").GetString()!);
var package = new StandardImportPackageReader().Read(Path.Combine(packagePath, "standard.xlsx"), Path.Combine(packagePath, "manifest.json"), scope);
var relations = new ImportSourceRelationService().Build(package.Tables);
var legacyComparison = LegacyRelationOracle.Verify(package, relations);
var result = new
{
    Status = "PackageVerified", Committed = false, DatabaseAccessed = false,
    package.ManifestSha256, package.SemanticSha256, package.ContentFingerprint,
    Sheets = package.Tables.Select(t => new { t.Schema.Name, Rows = t.Rows.Count }),
    SourceRows = package.Origins.Count,
    EmittedRows = package.Tables.Sum(t => t.Rows.Count),
    Cells = package.Tables.Sum(t => (long)t.Rows.Count * t.Schema.Headers.Count),
    Dispositions = package.Origins.Values.GroupBy(r => r.Disposition).ToDictionary(g => g.Key, g => g.Count()),
    // Each row is represented independently even when teacher IDs/values repeat.
    DistinctSourceRowIds = package.Tables.SelectMany(t => t.Rows).Select(r => r.SourceRowId).Distinct().Count(),
    LegacyRelationComparison = legacyComparison,
    Relations = new
    {
        Colleges = relations.Colleges.Count,
        Resolved = relations.Rows.Count(r => r.IsResolved),
        ParentReferenceReuses = relations.Rows.Count(r => r.ReusesExistingParent),
        Issues = relations.Rows.Where(r => !r.IsResolved).GroupBy(r => r.IssueCode!).ToDictionary(g => g.Key, g => g.Count()),
        FieldAndBusinessValidationExecuted = false
    }
};
using var output = new FileStream(reportPath, FileMode.CreateNew, FileAccess.Write, FileShare.None);
JsonSerializer.Serialize(output, result, new JsonSerializerOptions { WriteIndented = true });
Console.WriteLine(JsonSerializer.Serialize(new { result.Status, result.SourceRows, result.EmittedRows, result.Cells, result.Committed }));
