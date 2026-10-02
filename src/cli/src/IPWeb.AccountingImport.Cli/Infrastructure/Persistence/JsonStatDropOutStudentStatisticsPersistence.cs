using System.Text.Json;
using System.Text.Json.Serialization;
using IPWeb.AccountingImport.Cli.Student;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public sealed class JsonStatDropOutStudentStatisticsPersistence
    : IStatDropOutStudentStatisticsPersistence
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    };

    public StatDropOutStudentStatisticsPersistenceResult Commit(
        StatDropOutStudentStatisticsWritePlan writePlan,
        StatDropOutStudentStatisticsImportRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.OutputPath))
        {
            throw new StatDropOutStudentStatisticsImportException(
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

        var preparedRowCount = writePlan.DetailRows.Count + writePlan.UniversityRows.Count;
        var result = new StatDropOutStudentStatisticsPersistenceResult(
            Provider: "json",
            DetailTableName: writePlan.DetailTableName,
            UniversityTableName: writePlan.UniversityTableName,
            PreparedRowCount: preparedRowCount,
            CommittedRowCount: preparedRowCount,
            ArtifactPath: outputPath,
            HasDatabaseSideEffects: false);

        var artifact = new StatDropOutStudentStatisticsJsonArtifact(
            Schema: "ipweb.student.stat-drop-out-student-statistics.persistence-artifact.v1",
            Persistence: result,
            WritePlan: writePlan);

        File.WriteAllText(outputPath, JsonSerializer.Serialize(artifact, JsonOptions));
        return result;
    }
}
