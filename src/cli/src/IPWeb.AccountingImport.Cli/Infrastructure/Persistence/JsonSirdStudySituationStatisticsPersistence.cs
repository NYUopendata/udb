using System.Text.Json;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public sealed class JsonSirdStudySituationStatisticsPersistence
    : ISirdStudySituationStatisticsPersistence
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true,
    };

    public SirdStudySituationStatisticsPersistenceResult Commit(
        SirdStudySituationStatisticsWritePlan writePlan,
        SirdStudySituationStatisticsImportRequest request)
    {
        var outputPath = request.OutputPath;
        if (string.IsNullOrWhiteSpace(outputPath))
        {
            throw new InvalidOperationException("OutputPath is required for JSON persistence.");
        }

        var artifact = new SirdStudySituationStatisticsJsonArtifact(
            Schema: "ipweb.student.student-sird-study-situation-statistics.persistence-artifact.v1",
            Persistence: new SirdStudySituationStatisticsPersistenceResult(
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
