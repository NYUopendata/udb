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
        if (string.IsNullOrWhiteSpace(request.OutputPath))
        {
            throw new SchoolImportException(
            [
                new("MissingOutputPath", "--output is required when --target json is used.", null, null),
            ]);
        }

        var outputPath = Path.GetFullPath(request.OutputPath);
        var directory = Path.GetDirectoryName(outputPath);
        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }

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

        File.WriteAllText(outputPath, JsonSerializer.Serialize(artifact, JsonOptions));
        return result;
    }
}
