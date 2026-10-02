using System.Text.Json;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public sealed class JsonSirdDelayGraduationStatisticsPersistence
    : ISirdDelayGraduationStatisticsPersistence
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true,
    };

    public SirdDelayGraduationStatisticsPersistenceResult Commit(
        SirdDelayGraduationStatisticsWritePlan writePlan,
        SirdDelayGraduationStatisticsImportRequest request)
    {
        var outputPath = request.OutputPath;
        if (string.IsNullOrWhiteSpace(outputPath))
        {
            throw new InvalidOperationException("OutputPath is required for JSON persistence.");
        }

        var artifact = new SirdDelayGraduationStatisticsJsonArtifact(
            Schema: "ipweb.student.student-sird-delay-graduation-statistics.persistence-artifact.v1",
            Persistence: new SirdDelayGraduationStatisticsPersistenceResult(
                Provider: "json",
                TableName: writePlan.TableName,
                PreparedRowCount: writePlan.Rows.Count,
                CommittedRowCount: writePlan.Rows.Count,
                ArtifactPath: outputPath,
                HasDatabaseSideEffects: false),
            WritePlan: writePlan);

        var directory = Path.GetDirectoryName(outputPath);
        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }

        File.WriteAllText(outputPath, JsonSerializer.Serialize(artifact, JsonOptions));
        return artifact.Persistence;
    }
}
