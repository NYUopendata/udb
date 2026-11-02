using System.Text.Json;
using System.Text.Json.Serialization;
using IPWeb.AccountingImport.Cli.School;
using IPWeb.AccountingImport.Contracts.School;

namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public sealed class JsonTeacherTeachingRatioPersistence : ITeacherTeachingRatioPersistence
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    };

    public TeacherTeachingRatioPersistenceResult Commit(
        TeacherTeachingRatioWritePlan writePlan,
        TeacherTeachingRatioImportRequest request)
    {
        if (request.Target != TeacherTeachingRatioPersistenceTarget.Json || !request.DryRun)
            throw new SchoolImportException([new("PersistenceTargetMismatch", "JSON requires a request preview target; existing write-plan DryRun is informational.", null, null)]);
        if (string.IsNullOrWhiteSpace(request.OutputPath))
        {
            throw new SchoolImportException(
            [
                new("MissingOutputPath", "--output is required when --target json is used.", null, null),
            ]);
        }

        var outputPath = Path.GetFullPath(request.OutputPath);
        var protectedPaths = new List<string?> { request.FilePath, request.SourceManifestPath };
        if (!string.IsNullOrWhiteSpace(request.SourceManifestPath))
        {
            using var manifest = JsonDocument.Parse(File.ReadAllText(request.SourceManifestPath));
            protectedPaths.Add(manifest.RootElement.GetProperty("sourcePath").GetString());
            protectedPaths.Add(manifest.RootElement.GetProperty("outputPath").GetString());
        }
        if (protectedPaths.Where(p => !string.IsNullOrWhiteSpace(p)).Any(p => Path.GetFullPath(p!) == outputPath) || File.Exists(outputPath) || Directory.Exists(outputPath) || new FileInfo(outputPath).LinkTarget is not null)
            throw new SchoolImportException([new("OutputInputCollision", "JSON output must be a new path distinct from all source and manifest paths.", null, null)]);
        for (var parent = Directory.GetParent(outputPath); parent is not null; parent = parent.Parent)
            if (parent.LinkTarget is not null) throw new SchoolImportException([new("OutputInputCollision", "Output symlink directories are unsupported.", null, null)]);

        var preparedRowCount = writePlan.RatioRows.Count + writePlan.AllocationRows.Count;
        var result = new TeacherTeachingRatioPersistenceResult(
            Provider: "json",
            PrimaryTableName: writePlan.PrimaryTableName,
            DetailTableName: writePlan.DetailTableName,
            PreparedRowCount: preparedRowCount,
            CommittedRowCount: preparedRowCount,
            ArtifactPath: outputPath,
            HasDatabaseSideEffects: false);

        var artifact = new TeacherTeachingRatioJsonArtifact(
            Schema: "ipweb.school.teacher-teaching-ratio.persistence-artifact.v1",
            Persistence: result,
            WritePlan: writePlan);

        var bytes = JsonSerializer.SerializeToUtf8Bytes(artifact, JsonOptions);
        Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);
        using var stream = new FileStream(outputPath, FileMode.CreateNew, FileAccess.Write, FileShare.None);
        stream.Write(bytes);
        return result;
    }
}
