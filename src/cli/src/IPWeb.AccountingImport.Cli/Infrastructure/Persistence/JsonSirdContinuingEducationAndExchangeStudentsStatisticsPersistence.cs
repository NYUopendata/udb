using System.Text.Json;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public sealed class JsonSirdContinuingEducationAndExchangeStudentsStatisticsPersistence
    : ISirdContinuingEducationAndExchangeStudentsStatisticsPersistence
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true,
    };

    public SirdContinuingEducationAndExchangeStudentsStatisticsPersistenceResult Commit(
        SirdContinuingEducationAndExchangeStudentsStatisticsWritePlan writePlan,
        SirdContinuingEducationAndExchangeStudentsStatisticsImportRequest request)
    {
        var outputPath = request.OutputPath;
        if (string.IsNullOrWhiteSpace(outputPath))
        {
            throw new InvalidOperationException("OutputPath is required for JSON persistence.");
        }

        var artifact = new SirdContinuingEducationAndExchangeStudentsStatisticsJsonArtifact(
            Schema: "ipweb.student.student-sird-continuing-education-and-exchange-students-statistics.persistence-artifact.v1",
            Persistence: new SirdContinuingEducationAndExchangeStudentsStatisticsPersistenceResult(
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
