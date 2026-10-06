using System.Text.Json;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Student;
using IPWeb.AccountingImport.Contracts.Accounting;
namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public sealed class JsonSirdAssistancesForStudentPersistence : ISirdAssistancesForStudentPersistence
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web) { WriteIndented = true };
    public SirdAssistancesForStudentPersistenceResult Commit(SirdAssistancesForStudentWritePlan plan, SirdAssistancesForStudentImportRequest request)
    {
        if (request.Target != ReportPersistenceTarget.Json) throw new AccountingImportException([new("PersistenceTargetMismatch", "JSON request target required.", null, null)]);
        if (string.IsNullOrWhiteSpace(request.OutputPath))
            throw new AccountingImportException([new("MissingOutputPath", "--output is required for JSON persistence.", null, null)]);
        var outputPath = Path.GetFullPath(request.OutputPath);
        var protectedPaths = new List<string> { Path.GetFullPath(request.FilePath) };
        if (request.SourceManifestPath is not null)
        {
            protectedPaths.Add(Path.GetFullPath(request.SourceManifestPath));
            using var manifest = JsonDocument.Parse(File.ReadAllText(request.SourceManifestPath));
            if (manifest.RootElement.TryGetProperty("sourcePath", out var original)) protectedPaths.Add(Path.GetFullPath(original.GetString()!));
        }
        if (protectedPaths.Contains(outputPath, StringComparer.Ordinal)) throw new IOException("Output collides with a source or manifest.");
        for (var current = outputPath; current is not null; current = Path.GetDirectoryName(current))
            if ((File.Exists(current) || Directory.Exists(current)) && (File.GetAttributes(current) & FileAttributes.ReparsePoint) != 0) throw new IOException("Symlink output is not supported.");
        Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);
        var result = new SirdAssistancesForStudentPersistenceResult("json", plan.Rows.Count, plan.Rows.Count, false, outputPath);
        using var stream = new FileStream(outputPath, FileMode.CreateNew, FileAccess.Write);
        JsonSerializer.Serialize(stream, new
        {
            schema = "ipweb.student.sird-assistances-for-student.persistence-artifact.v1",
            persistence = result,
            writePlan = plan
        }, JsonOptions);
        return result;
    }
}
